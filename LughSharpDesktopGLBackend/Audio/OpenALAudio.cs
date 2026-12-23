// ///////////////////////////////////////////////////////////////////////////////
// MIT License
//
// Copyright (c) 2024 Circa64 Software Projects / Richard Ikin.
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// ///////////////////////////////////////////////////////////////////////////////

using JetBrains.Annotations;

using LughSharp.Source.Audio;
using LughSharp.Source.Collections;
using LughSharp.Source.Maths;
using LughSharp.Source.Utils.Exceptions;

using Exception = System.Exception;

using JetBrains.Annotations;

using LughSharp.Source.Audio.MockAudio;
using LughSharp.Source.Utils.Logging;

using Silk.NET.OpenAL;

namespace LughSharpDesktopGLBackend.Audio;

public delegate OpenALSound SoundFactory( OpenALAudio audio, FileInfo file );
public delegate OpenALMusic MusicFactory( OpenALAudio audio, FileInfo file );

[PublicAPI]
public sealed unsafe class OpenALAudio : IAudio
{
    /// <summary>
    /// True if OpenAL couldn't be loaded or no device/context could be created.
    /// While true, every method is a safe no-op.
    /// </summary>
    public bool NoDevice { get; private set; }

    /// <summary>
    /// Shared OpenAL API instance for OpenALSound / OpenALMusic to use.
    /// Only valid when <see cref="NoDevice"/> is false.
    /// </summary>
    public AL Al { get; private set; } = null!;

    /// <summary>
    /// Currently playing streamed music, updated every frame by <see cref="Update"/>.
    /// </summary>
    public List< OpenALMusic > Music { get; } = new( 1 );

    // ========================================================================

    private readonly List< uint >                      _allSources;
    private readonly List< uint >                      _idleSources;
    private readonly Dictionary< long, int >           _soundIdToSource = new();
    private readonly Dictionary< int, long >           _sourceToSoundId = new();
    private readonly Dictionary< string, MusicFactory> _musicFactories  = new();
    private readonly Dictionary< string, SoundFactory> _soundFactories  = new();
    private readonly OpenALSound?[]                    _recentSounds;
    private readonly int                               _deviceBufferCount;
    private readonly int                               _deviceBufferSize;

    private ALContext? _alc;
    private Device*    _device;
    private Context*   _context;
    private int        _mostRecentSound = -1;
    private long       _nextSoundId;
    private bool       _disposed;

    // ========================================================================

    public OpenALAudio( int simultaneousSources = 16,
                        int deviceBufferCount = 9,
                        int deviceBufferSize = 512 )
    {
        _deviceBufferSize  = deviceBufferSize;
        _deviceBufferCount = deviceBufferCount;
        _allSources        = new List< uint >( simultaneousSources );
        _idleSources       = new List< uint >( simultaneousSources );
        _recentSounds      = new OpenALSound?[ Math.Max( simultaneousSources, 1 ) ];

        // Assumes constructors of the form (OpenALAudio, FileInfo) as in LibGDX.
        RegisterMusic( "ogg", ( a, f ) => new Ogg.Music( a, f ) );
        RegisterMusic( "wav", ( a, f ) => new Wav.Music( a, f ) );
        RegisterMusic( "mp3", ( a, f ) => new Mp3.Music( a, f ) );

        RegisterSound( "ogg", ( a, f ) => new Ogg.Sound( a, f ) );
        RegisterSound( "wav", ( a, f ) => new Wav.Sound( a, f ) );
        RegisterSound( "mp3", ( a, f ) => new Mp3.Sound( a, f ) );

        if ( !TryInitialiseDevice() )
        {
            NoDevice = true;

            return;
        }

        // The hardware/driver may give us fewer sources than requested
        for ( var i = 0; i < simultaneousSources; i++ )
        {
            uint sourceId = Al.GenSource();

            if ( Al.GetError() != AudioError.NoError )
            {
                break;
            }

            _allSources.Add( sourceId );
        }

        _idleSources.AddRange( _allSources );

        float* orientation = stackalloc float[] { 0f, 0f, -1f, 0f, 1f, 0f };

        Al.SetListenerProperty( ListenerFloatArray.Orientation, orientation );
        Al.SetListenerProperty( ListenerVector3.Velocity, 0f, 0f, 0f );
        Al.SetListenerProperty( ListenerVector3.Position, 0f, 0f, 0f );
    }

    private bool TryInitialiseDevice()
    {
        try
        {
            _alc = ALContext.GetApi();
            Al   = AL.GetApi();

            // Empty string = default device
            _device = _alc.OpenDevice( "" );

            if ( _device == null )
            {
                TraceLog.Error( "Unable to initialise Audio Device: No device found" );
                
                return false;
            }

            _context = _alc.CreateContext( _device, null );

            if ( ( _context == null ) || !_alc.MakeContextCurrent( _context ) )
            {
                TraceLog.Error( "Unable to initialise Audio Device: Failed to create context" );
                
                DestroyDevice();

                return false;
            }

            return true;
        }
        catch ( Exception ex )
        {
            // Typically DllNotFoundException when the OpenAL native library is missing.
            TraceLog.Error( $"Unable to initialise Audio Device: {ex.GetType()}, {ex.Message}" );
            
            DestroyDevice();

            return false;
        }
    }

    private void DestroyDevice()
    {
        if ( _alc == null )
        {
            return;
        }

        if ( _context != null )
        {
            _alc.MakeContextCurrent( null );
            _alc.DestroyContext( _context );
            _context = null;
        }

        if ( _device != null )
        {
            _alc.CloseDevice( _device );
            _device = null;
        }
    }

    // ========================================================================

    public ISound NewSound( FileInfo? file )
    {
        Guard.Against.Null( file );

        if ( !_soundFactories.TryGetValue( GetExtension( file ), out SoundFactory? factory ) )
        {
            throw new LughRuntimeException( $"Unknown file extension for sound: {file}" );
        }

        try
        {
            return factory( this, file );
        }
        catch ( Exception ex )
        {
            throw new LughRuntimeException( $"Error creating sound for file: {file}", ex );
        }
    }

    public IMusic NewMusic( FileInfo? file )
    {
        Guard.Against.Null( file );

        if ( !_musicFactories.TryGetValue( GetExtension( file ), out MusicFactory? factory ) )
        {
            throw new LughRuntimeException( $"Unknown file extension for music: {file}" );
        }

        try
        {
            return factory( this, file );
        }
        catch ( Exception ex )
        {
            throw new LughRuntimeException( $"Error creating music for file: {file}", ex );
        }
    }

    public void RegisterSound( string extension, SoundFactory factory )
    {
        Guard.Against.Null( extension );
        Guard.Against.Null( factory );

        _soundFactories[ NormaliseExtension( extension ) ] = factory;
    }

    public void RegisterMusic( string extension, MusicFactory factory )
    {
        Guard.Against.Null( extension );
        Guard.Against.Null( factory );

        _musicFactories[ NormaliseExtension( extension ) ] = factory;
    }

    public void Update()
    {
        if ( NoDevice )
        {
            return;
        }

        // Music.Update() can end up calling Stop(), which removes the track from this list.
        // A foreach would throw, so walk backwards (and re-check the bounds each time).
        for ( int i = Music.Count - 1; i >= 0; i-- )
        {
            if ( i < Music.Count )
            {
                Music[ i ].Update();
            }
        }
    }

    // ========================================================================

    public IAudioDevice NewAudioDevice( int sampleRate, bool isMono )
    {
        if ( NoDevice )
        {
            return new MockAudioDevice( isMono );
        }

        return new OpenALAudioDevice( this, sampleRate, isMono, _deviceBufferSize, _deviceBufferCount );
    }

    public IAudioRecorder NewAudioRecorder( int samplingRate, bool isMono )
    {
        // Recording isn't implemented. Options for later: OpenAL capture (ALC_EXT_CAPTURE),
        // or NAudio's WaveInEvent if a Windows-only recorder is acceptable.
        throw new NotSupportedException( "Audio recording is not supported by this backend yet." );
    }

    // ========================================================================
    // Source management
    // ========================================================================

    /// <returns>
    /// A source id, 0 if there is no device, or -1 if every source is busy.
    /// </returns>
    public int ObtainSource( bool isMusic )
    {
        if ( NoDevice )
        {
            return 0;
        }

        for ( var i = 0; i < _idleSources.Count; i++ )
        {
            uint sourceId = _idleSources[ i ];

            Al.GetSourceProperty( sourceId, GetSourceInteger.SourceState, out int state );

            if ( ( state == ( int )SourceState.Playing ) || ( state == ( int )SourceState.Paused ) )
            {
                continue;
            }

            if ( isMusic )
            {
                // Music owns its source until FreeSource() hands it back
                _idleSources.RemoveAt( i );
            }
            else
            {
                // Sound sources stay in the idle list and get recycled
                ForgetSource( ( int )sourceId );

                long soundId = _nextSoundId++;

                _sourceToSoundId[ ( int )sourceId ] = soundId;
                _soundIdToSource[ soundId ]         = ( int )sourceId;
            }

            Al.SourceStop( sourceId );
            Al.SetSourceProperty( sourceId, SourceInteger.Buffer, 0 );
            Al.SetSourceProperty( sourceId, SourceFloat.Gain, 1f );
            Al.SetSourceProperty( sourceId, SourceFloat.Pitch, 1f );
            Al.SetSourceProperty( sourceId, SourceVector3.Position, 0f, 0f, 1f );

            return ( int )sourceId;
        }

        return -1;
    }

    public void FreeSource( int sourceId )
    {
        if ( NoDevice )
        {
            return;
        }

        Al.SourceStop( ( uint )sourceId );
        Al.SetSourceProperty( ( uint )sourceId, SourceInteger.Buffer, 0 );

        ForgetSource( sourceId );

        _idleSources.Add( ( uint )sourceId );
    }

    public void FreeBuffer( int bufferId )
    {
        if ( NoDevice )
        {
            return;
        }

        foreach ( uint sourceId in _idleSources )
        {
            if ( SourceUsesBuffer( sourceId, bufferId ) )
            {
                ForgetSource( ( int )sourceId );

                Al.SourceStop( sourceId );
                Al.SetSourceProperty( sourceId, SourceInteger.Buffer, 0 );
            }
        }
    }

    public void StopSourcesWithBuffer( int bufferId )
    {
        if ( NoDevice )
        {
            return;
        }

        foreach ( uint sourceId in _idleSources )
        {
            if ( SourceUsesBuffer( sourceId, bufferId ) )
            {
                ForgetSource( ( int )sourceId );

                Al.SourceStop( sourceId );
            }
        }
    }

    public void PauseSourcesWithBuffer( int bufferId )
    {
        if ( NoDevice )
        {
            return;
        }

        foreach ( uint sourceId in _idleSources )
        {
            if ( SourceUsesBuffer( sourceId, bufferId ) )
            {
                Al.SourcePause( sourceId );
            }
        }
    }

    public void ResumeSourcesWithBuffer( int bufferId )
    {
        if ( NoDevice )
        {
            return;
        }

        foreach ( uint sourceId in _idleSources )
        {
            if ( SourceUsesBuffer( sourceId, bufferId ) && IsPaused( sourceId ) )
            {
                Al.SourcePlay( sourceId );
            }
        }
    }

    // ========================================================================
    // Per-sound control (by sound id)
    // ========================================================================

    public long GetSoundId( int sourceId )
    {
        return _sourceToSoundId.TryGetValue( sourceId, out long soundId ) ? soundId : -1;
    }

    public int GetSourceId( long soundId )
    {
        return _soundIdToSource.TryGetValue( soundId, out int sourceId ) ? sourceId : -1;
    }

    public void StopSound( long soundId )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SourceStop( source );
        }
    }

    public void PauseSound( long soundId )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SourcePause( source );
        }
    }

    public void ResumeSound( long soundId )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) && IsPaused( source ) )
        {
            Al.SourcePlay( source );
        }
    }

    public void SetSoundGain( long soundId, float volume )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SetSourceProperty( source, SourceFloat.Gain, volume );
        }
    }

    public void SetSoundLooping( long soundId, bool looping )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SetSourceProperty( source, SourceBoolean.Looping, looping );
        }
    }

    public void SetSoundPitch( long soundId, float pitch )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SetSourceProperty( source, SourceFloat.Pitch, pitch );
        }
    }

    public void SetSoundPan( long soundId, float pan, float volume )
    {
        if ( !NoDevice && TryGetSource( soundId, out uint source ) )
        {
            Al.SetSourceProperty( source,
                                  SourceVector3.Position,
                                  MathUtils.Cos( ( pan - 1 ) * MathUtils.HalfPi ),
                                  0f,
                                  MathUtils.Sin( ( pan + 1 ) * MathUtils.HalfPi ) );

            Al.SetSourceProperty( source, SourceFloat.Gain, volume );
        }
    }

    // ========================================================================
    // Recently-played tracking
    // ========================================================================

    /// <summary>
    /// Retains a list of the most recently played sounds and stops the sound played
    /// least recently if necessary for a new sound to play.
    /// </summary>
    public void Retain( OpenALSound sound, bool stop )
    {
        // Move the pointer ahead and wrap
        _mostRecentSound = ( _mostRecentSound + 1 ) % _recentSounds.Length;

        if ( stop )
        {
            // Stop the least recent sound (the one we are about to bump off the buffer)
            _recentSounds[ _mostRecentSound ]?.Stop();
        }

        _recentSounds[ _mostRecentSound ] = sound;
    }

    /// <summary>
    /// Removes the disposed sound from the least recently played list.
    /// </summary>
    public void Forget( OpenALSound sound )
    {
        for ( var i = 0; i < _recentSounds.Length; i++ )
        {
            if ( _recentSounds[ i ] == sound )
            {
                _recentSounds[ i ] = null;
            }
        }
    }

    // ========================================================================
    // Helpers
    // ========================================================================

    private bool TryGetSource( long soundId, out uint source )
    {
        if ( _soundIdToSource.TryGetValue( soundId, out int id ) )
        {
            source = ( uint )id;

            return true;
        }

        source = 0;

        return false;
    }

    private void ForgetSource( int sourceId )
    {
        if ( _sourceToSoundId.Remove( sourceId, out long soundId ) )
        {
            _soundIdToSource.Remove( soundId );
        }
    }

    private bool SourceUsesBuffer( uint sourceId, int bufferId )
    {
        Al.GetSourceProperty( sourceId, GetSourceInteger.Buffer, out int current );

        return current == bufferId;
    }

    private bool IsPaused( uint sourceId )
    {
        Al.GetSourceProperty( sourceId, GetSourceInteger.SourceState, out int state );

        return state == ( int )SourceState.Paused;
    }

    // FileInfo.Extension includes the dot (".ogg"), registrations don't ("ogg")
    private static string GetExtension( FileInfo file ) => NormaliseExtension( file.Extension );

    private static string NormaliseExtension( string extension ) => extension.TrimStart( '.' ).ToLowerInvariant();

    // ========================================================================

    public void Dispose()
    {
        if ( _disposed )
        {
            return;
        }

        _disposed = true;

        if ( !NoDevice )
        {
            foreach ( uint sourceId in _allSources )
            {
                Al.GetSourceProperty( sourceId, GetSourceInteger.SourceState, out int state );

                if ( state != ( int )SourceState.Stopped )
                {
                    Al.SourceStop( sourceId );
                }
            }

            Al.DeleteSources( _allSources.ToArray() );

            _sourceToSoundId.Clear();
            _soundIdToSource.Clear();
            _allSources.Clear();
            _idleSources.Clear();

            DestroyDevice();

            Al.Dispose();
        }

        _alc?.Dispose();
    }
}

// ============================================================================
// ============================================================================