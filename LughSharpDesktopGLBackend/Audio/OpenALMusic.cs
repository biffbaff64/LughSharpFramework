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
using LughSharp.Source.Maths;
using LughSharp.Source.Utils.Exceptions;

namespace LughSharpDesktopGLBackend.Audio;

// NOTE: add your own namespace. Written against Silk.NET.OpenAL 2.x - not compiled here,
// so check enum/overload names against your installed version.

using JetBrains.Annotations;

using Silk.NET.OpenAL;

[PublicAPI]
public abstract unsafe class OpenALMusic : IMusic
{
    public const int InvalidSourceId = -1;

    public int                           SourceId             { get; private set; } = InvalidSourceId;
    public IMusic.IOnCompletionListener? OnCompletionListener { get; set; }
    public bool                          IsLooping            { get; set; }

    // ========================================================================

    protected readonly FileInfo File;

    // ========================================================================

    private const int BufferSize     = 4096 * 10;
    private const int BufferCount    = 3;
    private const int BytesPerSample = 2;

    // Shared scratch buffer, as in LibGDX. Safe because all music is updated on one thread.
    private static readonly byte[] _tempBytes = new byte[ BufferSize ];

    private readonly OpenALAudio  _audio;
    private readonly List< float > _renderedSecondsQueue = new( BufferCount );

    private uint[]?      _buffers;
    private BufferFormat _format = BufferFormat.Stereo16;
    private int          _channels = 2;
    private int          _sampleRate;
    private float        _pan;
    private float        _volume = 1;
    private float        _maxSecondsPerBuffer;
    private float        _renderedSeconds;
    private bool         _isPlaying;

    // ========================================================================

    protected OpenALMusic( OpenALAudio audio, FileInfo file )
    {
        _audio = audio;
        File   = file;
    }

    public void Play()
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        AL al = _audio.Al;

        if ( SourceId == InvalidSourceId )
        {
            SourceId = _audio.ObtainSource( true );

            if ( SourceId == InvalidSourceId )
            {
                return;
            }

            _audio.Music.Add( this );

            if ( _buffers == null )
            {
                al.GetError(); // Clear any stale error

                _buffers = al.GenBuffers( BufferCount );

                AudioError err = al.GetError();

                if ( err != AudioError.NoError )
                {
                    _buffers = null;

                    Stop(); // Give the source back before throwing

                    throw new LughRuntimeException( $"Unable to allocate audio buffers. AL Error: {err}" );
                }
            }

            al.SetSourceProperty( Source, SourceBoolean.Looping, false );

            SetPan( _pan, _volume );

            var filled = false; // Check if there's anything to actually play.

            for ( var i = 0; i < BufferCount; i++ )
            {
                uint bufferId = _buffers[ i ];

                if ( !Fill( bufferId ) )
                {
                    break;
                }

                filled = true;

                al.SourceQueueBuffers( Source, 1, &bufferId );
            }

            if ( !filled )
            {
                Stop();

                OnCompletionListener?.OnCompletion( this );

                return;
            }

            if ( al.GetError() != AudioError.NoError )
            {
                Stop();

                return;
            }
        }

        if ( !_isPlaying )
        {
            al.SourcePlay( Source );

            _isPlaying = true;
        }
    }

    public bool IsPlaying
    {
        get => !_audio.NoDevice && ( SourceId != InvalidSourceId ) && _isPlaying;
        set { }
    }

    public void Stop()
    {
        if ( _audio.NoDevice || ( SourceId == InvalidSourceId ) )
        {
            return;
        }

        _audio.Music.Remove( this );

        Reset();

        _audio.FreeSource( SourceId );

        SourceId         = InvalidSourceId;
        _renderedSeconds = 0;

        _renderedSecondsQueue.Clear();

        _isPlaying = false;
    }

    public void Pause()
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        if ( SourceId != InvalidSourceId )
        {
            _audio.Al.SourcePause( Source );
        }

        _isPlaying = false;
    }

    public void SetVolume( float volume )
    {
        _volume = volume;

        if ( _audio.NoDevice )
        {
            return;
        }

        if ( SourceId != InvalidSourceId )
        {
            _audio.Al.SetSourceProperty( Source, SourceFloat.Gain, volume );
        }
    }

    public float GetVolume()
    {
        return _volume;
    }

    public void SetPan( float pan, float volume )
    {
        _volume = volume;
        _pan    = pan;

        if ( _audio.NoDevice || ( SourceId == InvalidSourceId ) )
        {
            return;
        }

        AL al = _audio.Al;

        al.SetSourceProperty( Source,
                              SourceVector3.Position,
                              MathUtils.Cos( ( pan - 1 ) * MathUtils.HalfPi ),
                              0f,
                              MathUtils.Sin( ( pan + 1 ) * MathUtils.HalfPi ) );

        al.SetSourceProperty( Source, SourceFloat.Gain, volume );
    }

    public void SetPosition( float position )
    {
        if ( _audio.NoDevice || ( SourceId == InvalidSourceId ) )
        {
            return;
        }

        AL al = _audio.Al;

        bool wasPlaying = _isPlaying;

        _isPlaying = false;

        al.SourceStop( Source );

        // On a stopped source, setting Buffer to 0 unqueues everything
        al.SetSourceProperty( Source, SourceInteger.Buffer, 0 );

        while ( _renderedSecondsQueue.Count > 0 )
        {
            _renderedSeconds = PopOldest();
        }

        if ( position <= _renderedSeconds )
        {
            Reset();

            _renderedSeconds = 0;
        }

        while ( _renderedSeconds < ( position - _maxSecondsPerBuffer ) )
        {
            if ( Read( _tempBytes ) <= 0 )
            {
                break;
            }

            _renderedSeconds += _maxSecondsPerBuffer;
        }

        _renderedSecondsQueue.Insert( 0, _renderedSeconds );

        var filled = false;

        for ( var i = 0; i < BufferCount; i++ )
        {
            uint bufferId = _buffers![ i ];

            if ( !Fill( bufferId ) )
            {
                break;
            }

            filled = true;

            al.SourceQueueBuffers( Source, 1, &bufferId );
        }

        PopOldest();

        if ( !filled )
        {
            Stop();

            OnCompletionListener?.OnCompletion( this );

            return;
        }

        al.SetSourceProperty( Source, SourceFloat.SecOffset, position - _renderedSeconds );

        if ( wasPlaying )
        {
            al.SourcePlay( Source );

            _isPlaying = true;
        }
    }

    public float GetPosition()
    {
        if ( _audio.NoDevice || ( SourceId == InvalidSourceId ) )
        {
            return 0;
        }

        _audio.Al.GetSourceProperty( Source, SourceFloat.SecOffset, out float offset );

        return _renderedSeconds + offset;
    }

    public void Dispose()
    {
        Stop();

        if ( _audio.NoDevice || ( _buffers == null ) )
        {
            return;
        }

        _audio.Al.DeleteBuffers( _buffers );

        _buffers             = null;
        OnCompletionListener = null;
    }

    protected void Setup( int channels, int sampleRate )
    {
        _channels            = channels;
        _format              = channels > 1 ? BufferFormat.Stereo16 : BufferFormat.Mono16;
        _sampleRate          = sampleRate;
        _maxSecondsPerBuffer = ( float )BufferSize / ( BytesPerSample * channels * sampleRate );
    }

    /// <summary>
    /// Fills as much of the buffer as possible and returns the number of
    /// bytes filled. Returns &lt;= 0 to indicate the end of the stream.
    /// </summary>
    public abstract int Read( byte[] buffer );

    /// <summary>
    /// Resets the stream to the beginning.
    /// </summary>
    public abstract void Reset();

    /// <summary>
    /// By default, does just the same as Reset().
    /// Override to add special behaviour (e.g. in Ogg.Music).
    /// </summary>
    protected virtual void Loop()
    {
        Reset();
    }

    public int GetChannels()
    {
        return _channels;
    }

    public int GetRate()
    {
        return _sampleRate;
    }

    /// <summary>
    /// Called every frame by <see cref="OpenALAudio.Update"/>. Recycles processed
    /// buffers, refills them from the decoder and restarts the source after an underrun.
    /// </summary>
    public void Update()
    {
        if ( _audio.NoDevice || ( SourceId == InvalidSourceId ) )
        {
            return;
        }

        AL   al     = _audio.Al;
        uint source = Source;
        var  end    = false;

        al.GetError(); // Clear any stale error so the checks below are meaningful

        al.GetSourceProperty( source, GetSourceInteger.BuffersProcessed, out int processed );

        while ( processed-- > 0 )
        {
            uint bufferId;

            al.SourceUnqueueBuffers( source, 1, &bufferId );

            if ( al.GetError() != AudioError.NoError )
            {
                break;
            }

            if ( _renderedSecondsQueue.Count > 0 )
            {
                _renderedSeconds = PopOldest();
            }

            if ( end )
            {
                continue;
            }

            if ( Fill( bufferId ) )
            {
                al.SourceQueueBuffers( source, 1, &bufferId );
            }
            else
            {
                end = true;
            }
        }

        if ( end )
        {
            al.GetSourceProperty( source, GetSourceInteger.BuffersQueued, out int queued );

            if ( queued == 0 )
            {
                Stop();

                OnCompletionListener?.OnCompletion( this );

                return;
            }
        }

        // A buffer underflow will cause the source to stop.
        if ( _isPlaying )
        {
            al.GetSourceProperty( source, GetSourceInteger.SourceState, out int state );

            if ( state != ( int )SourceState.Playing )
            {
                al.SourcePlay( source );
            }
        }
    }

    private bool Fill( uint bufferId )
    {
        int length = Read( _tempBytes );

        if ( length <= 0 )
        {
            if ( !IsLooping )
            {
                return false;
            }

            Loop();

            length = Read( _tempBytes );

            if ( length <= 0 )
            {
                return false;
            }

            if ( _renderedSecondsQueue.Count > 0 )
            {
                _renderedSecondsQueue[ 0 ] = 0;
            }
        }

        // Queue is newest-first: index 0 is the most recently filled buffer
        float previousLoadedSeconds = _renderedSecondsQueue.Count > 0 ? _renderedSecondsQueue[ 0 ] : 0;
        float currentBufferSeconds  = ( _maxSecondsPerBuffer * length ) / BufferSize;

        _renderedSecondsQueue.Insert( 0, previousLoadedSeconds + currentBufferSeconds );

        // Upload only the bytes actually read, not the whole scratch buffer
        fixed ( byte* data = _tempBytes )
        {
            _audio.Al.BufferData( bufferId, _format, data, length, _sampleRate );
        }

        return true;
    }

    // Removes and returns the oldest entry (the end of the newest-first list)
    private float PopOldest()
    {
        int   last  = _renderedSecondsQueue.Count - 1;
        float value = _renderedSecondsQueue[ last ];

        _renderedSecondsQueue.RemoveAt( last );

        return value;
    }

    private uint Source => ( uint )SourceId;
}

// ============================================================================
// ============================================================================