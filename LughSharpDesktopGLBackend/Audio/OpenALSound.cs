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
using LughSharp.Source.Utils;
using LughSharp.Source.Utils.Exceptions;

using JetBrains.Annotations;

using Silk.NET.OpenAL;

namespace LughSharpDesktopGLBackend.Audio;

[PublicAPI]
public unsafe class OpenALSound : ISound
{
    private readonly OpenALAudio _audio;
    private          int         _bufferId = -1;

    /// <summary>
    /// Length of the sound in seconds. Set by <see cref="Setup"/>.
    /// </summary>
    public float Duration { get; private set; }

    // ========================================================================

    public OpenALSound( OpenALAudio audio, FileInfo file )
        : this( audio )
    {
    }

    public OpenALSound( OpenALAudio audio )
    {
        _audio = audio;
    }

    // ========================================================================

    public long Play( float volume = 1f )
    {
        if ( _audio.NoDevice )
        {
            return 0;
        }

        if ( _bufferId == -1 )
        {
            return -1; // Disposed, or Setup() never ran
        }

        int sourceId = _audio.ObtainSource( false );

        if ( sourceId == -1 )
        {
            // Attempt to recover by stopping the least recently played sound
            _audio.Retain( this, true );
            sourceId = _audio.ObtainSource( false );
        }
        else
        {
            _audio.Retain( this, false );
        }

        // In case it still didn't work
        if ( sourceId == -1 )
        {
            return -1;
        }

        long soundId = _audio.GetSoundId( sourceId );

        StartSource( sourceId, false, volume );

        return soundId;
    }

    public long Loop( float volume = 1f )
    {
        if ( _audio.NoDevice )
        {
            return 0;
        }

        if ( _bufferId == -1 )
        {
            return -1;
        }

        int sourceId = _audio.ObtainSource( false );

        if ( sourceId == -1 )
        {
            return -1;
        }

        long soundId = _audio.GetSoundId( sourceId );

        StartSource( sourceId, true, volume );

        return soundId;
    }

    public long Play( float volume, float pitch, float pan )
    {
        long id = Play();

        SetPitch( id, pitch );
        SetPan( id, pan, volume );

        return id;
    }

    public long Loop( float volume, float pitch, float pan )
    {
        long id = Loop();

        SetPitch( id, pitch );
        SetPan( id, pan, volume );

        return id;
    }

    private void StartSource( int sourceId, bool looping, float volume )
    {
        AL   al     = _audio.Al;
        uint source = ( uint )sourceId;

        al.SetSourceProperty( source, SourceInteger.Buffer, _bufferId );
        al.SetSourceProperty( source, SourceBoolean.Looping, looping );
        al.SetSourceProperty( source, SourceFloat.Gain, volume );
        al.SourcePlay( source );
    }

    // ========================================================================
    // Whole-sound control (every instance playing this buffer)
    // ========================================================================

    public void Stop()
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.StopSourcesWithBuffer( _bufferId );
    }

    public void Pause()
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.PauseSourcesWithBuffer( _bufferId );
    }

    public void Resume()
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.ResumeSourcesWithBuffer( _bufferId );
    }

    // ========================================================================
    // Single-instance control (by sound id)
    // ========================================================================

    public void Stop( long soundId )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.StopSound( soundId );
    }

    public void Pause( long soundId )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.PauseSound( soundId );
    }

    public void Resume( long soundId )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.ResumeSound( soundId );
    }

    public void SetPitch( long soundId, float pitch )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.SetSoundPitch( soundId, pitch );
    }

    public void SetVolume( long soundId, float volume )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.SetSoundGain( soundId, volume );
    }

    public void SetLooping( long soundId, bool looping )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.SetSoundLooping( soundId, looping );
    }

    public void SetPan( long soundId, float pan, float volume )
    {
        if ( _audio.NoDevice )
        {
            return;
        }

        _audio.SetSoundPan( soundId, pan, volume );
    }

    // ========================================================================

    /// <summary>
    /// Called by the decoder subclasses (Wav.Sound etc.) with 16-bit little-endian PCM.
    /// Subclasses should skip decoding entirely when <c>audio.NoDevice</c> is true.
    /// </summary>
    protected void Setup( byte[] pcm, int channels, int sampleRate )
    {
        int bytes   = pcm.Length - ( pcm.Length % ( channels > 1 ? 4 : 2 ) );
        int samples = bytes / ( 2 * channels );

        Duration = samples / ( float )sampleRate;

        if ( _audio.NoDevice || ( _bufferId != -1 ) )
        {
            return;
        }

        AL al = _audio.Al;

        al.GetError(); // Clear any stale error

        uint id = al.GenBuffer();

        // Straight from the managed array - no intermediate copy needed
        fixed ( byte* data = pcm )
        {
            al.BufferData( id,
                           channels > 1 ? BufferFormat.Stereo16 : BufferFormat.Mono16,
                           data,
                           bytes,
                           sampleRate );
        }

        AudioError err = al.GetError();

        if ( err != AudioError.NoError )
        {
            al.DeleteBuffer( id );

            throw new LughRuntimeException( $"Unable to create sound buffer. AL Error: {err}" );
        }

        _bufferId = ( int )id;
    }

    // ========================================================================

    public void Dispose()
    {
        if ( _audio.NoDevice || ( _bufferId == -1 ) )
        {
            return;
        }

        // Detach the buffer from any source still using it, then delete it
        _audio.FreeBuffer( _bufferId );

        _audio.Al.DeleteBuffer( ( uint )_bufferId );

        _bufferId = -1;

        _audio.Forget( this );
    }
}

// ============================================================================
// ============================================================================