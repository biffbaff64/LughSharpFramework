// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Richard Ikin
// 
//  Permission is hereby granted, free of charge, to any person obtaining a copy
//  of this software and associated documentation files (the "Software"), to deal
//  in the Software without restriction, including without limitation the rights
//  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//  copies of the Software, and to permit persons to whom the Software is
//  furnished to do so, subject to the following conditions:
// 
//  The above copyright notice and this permission notice shall be included in all
//  copies or substantial portions of the Software.
// 
//  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//  SOFTWARE.
// /////////////////////////////////////////////////////////////////////////////

using System.IO.Compression;

using LughSharp.Source.Graphics.Utils;

namespace LughSharp.Source.Graphics.Images.Decoders;

/// <summary>
/// This class provides methods for decoding PNG images.
/// </summary>
[PublicAPI]
public class PNGDecoder
{
    public const int ChunkLengthFieldSize = 4;
    public const int SignatureLength      = 8;
    public const int IHDRStart            = 8;
    public const int IHDRChunkTypeOffset  = IHDRStart + ChunkLengthFieldSize;
    public const int IHDRChunkTypeSize    = 4;
    public const int IHDRDataOffset       = IHDRChunkTypeOffset + IHDRChunkTypeSize;
    public const int IHDRDataSize         = 13;
    public const int IHDRCrcStart         = IHDRDataOffset + IHDRDataSize;
    public const int IHDRCrcSize          = 4;

    // ------------------------------------------------------------------------

    public static readonly byte[] StandardPNGSignature =
    [
        // DO NOT CHANGE THESE VALUES!
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A
    ];

    public static readonly byte[] IHDRSequence = "IHDR"u8.ToArray();
    public static readonly byte[] IDATSequence = "IDAT"u8.ToArray();
    public static readonly byte[] IENDSequence = "IEND"u8.ToArray();

    // ------------------------------------------------------------------------
    // Offsets into PNG data starting at IHDR_DATA_OFFSET

    private const int WidthOffset       = 0;
    private const int WidthSize         = sizeof( uint );
    private const int HeightOffset      = WidthOffset + WidthSize;
    private const int HeightSize        = sizeof( uint );
    private const int BitdepthOffset    = HeightOffset + HeightSize;
    private const int ColortypeOffset   = BitdepthOffset + 1;
    private const int CompressionOffset = ColortypeOffset + 1;
    private const int FilterOffset      = CompressionOffset + 1;
    private const int InterlaceOffset   = FilterOffset + 1;

    // ========================================================================

    // ( Example... )
    //  0 -  7 => 89 50 4E 47 0D 0A 1A 0A                  - PNG Signature (8 bytes)
    //  8 - 11 => 00 00 00 0D                              - IHDR Chunk size (4 bytes)
    // 12 - 15 => 49 48 44 52                              - IHDR Chunk Type (4 bytes - 'I', 'H', 'D', 'R')
    // 16 - 28 => 00 00 00 44 00 00 00 44 08 06 00 00 00   - IHDR Data (Width: 68px, Height: 68px, Bit Depth: 8, Color Type: 6 (RGBA), Compression: 0, Filter: 0, Interlace: 0)
    // 29 - 32 => 38 13 93 B2                              - IHDR CRC (Checksum) (4 bytes)
    // 33 - 36 => 00 00 24 9E                              - IDAT Chunk size (9374 bytes)
    // 37 - 40 => 49 44 41 54                              - IDAT Chunk Type (4 bytes - 'I', 'D', 'A', 'T')
    // ... (IDAT data follows)

    // ========================================================================

    public static PNGFormatStructs.PNGSignature PngSignature   { get; private set; }
    public static PNGFormatStructs.IHDRChunk    IHDRchunk      { get; private set; }
    public static PNGFormatStructs.IDATChunk    IDATchunk      { get; private set; }
    public static long                          TotalIDATSize  { get; private set; }
    public static int                           PNGPixelFormat { get; private set; }
    public static int                           BytesPerPixel  { get; private set; }

    // ========================================================================

    public static byte BitDepth    => IHDRchunk.BitDepth;
    public static uint Width       => IHDRchunk.Width;
    public static uint Height      => IHDRchunk.Height;
    public static byte ColorType   => IHDRchunk.ColorType;
    public static byte Compression => IHDRchunk.Compression;
    public static byte Filter      => IHDRchunk.Filter;
    public static byte Interlace   => IHDRchunk.Interlace;

    // ========================================================================

    private static int _idatStartPosition;
    private static int _idatChunkTypeOffset;
    private static int _idatDataOffset;

    // ========================================================================

    /// <summary>
    /// Analyzes the specified <see cref="Texture2D"/> image to extract metadata, including
    /// details such as dimensions, bit depth, color type, and interlace method, while
    /// optionally displaying the results.
    /// The extracted details are logged for debugging purposes if '<paramref name="verbose"/>'
    /// is set to true.
    /// This method will return, after logging a warning, if the provided texture is null
    /// or if the texture has no image data.
    /// </summary>
    /// <param name="texture">The <see cref="Texture2D"/> image to analyze.</param>
    /// <param name="verbose">
    /// Specifies whether to display the analysis results in the output. Defaults to false.
    /// </param>
    public static void AnalysePNG( Texture2D? texture, bool verbose = false )
    {
        if ( texture == null )
        {
            throw new LughRuntimeException( "Unable to perform analysis, texture is null" );
        }

        byte[]? data = CreatePNGFromTexture( texture );

        if ( data == null )
        {
            throw new LughRuntimeException( "WARNING: Unable to analyse Texture. No image data found." );
        }

        AnalysePNG( data, verbose );
    }

    /// <summary>
    /// Analyzes the specified PNG file to extract metadata, including details such
    /// as dimensions, bit depth, color type, and interlace method, while optionally
    /// displaying the results.
    /// The extracted details are logged for debugging purposes if the <paramref name="verbose"/>
    /// is set to true.
    /// </summary>
    /// <param name="filename">The file path of the PNG image to analyze.</param>
    /// <param name="verbose">Specifies whether to display the analysis results in the output.</param>
    /// <exception cref="ArgumentNullException">Thrown if the provided filename is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    /// <exception cref="ArgumentException">Thrown if the file format is invalid or not a valid PNG.</exception>
    public static void AnalysePNG( string filename, bool verbose = false )
    {
        AnalysePNG( File.ReadAllBytes( filename ), verbose );
    }

    /// <summary>
    /// Analyzes PNG image data to extract metadata such as width, height, bit depth, color type,
    /// compression method, filter method, interlace method, and other structural components of
    /// the PNG format.
    /// The extracted details are logged for debugging purposes if <paramref name="verbose"/>
    /// is set to true.
    /// Once completed, the PNG data is written to the specified file path as a valid PNG image file. 
    /// </summary>
    /// <param name="path">The file path where the analyzed PNG data will be written.</param>
    /// <param name="pngData">A byte array containing the PNG file data to be analyzed.</param>
    /// <param name="verbose">
    /// Indicates whether to display the analysis results after processing. Defaults to false.
    /// </param>
    public static void AnalyseAndWritePNG( string path, byte[] pngData, bool verbose = false )
    {
        AnalysePNG( pngData, verbose );

        WritePNGToFile( pngData, path );
    }

    /// <summary>
    /// Analyzes PNG image data to extract metadata such as width, height, bit depth, color type,
    /// compression method, filter method, interlace method, and other structural components of
    /// the PNG format.
    /// The extracted details are logged for debugging purposes if the <paramref name="verbose"/>
    /// is set to true.
    /// </summary>
    /// <param name="pngData">A byte array containing the PNG file data to be analyzed.</param>
    /// <param name="verbose">
    /// Indicates whether to display the analysis results after processing. Defaults to false.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown if the input byte array is null or empty, or if the PNG data is invalid.
    /// </exception>
    public static void AnalysePNG( byte[] pngData, bool verbose = false )
    {
        if ( ( pngData == null ) || ( pngData.Length == 0 ) )
        {
            throw new ArgumentException( "Invalid PNG Data" );
        }

        // --------------------------------------
        // PNG Signature (8 bytes)
        // --------------------------------------

        PngSignature = ExtractSignature( pngData );

        if ( PngSignature.Signature.Length <= 0 )
        {
            return;
        }

        // --------------------------------------
        // IHDR
        // --------------------------------------

        IHDRchunk = ExtractIHDR( pngData );

        // --------------------------------------
        // IDAT
        // --------------------------------------

        _idatStartPosition   = FindFirstIDATDataOffset( pngData );
        _idatChunkTypeOffset = _idatStartPosition + 4;
        _idatDataOffset      = _idatStartPosition + 8;

        TraceLog.Debug( $"_idatStartPosition: {_idatStartPosition}" );
        TraceLog.Debug( $"_idatChunkTypeOffset: {_idatChunkTypeOffset}" );
        TraceLog.Debug( $"_idatDataOffset: {_idatDataOffset}" );

        IDATchunk     = ExtractIDAT( pngData );
        TotalIDATSize = CalculateTotalIDATSize( pngData );

        // --------------------------------------
        // ANALYSIS
        // --------------------------------------

        byte colorType = IHDRchunk.ColorType;
        byte bitDepth  = IHDRchunk.BitDepth;

        BytesPerPixel  = GetBytesPerPixel( colorType, bitDepth );
        PNGPixelFormat = PixFormat.FromPNGColorAndBitDepth( colorType, bitDepth );

        if ( PNGPixelFormat == LughFormat.Invalid )
        {
            ImageUtils.RejectInvalidImage
                (
                 ImageUtils.RejectionReason.ColorTypeBitDepthMismatch,
                 $"BitDepth: {bitDepth}, ColorType: {colorType}."
                );
        }

        if ( verbose )
        {
            OutputAnalysis( pngData );
        }
    }

    /// <summary>
    /// Calculates the total size of all IDAT chunks in the provided PNG data.
    /// </summary>
    /// <param name="pngData">The byte array containing the PNG file data.</param>
    /// <returns>The total size of all IDAT chunks in bytes.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="pngData"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown if <paramref name="pngData"/> has an invalid or corrupted format.
    /// </exception>
    public static long CalculateTotalIDATSize( byte[] pngData )
    {
        var totalIDATSize = 0L;
        var idatIndex     = 0;

        while ( ( idatIndex = FindChunk( pngData, "IDAT", idatIndex + 1 ) ) != -1 )
        {
            int chunkSize     = ReadIntFromBytes( pngData, idatIndex );
            int fullChunkSize = chunkSize + 12; // Add 12 bytes for type and CRC

            if ( ( idatIndex + fullChunkSize ) > pngData.Length )
            {
                TraceLog.Error
                    (
                     $"Error: Invalid Chunk Size or truncated file. " +
                     $"Index: {idatIndex}, " +
                     $"Chunksize: {fullChunkSize}, " +
                     $"File Length: {pngData.Length}"
                    );

                break;
            }

            totalIDATSize += chunkSize;
            idatIndex += fullChunkSize - 1; //Correctly increment the index. -1 to account for the +1 in the while loop.
        }

        return totalIDATSize;
    }

    /// <summary>
    /// Parses the provided byte array containing IHDR chunk data to extract information such
    /// as image dimensions, bit depth, color type, compression method, filter method, and
    /// interlace method. The extracted details are logged for debugging purposes.
    /// </summary>
    /// <param name="data">
    /// The byte array containing the IHDR chunk data. Expected to be 13 bytes in length.
    /// </param>
    /// <param name="verbose"></param>
    /// <exception cref="ArgumentException">
    /// Thrown if the provided byte array is not the correct length.
    /// </exception>
    private static void ParseIHDR( byte[] data, bool verbose = false )
    {
        if ( data.Length != IHDRDataSize )
        {
            TraceLog.Error( "IHDR chunk is an unexpected size" );

            return;
        }

        if ( verbose )
        {
            byte   bitDepth    = data[ BitdepthOffset ];
            byte   colorType   = data[ ColortypeOffset ];
            string colorFormat = DetermineColorFormat( ColorType, bitDepth );

            TraceLog.Debug( "IHDR Data Breakdown:" );
            TraceLog.Debug
                (
                 $"Width: {ReadBigEndianUInt32( new BinaryReader( new MemoryStream( data.Take( 4 ).ToArray() ) ) )} pixels"
                );
            TraceLog.Debug
                (
                 $"Height: {ReadBigEndianUInt32( new BinaryReader( new MemoryStream( data.Skip( 4 ).Take( 4 ).ToArray() ) ) )} pixels"
                );
            TraceLog.Debug( $"Bit Depth: {data[ BitdepthOffset ]}" );
            TraceLog.Debug( $"Color Type: {colorType}, {ColorTypeName( colorType )}" );
            TraceLog.Debug( $"Color Format: {colorFormat}" );
            TraceLog.Debug( $"Compression Method: {data[ CompressionOffset ]}" );
            TraceLog.Debug( $"Filter Method: {data[ FilterOffset ]}" );
            TraceLog.Debug( $"Interlace Method: {data[ InterlaceOffset ]}" );
        }
    }

    /// <summary>
    /// Searches for the specified PNG chunk type in the provided byte array, starting at the given index.
    /// </summary>
    /// <param name="bytes">The byte array containing the PNG data to search.</param>
    /// <param name="chunkType">
    /// The four-character ASCII string representing the chunk type (e.g., "IHDR", "IDAT").
    /// </param>
    /// <param name="startIndex">The index in the byte array from which to start the search.</param>
    /// <returns>
    /// The index of the located chunk within the byte array, or -1 if the chunk is not found
    /// or the start index is invalid.
    /// </returns>
    public static int FindChunk( byte[] bytes, string chunkType, int startIndex = 0 )
    {
        byte[] chunkTypeBytes = Encoding.ASCII.GetBytes( chunkType );

        if ( ( startIndex < 0 ) || ( startIndex > ( bytes.Length - 8 ) ) ) // Corrected end condition
        {
            return -1;
        }

        for ( int i = startIndex; i <= ( bytes.Length - 8 ); i++ )
        {
            if ( ( bytes[ i + 5 ] == chunkTypeBytes[ 1 ] )
              && ( bytes[ i + 4 ] == chunkTypeBytes[ 0 ] )
              && ( bytes[ i + 6 ] == chunkTypeBytes[ 2 ] )
              && ( bytes[ i + 7 ] == chunkTypeBytes[ 3 ] ) )
            {
                return i; // Return the index of the chunk size
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds the offset in the PNG data where the first IDAT (Image Data) chunk begins.
    /// The method skips the PNG signature, the IHDR chunk, and ancillary chunks until
    /// the IDAT chunk is located. If no IDAT chunk is found, an exception is thrown
    /// indicating an invalid PNG file structure.
    /// </summary>
    /// <param name="data">The byte array containing the raw PNG data to be analyzed.</param>
    /// <returns>The offset (in bytes) of the first IDAT chunk within the PNG data.</returns>
    /// <exception cref="LughRuntimeException">
    /// Thrown when no IDAT chunk is found, indicating an invalid PNG file structure.
    /// </exception>
    private static int FindFirstIDATDataOffset( byte[] data )
    {
        // 1. Initial Position: Skip the PNG Signature (8 bytes)
        int currentOffset = IHDRStart;

        // 2. Parse the mandatory IHDR Chunk (25 bytes)
        //    We don't need the data, just skip the chunk.
        currentOffset += 25; // Now at offset 33

        // 3. Loop through Ancillary Chunks until IDAT is found
        while ( currentOffset < data.Length )
        {
            // --- Read the current chunk's metadata ---

            // A. Read 4 bytes at 'current_offset' to get the Data Length (L)
            int lengthBytes = ReadIntFromBytes( data, currentOffset );

            // B. Read 4 bytes at 'current_offset + 4' and convert to a string
            // to get the Chunk Type
            var chunkTypeBytes = new byte[ 4 ];
            Array.Copy( data, currentOffset + 4, chunkTypeBytes, 0, 4 );

            // C. Check the type
            if ( chunkTypeBytes.SequenceEqual( IDATSequence ) )
            {
                // Found the start of the image data!
                // The data field starts 8 bytes after the current chunk's offset
                // (4 for Length, 4 for Type).
                TraceLog.Debug( "Found IDAT Chunk" );

                return currentOffset + 8;
            }

            if ( chunkTypeBytes.SequenceEqual( IENDSequence ) )
            {
                // Reached the end marker before finding IDAT. Something is wrong
                // with the file structure.

                throw new LughRuntimeException( "Invalid PNG file structure. Could not find IDAT chunk." );
            }

            // Skip the current chunk and move to the next one.
            // Total size to skip = 4 (Type) + L (Data) + 4 (CRC)

            // L + 12 is the total size of the chunk:
            currentOffset = currentOffset + 4 + lengthBytes + 4;

            // The next iteration will read the Length of the new chunk at 'current_offset'
        }

        // End of file reached without finding IDAT
        throw new LughRuntimeException( "Invalid PNG file structure. Could not find IDAT chunk." );
    }

    /// <summary>
    /// Reads a 32-bit integer from a byte array starting at the specified index.
    /// The integer is interpreted as big-endian, meaning the most significant
    /// byte is stored first.
    /// </summary>
    /// <param name="bytes">The byte array from which to read the integer.</param>
    /// <param name="startIndex">
    /// The index in the byte array at which to start reading. Must be within the
    /// valid range of the array.</param>
    /// <returns>The 32-bit integer value read from the byte array.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the start index is out of bounds or if there are not enough bytes
    /// remaining in the array to read a full integer.
    /// </exception>
    public static int ReadIntFromBytes( byte[] bytes, int startIndex )
    {
        if ( ( startIndex < 0 ) || ( ( startIndex + 3 ) >= bytes.Length ) )
        {
            TraceLog.Error( $"Error: ReadIntFromBytes out of bounds: {startIndex}" );

            return 0; // Or throw an exception
        }

        return ( bytes[ startIndex ] << 24 )
             | ( bytes[ startIndex + 1 ] << 16 )
             | ( bytes[ startIndex + 2 ] << 8 )
             | bytes[ startIndex + 3 ];
    }

    /// <summary>
    /// Reads a 4-byte string from the specified byte array starting at the given
    /// index. The extracted string is returned in hexadecimal format without hyphens.
    /// Logs an error message and returns an empty string if the specified index is
    /// out of bounds.
    /// </summary>
    /// <param name="bytes">The byte array from which the string will be read.</param>
    /// <param name="startIndex">
    /// The starting index in the byte array to read the 4-byte string.
    /// </param>
    /// <returns>
    /// A string representation of the 4 bytes in hexadecimal format, or an empty string
    /// if the index is invalid.
    /// </returns>
    public static string ReadStringFromBytes( byte[] bytes, int startIndex )
    {
        if ( ( startIndex < 0 ) || ( ( startIndex + 3 ) >= bytes.Length ) )
        {
            TraceLog.Error( $"Error: ReadStringFromBytes out of bounds: {startIndex}" );

            return string.Empty; // Or throw an exception
        }

        var byteArray = new byte[ 4 ];
        Array.Copy( bytes, startIndex, byteArray, 0, 4 );

        return BitConverter.ToString( byteArray ).Replace( "-", string.Empty );
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer from a byte array in big-endian format.
    /// </summary>
    /// <param name="data">
    /// The byte array containing the data to be interpreted as a 32-bit unsigned integer.
    /// </param>
    /// <param name="count">
    /// The number of bytes to read from the array. This value must not exceed the length
    /// of the array.
    /// </param>
    /// <returns>
    /// Returns the 32-bit unsigned integer value derived from the specified byte array in
    /// big-endian format.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the input byte array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the specified count exceeds the length of the byte array.
    /// </exception>
    private static uint ReadBigEndianUInt32( byte[] data, int count )
    {
        var bytes = new byte[ count ];

        Array.Copy( data, 0, bytes, 0, count );

        if ( BitConverter.IsLittleEndian )
        {
            Array.Reverse( bytes );
        }

        return BitConverter.ToUInt32( bytes, 0 );
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer from a binary reader, assuming big-endian
    /// byte order. Converts the order to suit the local system if necessary.
    /// </summary>
    /// <param name="reader">
    /// The BinaryReader instance from which to read the 32-bit unsigned integer.
    /// </param>
    /// <returns>The 32-bit unsigned integer read from the binary stream.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown if the provided BinaryReader instance is null.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// Thrown if there are fewer than 4 bytes remaining in the stream.
    /// </exception>
    private static uint ReadBigEndianUInt32( BinaryReader reader )
    {
        byte[] bytes = reader.ReadBytes( 4 );

        if ( BitConverter.IsLittleEndian )
        {
            Array.Reverse( bytes );
        }

        return BitConverter.ToUInt32( bytes, 0 );
    }

    /// <summary>
    /// Returns <c>true</c> if the provided byte array represents
    /// a valid PNG file based on its signature.
    /// <para>
    /// The PNG signature is 8 bytes long and consists of the following bytes:
    /// <li>89 50 4E 47 0D 0A 1A 0A</li>
    /// </para>
    /// If the first 8 bytes of the provided byte array do not match the PNG
    /// signature, then the provided byte array is not a valid PNG file.
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static bool IsPNG( byte[] data )
    {
        var signature = new byte[ SignatureLength ];

        Array.Copy( data, 0, signature, 0, SignatureLength );

        return signature.SequenceEqual( StandardPNGSignature );
    }

    /// <summary>
    /// Calculates the number of bytes per pixel for a given PNG color type and bit depth.
    /// </summary>
    /// <param name="colorType">
    /// The color type of the PNG, representing the format of pixel data (e.g., grayscale,
    /// RGB, RGBA).
    /// </param>
    /// <param name="bitDepth">
    /// The bit depth of the image, indicating the number of bits used per channel in
    /// the pixel data.
    /// </param>
    /// <returns>
    /// The number of bytes per pixel. Returns -1 if the color type or bit depth is
    /// unsupported.
    /// </returns>
    public static int GetBytesPerPixel( int colorType, int bitDepth )
    {
        TraceLog.Debug( $"colorType: {colorType}" );
        TraceLog.Debug( $"bitDepth : {bitDepth}" );

        return colorType switch
               {
                   // Grayscale
                   0 => bitDepth switch
                        {
                            8     => 1,
                            16    => 2,
                            var _ => -1
                        },

                   // RGB
                   2 => bitDepth switch
                        {
                            8     => 3,
                            16    => 6,
                            var _ => -1
                        },

                   // Indexed-color ( Indexed color uses a palette )
                   3 => 1,

                   // Grayscale with alpha
                   4 => bitDepth switch
                        {
                            8     => 2,
                            16    => 4,
                            var _ => -1
                        },

                   // RGBA
                   6 => bitDepth switch
                        {
                            8     => 4,
                            16    => 8,
                            var _ => -1
                        },

                   // ----------------------------------

                   var _ => -1
               };
    }

    /// <summary>
    /// Determines the color format of a PNG image based on the provided color type and bit depth.
    /// </summary>
    /// <param name="colorType">The color type value extracted from the PNG image's IHDR chunk.</param>
    /// <param name="bitDepth">The bit depth value extracted from the PNG image's IHDR chunk.</param>
    /// <returns>
    /// A string representing the color format, such as "RGB888" or "Grayscale with Alpha 88".
    /// If the color format cannot be determined, returns "Unknown Color Format".
    /// </returns>
    public static string DetermineColorFormat( byte colorType, byte bitDepth )
    {
        return colorType switch
               {
                   0 => $"Grayscale {bitDepth}-bit",

                   // --------------------------------------------
                   2 => bitDepth switch
                        {
                            8     => "RGB888",
                            16    => "RGB161616",
                            var _ => $"Truecolor {bitDepth}-bit"
                        },

                   // --------------------------------------------
                   3 => $"Indexed {bitDepth}-bit",

                   // --------------------------------------------
                   4 => bitDepth switch
                        {
                            8     => "Grayscale with Alpha 88",
                            16    => "Grayscale with Alpha 1616",
                            var _ => $"Grayscale with Alpha {bitDepth}{bitDepth}"
                        },

                   // --------------------------------------------
                   6 => bitDepth switch
                        {
                            8     => "RGBA8888",
                            16    => "RGBA16161616",
                            var _ => $"Truecolor with Alpha {bitDepth}{bitDepth}{bitDepth}{bitDepth}"
                        },

                   // --------------------------------------------
                   var _ => "Unknown Color Format"
               };
    }

    /// <summary>
    /// Returns a string representation of the Color Type for this PNG, which is held at
    /// offset 25 into the 41-byte Signature/IHDR/IDAT Png file header.
    /// </summary>
    /// <seealso cref="AnalysePNG(byte[], bool)"/>
    public static string ColorTypeName( int colortype )
    {
        return colortype switch
               {
                   0 => "Grayscale - Allowed Bit Depths: 1,2,4,8,16",
                   2 => "Truecolor - Allowed Bit Depths: 8,16",
                   3 => "Indexed Color - Allowed Bit Depths: 1,2,4,8",
                   4 => "Grayscale with Alpha - Allowed Bit Depths: 8,16",
                   6 => "Truecolor with Alpha - Allowed Bit Depths: 8,16",

                   // ----------------------------------

                   var _ => $"Unknown colortype: {colortype}"
               };
    }

    /// <summary>
    /// Extracts the <c>Width</c> and <c>Height</c> from a PNG file.
    /// </summary>
    public static ( int width, int height ) GetPNGDimensions( FileInfo file )
    {
        if ( !file.Extension.Equals( ".png", StringComparison.CurrentCultureIgnoreCase ) )
        {
            throw new LughRuntimeException( $"PNG files ONLY!: ({file.Name})" );
        }

        var widthbytes  = new byte[ sizeof( int ) ];
        var heightbytes = new byte[ sizeof( int ) ];

        var br = new BinaryReader( File.OpenRead( file.Name ) );
        br.BaseStream.Position = 16;

        for ( var i = 0; i < sizeof( int ); i++ )
        {
            widthbytes[ sizeof( int ) - 1 - i ] = br.ReadByte();
        }

        for ( var i = 0; i < sizeof( int ); i++ )
        {
            heightbytes[ sizeof( int ) - 1 - i ] = br.ReadByte();
        }

        return ( BitConverter.ToInt32( widthbytes, 0 ),
                 BitConverter.ToInt32( heightbytes, 0 ) );
    }

    /// <summary>
    /// Creates a PNG from the supplied <see cref="Texture2D"/>
    /// </summary>
    /// <param name="texture"> The <see cref="Texture2D"/> to be converted into a PNG. </param>
    /// <returns> The resulting PNG data as a byte array. </returns>
    public static byte[] CreatePNGFromTexture( Texture2D texture )
    {
        TraceLog.Checkpoint();

        Guard.Against.Null( texture );
        Guard.Against.Null( texture.GetImageData() );

        return CreatePNGFromRawRGBA
            (
             texture.GetImageData()!,
             texture.Width,
             texture.Height,
             texture.ColorFormat,
             ( byte )texture.BitDepth
            );
    }

    /// <summary>
    /// Creates a PNG from raw RGBA data by adding the necessary PNG headers and chunks.
    /// </summary>
    /// <param name="rawRgba"> The raw RGBA data to be converted into a PNG. </param>
    /// <param name="width"> The width of the image in pixels. </param>
    /// <param name="height"> The height of the image in pixels. </param>
    /// <param name="format"> The color format of the image. </param>
    /// <param name="bitDepth"> The bit depth of the image. </param>
    /// <returns> The resulting PNG data as a byte array. </returns>
    /// <exception cref="ArgumentException"></exception>
    public static byte[] CreatePNGFromRawRGBA( byte[] rawRgba,
                                               int width,
                                               int height,
                                               int format,
                                               byte bitDepth = 8 )
    {
        if ( rawRgba == null )
        {
            throw new LughRuntimeException( "Cannot perform PNG conversion as Input data is null." );
        }

        int bytesPerPixel = PixFormat.BytesPerPixel( format );

        if ( rawRgba.Length != ( width * height * bytesPerPixel ) )
        {
            TraceLog.Debug( $"Input data size does not match width x height x {bytesPerPixel}" );
            TraceLog.Debug( $"Expected: {width * height * bytesPerPixel}, Actual: {rawRgba.Length}" );
            TraceLog.Debug( $"Width: {width}, Height: {height}" );
            TraceLog.Debug( $"Format: {format}" );

            throw new ArgumentException( $"Input data size does not match width x height x {bytesPerPixel}" );
        }

        TraceLog.Debug( $"Input data size, {rawRgba.Length}, matches {width} x {height} x {bytesPerPixel}" );

        using var ms = new MemoryStream();

        // PNG signature
        ms.Write( StandardPNGSignature );

        // IHDR chunk
        using ( var ihdr = new MemoryStream() )
        {
            WriteBigEndian( ihdr, width );
            WriteBigEndian( ihdr, height );

            ihdr.WriteByte( bitDepth );       // bit depth
            ihdr.WriteByte( ( byte )format ); // color type: RGBA
            ihdr.WriteByte( 0 );              // compression
            ihdr.WriteByte( 0 );              // filter
            ihdr.WriteByte( 0 );              // interlace

            WriteChunk( ms, "IHDR", ihdr.ToArray() );
        }

        // Prepare image data with filter bytes
        int scanlineLen = ( width * 4 ) + 1;
        var imageData   = new byte[ scanlineLen * height ];

        for ( var y = 0; y < height; y++ )
        {
            imageData[ y * scanlineLen ] = 0; // filter type 0 (None)
            Buffer.BlockCopy( rawRgba, y * width * 4, imageData, ( y * scanlineLen ) + 1, width * 4 );
        }

        // Compress image data (zlib)
        byte[] compressed;

        using ( var comp = new MemoryStream() )
        {
            using ( var deflate = new ZLibStream( comp, CompressionLevel.Optimal, true ) )
            {
                deflate.Write( imageData, 0, imageData.Length );
            }

            compressed = comp.ToArray();
        }

        // IDAT chunk
        WriteChunk( ms, "IDAT", compressed );

        // IEND chunk
        WriteChunk( ms, "IEND", [ ] );

        return ms.ToArray();

        // --- Local helpers ---
        static void WriteBigEndian( Stream s, int v )
        {
            s.WriteByte( ( byte )( ( v >> 24 ) & 0xFF ) );
            s.WriteByte( ( byte )( ( v >> 16 ) & 0xFF ) );
            s.WriteByte( ( byte )( ( v >> 8 ) & 0xFF ) );
            s.WriteByte( ( byte )( v & 0xFF ) );
        }

        static void WriteChunk( Stream s, string type, byte[] data )
        {
            WriteBigEndian( s, data.Length );
            byte[] typeBytes = Encoding.ASCII.GetBytes( type );
            s.Write( typeBytes, 0, 4 );
            s.Write( data, 0, data.Length );

            // CRC
            using var crc32 = new MinimalCrc32();

            crc32.TransformBlock( typeBytes, 0, 4, null, 0 );
            crc32.TransformBlock( data, 0, data.Length, null, 0 );
            crc32.TransformFinalBlock( [ ], 0, 0 );

            if ( crc32.Hash != null )
            {
                WriteBigEndian( s, BitConverter.ToInt32( crc32.Hash, 0 ) );

//                WriteBigEndian( s, BitConverter.ToInt32( crc32.Hash.Reverse().ToArray(), 0 ) );
            }
        }
    }

    /// <summary>
    /// Writes the supplied PNG data to a file.
    /// </summary>
    /// <param name="pngData"> The PNG data to be written to the file. </param>
    /// <param name="filename"> The name of the file to write the PNG data to. </param>
    /// <exception cref="ArgumentException"></exception>
    public static void WritePNGToFile( byte[] pngData, string filename )
    {
        if ( ( pngData == null ) || ( pngData.Length == 0 ) )
        {
            throw new ArgumentException( "PNG data is null or empty." );
        }

        if ( string.IsNullOrWhiteSpace( filename ) )
        {
            throw new ArgumentException( "Filename is null or empty." );
        }

        TraceLog.Debug( $"Writing PNG data to file: {filename}" );

        File.WriteAllBytes( filename, pngData );
    }

    // ========================================================================

    /// <summary>
    /// Extracts the PNG signature (first 8 bytes) from the provided PNG data and returns it
    /// as a <see cref="PNGFormatStructs.PNGSignature"/> structure. The signature is validated
    /// against the standard PNG signature to determine its validity.
    /// If the validation fails, an error is logged, and an empty signature is returned.
    /// </summary>
    /// <param name="pngData"> The byte array containing PNG file data to extract the signature from. </param>
    /// <returns>
    /// A <see cref="PNGFormatStructs.PNGSignature"/> structure containing the extracted PNG signature.
    /// If the provided data is invalid, an empty signature is returned.
    /// </returns>
    private static PNGFormatStructs.PNGSignature ExtractSignature( byte[] pngData )
    {
        var signature = new byte[ SignatureLength ];

        Array.Copy( pngData, 0, signature, 0, SignatureLength );

        var signatureStruct = new PNGFormatStructs.PNGSignature
        {
            Signature = signature
        };

        if ( !IsPNG( pngData ) )
        {
            TraceLog.Error( "Invalid PNG Signature" );

            if ( Engine.DevMode )
            {
                StringBuilder sb  = new();
                StringBuilder sb2 = new();

                for ( var i = 0; i < SignatureLength; i++ )
                {
                    sb.Append( $"[{PngSignature.Signature[ i ]:X2}]" );
                    sb2.Append( $"[{StandardPNGSignature[ i ]:X2}]" );
                }

                sb.Append( " - Image signature" );
                sb2.Append( " - Correct PNG signature" );

                TraceLog.Debug( sb.ToString() );
                TraceLog.Debug( sb2.ToString() );
            }

            signatureStruct.Signature = [ ];
        }

        return signatureStruct;
    }

    /// <summary>
    /// Extracts and parses the IHDR chunk from the provided PNG data, retrieving essential
    /// metadata such as image dimensions, color properties, and compression information.
    /// This method processes the data starting from the expected IHDR chunk location in the
    /// PNG byte array.
    /// </summary>
    /// <param name="pngData">
    /// The binary data of the PNG file from which the IHDR chunk is extracted. Must not be null or empty.
    /// </param>
    /// <returns>
    /// An instance of <see cref="PNGFormatStructs.IHDRChunk"/> containing the parsed IHDR chunk data,
    /// including width, height, bit depth, color type, compression, filter, interlace information,
    /// and CRC values.
    /// </returns>
    private static PNGFormatStructs.IHDRChunk ExtractIHDR( byte[] pngData )
    {
        var ihdr         = new byte[ ChunkLengthFieldSize ];
        var ihdrTypeData = new byte[ IHDRChunkTypeSize ];
        var crc          = new byte[ IHDRCrcSize ];
        var widthData    = new byte[ WidthSize ];
        var heightData   = new byte[ HeightSize ];

        Array.Copy( pngData, IHDRStart, ihdr, 0, ChunkLengthFieldSize );
        Array.Copy( pngData, IHDRChunkTypeOffset, ihdrTypeData, 0, IHDRChunkTypeSize );
        Array.Copy( pngData, IHDRCrcStart, crc, 0, IHDRCrcSize );
        Array.Copy( pngData, IHDRDataOffset + WidthOffset, widthData, 0, WidthSize );
        Array.Copy( pngData, IHDRDataOffset + HeightOffset, heightData, 0, HeightSize );

        return new PNGFormatStructs.IHDRChunk
        {
            Ihdr        = ihdr,
            IhdrType    = ihdrTypeData,
            Width       = ReadBigEndianUInt32( widthData, WidthSize ),
            Height      = ReadBigEndianUInt32( heightData, HeightSize ),
            BitDepth    = pngData[ IHDRDataOffset + BitdepthOffset ],
            ColorType   = pngData[ IHDRDataOffset + ColortypeOffset ],
            Compression = pngData[ IHDRDataOffset + CompressionOffset ],
            Filter      = pngData[ IHDRDataOffset + FilterOffset ],
            Interlace   = pngData[ IHDRDataOffset + InterlaceOffset ],
            Crc         = crc
        };
    }

    /// <summary>
    /// Extracts the IDAT chunk from the provided PNG data. The IDAT chunk contains
    /// the image data of the PNG file, including its compressed size and type.
    /// </summary>
    /// <param name="pngData">The byte array containing the PNG file data.</param>
    /// <returns>
    /// A <see cref="PNGFormatStructs.IDATChunk"/> containing the size and type
    /// information of the IDAT chunk.
    /// </returns>
    private static PNGFormatStructs.IDATChunk ExtractIDAT( byte[] pngData )
    {
        var tmp = new byte[ ChunkLengthFieldSize ];

        Array.Copy( pngData, _idatStartPosition, tmp, 0, ChunkLengthFieldSize );

        uint tmpChunkSize = ReadBigEndianUInt32( tmp, ChunkLengthFieldSize );

        return new PNGFormatStructs.IDATChunk
        {
            ChunkSize = tmpChunkSize,
            ChunkType = tmp
        };
    }

    /// <summary>
    /// Outputs the analysis of the PNG image, including details such as the PNG
    /// signature, IHDR chunk properties (e.g., dimensions, bit depth, color type),
    /// pixel format, compression, filter method, interlace method, and checksum.
    /// Logs the analysis results to the debug console.
    /// </summary>
    /// <param name="pngData">The byte array containing the PNG file data.</param>">
    private static void OutputAnalysis( byte[] pngData )
    {
        var idatData = new byte[ IHDRDataSize ];

        Array.Copy( pngData, IHDRDataOffset, idatData, 0, IHDRDataSize );

        TraceLog.Debug( $"PNG Signature   : {BitConverter.ToString( PngSignature.Signature ).Replace( "-", " " )}" );
        TraceLog.Debug( "-----------------------------" );
        TraceLog.Debug( $"IHDR            : {BitConverter.ToString( IHDRchunk.Ihdr ).Replace( "-", " " )}" );
        TraceLog.Debug( $"IHDR TYPE       : {BitConverter.ToString( IHDRchunk.IhdrType ).Replace( "-", " " )}" );
        TraceLog.Debug( $"IHDR DATA       : {BitConverter.ToString( idatData ).Replace( "-", " " )}" );
        TraceLog.Debug( "-----------------------------" );
        TraceLog.Debug( $"- Width         : {IHDRchunk.Width}" );
        TraceLog.Debug( $"- Height        : {IHDRchunk.Height}" );
        TraceLog.Debug( $"- BitDepth      : {IHDRchunk.BitDepth}" );
        TraceLog.Debug( $"- ColorType     : {IHDRchunk.ColorType} :: ( {ColorTypeName( IHDRchunk.ColorType )} )" );
        TraceLog.Debug( $"- PixelFormat   : {PixFormat.LughFormatAsString( PNGPixelFormat )} :: ( {PNGPixelFormat} )" );
        TraceLog.Debug( $"- BytesPerPixel : {BytesPerPixel}" );
        TraceLog.Debug( $"- Compression   : {IHDRchunk.Compression}" );
        TraceLog.Debug( $"- Filter        : {IHDRchunk.Filter}" );
        TraceLog.Debug( $"- Interlace     : {IHDRchunk.Interlace}" );
        TraceLog.Debug( $"- Checksum      : 0x{ReadBigEndianUInt32( IHDRchunk.Crc, 4 ):X}" );
        TraceLog.Debug( "-----------------------------" );

//            Logger.Debug( $"- IHDR/IDAT Data: {BitConverter.ToString( pngData ).Replace( "-", " " )}" );
        TraceLog.Debug( $"- TotalIDATSize : 0x{TotalIDATSize:X} ({TotalIDATSize})" );
        TraceLog.Debug( "-----------------------------" );

        TraceLog.Debug( "-----------------------------" );
        TraceLog.Debug( "-----------------------------" );
        TraceLog.Debug( $"CHUNK_LENGTH_FIELD_SIZE: {ChunkLengthFieldSize}" );
        TraceLog.Debug( $"SIGNATURE_LENGTH       : {SignatureLength}" );
        TraceLog.Debug( $"IHDR_START             : {IHDRStart}" );
        TraceLog.Debug( $"IHDR_CHUNK_TYPE_OFFSET : {IHDRChunkTypeOffset}" );
        TraceLog.Debug( $"IHDR_CHUNK_TYPE_SIZE   : {IHDRChunkTypeSize}" );
        TraceLog.Debug( $"IHDR_DATA_OFFSET       : {IHDRDataOffset}" );
        TraceLog.Debug( $"IHDR_DATA_SIZE         : {IHDRDataSize}" );
        TraceLog.Debug( $"IHDR_CRC_START         : {IHDRCrcStart}" );
        TraceLog.Debug( $"IHDR_CRC_SIZE          : {IHDRCrcSize}" );
        TraceLog.Debug( $"IDAT_START             : {_idatStartPosition}" );
        TraceLog.Debug( $"IDAT_CHUNK_TYPE_OFFSET : {_idatChunkTypeOffset}" );
        TraceLog.Debug( $"IDAT_DATA_OFFSET       : {_idatDataOffset}" );
        TraceLog.Debug( "-----------------------------" );
        TraceLog.Debug( "-----------------------------" );
    }

    /// <summary>
    /// Debug writes the supplied PNG data to the log.
    /// </summary>
    /// <param name="pngData"> The PNG data to be written to the log. </param>
    private static void DebugDumpPngData( byte[] pngData )
    {
        var offset    = 0;
        int length    = pngData.Length;
        int remaining = pngData.Length;
        int end       = pngData.Length; // 20 * 8;
        var sb        = new StringBuilder();
        var index     = 0;

        while ( index < end )
        {
            sb.Clear();

            int count = Math.Min( remaining, 8 );

            for ( var i = 0; i < count; i++ )
            {
                sb.Append( $"[{pngData[ offset + index + i ]:X2}]" );
            }

            TraceLog.Debug( sb.ToString() );

            index     += Math.Min( 8, remaining );
            remaining -= count;
        }
    }
}

// ============================================================================
// ============================================================================
