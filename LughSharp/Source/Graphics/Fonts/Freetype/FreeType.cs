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

using LughSharp.Source.Graphics.Images;
using LughSharp.Source.IO;

using static FreeTypeSharp.FT;

namespace LughSharp.Source.Graphics.Fonts.Freetype;

/// <summary>
/// Object-oriented wrapper over the FreeType C API, modelled on LibGDX's <c>FreeType.java</c>.
/// <para>
/// LibGDX implements this layer as JNI glue in C. Here the same work (reading struct fields,
/// expanding macros, converting error codes to success flags) is done in C# on top of the raw
/// bindings supplied by the <c>FreeTypeSharp</c> package, which also ships the native libraries.
/// </para>
/// <para>
/// Values documented by FreeType as 26.6 fixed point (metrics, advances, kerning) are returned
/// unconverted, as in LibGDX; use <c>NumberUtils.ToInt</c> to convert them to pixels.
/// </para>
/// </summary>
[PublicAPI]
public unsafe class FreeType
{
    public const int FtPixelModeNone                = 0;
    public const int FtPixelModeMono                = 1;
    public const int FtPixelModeGray                = 2;
    public const int FtPixelModeGray2               = 3;
    public const int FtPixelModeGray4               = 4;
    public const int FtPixelModeLcd                 = 5;
    public const int FtPixelModeLcdV                = 6;
    public const int FtFaceFlagScalable             = 1 << 0;
    public const int FtFaceFlagFixedSizes           = 1 << 1;
    public const int FtFaceFlagFixedWidth           = 1 << 2;
    public const int FtFaceFlagSfnt                 = 1 << 3;
    public const int FtFaceFlagHorizontal           = 1 << 4;
    public const int FtFaceFlagVertical             = 1 << 5;
    public const int FtFaceFlagKerning              = 1 << 6;
    public const int FtFaceFlagFastGlyphs           = 1 << 7;
    public const int FtFaceFlagMultipleMasters      = 1 << 8;
    public const int FtFaceFlagGlyphNames           = 1 << 9;
    public const int FtFaceFlagExternalStream       = 1 << 10;
    public const int FtFaceFlagHinter               = 1 << 11;
    public const int FtFaceFlagCidKeyed             = 1 << 12;
    public const int FtFaceFlagTricky               = 1 << 13;
    public const int FtStyleFlagItalic              = 1 << 0;
    public const int FtStyleFlagBold                = 1 << 1;
    public const int FtLoadDefault                  = 0x0;
    public const int FtLoadNoScale                  = 0x1;
    public const int FtLoadNoHinting                = 0x2;
    public const int FtLoadRender                   = 0x4;
    public const int FtLoadNoBitmap                 = 0x8;
    public const int FtLoadVerticalLayout           = 0x10;
    public const int FtLoadForceAutohint            = 0x20;
    public const int FtLoadCropBitmap               = 0x40;
    public const int FtLoadPedantic                 = 0x80;
    public const int FtLoadIgnoreGlobalAdvanceWidth = 0x200;
    public const int FtLoadNoRecurse                = 0x400;
    public const int FtLoadIgnoreTransform          = 0x800;
    public const int FtLoadMonochrome               = 0x1000;
    public const int FtLoadLinearDesign             = 0x2000;
    public const int FtLoadNoAutohint               = 0x8000;
    public const int FtLoadTargetNormal             = 0x0;
    public const int FtLoadTargetLight              = 0x10000;
    public const int FtLoadTargetMono               = 0x20000;
    public const int FtLoadTargetLcd                = 0x30000;
    public const int FtLoadTargetLcdV               = 0x40000;
    public const int FtRenderModeNormal             = 0;
    public const int FtRenderModeLight              = 1;
    public const int FtRenderModeMono               = 2;
    public const int FtRenderModeLcd                = 3;
    public const int FtRenderModeLcdV               = 4;
    public const int FtRenderModeMax                = 5;
    public const int FtKerningDefault               = 0;
    public const int FtKerningUnfitted              = 1;
    public const int FtKerningUnscaled              = 2;
    public const int FtStrokerLinecapButt           = 0;
    public const int FtStrokerLinecapRound          = 1;
    public const int FtStrokerLinecapSquare         = 2;
    public const int FtStrokerLinejoinRound         = 0;
    public const int FtStrokerLinejoinBevel         = 1;
    public const int FtStrokerLinejoinMiterVariable = 2;
    public const int FtStrokerLinejoinMiter         = FtStrokerLinejoinMiterVariable;
    public const int FtStrokerLinejoinMiterFixed    = 3;

    // ========================================================================

    public static readonly int FtEncodingAdobeCustom   = Encode( 'A', 'D', 'B', 'C' );
    public static readonly int FtEncodingAdobeExpert   = Encode( 'A', 'D', 'B', 'E' );
    public static readonly int FtEncodingAdobeLatin1   = Encode( 'l', 'a', 't', '1' );
    public static readonly int FtEncodingAdobeStandard = Encode( 'A', 'D', 'O', 'B' );
    public static readonly int FtEncodingAppleRoman    = Encode( 'a', 'r', 'm', 'n' );
    public static readonly int FtEncodingBig5          = Encode( 'b', 'i', 'g', '5' );
    public static readonly int FtEncodingGb2312        = Encode( 'g', 'b', ' ', ' ' );
    public static readonly int FtEncodingJohab         = Encode( 'j', 'o', 'h', 'a' );
    public static readonly int FtEncodingMsSymbol      = Encode( 's', 'y', 'm', 'b' );
    public static readonly int FtEncodingOldLatin2     = Encode( 'l', 'a', 't', '2' );
    public static readonly int FtEncodingSjis          = Encode( 's', 'j', 'i', 's' );
    public static readonly int FtEncodingUnicode       = Encode( 'u', 'n', 'i', 'c' );
    public static readonly int FtEncodingWansung       = Encode( 'w', 'a', 'n', 's' );
    public static readonly int FtEncodingNone          = 0;

    // ========================================================================

    /// <summary>
    /// A record of the FreeType library address. Can be used for debug or any
    /// other purposes.
    /// </summary>
    public static IntPtr LibraryRecord { get; private set; }

    // ========================================================================

    // FreeType has no "last error" API; LibGDX's JNI glue keeps one, and so do we.
    [ThreadStatic] private static FT_Error _lastError;

    [ThreadStatic] private static Library? _library;

    /// <summary>
    /// Returns the error code of the most recent failed FreeType call on this thread.
    /// </summary>
    public static int GetLastErrorCode() => ( int )_lastError;

    /// <summary>
    /// Records <paramref name="error"/> and returns <c>true</c> if it indicates success.
    /// </summary>
    private static bool Check( FT_Error error )
    {
        if ( error == FT_Error.FT_Err_Ok )
        {
            return true;
        }

        _lastError = error;

        return false;
    }

    /// <summary>
    /// Initializes FreeType library.
    /// </summary>
    /// <returns>  </returns>
    /// <exception cref="LughRuntimeException"></exception>
    public static Library InitFreeType()
    {
        FT_LibraryRec_* library;

        if ( _library != null )
        {
            return _library;
        }

        if ( !Check( FT_Init_FreeType( &library ) ) || ( library == null ) )
        {
            throw new LughRuntimeException( $"Couldn't initialize FreeType "
                                          + $"library, FreeType error: {LastErrorText}" );
        }

        LibraryRecord = ( IntPtr )library;
        _library      = new Library( ( IntPtr )library );

        return _library;
    }

    private static string LastErrorText => $"{_lastError} ({( int )_lastError})";

    private static int Encode( char a, char b, char c, char d )
    {
        return ( a << 24 ) | ( b << 16 ) | ( c << 8 ) | d;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// 
    /// </summary>
    /// <param name="address"></param>
    [PublicAPI]
    public abstract class Pointer( IntPtr address )
    {
        public IntPtr Address { get; protected set; } = address;
    }

    // ========================================================================

    /// <summary>
    /// 
    /// </summary>
    [PublicAPI]
    public class Library : Pointer, IDisposable
    {
        // Maps face address → unmanaged buffer allocated with Marshal.AllocHGlobal.
        // FT_New_Memory_Face retains a reference to the buffer for the lifetime of the face.
        public Dictionary< IntPtr, IntPtr > FontData { get; } = new();

        // Faces still open. FT_Done_FreeType destroys these itself, so they must not be
        // released again afterwards.
        private readonly HashSet< Face > _faces = [ ];

        internal Library( IntPtr address ) : base( address )
        {
        }

        internal bool IsDisposed => Address == IntPtr.Zero;

        private FT_LibraryRec_* Rec => ( FT_LibraryRec_* )Address;

        public Face NewFace( FileInfo fontFile, int faceIndex )
        {
            byte[]? data = null;

            try
            {
                data = File.ReadAllBytes( fontFile.FullName );
            }
            catch ( IOException )
            {
                // Fall through to stream-based fallback.
            }

            if ( ( data == null ) || ( data.Length == 0 ) )
            {
                using FileStream input = fontFile.OpenRead();

                try
                {
                    var fileSize = ( int )fontFile.Length;

                    if ( fileSize == 0 )
                    {
                        data = StreamUtils.CopyStreamToByteArray( input, 1024 * 16 );
                    }
                    else
                    {
                        data = new byte[ fileSize ];
                        StreamUtils.CopyStream( input, data );
                    }
                }
                catch ( IOException ex )
                {
                    throw new LughRuntimeException( ex );
                }
            }

            return NewMemoryFace( data, faceIndex );
        }

        public Face NewMemoryFace( byte[] buffer, int faceIndex )
        {
            IntPtr unmanagedBuffer = Marshal.AllocHGlobal( buffer.Length );
            Marshal.Copy( buffer, 0, unmanagedBuffer, buffer.Length );

            FT_FaceRec_* face;

            if ( !Check( FT_New_Memory_Face( Rec, ( byte* )unmanagedBuffer, buffer.Length, faceIndex, &face ) )
              || ( face == null ) )
            {
                Marshal.FreeHGlobal( unmanagedBuffer );

                throw new LughRuntimeException( $"Couldn't load font, FreeType error: {LastErrorText}" );
            }

            FontData[ ( IntPtr )face ] = unmanagedBuffer;

            var result = new Face( ( IntPtr )face, this );
            _faces.Add( result );

            return result;
        }

        public Stroker CreateStroker()
        {
            FT_StrokerRec_* stroker;

            if ( !Check( FT_Stroker_New( Rec, &stroker ) ) || ( stroker == null ) )
            {
                throw new LughRuntimeException( $"Couldn't create FreeType stroker, FreeType error: {LastErrorText}" );
            }

            return new Stroker( ( IntPtr )stroker, this );
        }

        /// <summary>Called by <see cref="Face"/> when it has released itself.</summary>
        internal void OnFaceDisposed( Face face, IntPtr faceAddress )
        {
            _faces.Remove( face );

            if ( FontData.Remove( faceAddress, out IntPtr bufferPtr ) && ( bufferPtr != IntPtr.Zero ) )
            {
                Marshal.FreeHGlobal( bufferPtr );
            }
        }

        ~Library()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
            if ( IsDisposed ) return;

            // FT_Done_FreeType destroys every face, glyph and stroker created from this library.
            foreach ( Face face in _faces )
            {
                face.Detach();
            }

            _faces.Clear();

            FT_Done_FreeType( Rec );
            Address = IntPtr.Zero;

            foreach ( IntPtr bufferPtr in FontData.Values )
            {
                if ( bufferPtr != IntPtr.Zero )
                {
                    Marshal.FreeHGlobal( bufferPtr );
                }
            }

            FontData.Clear();
        }
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class Face : Pointer, IDisposable
    {
        internal Library Library { get; }

        // ====================================================================

        internal Face( IntPtr address, Library library ) : base( address )
        {
            Library = library;
        }

        private FT_FaceRec_* Rec => ( FT_FaceRec_* )Address;

        public int GetFaceFlags() => ( int )Rec->face_flags;

        public int GetStyleFlags() => ( int )Rec->style_flags;

        public int GetNumGlyphs() => ( int )Rec->num_glyphs;

        public int GetAscender() => Rec->ascender;

        public int GetDescender() => Rec->descender;

        public int GetHeight() => Rec->height;

        public int GetMaxAdvanceWidth() => Rec->max_advance_width;

        public int GetMaxAdvanceHeight() => Rec->max_advance_height;

        public int GetUnderlinePosition() => Rec->underline_position;

        public int GetUnderlineThickness() => Rec->underline_thickness;

        /// <summary>Equivalent of the <c>FT_HAS_KERNING</c> macro.</summary>
        public bool HasKerning() => ( GetFaceFlags() & FtFaceFlagKerning ) != 0;

        /// <summary>Returns the glyph index of <paramref name="charCode"/>, or 0 if the face has no glyph for it.</summary>
        public int GetCharIndex( int charCode ) => ( int )FT_Get_Char_Index( Rec, ( nuint )( uint )charCode );

        public bool SelectSize( int strikeIndex ) => Check( FT_Select_Size( Rec, strikeIndex ) );

        public bool SetCharSize( int charWidth, int charHeight, int horzResolution, int vertResolution )
        {
            return Check( FT_Set_Char_Size( Rec, charWidth, charHeight, ( uint )horzResolution,
                                            ( uint )vertResolution ) );
        }

        public bool SetPixelSizes( int pixelWidth, int pixelHeight )
        {
            return Check( FT_Set_Pixel_Sizes( Rec, ( uint )pixelWidth, ( uint )pixelHeight ) );
        }

        public bool LoadGlyph( int glyphIndex, int loadFlags )
        {
            return Check( FT_Load_Glyph( Rec, ( uint )glyphIndex, ( FT_LOAD )loadFlags ) );
        }

        public bool LoadChar( int charCode, int loadFlags )
        {
            return Check( FT_Load_Char( Rec, ( nuint )( uint )charCode, ( FT_LOAD )loadFlags ) );
        }

        /// <summary>Returns the face's glyph slot, which holds the most recently loaded glyph.</summary>
        public GlyphSlot GetGlyph() => new( ( IntPtr )Rec->glyph, Library );

        public Size GetSize() => new( ( IntPtr )Rec->size );

        /// <summary>
        /// Returns the horizontal kerning between two glyph indices (26.6 fixed point
        /// unless <see cref="FtKerningUnscaled"/> is used), or 0 if there is none.
        /// </summary>
        public int GetKerning( int leftGlyph, int rightGlyph, int kernMode )
        {
            FT_Vector_ kerning;

            if ( !Check( FT_Get_Kerning( Rec, ( uint )leftGlyph, ( uint )rightGlyph,
                                         ( FT_Kerning_Mode_ )kernMode, &kerning ) ) )
            {
                return 0;
            }

            return ( int )kerning.x;
        }

        /// <summary>
        /// Marks this face as already destroyed, because its <see cref="Library"/> is being disposed.
        /// </summary>
        internal void Detach()
        {
            Address = IntPtr.Zero;
            GC.SuppressFinalize( this );
        }

        ~Face()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
            if ( Address == IntPtr.Zero ) return;

            IntPtr address = Address;
            Address = IntPtr.Zero;

            // If the library has gone, FT_Done_FreeType has already destroyed this face.
            if ( Library.IsDisposed ) return;

            FT_Done_Face( ( FT_FaceRec_* )address );
            Library.OnFaceDisposed( this, address );
        }
    }

    // ========================================================================

    [PublicAPI]
    public class Size : Pointer
    {
        internal Size( IntPtr address ) : base( address )
        {
        }

        public SizeMetrics GetMetrics() => new( ( IntPtr )( &( ( FT_SizeRec_* )Address )->metrics ) );
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class SizeMetrics : Pointer
    {
        internal SizeMetrics( IntPtr address ) : base( address )
        {
        }

        private FT_Size_Metrics_* Rec => ( FT_Size_Metrics_* )Address;

        public int GetXppem() => Rec->x_ppem;

        public int GetYppem() => Rec->y_ppem;

        public int GetXScale() => ( int )Rec->x_scale;

        public int GetYScale() => ( int )Rec->y_scale;

        public int GetAscender() => ( int )Rec->ascender;

        public int GetDescender() => ( int )Rec->descender;

        public int GetHeight() => ( int )Rec->height;

        public int GetMaxAdvance() => ( int )Rec->max_advance;
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class GlyphSlot : Pointer
    {
        private readonly Library _library;

        internal GlyphSlot( IntPtr address, Library library ) : base( address )
        {
            _library = library;
        }

        private FT_GlyphSlotRec_* Rec => ( FT_GlyphSlotRec_* )Address;

        public GlyphMetrics GetMetrics() => new( ( IntPtr )( &Rec->metrics ) );

        public int GetLinearHoriAdvance() => ( int )Rec->linearHoriAdvance;

        public int GetLinearVertAdvance() => ( int )Rec->linearVertAdvance;

        public int GetAdvanceX() => ( int )Rec->advance.x;

        public int GetAdvanceY() => ( int )Rec->advance.y;

        public int GetFormat() => ( int )Rec->format;

        public Bitmap GetBitmap() => new( ( IntPtr )( &Rec->bitmap ) );

        public int GetBitmapLeft() => Rec->bitmap_left;

        public int GetBitmapTop() => Rec->bitmap_top;

        public bool RenderGlyph( int renderMode ) => Check( FT_Render_Glyph( Rec, ( FT_Render_Mode_ )renderMode ) );

        /// <summary>Copies the slot's current glyph into a standalone <see cref="Glyph"/>, which must be disposed.</summary>
        public Glyph GetGlyph()
        {
            FT_GlyphRec_* glyph;

            if ( !Check( FT_Get_Glyph( Rec, &glyph ) ) || ( glyph == null ) )
            {
                throw new LughRuntimeException( $"Couldn't get glyph, FreeType error: {LastErrorText}" );
            }

            return new Glyph( ( IntPtr )glyph, _library );
        }
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class Glyph : Pointer, IDisposable
    {
        private readonly Library _library;
        private          bool    _rendered;

        internal Glyph( IntPtr address, Library library ) : base( address )
        {
            _library = library;
        }

        /// <summary>Replaces this glyph's outline with its stroked border.</summary>
        public void StrokeBorder( Stroker? stroker, bool inside )
        {
            Guard.Against.Null( stroker );

            var glyph = ( FT_GlyphRec_* )Address;

            // On failure FreeType leaves the original glyph in place.
            if ( !Check( FT_Glyph_StrokeBorder( &glyph, ( FT_StrokerRec_* )stroker.Address,
                                                inside ? ( byte )1 : ( byte )0, 1 ) ) )
            {
                throw new LughRuntimeException( $"Couldn't stroke glyph, FreeType error: {LastErrorText}" );
            }

            Address = ( IntPtr )glyph;
        }

        /// <summary>Converts this glyph to a bitmap glyph, replacing the outline.</summary>
        public void ToBitmap( int renderMode )
        {
            var glyph = ( FT_GlyphRec_* )Address;

            if ( !Check( FT_Glyph_To_Bitmap( &glyph, ( FT_Render_Mode_ )renderMode, null, 1 ) ) )
            {
                throw new LughRuntimeException( $"Couldn't render glyph, FreeType error: {LastErrorText}" );
            }

            Address   = ( IntPtr )glyph;
            _rendered = true;
        }

        private BitmapGlyphRec* RenderedRec
        {
            get
            {
                if ( !_rendered ) throw new LughRuntimeException( "Glyph is not yet rendered" );

                return ( BitmapGlyphRec* )Address;
            }
        }

        public Bitmap GetBitmap() => new( ( IntPtr )( &RenderedRec->bitmap ) );

        public int GetLeft() => RenderedRec->left;

        public int GetTop() => RenderedRec->top;

        ~Glyph()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
            if ( Address == IntPtr.Zero ) return;

            // Glyph memory belongs to the library; if it has gone, so has the glyph.
            if ( !_library.IsDisposed )
            {
                FT_Done_Glyph( ( FT_GlyphRec_* )Address );
            }

            Address = IntPtr.Zero;
        }

        /// <summary>
        /// <c>FT_BitmapGlyphRec</c>, which FreeTypeSharp does not expose. A rendered glyph
        /// (after <c>FT_Glyph_To_Bitmap</c>) has this layout.
        /// </summary>
        [StructLayout( LayoutKind.Sequential )]
        private struct BitmapGlyphRec
        {
            public FT_GlyphRec_ root;
            public int          left;
            public int          top;
            public FT_Bitmap_   bitmap;
        }
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class Bitmap : Pointer
    {
        internal Bitmap( IntPtr address ) : base( address )
        {
        }

        private FT_Bitmap_* Rec => ( FT_Bitmap_* )Address;

        public int GetRows() => ( int )Rec->rows;

        public int GetWidth() => ( int )Rec->width;

        public int GetPitch() => Rec->pitch;

        public int GetNumGray() => Rec->num_grays;

        public int GetPixelMode() => ( int )Rec->pixel_mode;

        public byte[] GetBuffer()
        {
            int rows  = GetRows();
            int pitch = Math.Abs( GetPitch() );

            if ( rows == 0 ) return new byte[ 1 ];

            var nativeBufferPtr = ( IntPtr )Rec->buffer;

            if ( nativeBufferPtr == IntPtr.Zero ) return new byte[ 1 ];

            var managedBuffer = new byte[ rows * pitch ];
            Marshal.Copy( nativeBufferPtr, managedBuffer, 0, managedBuffer.Length );

            return managedBuffer;
        }

        /// <summary>
        /// Converts this bitmap to a <see cref="Pixmap"/>, tinted with <paramref name="color"/>
        /// and with <paramref name="gamma"/> applied to the coverage values.
        /// </summary>
        /// <param name="format">
        /// The <see cref="LughFormat"/> of the returned pixmap. <see cref="LughFormat.RGBA8888"/> is
        /// always supported; <see cref="LughFormat.Alpha"/> is supported for untinted grayscale
        /// bitmaps. Any other format is produced by converting from RGBA8888.
        /// </param>
        /// <param name="color"> Tint colour. Its alpha scales the glyph's coverage. </param>
        /// <param name="gamma"> Gamma applied to coverage values; 1 leaves them unchanged. </param>
        public Pixmap GetPixmap( int format, Color color, float gamma )
        {
            int    width     = GetWidth();
            int    rows      = GetRows();
            byte[] src       = GetBuffer();
            int    pixelMode = GetPixelMode();
            int    rowBytes  = Math.Abs( GetPitch() );

            // Fast path: an untinted grayscale bitmap is already an Alpha pixmap.
            if ( ( format == LughFormat.Alpha )
              && ( color == Color.White )
              && ( pixelMode == FtPixelModeGray )
              && ( Math.Abs( gamma - 1f ) < NumberUtils.FloatTolerance ) )
            {
                var    alphaPixmap = new Pixmap( width, rows, LughFormat.Alpha );
                byte[] dst         = alphaPixmap.PixelData;

                for ( var y = 0; y < rows; y++ )
                {
                    Array.Copy( src, y * rowBytes, dst, y * width, width );
                }

                return alphaPixmap;
            }

            var    pixmap = new Pixmap( width, rows, LughFormat.RGBA8888 );
            byte[] pixels = pixmap.PixelData;

            // OpenGL RGBA / GL_UNSIGNED_BYTE expects bytes in R, G, B, A order.
            var r = ( byte )( color.R * 255 );
            var g = ( byte )( color.G * 255 );
            var b = ( byte )( color.B * 255 );
            var a = ( byte )( color.A * 255 );

            // Coverage (0-255) → output alpha, with tint alpha and gamma applied.
            var alphaTable = new byte[ 256 ];

            for ( var coverage = 0; coverage < 256; coverage++ )
            {
                alphaTable[ coverage ] = coverage switch
                                         {
                                             0     => 0,
                                             255   => a,
                                             var _ => ( byte )( a * MathF.Pow( coverage / 255f, gamma ) ),
                                         };
            }

            for ( var y = 0; y < rows; y++ )
            {
                int srcRow = y * rowBytes;
                int dstRow = y * width * 4;

                for ( var x = 0; x < width; x++ )
                {
                    int coverage = pixelMode == FtPixelModeMono
                                       ? ( ( src[ srcRow + ( x >> 3 ) ] >> ( 7 - ( x & 7 ) ) ) & 1 ) * 255
                                       : src[ srcRow + x ];

                    int p = dstRow + ( x * 4 );

                    // Transparent pixels keep the tint colour so that filtering at glyph
                    // edges doesn't bleed black into the glyph.
                    pixels[ p ]     = r;
                    pixels[ p + 1 ] = g;
                    pixels[ p + 2 ] = b;
                    pixels[ p + 3 ] = alphaTable[ coverage ];
                }
            }

            if ( format == pixmap.GetColorFormat() ) return pixmap;

            var converted = new Pixmap( pixmap.Width, pixmap.Height, format );
            converted.Blending = Pixmap.BlendType.None;
            converted.DrawPixmap( pixmap, 0, 0 );
            converted.Blending = Pixmap.BlendType.SourceOver;
            pixmap.Dispose();

            return converted;
        }
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class GlyphMetrics : Pointer
    {
        internal GlyphMetrics( IntPtr address ) : base( address )
        {
        }

        private FT_Glyph_Metrics_* Rec => ( FT_Glyph_Metrics_* )Address;

        public int GetWidth() => ( int )Rec->width;

        public int GetHeight() => ( int )Rec->height;

        public int GetHoriBearingX() => ( int )Rec->horiBearingX;

        public int GetHoriBearingY() => ( int )Rec->horiBearingY;

        public int GetHoriAdvance() => ( int )Rec->horiAdvance;

        public int GetVertBearingX() => ( int )Rec->vertBearingX;

        public int GetVertBearingY() => ( int )Rec->vertBearingY;

        public int GetVertAdvance() => ( int )Rec->vertAdvance;
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class Stroker : Pointer, IDisposable
    {
        private readonly Library _library;

        internal Stroker( IntPtr address, Library library ) : base( address )
        {
            _library = library;
        }

        /// <summary>
        /// Sets the stroker parameters.
        /// </summary>
        /// <param name="radius">Border radius, 26.6 fixed point.</param>
        /// <param name="lineCap">One of the <c>FtStrokerLinecap*</c> constants.</param>
        /// <param name="lineJoin">One of the <c>FtStrokerLinejoin*</c> constants.</param>
        /// <param name="miterLimit">Miter limit, 16.16 fixed point.</param>
        public void Set( int radius, int lineCap, int lineJoin, int miterLimit )
        {
            FT_Stroker_Set( ( FT_StrokerRec_* )Address,
                            radius,
                            ( FT_Stroker_LineCap_ )lineCap,
                            ( FT_Stroker_LineJoin_ )lineJoin,
                            miterLimit );
        }

        ~Stroker()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
            if ( Address == IntPtr.Zero ) return;

            // Stroker memory belongs to the library; if it has gone, so has the stroker.
            if ( !_library.IsDisposed )
            {
                FT_Stroker_Done( ( FT_StrokerRec_* )Address );
            }

            Address = IntPtr.Zero;
        }
    }
}

// ============================================================================
// ============================================================================
