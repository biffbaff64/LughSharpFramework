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

namespace LughSharpDesktopGLBackend.Audio;

[PublicAPI]
public static class Ogg
{
    /// <summary>
    /// Streamed OGG Vorbis playback. Only the header is read at construction;
    /// the file stays closed until the first <see cref="Read"/>, and is closed
    /// again by <see cref="Reset"/>.
    /// </summary>
    [PublicAPI]
    public class Music : OpenALMusic
    {
        private VorbisReader? _vorbis;
        private float[]       _samples = [];

        /// <summary>
        /// 
        /// </summary>
        /// <param name="audio"></param>
        /// <param name="file"></param>
        public Music( OpenALAudio audio, FileInfo file )
            : base( audio, file )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            // Open just long enough to learn the format
            using var probe = new VorbisReader( file.FullName );

            ValidateChannels( probe.Channels, file );

            Setup( probe.Channels, probe.SampleRate );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        /// <exception cref="LughRuntimeException"></exception>
        public override int Read( byte[] buffer )
        {
            if ( _vorbis == null )
            {
                _vorbis = new VorbisReader( File.FullName );

                ValidateChannels( _vorbis.Channels, File );

                Setup( _vorbis.Channels, _vorbis.SampleRate );
            }

            try
            {
                int channels = _vorbis.Channels;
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
                    int read = _vorbis.ReadSamples( _samples, total, wanted - total );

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
                throw new LughRuntimeException( $"Error reading OGG file: {File}", ex );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Reset()
        {
            _vorbis?.Dispose();
            _vorbis = null;
        }

        /// <summary>
        /// LibGDX closes and reopens the stream here purely to recycle memory. Seeking back to
        /// the start of the already-open file does the same job without touching the disk.
        /// </summary>
        protected override void Loop()
        {
            if ( _vorbis == null )
            {
                return; // Next Read() will open it at the start anyway
            }

            _vorbis.SeekTo( 0 );
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Fully decoded OGG sound effect, uploaded to a single OpenAL buffer.
    /// </summary>
    [PublicAPI]
    public class Sound : OpenALSound
    {
        /// <summary>
        /// Creates a new OGG sound effect from the supplied sound file.
        /// </summary>
        /// <param name="audio"> The <see cref="OpenALAudio"/> instance to use. </param>
        /// <param name="file"> The sound file. </param>
        /// <exception cref="LughRuntimeException"></exception>
        public Sound( OpenALAudio audio, FileInfo file )
            : base( audio )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            try
            {
                using var vorbis = new VorbisReader( file.FullName );

                int channels   = vorbis.Channels;
                int sampleRate = vorbis.SampleRate;

                ValidateChannels( channels, file );

                using var pcm = new MemoryStream( 64 * 1024 );

                var floats = new float[ 8192 ]; // Even, so always whole frames for mono/stereo
                var bytes  = new byte[ floats.Length * 2 ];

                int read;

                while ( ( read = vorbis.ReadSamples( floats, 0, floats.Length ) ) > 0 )
                {
                    read -= read % channels;

                    PcmConverter.FloatToPcm16( floats.AsSpan( 0, read ), bytes );

                    pcm.Write( bytes, 0, read * 2 );
                }

                if ( pcm.Length == 0 )
                {
                    throw new LughRuntimeException( $"Empty OGG: {file}" );
                }

                Setup( pcm.ToArray(), channels, sampleRate );
            }
            catch ( IOException ex )
            {
                throw new LughRuntimeException( $"Error reading OGG file: {file}", ex );
            }
        }
    }

    // OpenAL buffers here are mono or stereo 16-bit only
    private static void ValidateChannels( int channels, FileInfo file )
    {
        if ( ( channels != 1 ) && ( channels != 2 ) )
        {
            throw new LughRuntimeException( $"OGG files must have 1 or 2 channels ({channels} found): {file}" );
        }
    }
}

// ============================================================================
// ============================================================================