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

namespace LughSharp.Source.Graphics.Images;

/// <summary>
/// Provides functionality for managing and manipulating 2D pixel maps with various
/// color formats, blending modes, and scaling options. Gdx2DPixmap is designed to
/// handle image processing and manipulation at the pixel level. It supports multiple
/// color formats, allows drawing operations, and facilitates scaling and format
/// conversion for efficient rendering in 2D graphics. The class also allows management
/// of associated buffer data and provides constructors for different initialization
/// scenarios.
/// </summary>
[PublicAPI]
public class Gdx2DPixmap : IDisposable
{
    /// <summary>
    /// Struct holding data for a pixmap which is compatible with the native gdx2d library.
    /// <br></br>
    /// <para>
    /// <b> IMPORTANT: </b> This struct is used for marshalling data between managed and
    /// unmanaged code. It is vital that the layout of this struct is identical to the
    /// equivalent struct in the native library.
    /// <para>
    /// <b>DO NOT MODIFY THIS STRUCT WITHOUT ALSO UPDATING THE NATIVE STRUCT DEFINITION.</b>
    /// </para>
    /// </para>
    /// </summary>
    [StructLayout( LayoutKind.Sequential )]
    private struct NativePixmapStruct
    {
        public uint   Width;
        public uint   Height;
        public uint   ColorFormat;
        public uint   Blend;
        public uint   Scale;
        public IntPtr Pixels;
    }

    // ========================================================================

    public const int Gdx2DIgnore        = 0;
    public const int Gdx2DScaleNearest  = 0;
    public const int Gdx2DScaleLinear   = 1;
    public const int Gdx2DScaleBilinear = 1;
    public const int Gdx2DBlendNone     = 0;
    public const int Gdx2DBlendSrcOver  = 1;

    // ========================================================================

    public Buffer< byte > PixmapBuffer  { get; set; }
    public long           TotalIDATSize { get; set; }

    /// <summary>
    /// The width of the pixmap in pixels.
    /// </summary>
    public int    Width         { get; set; }
    
    /// <summary>
    /// The height of the pixmap in pixels.
    /// </summary>
    public int    Height        { get; set; }
    
    /// <summary>
    /// The color format of the pixmap.
    /// </summary>
    public int    ColorFormat   { get; set; }
    public byte   BitDepth      { get; set; }
    public int    BytesPerPixel { get; set; }
    public uint   Blend         { get; set; }
    public uint   Scale         { get; set; }
    public byte[] Pixels        { get; set; } = [ ];

    private const string DllFile = "gdx2d";
    
    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Creates a new Gdx2DPixmap instance using data from the supplied buffer.
    /// <paramref name="len"/> bytes are copied from <paramref name="encodedData"/>,
    /// starting at position specified by <paramref name="offset"/>.
    /// </summary>
    /// <param name="encodedData"> The source byte buffer. </param>
    /// <param name="offset"> The position in buffer to start copying data from. </param>
    /// <param name="len"> The number of bytes to copy from buffer. </param>
    /// <param name="requestedFormat"> The desired color format. </param>
    /// <exception cref="IOException"></exception>
    public Gdx2DPixmap( byte[] encodedData, int offset, int len, int requestedFormat )
    {
        PixmapBuffer = InitializeFromBuffer( encodedData, offset, len );

        if ( ( requestedFormat != 0 ) && ( requestedFormat != ColorFormat ) )
        {
            ConvertPixelFormatTo( requestedFormat );
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Gdx2DPixmap"/> class by loading
    /// image data from a stream.
    /// <param>
    /// This constructor reads all data from <paramref name="inStream"/> into an in-memory
    /// buffer, determines the image type, and then loads the pixmap.
    /// If <paramref name="requestedFormat"/> is specified and differs from the image's
    /// original format, the pixmap's pixel format will be converted.
    /// </param>
    /// </summary>
    /// <param name="inStream">
    /// The <see cref="StreamReader"/> containing the raw image data.
    /// </param>
    /// <param name="requestedFormat">
    /// The desired pixel format for the pixmap. Use 0 to keep the original format.
    /// </param>
    public Gdx2DPixmap( StreamReader inStream, int requestedFormat )
    {
        MemoryStream memoryStream = new( 1024 );
        StreamWriter writer       = new( memoryStream );

        int bytesRead;

        while ( ( bytesRead = inStream.Read() ) != -1 )
        {
            writer.Write( bytesRead );
        }

        byte[] buffer = memoryStream.ToArray();

        PixmapBuffer = InitializeFromBuffer( buffer, 0, buffer.Length );

        if ( ( requestedFormat != 0 ) && ( requestedFormat != ColorFormat ) )
        {
            ConvertPixelFormatTo( requestedFormat );
        }
    }

    /// <summary>
    /// Creates a new Gdx2DPixmap instance using data from the supplied buffer.
    /// </summary>
    /// <param name="buffer"></param>
    /// <exception cref="LughRuntimeException"></exception>
    public Gdx2DPixmap( byte[] buffer )
    {
        PixmapBuffer = InitializeFromBuffer( buffer, 0, buffer.Length );
    }

    /// <summary>
    /// Allocates memory for a new pixmap with the specified width and height, using
    /// the specified color format. This can be used to draw an existing Pixmap into
    /// this newly created EMPTY buffer.
    /// </summary>
    /// <param name="width"> Width in pixels. </param>
    /// <param name="height"> Height in pixels. </param>
    /// <param name="format"> The requested Pixmap.Format color format. </param>
    /// <exception cref="LughRuntimeException"></exception>
    /// <remarks> After buffer creation, the Pixmap BitDepth is undefined. </remarks>
    public Gdx2DPixmap( int width, int height, int format )
    {
        Width       = width;
        Height      = height;
        ColorFormat = format;
        Blend       = ( uint )Pixmap.BlendType.Default;
        Scale       = ( uint )Pixmap.ScaleType.Default;

        int length = width * height * PixFormat.BytesPerPixel( format );

        Pixels       = new byte[ length ];
        PixmapBuffer = new Buffer< byte >( length );
        PixmapBuffer.Put( Pixels );
    }

    /// <summary>
    /// Initializes the internal buffer of the Gdx2DPixmap from the provided byte array.
    /// The buffer data is processed starting from the specified offset and continues
    /// up to the given length.
    /// </summary>
    /// <param name="buffer">The byte array containing the encoded pixmap data.</param>
    /// <param name="offset">The starting position in the byte array from which the data is read.</param>
    /// <param name="len">The length of data to read from the byte array, starting at the offset.</param>
    /// <returns>A byte buffer wrapping the initialized pixmap data.</returns>
    private Buffer< byte > InitializeFromBuffer( byte[] buffer, int offset, int len )
    {
        GCHandle bufferHandle  = GCHandle.Alloc( buffer, GCHandleType.Pinned );
        IntPtr   pixmapPtr     = load( bufferHandle.AddrOfPinnedObject() + offset, len );
        var      pixmap        = Marshal.PtrToStructure< NativePixmapStruct >( pixmapPtr );
        var      dataBlockSize = ( int )( pixmap.Width * pixmap.Height * bytes_per_pixel( pixmap.ColorFormat ) );

        bufferHandle.Free();

        Width         = ( int )pixmap.Width;
        Height        = ( int )pixmap.Height;
        ColorFormat   = ( int )pixmap.ColorFormat;
        BytesPerPixel = ( int )bytes_per_pixel( pixmap.ColorFormat );
        Pixels        = new byte[ dataBlockSize ];

        Marshal.Copy( pixmap.Pixels, Pixels, 0, dataBlockSize );

        Buffer< byte > byteBuffer = Buffer< byte >.Wrap( Pixels );

        return byteBuffer;

        // --------------------------------------

        [DllImport( "gdx2d", EntryPoint = "gdx2d_load" )]
        static extern IntPtr load( IntPtr nativeData, int len );

        [DllImport( "gdx2d", EntryPoint = "gdx2d_bytes_per_pixel" )]
        static extern uint bytes_per_pixel( uint format );
    }

    // ========================================================================

    /// <summary>
    /// Converts this Pixmaps <see cref="ColorFormat"/> to the requested format.
    /// </summary>
    /// <param name="requestedFormat"> The new Format. </param>
    public void ConvertPixelFormatTo( int requestedFormat )
    {
        // Double-check conditions
        if ( ( requestedFormat != 0 ) && ( requestedFormat != ColorFormat ) )
        {
            // Create an empty pixmap of the requested format and size
            var pixmap = new Gdx2DPixmap( Width, Height, requestedFormat );

            pixmap.Blend = Gdx2DBlendNone;
            pixmap.DrawPixmap( this, 0, 0, 0, 0, Width, Height );

            // Swap buffers so that disposing the temporary pixmap releases our old buffer,
            // not the converted one we are taking from it.
            ( PixmapBuffer, pixmap.PixmapBuffer ) = ( pixmap.PixmapBuffer, PixmapBuffer );
            ( Pixels, pixmap.Pixels )             = ( pixmap.Pixels, Pixels );

            ColorFormat   = pixmap.ColorFormat;
            BytesPerPixel = PixFormat.BytesPerPixel( requestedFormat );
            BitDepth      = pixmap.BitDepth;

            pixmap.Dispose();
        }
    }

    // ========================================================================
    // Drawing.
    //
    // These are managed ports of the gdx2d C routines used by LibGDX. Pixel data lives in
    // PixmapBuffer's backing array (what Pixmap.PixelData returns and textures upload),
    // laid out as OpenGL expects for each format:
    //
    //   Alpha          : A
    //   LuminanceAlpha : L, A
    //   RGB888         : R, G, B
    //   RGBA8888       : R, G, B, A
    //   RGB565         : one 16-bit value, machine byte order
    //   RGBA4444       : one 16-bit value, machine byte order
    //
    // Colours passed in and out are RGBA8888 encoded as 0xRRGGBBAA.
    // ========================================================================

    /// <summary>
    /// Draws an area of the source pixmap onto this pixmap, without scaling. Areas outside
    /// either pixmap are clipped. Uses this pixmap's <see cref="Blend"/> mode.
    /// </summary>
    /// <param name="src"> The source pixmap. </param>
    /// <param name="srcX"> The source X coordinate. </param>
    /// <param name="srcY"> The source Y coordinate. </param>
    /// <param name="dstX"> The destination X coordinate. </param>
    /// <param name="dstY"> The destination Y coordinate. </param>
    /// <param name="width"> The width of the area. </param>
    /// <param name="height"> The height of the area. </param>
    public void DrawPixmap( Gdx2DPixmap src, int srcX, int srcY, int dstX, int dstY, int width, int height )
    {
        DrawPixmap( src, srcX, srcY, width, height, dstX, dstY, width, height );
    }

    /// <summary>
    /// Draws an area of the source pixmap onto an area of this pixmap, scaling it to fit
    /// with this pixmap's <see cref="Scale"/> filter (nearest or bilinear). Areas outside
    /// either pixmap are clipped. Uses this pixmap's <see cref="Blend"/> mode.
    /// </summary>
    public void DrawPixmap( Gdx2DPixmap src,
                            int srcX, int srcY, int srcWidth, int srcHeight,
                            int dstX, int dstY, int dstWidth, int dstHeight )
    {
        if ( ( srcWidth <= 0 ) || ( srcHeight <= 0 ) || ( dstWidth <= 0 ) || ( dstHeight <= 0 ) )
        {
            return;
        }

        if ( ( srcWidth == dstWidth ) && ( srcHeight == dstHeight ) )
        {
            BlitSameSize( src, srcX, srcY, dstX, dstY, srcWidth, srcHeight );
        }
        else if ( Scale == Gdx2DScaleNearest )
        {
            BlitNearest( src, srcX, srcY, srcWidth, srcHeight, dstX, dstY, dstWidth, dstHeight );
        }
        else
        {
            BlitBilinear( src, srcX, srcY, srcWidth, srcHeight, dstX, dstY, dstWidth, dstHeight );
        }
    }

    /// <summary>
    /// Returns the pixel at the specified coordinates as RGBA8888, or 0 if outside the pixmap.
    /// For formats without colour or alpha, the missing components are returned as 0xFF.
    /// </summary>
    public int GetPixel( int x, int y )
    {
        if ( !InBounds( x, y ) ) return 0;

        return ( int )ToRgba8888( ColorFormat, ReadRaw( PixmapBuffer.BackingArray(), PixelOffset( x, y ) ) );
    }

    /// <summary>
    /// Sets the pixel at the specified coordinates to the specified color, blending if
    /// <see cref="Blend"/> is <see cref="Gdx2DBlendSrcOver"/>. Coordinates outside the
    /// pixmap are ignored.
    /// </summary>
    public void SetPixel( int x, int y, Color color )
    {
        SetPixel( x, y, ( int )color.PackedColorRgba() );
    }

    /// <summary>
    /// Sets the color of a specific pixel in the pixmap, blending if <see cref="Blend"/> is
    /// <see cref="Gdx2DBlendSrcOver"/>. Coordinates outside the pixmap are ignored.
    /// </summary>
    /// <param name="x">The x-coordinate of the pixel.</param>
    /// <param name="y">The y-coordinate of the pixel.</param>
    /// <param name="color">The color, RGBA8888 encoded (0xRRGGBBAA).</param>
    public void SetPixel( int x, int y, int color )
    {
        if ( !InBounds( x, y ) ) return;

        byte[] data   = PixmapBuffer.BackingArray();
        int    offset = PixelOffset( x, y );
        var    rgba   = ( uint )color;

        if ( Blend != Gdx2DBlendNone )
        {
            rgba = BlendSrcOver( rgba, ToRgba8888( ColorFormat, ReadRaw( data, offset ) ) );
        }

        WriteRaw( data, offset, ToPixelFormat( ColorFormat, rgba ) );
    }

    // ------------------------------------------------------------------------

    private bool InBounds( int x, int y ) => ( x >= 0 ) && ( y >= 0 ) && ( x < Width ) && ( y < Height );

    private int PixelOffset( int x, int y ) => ( ( y * Width ) + x ) * PixFormat.BytesPerPixel( ColorFormat );

    /// <summary>Reads the pixel at <paramref name="offset"/> in this pixmap's own format.</summary>
    private uint ReadRaw( byte[] data, int offset ) => ReadRaw( ColorFormat, data, offset );

    private void WriteRaw( byte[] data, int offset, uint value ) => WriteRaw( ColorFormat, data, offset, value );

    private static uint ReadRaw( int format, byte[] data, int offset )
    {
        return format switch
               {
                   LughFormat.Alpha          => data[ offset ],
                   LughFormat.LuminanceAlpha => ( uint )( ( data[ offset ] << 8 ) | data[ offset + 1 ] ),
                   LughFormat.RGB888 => ( uint )( ( data[ offset ] << 16 )
                                                | ( data[ offset + 1 ] << 8 )
                                                | data[ offset + 2 ] ),
                   LughFormat.RGBA8888 => ( ( uint )data[ offset ] << 24 )
                                        | ( ( uint )data[ offset + 1 ] << 16 )
                                        | ( ( uint )data[ offset + 2 ] << 8 )
                                        | data[ offset + 3 ],
                   LughFormat.RGB565 or LughFormat.RGBA4444 => BitConverter.ToUInt16( data, offset ),

                   var _ => throw new LughRuntimeException( $"Unsupported color format: {format}" ),
               };
    }

    private static void WriteRaw( int format, byte[] data, int offset, uint value )
    {
        switch ( format )
        {
            case LughFormat.Alpha:
                data[ offset ] = ( byte )value;

                break;

            case LughFormat.LuminanceAlpha:
                data[ offset ]     = ( byte )( value >> 8 );
                data[ offset + 1 ] = ( byte )value;

                break;

            case LughFormat.RGB888:
                data[ offset ]     = ( byte )( value >> 16 );
                data[ offset + 1 ] = ( byte )( value >> 8 );
                data[ offset + 2 ] = ( byte )value;

                break;

            case LughFormat.RGBA8888:
                data[ offset ]     = ( byte )( value >> 24 );
                data[ offset + 1 ] = ( byte )( value >> 16 );
                data[ offset + 2 ] = ( byte )( value >> 8 );
                data[ offset + 3 ] = ( byte )value;

                break;

            case LughFormat.RGB565:
            case LughFormat.RGBA4444:
                BitConverter.TryWriteBytes( data.AsSpan( offset, 2 ), ( ushort )value );

                break;

            default:
                throw new LughRuntimeException( $"Unsupported color format: {format}" );
        }
    }

    /// <summary>
    /// Converts a pixel value in <paramref name="format"/> (as produced by
    /// <see cref="ToPixelFormat"/>) to RGBA8888. The inverse of <see cref="ToPixelFormat"/>.
    /// </summary>
    public static uint ToRgba8888( int format, uint value )
    {
        uint r, g, b, a;

        switch ( format )
        {
            case LughFormat.Alpha:
                return ( value & 0xff ) | 0xffffff00;

            case LughFormat.LuminanceAlpha:
                uint l = ( value >> 8 ) & 0xff;

                return ( l << 24 ) | ( l << 16 ) | ( l << 8 ) | ( value & 0xff );

            case LughFormat.RGB888:
                return ( value << 8 ) | 0xff;

            case LughFormat.RGB565:
                r = ( value >> 11 ) & 0x1f;
                g = ( value >> 5 ) & 0x3f;
                b = value & 0x1f;

                // Expand by replicating the high bits into the low bits, so 0x1f → 0xff.
                r = ( r << 3 ) | ( r >> 2 );
                g = ( g << 2 ) | ( g >> 4 );
                b = ( b << 3 ) | ( b >> 2 );

                return ( r << 24 ) | ( g << 16 ) | ( b << 8 ) | 0xff;

            case LughFormat.RGBA4444:
                r = ( ( value >> 12 ) & 0xf ) * 17;
                g = ( ( value >> 8 ) & 0xf ) * 17;
                b = ( ( value >> 4 ) & 0xf ) * 17;
                a = ( value & 0xf ) * 17;

                return ( r << 24 ) | ( g << 16 ) | ( b << 8 ) | a;

            case LughFormat.IndexedColor:
            case LughFormat.RGBA8888:
                return value;

            default:
                return 0;
        }
    }

    /// <summary>
    /// Source-over blend of two RGBA8888 colours, as in gdx2d's <c>blend()</c>.
    /// </summary>
    private static uint BlendSrcOver( uint src, uint dst )
    {
        int srcA = ( int )( src & 0xff );

        if ( srcA == 0xff ) return src;
        if ( srcA == 0 ) return dst;

        int srcR = ( int )( src >> 24 ), srcG = ( int )( ( src >> 16 ) & 0xff ), srcB = ( int )( ( src >> 8 ) & 0xff );
        int dstR = ( int )( dst >> 24 ), dstG = ( int )( ( dst >> 16 ) & 0xff ), dstB = ( int )( ( dst >> 8 ) & 0xff );
        int dstA = ( int )( dst & 0xff );

        dstR += ( srcA * ( srcR - dstR ) ) / 255;
        dstG += ( srcA * ( srcG - dstG ) ) / 255;
        dstB += ( srcA * ( srcB - dstB ) ) / 255;
        dstA =  ( int )( ( 1.0f - ( ( 1.0f - ( srcA / 255.0f ) ) * ( 1.0f - ( dstA / 255.0f ) ) ) ) * 255 );

        return ( ( uint )dstR << 24 ) | ( ( uint )dstG << 16 ) | ( ( uint )dstB << 8 ) | ( uint )dstA;
    }

    /// <summary>Writes one RGBA8888 colour into this pixmap, applying the blend mode.</summary>
    private void PutBlended( byte[] data, int offset, uint rgba )
    {
        if ( Blend != Gdx2DBlendNone )
        {
            rgba = BlendSrcOver( rgba, ToRgba8888( ColorFormat, ReadRaw( data, offset ) ) );
        }

        WriteRaw( data, offset, ToPixelFormat( ColorFormat, rgba ) );
    }

    private void BlitSameSize( Gdx2DPixmap src, int srcX, int srcY, int dstX, int dstY, int width, int height )
    {
        // Clip the area against both pixmaps.
        int x0 = Math.Max( 0, Math.Max( -srcX, -dstX ) );
        int y0 = Math.Max( 0, Math.Max( -srcY, -dstY ) );
        int x1 = Math.Min( width, Math.Min( src.Width - srcX, Width - dstX ) );
        int y1 = Math.Min( height, Math.Min( src.Height - srcY, Height - dstY ) );

        if ( ( x0 >= x1 ) || ( y0 >= y1 ) ) return;

        byte[] srcData = src.PixmapBuffer.BackingArray();
        byte[] dstData = PixmapBuffer.BackingArray();
        int    srcBpp  = PixFormat.BytesPerPixel( src.ColorFormat );
        int    dstBpp  = PixFormat.BytesPerPixel( ColorFormat );

        // Straight copy: same format and no blending.
        if ( ( Blend == Gdx2DBlendNone ) && ( src.ColorFormat == ColorFormat ) )
        {
            int rowBytes = ( x1 - x0 ) * dstBpp;

            for ( int y = y0; y < y1; y++ )
            {
                System.Buffer.BlockCopy( srcData,
                                  ( ( ( srcY + y ) * src.Width ) + srcX + x0 ) * srcBpp,
                                  dstData,
                                  ( ( ( dstY + y ) * Width ) + dstX + x0 ) * dstBpp,
                                  rowBytes );
            }

            return;
        }

        for ( int y = y0; y < y1; y++ )
        {
            int srcRow = ( ( srcY + y ) * src.Width ) + srcX;
            int dstRow = ( ( dstY + y ) * Width ) + dstX;

            for ( int x = x0; x < x1; x++ )
            {
                uint rgba = ToRgba8888( src.ColorFormat, ReadRaw( src.ColorFormat, srcData, ( srcRow + x ) * srcBpp ) );

                PutBlended( dstData, ( dstRow + x ) * dstBpp, rgba );
            }
        }
    }

    private void BlitNearest( Gdx2DPixmap src,
                              int srcX, int srcY, int srcWidth, int srcHeight,
                              int dstX, int dstY, int dstWidth, int dstHeight )
    {
        byte[] srcData = src.PixmapBuffer.BackingArray();
        byte[] dstData = PixmapBuffer.BackingArray();
        int    srcBpp  = PixFormat.BytesPerPixel( src.ColorFormat );
        int    dstBpp  = PixFormat.BytesPerPixel( ColorFormat );

        for ( var i = 0; i < dstHeight; i++ )
        {
            int dy = dstY + i;
            int sy = srcY + ( int )( ( long )i * srcHeight / dstHeight );

            if ( dy < 0 ) continue;
            if ( dy >= Height ) break;
            if ( ( sy < 0 ) || ( sy >= src.Height ) ) continue;

            for ( var j = 0; j < dstWidth; j++ )
            {
                int dx = dstX + j;
                int sx = srcX + ( int )( ( long )j * srcWidth / dstWidth );

                if ( dx < 0 ) continue;
                if ( dx >= Width ) break;
                if ( ( sx < 0 ) || ( sx >= src.Width ) ) continue;

                uint rgba = ToRgba8888( src.ColorFormat,
                                        ReadRaw( src.ColorFormat, srcData, ( ( sy * src.Width ) + sx ) * srcBpp ) );

                PutBlended( dstData, ( ( dy * Width ) + dx ) * dstBpp, rgba );
            }
        }
    }

    private void BlitBilinear( Gdx2DPixmap src,
                               int srcX, int srcY, int srcWidth, int srcHeight,
                               int dstX, int dstY, int dstWidth, int dstHeight )
    {
        byte[] srcData = src.PixmapBuffer.BackingArray();
        byte[] dstData = PixmapBuffer.BackingArray();
        int    srcBpp  = PixFormat.BytesPerPixel( src.ColorFormat );
        int    dstBpp  = PixFormat.BytesPerPixel( ColorFormat );

        // As in gdx2d: map the destination area onto [0, srcSize - 1] of the source area.
        float xRatio = ( srcWidth - 1f ) / dstWidth;
        float yRatio = ( srcHeight - 1f ) / dstHeight;

        // Last readable source pixel, limited to both the source area and the source pixmap.
        int maxX = Math.Min( srcX + srcWidth, src.Width ) - 1;
        int maxY = Math.Min( srcY + srcHeight, src.Height ) - 1;

        uint Sample( int sx, int sy )
        {
            return ToRgba8888( src.ColorFormat, ReadRaw( src.ColorFormat, srcData, ( ( sy * src.Width ) + sx ) * srcBpp ) );
        }

        for ( var i = 0; i < dstHeight; i++ )
        {
            int dy = dstY + i;

            if ( dy < 0 ) continue;
            if ( dy >= Height ) break;

            float fy    = yRatio * i;
            int   sy    = srcY + ( int )fy;
            float yDiff = ( fy + srcY ) - sy;

            if ( ( sy < 0 ) || ( sy > maxY ) ) continue;

            for ( var j = 0; j < dstWidth; j++ )
            {
                int dx = dstX + j;

                if ( dx < 0 ) continue;
                if ( dx >= Width ) break;

                float fx    = xRatio * j;
                int   sx    = srcX + ( int )fx;
                float xDiff = ( fx + srcX ) - sx;

                if ( ( sx < 0 ) || ( sx > maxX ) ) continue;

                bool hasRight = sx < maxX;
                bool hasBelow = sy < maxY;

                uint c1 = Sample( sx, sy );
                uint c2 = hasRight ? Sample( sx + 1, sy ) : c1;
                uint c3 = hasBelow ? Sample( sx, sy + 1 ) : c1;
                uint c4 = hasRight && hasBelow ? Sample( sx + 1, sy + 1 ) : c1;

                float ta = ( 1 - xDiff ) * ( 1 - yDiff );
                float tb = xDiff * ( 1 - yDiff );
                float tc = ( 1 - xDiff ) * yDiff;
                float td = xDiff * yDiff;

                uint Mix( int shift )
                {
                    float v = ( ( ( c1 >> shift ) & 0xff ) * ta )
                            + ( ( ( c2 >> shift ) & 0xff ) * tb )
                            + ( ( ( c3 >> shift ) & 0xff ) * tc )
                            + ( ( ( c4 >> shift ) & 0xff ) * td );

                    return ( uint )Math.Clamp( ( int )v, 0, 255 ) << shift;
                }

                PutBlended( dstData, ( ( dy * Width ) + dx ) * dstBpp, Mix( 24 ) | Mix( 16 ) | Mix( 8 ) | Mix( 0 ) );
            }
        }
    }

    // ========================================================================

    /// <summary>
    /// Performs application-defined tasks associated with freeing,
    /// releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose( true );
        GC.SuppressFinalize( this );
    }

    /// <summary>
    /// Centralise all logic related to releasing unmanaged resources.
    /// </summary>
    protected virtual void Dispose( bool disposing )
    {
        if ( disposing )
        {
            PixmapBuffer.Dispose();
            PixmapBuffer = null!;
            Pixels       = null!;
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Clears the pixmap with the specified color.
    /// </summary>
    /// <param name="color">
    /// The RGBA color value to clear the pixmap with, represented as an integer.
    /// </param>
    public void Clear( int color )
    {
        var colorObj = new Color();

        Color.Rgba8888ToColor( ref colorObj, ( uint )color );

        ClearWithColor( colorObj );
    }

    /// <summary>
    /// Fills the whole pixmap with <paramref name="color"/>, without blending.
    /// </summary>
    public void ClearWithColor( Color color )
    {
        byte[] data = PixmapBuffer.BackingArray();
        int    bpp  = PixFormat.BytesPerPixel( ColorFormat );
        int    size = Width * Height * bpp;

        if ( size == 0 ) return;

        // Encode one pixel, then replicate it across the buffer.
        WriteRaw( data, 0, ToPixelFormat( ColorFormat, color.PackedColorRgba() ) );

        Span< byte > span  = data.AsSpan( 0, size );
        ReadOnlySpan< byte > pixel = span[ ..bpp ];

        for ( int offset = bpp; offset < size; offset += bpp )
        {
            pixel.CopyTo( span.Slice( offset, bpp ) );
        }

        // Keep the legacy Pixels array in step where it mirrors the buffer.
        if ( !ReferenceEquals( Pixels, data ) && ( Pixels.Length == size ) )
        {
            span.CopyTo( Pixels );
        }
    }

    /// <summary>
    /// Converts a color to the specified pixel format
    /// </summary>
    public static uint ToPixelFormat( int format, uint color )
    {
        uint r, g, b, a;

        switch ( format )
        {
            case LughFormat.Alpha:
                return color & 0xff;

            case LughFormat.LuminanceAlpha:
                r = ( color & 0xff000000 ) >> 24;
                g = ( color & 0xff0000 ) >> 16;
                b = ( color & 0xff00 ) >> 8;
                a = color & 0xff;
                // Rounded, so that white stays 255 (the weights sum to 1).
                uint l = ( ( uint )Math.Round( ( 0.2126 * r ) + ( 0.7152 * g ) + ( 0.0722 * b ) ) & 0xff ) << 8;

                return ( l & 0xffffff00 ) | a;

            case LughFormat.RGB888:
                return color >> 8;

            case LughFormat.RGB565:
                r = ( ( ( color & 0xff000000 ) >> 27 ) << 11 ) & 0xf800;
                g = ( ( ( color & 0xff0000 ) >> 18 ) << 5 ) & 0x7e0;
                b = ( ( color & 0xff00 ) >> 11 ) & 0x1f;

                return r | g | b;

            case LughFormat.RGBA4444:
                r = ( ( ( color & 0xff000000 ) >> 28 ) << 12 ) & 0xf000;
                g = ( ( ( color & 0xff0000 ) >> 20 ) << 8 ) & 0xf00;
                b = ( ( ( color & 0xff00 ) >> 12 ) << 4 ) & 0xf0;
                a = ( ( color & 0xff ) >> 4 ) & 0xf;

                return r | g | b | a;

            case LughFormat.IndexedColor:
            case LughFormat.RGBA8888:
                return color;

            default:
                return 0;
        }
    }

    // ========================================================================
    // Shapes.
    //
    // Managed ports of the gdx2d shape routines. All use this pixmap's Blend mode and clip
    // to the pixmap. Unlike gdx2d, each pixel is touched at most once per call, so
    // translucent colours are never blended twice where edges meet or rows overlap.
    // ========================================================================

    /// <summary>
    /// Draws a line between two points (inclusive), using Bresenham's algorithm.
    /// </summary>
    /// <param name="x">Starting x coordinate</param>
    /// <param name="y">Starting y coordinate</param>
    /// <param name="x2">Ending x coordinate</param>
    /// <param name="y2">Ending y coordinate</param>
    /// <param name="color">Line color</param>
    public void DrawLine( int x, int y, int x2, int y2, Color color )
    {
        byte[] data  = PixmapBuffer.BackingArray();
        uint   rgba  = color.PackedColorRgba();
        int    dx    = Math.Abs( x2 - x );
        int    dy    = -Math.Abs( y2 - y );
        int    stepX = x < x2 ? 1 : -1;
        int    stepY = y < y2 ? 1 : -1;
        int    error = dx + dy;

        while ( true )
        {
            Plot( data, x, y, rgba );

            if ( ( x == x2 ) && ( y == y2 ) ) break;

            int e2 = 2 * error;

            if ( e2 >= dy )
            {
                error += dy;
                x     += stepX;
            }

            if ( e2 <= dx )
            {
                error += dx;
                y     += stepY;
            }
        }
    }

    /// <summary>
    /// Draws a rectangle outline, one pixel wide.
    /// </summary>
    /// <param name="x">The x coordinate of the top-left corner</param>
    /// <param name="y">The y coordinate of the top-left corner</param>
    /// <param name="width">The width of the rectangle</param>
    /// <param name="height">The height of the rectangle</param>
    /// <param name="color">The outline color</param>
    public void DrawRect( int x, int y, uint width, uint height, Color color )
    {
        if ( ( width == 0 ) || ( height == 0 ) ) return;

        byte[] data   = PixmapBuffer.BackingArray();
        uint   rgba   = color.PackedColorRgba();
        int    right  = x + ( int )width - 1;
        int    bottom = y + ( int )height - 1;

        HLine( data, x, right, y, rgba );

        if ( bottom != y )
        {
            HLine( data, x, right, bottom, rgba );
        }

        // Sides, excluding the corners already drawn by the top and bottom edges.
        for ( int py = y + 1; py < bottom; py++ )
        {
            Plot( data, x, py, rgba );

            if ( right != x )
            {
                Plot( data, right, py, rgba );
            }
        }
    }

    /// <summary>
    /// Draws a circle outline, one pixel wide, using the midpoint circle algorithm.
    /// </summary>
    /// <param name="x">The x coordinate of the center</param>
    /// <param name="y">The y coordinate of the center</param>
    /// <param name="radius">The radius of the circle</param>
    /// <param name="color">The outline color</param>
    public void DrawCircle( int x, int y, uint radius, Color color )
    {
        byte[] data = PixmapBuffer.BackingArray();
        uint   rgba = color.PackedColorRgba();
        var    r    = ( int )radius;

        if ( r == 0 )
        {
            Plot( data, x, y, rgba );

            return;
        }

        int px = 0;
        int py = r;
        int p  = ( 5 - ( r * 4 ) ) / 4;

        CirclePoints( data, x, y, px, py, rgba );

        while ( px < py )
        {
            px++;

            if ( p < 0 )
            {
                p += ( 2 * px ) + 1;
            }
            else
            {
                py--;
                p += ( 2 * ( px - py ) ) + 1;
            }

            CirclePoints( data, x, y, px, py, rgba );
        }
    }

    /// <summary>
    /// Fills a rectangle with a solid color.
    /// </summary>
    /// <param name="x">The x coordinate of the top-left corner</param>
    /// <param name="y">The y coordinate of the top-left corner</param>
    /// <param name="width">The width of the rectangle</param>
    /// <param name="height">The height of the rectangle</param>
    /// <param name="color">The fill color</param>
    public void FillRect( int x, int y, uint width, uint height, Color color )
    {
        if ( ( width == 0 ) || ( height == 0 ) ) return;

        byte[] data  = PixmapBuffer.BackingArray();
        uint   rgba  = color.PackedColorRgba();
        int    right = x + ( int )width - 1;
        int    y0    = Math.Max( y, 0 );
        int    y1    = Math.Min( y + ( int )height, Height );

        for ( int py = y0; py < y1; py++ )
        {
            HLine( data, x, right, py, rgba );
        }
    }

    /// <summary>
    /// Fills a circle with a solid color.
    /// </summary>
    /// <param name="x">The x coordinate of the center</param>
    /// <param name="y">The y coordinate of the center</param>
    /// <param name="radius">The radius of the circle</param>
    /// <param name="color">The fill color</param>
    public void FillCircle( int x, int y, uint radius, Color color )
    {
        byte[] data = PixmapBuffer.BackingArray();
        uint   rgba = color.PackedColorRgba();
        var    r    = ( int )radius;

        // Half-width of each row (indexed dy + r), from the same midpoint walk gdx2d uses.
        // Collecting spans first means each row is drawn once.
        var halfWidths = new int[ ( 2 * r ) + 1 ];

        void Widen( int dy, int half )
        {
            halfWidths[ dy + r ] = Math.Max( halfWidths[ dy + r ], half );
        }

        int f    = 1 - r;
        int ddFx = 1;
        int ddFy = -2 * r;
        int px   = 0;
        int py   = r;

        Widen( r, 0 );
        Widen( -r, 0 );
        Widen( 0, r );

        while ( px < py )
        {
            if ( f >= 0 )
            {
                py--;
                ddFy += 2;
                f    += ddFy;
            }

            px++;
            ddFx += 2;
            f    += ddFx;

            Widen( py, px );
            Widen( -py, px );
            Widen( px, py );
            Widen( -px, py );
        }

        for ( int dy = -r; dy <= r; dy++ )
        {
            int half = halfWidths[ dy + r ];

            HLine( data, x - half, x + half, y + dy, rgba );
        }
    }

    /// <summary>
    /// Fills a triangle with a solid color.
    /// </summary>
    /// <param name="x1">The x coordinate of the first vertex</param>
    /// <param name="y1">The y coordinate of the first vertex</param>
    /// <param name="x2">The x coordinate of the second vertex</param>
    /// <param name="y2">The y coordinate of the second vertex</param>
    /// <param name="x3">The x coordinate of the third vertex</param>
    /// <param name="y3">The y coordinate of the third vertex</param>
    /// <param name="color">The fill color</param>
    public void FillTriangle( int x1, int y1, int x2, int y2, int x3, int y3, Color color )
    {
        byte[] data = PixmapBuffer.BackingArray();
        uint   rgba = color.PackedColorRgba();

        // Sort the vertices so that y1 <= y2 <= y3.
        if ( y1 > y2 ) ( x1, y1, x2, y2 ) = ( x2, y2, x1, y1 );
        if ( y2 > y3 ) ( x2, y2, x3, y3 ) = ( x3, y3, x2, y2 );
        if ( y1 > y2 ) ( x1, y1, x2, y2 ) = ( x2, y2, x1, y1 );

        int yStart = Math.Max( y1, 0 );
        int yEnd   = Math.Min( y3, Height - 1 );

        for ( int y = yStart; y <= yEnd; y++ )
        {
            // The long edge 1→3 spans every row; the short side is 1→2, then 2→3.
            double xa = EdgeX( x1, y1, x3, y3, y );
            double xb = y < y2 ? EdgeX( x1, y1, x2, y2, y ) : EdgeX( x2, y2, x3, y3, y );

            // A flat top or bottom edge: cover the whole edge on that row.
            if ( ( y == y1 ) && ( y1 == y2 ) )
            {
                xa = Math.Min( x1, x2 );
                xb = Math.Max( x1, x2 );
            }
            else if ( ( y == y3 ) && ( y2 == y3 ) )
            {
                xa = Math.Min( x2, x3 );
                xb = Math.Max( x2, x3 );
            }

            HLine( data,
                   ( int )Math.Round( Math.Min( xa, xb ) ),
                   ( int )Math.Round( Math.Max( xa, xb ) ),
                   y,
                   rgba );
        }

        // --------------------------------------

        // x on the edge (ax, ay) → (bx, by) at row y.
        static double EdgeX( int ax, int ay, int bx, int by, int y )
        {
            return ay == by ? ax : ax + ( ( double )( bx - ax ) * ( y - ay ) / ( by - ay ) );
        }
    }

    // ------------------------------------------------------------------------

    /// <summary>Plots one RGBA8888 pixel, applying the blend mode; ignores out-of-bounds points.</summary>
    private void Plot( byte[] data, int x, int y, uint rgba )
    {
        if ( !InBounds( x, y ) ) return;

        PutBlended( data, PixelOffset( x, y ), rgba );
    }

    /// <summary>Draws the inclusive horizontal span x0..x1 on row y, clipped to the pixmap.</summary>
    private void HLine( byte[] data, int x0, int x1, int y, uint rgba )
    {
        if ( ( y < 0 ) || ( y >= Height ) ) return;

        if ( x0 > x1 ) ( x0, x1 ) = ( x1, x0 );

        x0 = Math.Max( x0, 0 );
        x1 = Math.Min( x1, Width - 1 );

        if ( x0 > x1 ) return;

        int bpp    = PixFormat.BytesPerPixel( ColorFormat );
        int offset = PixelOffset( x0, y );

        if ( Blend == Gdx2DBlendNone )
        {
            // No blending: every pixel gets the same encoded value.
            uint value = ToPixelFormat( ColorFormat, rgba );

            for ( int x = x0; x <= x1; x++, offset += bpp )
            {
                WriteRaw( data, offset, value );
            }

            return;
        }

        for ( int x = x0; x <= x1; x++, offset += bpp )
        {
            PutBlended( data, offset, rgba );
        }
    }

    /// <summary>Plots the symmetric points for one step of the midpoint circle, without duplicates.</summary>
    private void CirclePoints( byte[] data, int cx, int cy, int x, int y, uint rgba )
    {
        if ( x == 0 )
        {
            Plot( data, cx, cy + y, rgba );
            Plot( data, cx, cy - y, rgba );
            Plot( data, cx + y, cy, rgba );
            Plot( data, cx - y, cy, rgba );
        }
        else if ( x == y )
        {
            Plot( data, cx + x, cy + y, rgba );
            Plot( data, cx - x, cy + y, rgba );
            Plot( data, cx + x, cy - y, rgba );
            Plot( data, cx - x, cy - y, rgba );
        }
        else if ( x < y )
        {
            Plot( data, cx + x, cy + y, rgba );
            Plot( data, cx - x, cy + y, rgba );
            Plot( data, cx + x, cy - y, rgba );
            Plot( data, cx - x, cy - y, rgba );
            Plot( data, cx + y, cy + x, rgba );
            Plot( data, cx - y, cy + x, rgba );
            Plot( data, cx + y, cy - x, rgba );
            Plot( data, cx - y, cy - x, rgba );
        }
    }

    // ========================================================================
    // ========================================================================

    private const string DllPath = "gdx2d";

    // ------------------------------------------

    [DllImport( DllPath, EntryPoint = "gdx2d_load", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr gdx2d_load( IntPtr nativeData, int len );

    [DllImport( DllPath, EntryPoint = "gdx2d_new", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr gdx2d_new( [In] [Out] long[] nativeData, int width, int height, int format );

    [DllImport( DllPath, EntryPoint = "gdx2d_clear", CallingConvention = CallingConvention.Cdecl )]
    private static extern void gdx2d_clear( uint color );
}

// ============================================================================
// ============================================================================
