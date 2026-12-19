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

using System.Runtime.InteropServices;

using JetBrains.Annotations;

using LughSharp.Source.Audio;
using LughSharp.Source.Utils.Exceptions;

using Silk.NET.OpenAL;

namespace LughSharpDesktopGLBackend.Audio;

/// <summary>
/// Raw PCM output. Call WriteSamples() repeatedly (normally from a dedicated audio thread);
/// each call blocks until all of the data has been queued, which is what paces the producer.
/// </summary>
[PublicAPI]
public sealed unsafe class OpenALAudioDevice : IAudioDevice
{
    private const int BytesPerSample = 2;

    // ========================================================================

    private readonly OpenALAudio  _audio;
    private readonly int          _channels;
    private readonly BufferFormat _format;
    private readonly int          _sampleRate;
    private readonly int          _bufferSize;  // bytes per OpenAL buffer
    private readonly int          _bufferCount;
    private readonly float        _secondsPerBuffer;
    private readonly int          _sleepMs;

    private uint[]?       _buffers;
    private byte[]        _bytes;
    private int           _sourceId = -1;
    private float         _volume   = 1;
    private bool          _isPlaying;
    private volatile bool _disposed;

    // ========================================================================

    public OpenALAudioDevice( OpenALAudio audio, int sampleRate, bool isMono, int bufferSize, int bufferCount )
    {
        _audio      = audio;
        _channels   = isMono ? 1 : 2;
        _sampleRate = sampleRate;
        _format     = isMono ? BufferFormat.Mono16 : BufferFormat.Stereo16;

        // Buffers must hold a whole number of sample frames
        int frameSize = BytesPerSample * _channels;

        _bufferSize  = Math.Max( frameSize, bufferSize - ( bufferSize % frameSize ) );
        _bufferCount = bufferCount;

        _secondsPerBuffer = ( float )_bufferSize / BytesPerSample / _channels / sampleRate;
        _sleepMs          = Math.Max( 1, ( int )( 1000 * _secondsPerBuffer ) );
        _bytes            = new byte[ _bufferSize ];

        AL al = audio.Al;

        al.GetError(); // Clear any stale error

        _buffers = al.GenBuffers( bufferCount );

        AudioError err = al.GetError();

        if ( err != AudioError.NoError )
        {
            _buffers = null;

            throw new LughRuntimeException( $"Unable to allocate audio buffers. AL Error: {err}" );
        }
    }

    // ========================================================================

    public bool IsMono => _channels == 1;

    /// <summary>
    /// Approximate output latency in milliseconds.
    /// </summary>
    public int GetLatency()
    {
        return ( int )( _secondsPerBuffer * _bufferCount * 1000 );
    }

    public void SetVolume( float volume )
    {
        _volume = volume;

        if ( _sourceId != -1 )
        {
            _audio.Al.SetSourceProperty( ( uint )_sourceId, SourceFloat.Gain, volume );
        }
    }

    public void Pause()
    {
        if ( _sourceId != -1 )
        {
            _audio.Al.SourcePause( ( uint )_sourceId );
        }

        _isPlaying = false;
    }

    public void Resume()
    {
        if ( _sourceId != -1 )
        {
            _audio.Al.SourcePlay( ( uint )_sourceId );
        }

        _isPlaying = true;
    }

    // ========================================================================

    /// <summary>
    /// Writes 16-bit samples (interleaved if stereo). Blocks until all of them are queued.
    /// </summary>
    public void WriteSamples( int[] samples, int offset, int numSamples )
    {
        CheckSampleCount( numSamples );

        // Little-endian shorts are already exactly what OpenAL wants - no copy needed
        WriteBytes( MemoryMarshal.AsBytes( samples.AsSpan( offset, numSamples ) ) );
    }

    /// <summary>
    /// Writes float samples in [-1, 1] (interleaved if stereo). Blocks until all of them are queued.
    /// </summary>
    public void WriteSamples( float[] samples, int offset, int numSamples )
    {
        CheckSampleCount( numSamples );

        int byteCount = numSamples * BytesPerSample;

        if ( _bytes.Length < byteCount )
        {
            _bytes = new byte[ byteCount ];
        }

        PcmConverter.FloatToPcm16( samples.AsSpan( offset, numSamples ), _bytes );

        WriteBytes( _bytes.AsSpan( 0, byteCount ) );
    }

    private void CheckSampleCount( int numSamples )
    {
        ArgumentOutOfRangeException.ThrowIfNegative( numSamples );

        if ( ( numSamples % _channels ) != 0 )
        {
            throw new ArgumentException( $"numSamples must be a multiple of the channel count ({_channels}).",
                                         nameof( numSamples ) );
        }
    }

    private void WriteBytes( ReadOnlySpan< byte > data )
    {
        if ( _disposed || ( _buffers == null ) )
        {
            return;
        }

        AL al = _audio.Al;

        if ( _sourceId == -1 )
        {
            _sourceId = _audio.ObtainSource( true );

            if ( _sourceId == -1 )
            {
                return; // No free source: the data is dropped, as in LibGDX
            }

            uint source = ( uint )_sourceId;

            al.SetSourceProperty( source, SourceBoolean.Looping, false );
            al.SetSourceProperty( source, SourceFloat.Gain, _volume );

            // Fill the initial buffers...
            var queued = 0;

            for ( var i = 0; i < _bufferCount; i++ )
            {
                int written = Math.Min( _bufferSize, data.Length );

                UploadAndQueue( source, _buffers[ i ], data[ ..written ] );

                data = data[ written.. ];
                queued++;

                if ( data.IsEmpty )
                {
                    break;
                }
            }

            // ...and queue the rest empty, so every buffer is in play
            for ( int i = queued; i < _bufferCount; i++ )
            {
                UploadAndQueue( source, _buffers[ i ], ReadOnlySpan< byte >.Empty );
            }

            al.SourcePlay( source );

            _isPlaying = true;
        }

        while ( !data.IsEmpty && !_disposed )
        {
            int written = FillBuffer( data );

            data = data[ written.. ];
        }
    }

    /// <summary>
    /// Blocks until one buffer has finished playing, then refills it with the next chunk of data.
    /// </summary>
    private int FillBuffer( ReadOnlySpan< byte > data )
    {
        AL   al      = _audio.Al;
        uint source  = ( uint )_sourceId;
        int  written = Math.Min( _bufferSize, data.Length );

        while ( true )
        {
            if ( _disposed )
            {
                return data.Length; // Shutting down: discard the rest so the writer can return
            }

            al.GetSourceProperty( source, GetSourceInteger.BuffersProcessed, out int processed );

            if ( processed > 0 )
            {
                uint bufferId;

                al.SourceUnqueueBuffers( source, 1, &bufferId );

                Upload( bufferId, data[ ..written ] );

                al.SourceQueueBuffers( source, 1, &bufferId );

                break;
            }

            // Wait for a buffer to be free.
            Thread.Sleep( _sleepMs );
        }

        // A buffer underflow will cause the source to stop.
        if ( !_isPlaying || !IsSourcePlaying( al, source ) )
        {
            al.SourcePlay( source );

            _isPlaying = true;
        }

        return written;
    }

    private void UploadAndQueue( uint source, uint bufferId, ReadOnlySpan< byte > data )
    {
        Upload( bufferId, data );

        _audio.Al.SourceQueueBuffers( source, 1, &bufferId );
    }

    private void Upload( uint bufferId, ReadOnlySpan< byte > data )
    {
        byte dummy = 0; // OpenAL wants a valid pointer even for an empty buffer

        fixed ( byte* p = data )
        {
            _audio.Al.BufferData( bufferId, _format, data.IsEmpty ? &dummy : p, data.Length, _sampleRate );
        }
    }

    private static bool IsSourcePlaying( AL al, uint source )
    {
        al.GetSourceProperty( source, GetSourceInteger.SourceState, out int state );

        return state == ( int )SourceState.Playing;
    }

    // ========================================================================

    /// <summary>
    /// Releases the source and buffers. Safe to call while another thread is blocked in
    /// WriteSamples(); that call will return promptly.
    /// </summary>
    public void Dispose()
    {
        if ( _disposed )
        {
            return;
        }

        _disposed = true;

        if ( _buffers == null )
        {
            return;
        }

        if ( _sourceId != -1 )
        {
            _audio.FreeSource( _sourceId ); // Also detaches the queued buffers

            _sourceId = -1;
        }

        _audio.Al.DeleteBuffers( _buffers );

        _buffers = null;
    }
}

/// <summary>
/// Returned by <see cref="OpenALAudio.NewAudioDevice"/> when there is no audio device.
/// Accepts and discards everything, so game code never needs a NoDevice check.
/// </summary>
internal sealed class NoOpAudioDevice : IAudioDevice
{
    public NoOpAudioDevice( bool isMono )
    {
        IsMono = isMono;
    }

    public bool IsMono { get; }

    public void WriteSamples( int[] samples, int offset, int numSamples )
    {
    }

    public void WriteSamples( float[] samples, int offset, int numSamples )
    {
    }

    public int GetLatency() => 0;

    public void SetVolume( float volume )
    {
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Dispose()
    {
    }
}

// ============================================================================
// ============================================================================