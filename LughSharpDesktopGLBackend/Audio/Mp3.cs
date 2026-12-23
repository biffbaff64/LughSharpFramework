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

using NLayer;

using JetBrains.Annotations;

using LughSharp.Source.Utils.Exceptions;

namespace LughSharpDesktopGLBackend.Audio;

[PublicAPI]
public static class Mp3
{
    /// <summary>
    /// Streamed MP3 playback. Only the header is read at construction; the
    /// file stays closed until the first <see cref="Read"/>, and is closed
    /// again by <see cref="Reset"/>.
    /// </summary>
    [PublicAPI]
    public class Music : OpenALMusic
    {
        private MpegFile? _mpeg;
        private float[]    _samples = [];

        /// <summary>
        /// Creates a new <see cref="Music"/> instance.
        /// </summary>
        /// <param name="audio"> The audio device. </param>
        /// <param name="file"> The file to play. </param>
        public Music( OpenALAudio audio, FileInfo file )
            : base( audio, file )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            // Open just long enough to learn the format
            using var probe = new MpegFile( file.FullName );

            Setup( probe.Channels, probe.SampleRate );
        }

        /// <summary>
        /// Reads the next chunk of audio data.
        /// </summary>
        /// <param name="buffer"> The buffer to read into. </param>
        /// <returns> The number of bytes read. </returns>
        /// <exception cref="LughRuntimeException"> If a read error occurs. </exception>
        public override int Read( byte[] buffer )
        {
            if ( _mpeg == null )
            {
                _mpeg = new MpegFile( File.FullName );

                Setup( _mpeg.Channels, _mpeg.SampleRate );
            }

            try
            {
                int channels = _mpeg.Channels;
                int wanted   = buffer.Length / 2; // 16-bit samples that fit in the buffer

                wanted -= wanted % channels;

                if ( _samples.Length < wanted )
                {
                    _samples = new float[ wanted ];
                }

                // Keep reading until the buffer is full or the stream ends
                var total = 0;

                while ( total < wanted )
                {
                    int read = _mpeg.ReadSamples( _samples, total, wanted - total );

                    if ( read <= 0 )
                    {
                        break;
                    }

                    total += read;
                }

                total -= total % channels; // Whole sample frames only

                if ( total <= 0 )
                {
                    return -1;
                }

                PcmConverter.FloatToPcm16( _samples.AsSpan( 0, total ), buffer );

                return total * 2;
            }
            catch ( IOException ex )
            {
                throw new LughRuntimeException( $"Error reading MP3 file: {File}", ex );
            }
        }

        /// <summary>
        /// Disposes of the <see cref="MpegFile"/> instance.
        /// </summary>
        public override void Reset()
        {
            _mpeg?.Dispose();
            _mpeg = null;
        }
    }
    
    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Fully decoded MP3 sound effect, uploaded to a single OpenAL buffer.
    /// </summary>
    [PublicAPI]
    public class Sound : OpenALSound
    {
        /// <summary>
        /// Creates a new <see cref="Sound"/> instance.
        /// </summary>
        /// <param name="audio"> The audio device. </param>
        /// <param name="file"> The file to play. </param>
        /// <exception cref="LughRuntimeException"> If an error occurs while loading the sound. </exception>
        public Sound( OpenALAudio audio, FileInfo file )
            : base( audio )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            try
            {
                using var mpeg = new MpegFile( file.FullName );

                int channels   = mpeg.Channels;
                int sampleRate = mpeg.SampleRate;

                using var pcm = new MemoryStream( 64 * 1024 );

                var floats = new float[ 8192 ]; // Even, so always whole frames for mono/stereo
                var bytes  = new byte[ floats.Length * 2 ];

                int read;

                while ( ( read = mpeg.ReadSamples( floats, 0, floats.Length ) ) > 0 )
                {
                    read -= read % channels;

                    PcmConverter.FloatToPcm16( floats.AsSpan( 0, read ), bytes );

                    pcm.Write( bytes, 0, read * 2 );
                }

                if ( pcm.Length == 0 )
                {
                    throw new LughRuntimeException( $"Empty MP3: {file}" );
                }

                Setup( pcm.ToArray(), channels, sampleRate );
            }
            catch ( IOException ex )
            {
                throw new LughRuntimeException( $"Error reading MP3 file: {file}", ex );
            }
        }
    }
}

// ============================================================================
// ============================================================================