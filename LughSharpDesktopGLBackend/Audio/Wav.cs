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

using LughSharp.Source.Utils.Exceptions;

using System.Buffers.Binary;

namespace LughSharpDesktopGLBackend.Audio;

[PublicAPI]
public static class Wav
{
    /// <summary>
    /// Streamed WAV playback. Only the header is read at construction; the file stays
    /// closed until the first <see cref="Read"/>, and is closed again by <see cref="Reset"/>.
    /// </summary>
    [PublicAPI]
    public class Music : OpenALMusic
    {
        private WavInputStream? _input;

        public Music( OpenALAudio audio, FileInfo file )
            : base( audio, file )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            // Read the header just to learn the format, then close the file again.
            using var probe = new WavInputStream( file );

            Setup( probe.Channels, probe.SampleRate );
        }

        public override int Read( byte[] buffer )
        {
            if ( _input == null )
            {
                _input = new WavInputStream( File );

                Setup( _input.Channels, _input.SampleRate );
            }

            try
            {
                return _input.Read( buffer );
            }
            catch ( IOException ex )
            {
                throw new LughRuntimeException( $"Error reading WAV file: {File}", ex );
            }
        }

        public override void Reset()
        {
            _input?.Dispose();
            _input = null;
        }
    }

    /// <summary>
    /// Fully decoded WAV sound effect, uploaded to a single OpenAL buffer.
    /// </summary>
    [PublicAPI]
    public class Sound : OpenALSound
    {
        public Sound( OpenALAudio audio, FileInfo file )
            : base( audio )
        {
            if ( audio.NoDevice )
            {
                return;
            }

            try
            {
                using var input = new WavInputStream( file );

                Setup( input.ReadRemaining(), input.Channels, input.SampleRate );
            }
            catch ( IOException ex )
            {
                throw new LughRuntimeException( $"Error reading WAV file: {file}", ex );
            }
        }
    }

    /// <summary>
    /// Minimal RIFF/WAVE reader: 16-bit PCM, mono or stereo. After construction the stream
    /// is positioned at the start of the sample data.
    /// </summary>
    internal sealed class WavInputStream : IDisposable
    {
        private readonly Stream _stream;

        public int  Channels      { get; private set; }
        public int  SampleRate    { get; private set; }
        public long DataRemaining { get; private set; }

        private int BlockAlign => Channels * 2;

        internal WavInputStream( FileInfo file )
        {
            _stream = file.OpenRead();

            try
            {
                ReadHeader();
            }
            catch ( Exception ex )
            {
                _stream.Dispose();

                throw new LughRuntimeException( $"Error reading WAV file: {file}", ex );
            }
        }

        private void ReadHeader()
        {
            Span< byte > riff = stackalloc byte[ 12 ];

            _stream.ReadExactly( riff );

            if ( !riff[ ..4 ].SequenceEqual( "RIFF"u8 ) )
            {
                throw new InvalidDataException( "RIFF header not found" );
            }

            if ( !riff[ 8..12 ].SequenceEqual( "WAVE"u8 ) )
            {
                throw new InvalidDataException( "Invalid wave file header" );
            }

            Span< byte > chunk  = stackalloc byte[ 8 ];
            var          gotFmt = false;

            while ( true )
            {
                if ( _stream.ReadAtLeast( chunk, 8, throwOnEndOfStream: false ) < 8 )
                {
                    throw new InvalidDataException( gotFmt ? "Chunk not found: data" : "Chunk not found: fmt " );
                }

                uint size = BinaryPrimitives.ReadUInt32LittleEndian( chunk[ 4.. ] );

                if ( chunk[ ..4 ].SequenceEqual( "fmt "u8 ) )
                {
                    ReadFormat( size );

                    gotFmt = true;
                }
                else if ( chunk[ ..4 ].SequenceEqual( "data"u8 ) )
                {
                    if ( !gotFmt )
                    {
                        throw new InvalidDataException( "data chunk found before fmt chunk" );
                    }

                    // Clamp: some writers leave the size as 0 or 0xFFFFFFFF
                    DataRemaining = Math.Min( size, _stream.Length - _stream.Position );

                    return;
                }
                else
                {
                    SkipChunk( size );
                }
            }
        }

        private void ReadFormat( uint size )
        {
            if ( ( size < 16 ) || ( size > 4096 ) )
            {
                throw new InvalidDataException( $"Unsupported fmt chunk size: {size}" );
            }

            var fmt = new byte[ size ];

            _stream.ReadExactly( fmt );

            if ( ( size & 1 ) != 0 )
            {
                _stream.ReadExactly( new byte[ 1 ] ); // Chunks are word-aligned
            }

            int type = BinaryPrimitives.ReadUInt16LittleEndian( fmt );

            // WAVE_FORMAT_EXTENSIBLE: the real format tag is the first 2 bytes of the sub-format GUID
            if ( ( type == 0xFFFE ) && ( fmt.Length >= 26 ) )
            {
                type = BinaryPrimitives.ReadUInt16LittleEndian( fmt.AsSpan( 24 ) );
            }

            if ( type != 1 )
            {
                throw new InvalidDataException( $"WAV files must be PCM: {type}" );
            }

            Channels = BinaryPrimitives.ReadUInt16LittleEndian( fmt.AsSpan( 2 ) );

            if ( ( Channels != 1 ) && ( Channels != 2 ) )
            {
                throw new InvalidDataException( $"WAV files must have 1 or 2 channels: {Channels}" );
            }

            SampleRate = ( int )BinaryPrimitives.ReadUInt32LittleEndian( fmt.AsSpan( 4 ) );

            int bitsPerSample = BinaryPrimitives.ReadUInt16LittleEndian( fmt.AsSpan( 14 ) );

            if ( bitsPerSample != 16 )
            {
                throw new InvalidDataException( $"WAV files must have 16 bits per sample: {bitsPerSample}" );
            }
        }

        private void SkipChunk( uint size )
        {
            // Odd-sized chunks are followed by a pad byte
            long count = size + ( size & 1 );

            if ( _stream.Position + count > _stream.Length )
            {
                throw new EndOfStreamException( "Unable to skip." );
            }

            _stream.Seek( count, SeekOrigin.Current );
        }

        /// <summary>
        /// Fills as much of the buffer as possible with sample data.
        /// Returns the number of bytes read, or -1 at the end of the data.
        /// </summary>
        public int Read( byte[] buffer )
        {
            if ( DataRemaining <= 0 )
            {
                return -1;
            }

            var offset = 0;

            while ( ( offset < buffer.Length ) && ( DataRemaining > 0 ) )
            {
                int toRead = ( int )Math.Min( buffer.Length - offset, DataRemaining );
                int read   = _stream.Read( buffer, offset, toRead );

                if ( read <= 0 )
                {
                    DataRemaining = 0; // File was shorter than its header claimed

                    break;
                }

                offset        += read;
                DataRemaining -= read;
            }

            // OpenAL wants whole sample frames; drop any ragged tail
            offset -= offset % BlockAlign;

            return offset > 0 ? offset : -1;
        }

        /// <summary>
        /// Reads all the remaining sample data into a new array.
        /// </summary>
        public byte[] ReadRemaining()
        {
            if ( DataRemaining > int.MaxValue )
            {
                throw new InvalidDataException( "WAV data too large to load as a Sound; use Music instead." );
            }

            var pcm   = new byte[ ( int )DataRemaining ];
            int total = _stream.ReadAtLeast( pcm, pcm.Length, throwOnEndOfStream: false );

            DataRemaining = 0;

            return total == pcm.Length ? pcm : pcm[ ..total ];
        }

        public void Dispose()
        {
            _stream.Dispose();
        }
    }
}

// ============================================================================
// ============================================================================