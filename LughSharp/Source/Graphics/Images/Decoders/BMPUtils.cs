// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Richard Ikin / Circa64 Software Projects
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

using System.Drawing.Imaging;
using System.Runtime.Versioning;

using Bitmap = System.Drawing.Bitmap;

namespace LughSharp.Source.Graphics.Images.Decoders;

/// <summary>
/// Provides utility methods for working with BMP (Bitmap) images.
/// </summary>
[PublicAPI]
[SupportedOSPlatform( "windows" )]
public static class BmpUtils
{
    public static BitmapFileHeader     BitmapFileHeader     { get; private set; }
    public static BitmapFileInfoHeader BitmapFileInfoHeader { get; private set; }

    // ========================================================================

    private static byte[] _fileHeaderBytes = new byte[ Marshal.SizeOf( typeof( BitmapFileHeader ) ) ];
    private static byte[] _infoHeaderBytes = new byte[ Marshal.SizeOf( typeof( BitmapFileInfoHeader ) ) ];

    // ========================================================================

    /// <summary>
    /// Analyse a bitmap file and extract its header information.
    /// </summary>
    /// <param name="filePath">The path to the bitmap file.</param>
    public static void AnalyseBitmap( string filePath )
    {
        try
        {
            using ( var fs = new FileStream( filePath, FileMode.Open, FileAccess.Read ) )
            {
                if ( fs.Read( _fileHeaderBytes, 0, _fileHeaderBytes.Length ) > 0 )
                {
                    GCHandle fileHeaderHandle = GCHandle.Alloc( _fileHeaderBytes, GCHandleType.Pinned );
                    var fileHeader =
                        ( BitmapFileHeader )( Marshal.PtrToStructure( fileHeaderHandle.AddrOfPinnedObject(),
                                                                      typeof( BitmapFileHeader ) )
                                           ?? new BitmapFileHeader() );
                    fileHeaderHandle.Free();

                    TraceLog.Debug( $"--- BMP File Header for: {filePath} ---" );
                    TraceLog.Debug( $"Type (BM)       : 0x{fileHeader.FileType:X4}" );
                    TraceLog.Debug( $"File Size       : {fileHeader.FileSize} bytes" );
                    TraceLog.Debug( $"Reserved #1     : {fileHeader.Reserved1} bytes" );
                    TraceLog.Debug( $"Reserved #2     : {fileHeader.Reserved2} bytes" );
                    TraceLog.Debug( $"Offset to Pixels: {fileHeader.OffsetToPixelArray} bytes" );
                }

                // ----------------------------------------

                if ( fs.Read( _infoHeaderBytes, 0, _infoHeaderBytes.Length ) > 0 )
                {
                    GCHandle infoHeaderHandle = GCHandle.Alloc( _infoHeaderBytes, GCHandleType.Pinned );
                    var infoHeader =
                        ( BitmapFileInfoHeader )( Marshal.PtrToStructure( infoHeaderHandle.AddrOfPinnedObject(),
                                                                          typeof( BitmapFileInfoHeader ) )
                                               ?? new BitmapFileInfoHeader() );
                    infoHeaderHandle.Free();

                    TraceLog.Debug( $"--- BMP Info Header ---" );
                    TraceLog.Debug( $"Header Size       : {infoHeader.HeaderSize} bytes" );
                    TraceLog.Debug( $"Width             : {infoHeader.Width} pixels" );
                    TraceLog.Debug( $"Height            : {infoHeader.Height} pixels" );
                    TraceLog.Debug( $"Planes            : {infoHeader.Planes}" );
                    TraceLog.Debug( $"Bits per Pixel    : {infoHeader.BitCount}" );
                    TraceLog.Debug( $"Compression       : {infoHeader.Compression}" ); // See BMP spec for values (0=BI_RGB, 1=BI_RLE8, etc.)
                    TraceLog.Debug( $"Image Size        : {infoHeader.ImageSize} bytes" );
                    TraceLog.Debug( $"X Pixels per Meter: {infoHeader.XPixelsPerMeter}" );
                    TraceLog.Debug( $"Y Pixels per Meter: {infoHeader.YPixelsPerMeter}" );
                    TraceLog.Debug( $"Colors Used       : {infoHeader.ColorsUsed}" );
                    TraceLog.Debug( $"Colors Important  : {infoHeader.ImportantColors}" );
                }
            }
        }
        catch ( Exception ex )
        {
            TraceLog.Debug( $"Error reading BMP header: {ex.Message}" );
        }
    }

    /// <summary>
    /// Analyse a bitmap file and extract its header information.
    /// </summary>
    /// <param name="bmp">The bitmap object to analyze.</param>
    public static void AnalyseBitmap( Bitmap bmp )
    {
        try
        {
            TraceLog.Debug( $"--- Bitmap Properties (from object) ---" );
            TraceLog.Debug( $"Width                : {bmp.Width} pixels" );
            TraceLog.Debug( $"Height               : {bmp.Height} pixels" );
            TraceLog.Debug( $"Pixel Format         : {bmp.PixelFormat}" );
            TraceLog.Debug( $"Raw Format           : {bmp.RawFormat}" );
            TraceLog.Debug( $"Horizontal Resolution: {bmp.HorizontalResolution} DPI" );
            TraceLog.Debug( $"Vertical Resolution  : {bmp.VerticalResolution} DPI" );
            TraceLog.Debug( $"Flags                : {bmp.Flags} (hex: 0x{bmp.Flags:X})" );

            // Get more detailed info from PixelFormat
            int bitsPerPixel = System.Drawing.Image.GetPixelFormatSize( bmp.PixelFormat );
            TraceLog.Debug( $"Bits per Pixel: {bitsPerPixel}" );

            // Check for Alpha Channel
            if ( bmp.PixelFormat is System.Drawing.Imaging.PixelFormat.Format32bppArgb
                                 or System.Drawing.Imaging.PixelFormat.Format32bppPArgb
                                 or System.Drawing.Imaging.PixelFormat.Format64bppArgb
                                 or System.Drawing.Imaging.PixelFormat.Format64bppPArgb
                                 or System.Drawing.Imaging.PixelFormat.Format16bppArgb1555 )
            {
                TraceLog.Debug( "Image has an Alpha channel." );
            }
            else if ( ( bmp.Flags & ( int )ImageFlags.HasAlpha ) != 0 ) // Check ImageFlags as well
            {
                TraceLog.Debug( "Image *might* have an Alpha channel (via ImageFlags)." );
            }
            else
            {
                TraceLog.Debug( "Image does NOT seem to have a direct Alpha channel." );
            }

            // Check if it's Indexed
            if ( bmp.PixelFormat is System.Drawing.Imaging.PixelFormat.Format1bppIndexed
                                 or System.Drawing.Imaging.PixelFormat.Format4bppIndexed
                                 or System.Drawing.Imaging.PixelFormat.Format8bppIndexed )
            {
                TraceLog.Debug( "Image is Indexed (uses a color palette)." );
                TraceLog.Debug( $"Number of Palette Entries: {bmp.Palette.Entries.Length}" );
            }
            else
            {
                TraceLog.Debug( "Image is NOT Indexed (uses direct color)." );
            }

            // Get PropertyItems (can contain EXIF data, etc.)
            foreach ( PropertyItem propItem in bmp.PropertyItems )
            {
                TraceLog.Debug( $"- PropertyItem ID: 0x{propItem.Id:X}, Type: {propItem.Type}, Length: {propItem.Len}" );

                //TODO: parse propItem.Value for its meaning
            }
        }
        catch ( NullReferenceException nre )
        {
            TraceLog.Error( $"Error: Bitmap object is null: {nre.Message}" );
        }
        catch ( Exception e )
        {
            TraceLog.Error( e.Message );
        }
    }

    /// <summary>
    /// Analyse a bitmap file and extract its header information.
    /// </summary>
    /// <param name="bmpData">
    /// The byte array containing the bitmap data. This MUST be valid Bmp data.
    /// </param>
    /// <param name="showResults">Whether to display the analysis results.</param>
    /// <exception cref="ArgumentException">Thrown if the BMP data is invalid.</exception>
    public static void AnalyseBitmap( byte[] bmpData, bool showResults = false )
    {
        if ( ( bmpData == null ) || ( bmpData.Length == 0 ) )
        {
            throw new ArgumentException( "Invalid BMP Data" );
        }

        BitmapFileHeader = new BitmapFileHeader
        {
            FileType = ( ushort )( bmpData[ 0 ] | ( bmpData[ 1 ] << 8 ) ),
            FileSize = ( uint )( bmpData[ 2 ]
                               | ( bmpData[ 3 ] << 8 )
                               | ( bmpData[ 4 ] << 16 )
                               | ( bmpData[ 5 ] << 24 ) ),
            Reserved1 = bmpData[ 6 ],
            Reserved2 = bmpData[ 7 ],
            OffsetToPixelArray = ( uint )( bmpData[ 10 ]
                                         | ( bmpData[ 11 ] << 8 )
                                         | ( bmpData[ 12 ] << 16 )
                                         | ( bmpData[ 13 ] << 24 ) ),
        };

        for ( var i = 0; i < 10; i++ )
        {
            for ( var j = 0; j < 10; j++ )
            {
                TraceLog.Debug( $"{bmpData[ ( i * 10 ) + j ]:2X}," );
            }

            TraceLog.NewLine();
        }

        /*
        try
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                // Read BITMAPFILEHEADER
                fs.Read(fileHeaderBytes, 0, fileHeaderBytes.Length);
                GCHandle fileHeaderHandle = GCHandle.Alloc(fileHeaderBytes, GCHandleType.Pinned);
                BITMAPFILEHEADER fileHeader = (BITMAPFILEHEADER)Marshal.PtrToStructure(fileHeaderHandle.AddrOfPinnedObject(), typeof(BITMAPFILEHEADER));
                fileHeaderHandle.Free();

                Logger.Debug($"--- BMP File Header for: {filePath} ---");
                Logger.Debug($"Type (BM): 0x{fileHeader.bfType:X4}");
                Logger.Debug($"File Size: {fileHeader.bfSize} bytes");
                Logger.Debug($"Offset to Pixels: {fileHeader.bfOffBits} bytes");

                // Read BITMAPINFOHEADER (assuming it immediately follows the file header)
                fs.Read(infoHeaderBytes, 0, infoHeaderBytes.Length);
                GCHandle infoHeaderHandle = GCHandle.Alloc(infoHeaderBytes, GCHandleType.Pinned);
                BITMAPINFOHEADER infoHeader = (BITMAPINFOHEADER)Marshal.PtrToStructure(infoHeaderHandle.AddrOfPinnedObject(), typeof(BITMAPINFOHEADER));
                infoHeaderHandle.Free();

                Logger.Debug($"--- BMP Info Header ---");
                Logger.Debug($"Header Size: {infoHeader.biSize} bytes");
                Logger.Debug($"Width: {infoHeader.biWidth} pixels");
                Logger.Debug($"Height: {infoHeader.biHeight} pixels");
                Logger.Debug($"Planes: {infoHeader.biPlanes}");
                Logger.Debug($"Bits per Pixel: {infoHeader.biBitCount}");
                Logger.Debug($"Compression: {infoHeader.biCompression}"); // See BMP spec for values (0=BI_RGB, 1=BI_RLE8, etc.)
                Logger.Debug($"Image Size: {infoHeader.biSizeImage} bytes");
                Logger.Debug($"X Pels per Meter: {infoHeader.biXPelsPerMeter}");
                Logger.Debug($"Y Pels per Meter: {infoHeader.biYPelsPerMeter}");
                Logger.Debug($"Colors Used: {infoHeader.biClrUsed}");
                Logger.Debug($"Colors Important: {infoHeader.biClrImportant}");
            }
        }
        catch (Exception ex)
        {
            Logger.Debug($"Error reading BMP header: {ex.Message}");
        }
        */
    }
}

// ============================================================================
// ============================================================================
