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
using LughSharp.Source.Audio.OpenAL;
using LughSharp.Source.Utils;

namespace LughSharpDesktopGLBackend.Audio;

[PublicAPI]
public class OpenALSound( OpenALAudio audio ) : ISound
{
    private int _bufferID = -1;

    public float Duration { get; set; }

    public long Play( float volume = 1f )
    {
        if ( audio.NoDevice )
        {
            return 0;
        }

        int sourceID = audio.ObtainSource( false );

        if ( sourceID == -1 )
        {
            // Attempt to recover by stopping the least recently played sound
            audio.Retain( this, true );
            sourceID = audio.ObtainSource( false );
        }
        else
        {
            audio.Retain( this, false );
        }

        // In case it still didn't work
        if ( sourceID == -1 )
        {
            return -1;
        }

        long soundId = audio.GetSoundId( sourceID );

        AL.Sourcei( ( uint )sourceID, AL.Buffer, _bufferID );
        AL.Sourcei( ( uint )sourceID, AL.Looping, AL.False );
        AL.Sourcef( ( uint )sourceID, AL.Gain, volume );
        AL.SourcePlay( ( uint )sourceID );

        return soundId;
    }

    public long Loop( float volume = 1f )
    {
        if ( audio.NoDevice )
        {
            return 0;
        }

        int sourceID = audio.ObtainSource( false );

        if ( sourceID == -1 )
        {
            return -1;
        }

        long soundId = audio.GetSoundId( sourceID );

        AL.Sourcei( ( uint )sourceID, AL.Buffer, _bufferID );
        AL.Sourcei( ( uint )sourceID, AL.Looping, AL.True );
        AL.Sourcef( ( uint )sourceID, AL.Gain, volume );
        AL.SourcePlay( ( uint )sourceID );

        return soundId;
    }

    public void Stop()
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.StopSourcesWithBuffer( _bufferID );
    }

    public void Dispose()
    {
        if ( audio.NoDevice )
        {
            return;
        }

        if ( _bufferID == -1 )
        {
            return;
        }

        audio.FreeBuffer( _bufferID );

//TODO: AL.DeleteBuffers( _bufferID );

        _bufferID = -1;

        audio.Forget( this );
    }

    public void Stop( long soundId )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.StopSound( soundId );
    }

    public void Pause()
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.PauseSourcesWithBuffer( _bufferID );
    }

    public void Pause( long soundId )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.PauseSound( soundId );
    }

    public void Resume()
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.ResumeSourcesWithBuffer( _bufferID );
    }

    public void Resume( long soundId )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.ResumeSound( soundId );
    }

    public void SetPitch( long soundId, float pitch )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.SetSoundPitch( soundId, pitch );
    }

    public void SetVolume( long soundId, float volume )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.SetSoundGain( soundId, volume );
    }

    public void SetLooping( long soundId, bool looping )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.SetSoundLooping( soundId, looping );
    }

    public void SetPan( long soundId, float pan, float volume )
    {
        if ( audio.NoDevice )
        {
            return;
        }

        audio.SetSoundPan( soundId, pan, volume );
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

    protected void Setup( byte[] pcm, int channels, int sampleRate )
    {
        int bytes   = pcm.Length - ( pcm.Length % ( channels > 1 ? 4 : 2 ) );
        int samples = bytes / ( 2 * channels );

        Duration = samples / ( float )sampleRate;

        Buffer< byte > buffer = Buffer< byte >.Allocate( bytes );

        buffer.SetOrder( ByteOrder.NativeOrder );
        buffer.PutBytes( pcm, 0, 0, bytes );
        buffer.Flip();

//TODO:
//        if ( _bufferID == -1 )
//        {
//            _bufferID = AL.GenBuffers();
//
//            AL.BufferData( _bufferID,
//                           channels > 1
//                               ? AL.FORMAT_STEREO16
//                               : AL.FORMAT_MONO16,
//                           buffer.AsShortBuffer(),
//                           sampleRate );
//        }
    }
}

// ============================================================================
// ============================================================================