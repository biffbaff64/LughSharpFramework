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
using LughSharp.Source.Graphics.OpenGL.Enums;

namespace LughSharp.Source.Graphics.Fonts.Freetype;

[PublicAPI]
public class FreeTypeFontGenerator : IDisposable
{
    /// <summary>
    /// Font smoothing algorithm.
    /// </summary>
    [PublicAPI]
    public enum Hinting
    {
        /// <summary>
        /// Disable hinting. Generated glyphs will look blurry.
        /// </summary>
        None,

        /// <summary>
        /// Light hinting with fuzzy edges, but close to the original shape
        /// </summary>
        Slight,

        /// <summary>
        /// Average hinting
        /// </summary>
        Medium,

        /// <summary>
        /// Strong hinting with crisp edges at the expense of shape fidelity
        /// </summary>
        Full,

        /// <summary>
        /// Light hinting with fuzzy edges, but close to the original shape. Uses the FreeType auto-hinter.
        /// </summary>
        AutoSlight,

        /// <summary>
        /// Average hinting. Uses the FreeType auto-hinter.
        /// </summary>
        AutoMedium,

        /// <summary>
        /// Strong hinting with crisp edges at the expense of shape fidelity.
        /// Uses the FreeType auto-hinter.
        /// </summary>
        AutoFull
    }

    // A hint to scale the texture as needed, without capping it at any maximum size
    public const int NoMaximum = -1;

    /// <summary>Null character (often used as a terminator).</summary>
    public static readonly string NullChar = "\0";

    /// <summary>Standard alphanumeric characters (A-Z, a-z, 0-9).</summary>
    public static readonly string AlphanumericChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";

    /// <summary>Common punctuation and symbol characters.</summary>
    public static readonly string CommonPunctuationSymbols = "\"`?'.,;:()[]{}\\<>|/@\\^$€-%+=#_&~*";

    /// <summary>Delete character (DEL), often used in control sequences.</summary>
    public static readonly string DeleteChar = "\u007F";

    /// <summary>
    /// C1 Control Characters (Unicode range U+0080 to U+009F).
    /// These are control codes, often not visible and have specific control functions.
    /// </summary>
    public static readonly string C1ControlChars =
        "\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087\u0088\u0089" +
        "\u008A\u008B\u008C\u008D\u008E\u008F\u0090\u0091\u0092\u0093" +
        "\u0094\u0095\u0096\u0097\u0098\u0099\u009A\u009B\u009C\u009D" +
        "\u009E\u009F";

    /// <summary>
    /// Latin-1 Supplement (Unicode range U+00A0 to U+00FF).
    /// This includes extended punctuation, symbols, and accented Latin characters.
    /// </summary>
    public static readonly string Latin1SupplementChars =
        "\u00A0\u00A1\u00A2\u00A3\u00A4\u00A5\u00A6\u00A7\u00A8\u00A9" +
        "\u00AA\u00AB\u00AC\u00AD\u00AE\u00AF\u00B0\u00B1\u00B2\u00B3" +
        "\u00B4\u00B5\u00B6\u00B7\u00B8\u00B9\u00BA\u00BB\u00BC\u00BD" +
        "\u00BE\u00BF\u00C0\u00C1\u00C2\u00C3\u00C4\u00C5\u00C6\u00C7" +
        "\u00C8\u00C9\u00CA\u00CB\u00CC\u00CD\u00CE\u00CF\u00D0\u00D1" +
        "\u00D2\u00D3\u00D4\u00D5\u00D6\u00D7\u00D8\u00D9\u00DA\u00DB" +
        "\u00DC\u00DD\u00DE\u00DF\u00E0\u00E1\u00E2\u00E3\u00E4\u00E5" +
        "\u00E6\u00E7\u00E8\u00E9\u00EA\u00EB\u00EC\u00ED\u00EE\u00EF" +
        "\u00F0\u00F1\u00F2\u00F3\u00F4\u00F5\u00F6\u00F7\u00F8\u00F9" +
        "\u00FA\u00FB\u00FC\u00FD\u00FE\u00FF";

    /// <summary>
    /// Combines all default character sets into a single string.
    /// This string contains a wide range of characters, including alphanumeric,
    /// punctuation, symbols, control codes, and extended Latin characters.
    /// </summary>
    /// <remarks> Refer to DefaultCharacters.txt in this folder for further informaton. </remarks>
    public static readonly string DefaultChars =
        NullChar +
        AlphanumericChars +
        CommonPunctuationSymbols +
        DeleteChar +
        C1ControlChars +
        Latin1SupplementChars;

    // The maximum texture size allowed by generateData, when storing in a texture atlas.
    // Multiple texture pages will be created if necessary.
    // Default is 1024.
    private static int _maxTextureSize = 1024;

    private FreeType.Face    _face;
    private FreeType.Library _library;
    private bool             _bitmapped;
    private string           _name;
    private int              _pixelHeight;
    private int              _pixelWidth;

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Creates a new generator from the given font file. If the file length could not be
    /// determined (it was 0), an extra copy of the font bytes is performed.
    /// </summary>
    /// <exception cref="LughRuntimeException"> Thrown if loading failed. </exception>
    public FreeTypeFontGenerator( FileInfo fontFile, int faceIndex = 0 )
    {
        TraceLog.Checkpoint();
        _name = Path.GetFileNameWithoutExtension( fontFile.Name );
        TraceLog.Debug( $"fontFile Name: {fontFile.FullName}" );
        _library = FreeType.InitFreeType();
        TraceLog.Checkpoint();
        _face = _library.NewFace( fontFile, faceIndex );
        TraceLog.Checkpoint();

        if ( CheckForBitmapFont() )
        {
            return;
        }

        TraceLog.Checkpoint();

        SetPixelSizes( 0, 15 );

        TraceLog.Checkpoint();
    }

    /// <summary>
    /// </summary>
    /// <param name="parameter"></param>
    /// <returns></returns>
    public BitmapFont GenerateFont( FreeTypeFontParameter parameter )
    {
        return GenerateFont( parameter, new FreeTypeBitmapFontData() );
    }

    /// <summary>
    /// Generates a new <see cref="BitmapFont"/>. The size is expressed in pixels. Throws
    /// a RuntimeException if the font could not be generated. Using big sizes might
    /// cause such an exception.
    /// </summary>
    /// <param name="parameter"> configures how the font is generated </param>
    /// <param name="data"></param>
    public BitmapFont GenerateFont( FreeTypeFontParameter parameter, FreeTypeBitmapFontData data )
    {
        bool updateTextureRegions = ( data.Regions == null ) && ( parameter.Packer != null );

        if ( updateTextureRegions )
        {
            data.Regions = [ ];
        }

        GenerateData( parameter, data );

        if ( updateTextureRegions )
        {
            parameter.Packer?.UpdateTextureRegions( data.Regions!,
                                                    parameter.MinFilter,
                                                    parameter.MagFilter,
                                                    parameter.GenMipMaps );
        }

        if ( data.Regions?.Count == 0 )
        {
            throw new LughRuntimeException( "Unable to create a font with no texture regions." );
        }

        BitmapFont font = NewBitmapFont( data, data.Regions!, true );
        font.OwnsTexture = parameter.Packer == null;

        return font;
    }

    /// <summary>
    /// Called by generateFont to create a new <see cref="BitmapFont"/> instance. This allows
    /// injecting a customized <see cref="BitmapFont"/>, eg for a RTL font.
    /// </summary>
    protected static BitmapFont NewBitmapFont( BitmapFontData data, List< TextureRegion > pageRegions,
                                               bool integer )
    {
        return new BitmapFont( data, pageRegions, integer );
    }

    /// <summary>
    /// Uses ascender and descender of font to calculate real height that makes all glyphs to
    /// fit in given pixel size.
    /// </summary>
    public int ScaleForPixelHeight( int height )
    {
        SetPixelSizes( 0, height );

        FreeType.SizeMetrics fontMetrics = _face.GetSize().GetMetrics();
        int                  ascent      = NumberUtils.ToInt( fontMetrics.GetAscender() );
        int                  descent     = NumberUtils.ToInt( fontMetrics.GetDescender() );

        return height * height / ( ascent - descent );
    }

    /// <summary>
    /// Uses max advance, ascender and descender of font to calculate real height that makes
    /// any n glyphs to fit in given pixel width.
    /// </summary>
    /// <param name="width"> the max width to fit (in pixels) </param>
    /// <param name="numChars"> max number of characters that to fill width </param>
    public int ScaleForPixelWidth( int width, int numChars )
    {
        FreeType.SizeMetrics fontMetrics    = _face.GetSize().GetMetrics();
        int                  advance        = NumberUtils.ToInt( fontMetrics.GetMaxAdvance() );
        int                  ascent         = NumberUtils.ToInt( fontMetrics.GetAscender() );
        int                  descent        = NumberUtils.ToInt( fontMetrics.GetDescender() );
        int                  unscaledHeight = ascent - descent;
        int                  height         = unscaledHeight * width / ( advance * numChars );

        SetPixelSizes( 0, height );

        return height;
    }

    /// <summary>
    /// Uses max advance, ascender and descender of font to calculate real height that
    /// makes any n glyphs to fit in given pixel width and height.
    /// </summary>
    /// <param name="width"> the max width to fit (in pixels) </param>
    /// <param name="height"> the max height to fit (in pixels) </param>
    /// <param name="numChars"> max number of characters that to fill width </param>
    public int ScaleToFitSquare( int width, int height, int numChars )
    {
        return Math.Min( ScaleForPixelHeight( height ), ScaleForPixelWidth( width, numChars ) );
    }

    /// <summary>
    /// Returns null if glyph was not found in the font. If there is nothing to render, for example
    /// with various space characters, then <see cref="GlyphAndBitmap.Bitmap"/> will be null.
    /// </summary>
    public GlyphAndBitmap? GenerateGlyphAndBitmap( int c, int size, bool flip )
    {
        SetPixelSizes( 0, size );

        FreeType.SizeMetrics fontMetrics = _face.GetSize().GetMetrics();
        int                  baseline    = NumberUtils.ToInt( fontMetrics.GetAscender() );

        // Check if character exists in this font.
        // 0 means 'undefined character code'
        if ( _face.GetCharIndex( c ) == 0 )
        {
            return null;
        }

        // Try to load character
        if ( !LoadChar( c ) )
        {
            throw new LughRuntimeException( "Unable to load character!" );
        }

        FreeType.GlyphSlot slot = _face.GetGlyph();

        // Try to render to bitmap
        FreeType.Bitmap? bitmap;

        if ( _bitmapped )
        {
            bitmap = slot.GetBitmap();
        }
        else if ( !slot.RenderGlyph( FreeType.FtRenderModeNormal ) )
        {
            bitmap = null;
        }
        else
        {
            bitmap = slot.GetBitmap();
        }

        FreeType.GlyphMetrics metrics = slot.GetMetrics();
        var                   glyph   = new Glyph();

        if ( bitmap != null )
        {
            glyph.Width  = bitmap.GetWidth();
            glyph.Height = bitmap.GetRows();
        }
        else
        {
            glyph.Width  = 0;
            glyph.Height = 0;
        }

        glyph.Xoffset  = slot.GetBitmapLeft();
        glyph.Yoffset  = flip ? -slot.GetBitmapTop() + baseline : -( glyph.Height - slot.GetBitmapTop() ) - baseline;
        glyph.Xadvance = NumberUtils.ToInt( metrics.GetHoriAdvance() );
        glyph.SrcX     = 0;
        glyph.SrcY     = 0;
        glyph.ID       = c;

        var result = new GlyphAndBitmap
        {
            Glyph  = glyph,
            Bitmap = bitmap
        };

        return result;
    }

    /// <summary>
    /// Generates a new <see cref="BitmapFontData"/> instance, expert usage only.
    /// Throws a <see cref="LughRuntimeException"/> if something went wrong.
    /// </summary>
    /// <param name="size"> the size in pixels. </param>
    public FreeTypeBitmapFontData GenerateData( int size )
    {
        var parameter = new FreeTypeFontParameter
        {
            Size = size
        };

        return GenerateData( parameter );
    }

    public FreeTypeBitmapFontData GenerateData( FreeTypeFontParameter parameter )
    {
        return GenerateData( parameter, new FreeTypeBitmapFontData() );
    }

    /// <summary>
    /// Generates a new <see cref="BitmapFontData"/> instance, expert usage
    /// only.Throws a RuntimeException if something went wrong.
    /// </summary>
    /// <param name="parameter"> configures how the font is generated </param>
    /// <param name="data"></param>
    public FreeTypeBitmapFontData GenerateData( FreeTypeFontParameter parameter, FreeTypeBitmapFontData data )
    {
        data.Name = _name + "-" + parameter.Size;

        char[] characters       = parameter.Characters.ToCharArray();
        int    charactersLength = characters.Length;
        bool   incremental      = parameter.Incremental;
        int    flags            = GetLoadingFlags( parameter );

        SetPixelSizes( 0, parameter.Size );

        // set general font data
        FreeType.SizeMetrics fontMetrics = _face.GetSize().GetMetrics();
        data.Flipped    = parameter.Flip;
        data.Ascent     = NumberUtils.ToInt( fontMetrics.GetAscender() );
        data.Descent    = NumberUtils.ToInt( fontMetrics.GetDescender() );
        data.LineHeight = NumberUtils.ToInt( fontMetrics.GetHeight() );
        float baseLine = data.Ascent;

        // if bitmapped
        if ( _bitmapped && ( data.LineHeight == 0 ) )
        {
            for ( var c = 32; c < ( 32 + _face.GetNumGlyphs() ); c++ )
            {
                if ( LoadChar( c, flags ) )
                {
                    int lh = NumberUtils.ToInt( _face.GetGlyph().GetMetrics().GetHeight() );
                    data.LineHeight = lh > data.LineHeight ? lh : data.LineHeight;
                }
            }
        }

        data.LineHeight += parameter.SpaceY;

        // determine space width
        if ( LoadChar( ' ', flags ) || LoadChar( 'l', flags ) )
        {
            data.SpaceXadvance = NumberUtils.ToInt( _face.GetGlyph().GetMetrics().GetHoriAdvance() );
        }
        else
        {
            data.SpaceXadvance = _face.GetMaxAdvanceWidth(); // Possibly very wrong.
        }

        // determine x-height
        foreach ( char xChar in data.XChars )
        {
            if ( !LoadChar( xChar, flags ) )
            {
                continue;
            }

            data.XHeight = NumberUtils.ToInt( _face.GetGlyph().GetMetrics().GetHeight() );

            break;
        }

        if ( data.XHeight == 0 )
        {
            throw new LughRuntimeException( "No x-height character found in font" );
        }

        // determine cap height
        foreach ( char capChar in data.CapChars )
        {
            if ( !LoadChar( capChar, flags ) )
            {
                continue;
            }

            data.CapHeight = NumberUtils.ToInt( _face.GetGlyph().GetMetrics().GetHeight() ) +
                             Math.Abs( parameter.ShadowOffsetY );

            break;
        }

        if ( !_bitmapped && ( Math.Abs( data.CapHeight - 1.0f ) < NumberUtils.FloatTolerance ) )
        {
            throw new LughRuntimeException( "No cap character found in font" );
        }

        data.Ascent -= data.CapHeight;
        data.Down   =  -data.LineHeight;

        if ( parameter.Flip )
        {
            data.Ascent = -data.Ascent;
            data.Down   = -data.Down;
        }

        var           ownsAtlas = false;
        PixmapPacker? packer    = parameter.Packer;

        if ( packer == null )
        {
            // Create a packer.
            int                        size;
            PixmapPacker.IPackStrategy packStrategy;

            if ( incremental )
            {
                size         = _maxTextureSize;
                packStrategy = new PixmapPacker.GuillotineStrategy();
            }
            else
            {
                var maxGlyphHeight = ( int )Math.Ceiling( data.LineHeight );
                size =
                    MathUtils.NextPowerOfTwo( ( int )Math.Sqrt( maxGlyphHeight * maxGlyphHeight * charactersLength ) );

                if ( _maxTextureSize > 0 )
                {
                    size = Math.Min( size, _maxTextureSize );
                }

                packStrategy = new PixmapPacker.SkylineStrategy();
            }

            ownsAtlas = true;
            packer    = new PixmapPacker( size, size, LughFormat.RGBA8888, 1, false, packStrategy );

            // Copy: Color is a mutable class, and the parameter colours default to shared statics
            // (Color.White / Color.Black). Setting A on the original would make them transparent
            // everywhere - including the glyphs generated below.
            packer.TransparentColor   = new Color( parameter.BorderWidth > 0 ? parameter.BorderColor : parameter.Color );
            packer.TransparentColor.A = 0;
        }

        if ( incremental )
        {
            data.GlyphsList = new List< Glyph >( charactersLength + 32 );
        }

        FreeType.Stroker? stroker = null;

        if ( parameter.BorderWidth > 0 )
        {
            stroker = _library.CreateStroker();
            stroker.Set( ( int )( parameter.BorderWidth * 64f ),
                         parameter.BorderStraight
                             ? FreeType.FtStrokerLinecapButt
                             : FreeType.FtStrokerLinecapRound,
                         parameter.BorderStraight
                             ? FreeType.FtStrokerLinejoinMiterFixed
                             : FreeType.FtStrokerLinejoinRound,
                         0 );
        }

        // Create glyphs largest height first for best packing.
        var heights = new int[ charactersLength ];

        for ( var i = 0; i < charactersLength; i++ )
        {
            char c = characters[ i ];

            int height = LoadChar( c, flags ) ? NumberUtils.ToInt( _face.GetGlyph().GetMetrics().GetHeight() ) : 0;
            heights[ i ] = height;

            if ( c == '\0' )
            {
                Glyph? missingGlyph = CreateGlyph( '\0', data, parameter, stroker, baseLine, packer );

                if ( ( missingGlyph != null ) && ( missingGlyph.Width != 0 ) && ( missingGlyph.Height != 0 ) )
                {
                    data.SetGlyph( '\0', missingGlyph );
                    data.MissingGlyph = missingGlyph;

                    if ( incremental )
                    {
                        data.GlyphsList.Add( missingGlyph );
                    }
                }
            }
        }

        int heightsCount = heights.Length;

        while ( heightsCount > 0 )
        {
            int best = 0, maXHeight = heights[ 0 ];

            for ( var i = 1; i < heightsCount; i++ )
            {
                int height = heights[ i ];

                if ( height > maXHeight )
                {
                    maXHeight = height;
                    best      = i;
                }
            }

            char c = characters[ best ];

            if ( data.GetGlyph( c ) == null )
            {
                Glyph? glyph = CreateGlyph( c, data, parameter, stroker, baseLine, packer );

                if ( glyph != null )
                {
                    data.SetGlyph( c, glyph );

                    if ( incremental )
                    {
                        data.GlyphsList.Add( glyph );
                    }
                }
            }

            heightsCount--;
            heights[ best ] = heights[ heightsCount ];

            ( characters[ best ], characters[ heightsCount ] ) = ( characters[ heightsCount ], characters[ best ] );
        }

        if ( ( stroker != null ) && !incremental )
        {
            stroker.Dispose();
        }

        if ( incremental )
        {
            data.Generator = this;
            data.Parameter = parameter;
            data.Stroker   = stroker;
            data.Packer    = packer;
        }

        // Generate kerning.
        parameter.Kerning &= _face.HasKerning();

        if ( parameter.Kerning )
        {
            for ( var i = 0; i < charactersLength; i++ )
            {
                char   firstChar = characters[ i ];
                Glyph? first     = data.GetGlyph( firstChar );

                if ( first == null )
                {
                    continue;
                }

                int firstIndex = _face.GetCharIndex( firstChar );

                for ( int ii = i; ii < charactersLength; ii++ )
                {
                    char   secondChar = characters[ ii ];
                    Glyph? second     = data.GetGlyph( secondChar );

                    if ( second == null )
                    {
                        continue;
                    }

                    int secondIndex = _face.GetCharIndex( secondChar );

                    int kerning = _face.GetKerning( firstIndex, secondIndex, FreeType.FtKerningDefault );

                    if ( kerning != 0 )
                    {
                        first.SetKerning( secondChar, NumberUtils.ToInt( kerning ) );
                    }

                    kerning = _face.GetKerning( secondIndex, firstIndex, FreeType.FtKerningDefault );

                    if ( kerning != 0 )
                    {
                        second.SetKerning( firstChar, NumberUtils.ToInt( kerning ) );
                    }
                }
            }
        }

        // Generate texture regions.
        if ( ownsAtlas )
        {
            data.Regions = [ ];
            packer.UpdateTextureRegions( data.Regions, parameter.MinFilter, parameter.MagFilter, parameter.GenMipMaps );
        }

        // Set space glyph.
        Glyph? spaceGlyph = data.GetGlyph( ' ' );

        if ( spaceGlyph == null )
        {
            spaceGlyph = new Glyph
            {
                Xadvance = ( int )data.SpaceXadvance + parameter.SpaceX,
                ID       = ' '
            };

            data.SetGlyph( ' ', spaceGlyph );
        }

        if ( spaceGlyph.Width == 0 )
        {
            spaceGlyph.Width = ( int )( spaceGlyph.Xadvance + data.PadRight );
        }

        return data;
    }

    protected Glyph? CreateGlyph( char c,
                                  FreeTypeBitmapFontData data,
                                  FreeTypeFontParameter parameter,
                                  FreeType.Stroker? stroker,
                                  float baseLine,
                                  PixmapPacker packer )
    {
        bool missing = ( _face.GetCharIndex( c ) == 0 ) && ( c != 0 );

        if ( missing )
        {
            return null;
        }

        if ( !LoadChar( c, GetLoadingFlags( parameter ) ) )
        {
            return null;
        }

        FreeType.GlyphSlot slot      = _face.GetGlyph();
        FreeType.Glyph     mainGlyph = slot.GetGlyph();

        try
        {
            mainGlyph.ToBitmap( parameter.Mono ? FreeType.FtRenderModeMono : FreeType.FtRenderModeNormal );
        }
        catch ( Exception )
        {
            mainGlyph.Dispose();
            TraceLog.Debug( "Couldn't render char: c" );

            return null;
        }

        FreeType.Bitmap mainBitmap = mainGlyph.GetBitmap();
        Pixmap          mainPixmap = mainBitmap.GetPixmap( LughFormat.RGBA8888, parameter.Color, parameter.Gamma );

        if ( ( mainBitmap.GetWidth() != 0 ) && ( mainBitmap.GetRows() != 0 ) )
        {
            if ( parameter.BorderWidth > 0 )
            {
                // execute stroker; this generates a glyph "extended" along the outline
                int top = mainGlyph.GetTop(), left = mainGlyph.GetLeft();

                FreeType.Glyph borderGlyph = slot.GetGlyph();

                borderGlyph.StrokeBorder( stroker, false );
                borderGlyph.ToBitmap( parameter.Mono ? FreeType.FtRenderModeMono : FreeType.FtRenderModeNormal );
                int offsetX = left - borderGlyph.GetLeft();
                int offsetY = -( top - borderGlyph.GetTop() );

                // Render border (pixmap is bigger than main).
                FreeType.Bitmap borderBitmap = borderGlyph.GetBitmap();
                Pixmap borderPixmap = borderBitmap.GetPixmap( LughFormat.RGBA8888,
                                                              parameter.BorderColor,
                                                              parameter.BorderGamma );

                // Draw main glyph on top of border.
                for ( int i = 0, n = parameter.RenderCount; i < n; i++ )
                {
                    borderPixmap.DrawPixmap( mainPixmap, offsetX, offsetY );
                }

                mainPixmap.Dispose();
                mainGlyph.Dispose();
                mainPixmap = borderPixmap;
                mainGlyph  = borderGlyph;
            }

            if ( ( parameter.ShadowOffsetX != 0 ) || ( parameter.ShadowOffsetY != 0 ) )
            {
                int mainW         = mainPixmap.Width;
                int mainH         = mainPixmap.Height;
                int shadowOffsetX = Math.Max( parameter.ShadowOffsetX, 0 );
                int shadowOffsetY = Math.Max( parameter.ShadowOffsetY, 0 );
                int shadowW       = mainW + Math.Abs( parameter.ShadowOffsetX );
                int shadowH       = mainH + Math.Abs( parameter.ShadowOffsetY );
                var shadowPixmap  = new Pixmap( shadowW, shadowH, mainPixmap.GetColorFormat() );

                // Pixmap's constructor fills with opaque white; the shadow canvas must start transparent.
                Array.Clear( shadowPixmap.PixelData );

                Color shadowColor = parameter.ShadowColor;
                float a           = shadowColor.A;

                if ( a != 0 )
                {
                    byte r = ( byte )( shadowColor.R * 255 ),
                         g = ( byte )( shadowColor.G * 255 ),
                         b = ( byte )( shadowColor.B * 255 );

                    // Both pixmaps are RGBA8888: bytes R, G, B, A.
                    byte[] mainPixels   = mainPixmap.PixelData;
                    byte[] shadowPixels = shadowPixmap.PixelData;

                    for ( var y = 0; y < mainH; y++ )
                    {
                        int shadowRow = ( shadowW * ( y + shadowOffsetY ) ) + shadowOffsetX;

                        for ( var x = 0; x < mainW; x++ )
                        {
                            int mainPixel = ( ( mainW * y ) + x ) * 4;
                            int mainA     = mainPixels[ mainPixel + 3 ];

                            if ( mainA == 0 )
                            {
                                continue;
                            }

                            int shadowPixel = ( shadowRow + x ) * 4;
                            shadowPixels[ shadowPixel ]     = r;
                            shadowPixels[ shadowPixel + 1 ] = g;
                            shadowPixels[ shadowPixel + 2 ] = b;
                            shadowPixels[ shadowPixel + 3 ] = ( byte )( mainA * a );
                        }
                    }
                }

                // Draw main glyph (with any border) on top of shadow.
                for ( int i = 0, n = parameter.RenderCount; i < n; i++ )
                {
                    shadowPixmap.DrawPixmap( mainPixmap,
                                             Math.Max( -parameter.ShadowOffsetX, 0 ),
                                             Math.Max( -parameter.ShadowOffsetY, 0 ) );
                }

                mainPixmap.Dispose();
                mainPixmap = shadowPixmap;
            }
            else if ( parameter.BorderWidth == 0 )
            {
                // No shadow and no border, draw glyph additional times.
                for ( int i = 0, n = parameter.RenderCount - 1; i < n; i++ )
                {
                    mainPixmap.DrawPixmap( mainPixmap, 0, 0 );
                }
            }

            if ( ( parameter.PadTop > 0 ) || ( parameter.PadLeft > 0 ) || ( parameter.PadBottom > 0 ) ||
                 ( parameter.PadRight > 0 ) )
            {
                var padPixmap = new Pixmap( mainPixmap.Width + parameter.PadLeft + parameter.PadRight,
                                            mainPixmap.Height + parameter.PadTop + parameter.PadBottom,
                                            mainPixmap.GetColorFormat() )
                {
                    Blending = Pixmap.BlendType.None
                };

                // Pixmap's constructor fills with opaque white; padding must be transparent.
                Array.Clear( padPixmap.PixelData );

                padPixmap.DrawPixmap( mainPixmap, parameter.PadLeft, parameter.PadTop );
                mainPixmap.Dispose();
                mainPixmap = padPixmap;
            }
        }

        FreeType.GlyphMetrics metrics = slot.GetMetrics();
        var glyph = new Glyph
        {
            ID      = c,
            Width   = mainPixmap.Width,
            Height  = mainPixmap.Height,
            Xoffset = mainGlyph.GetLeft()
        };

        if ( parameter.Flip )
        {
            glyph.Yoffset = -mainGlyph.GetTop() + ( int )baseLine;
        }
        else
        {
            glyph.Yoffset = -( glyph.Height - mainGlyph.GetTop() ) - ( int )baseLine;
        }

        glyph.Xadvance = NumberUtils.ToInt( metrics.GetHoriAdvance() ) + ( int )parameter.BorderWidth
                                                                       + parameter.SpaceX;

        if ( _bitmapped )
        {
            // Fixed-size (bitmap) fonts: redraw the 1-bit glyph as plain white on transparent.
            // Read the bitmap from the current glyph; mainBitmap may belong to a disposed glyph.
            FreeType.Bitmap bitmap = mainGlyph.GetBitmap();

            if ( ( bitmap.GetPixelMode() == FreeType.FtPixelModeMono ) && mainPixmap.IsRGBA8888() )
            {
                byte[] buf    = bitmap.GetBuffer();
                byte[] pixels = mainPixmap.PixelData;
                int    pitch  = Math.Abs( bitmap.GetPitch() );
                int    width  = Math.Min( glyph.Width + glyph.Xoffset, Math.Min( mainPixmap.Width, bitmap.GetWidth() ) );
                int    height = Math.Min( glyph.Height, Math.Min( mainPixmap.Height, bitmap.GetRows() ) );

                Array.Clear( pixels );

                for ( var h = 0; h < height; h++ )
                {
                    int idx = h * pitch;

                    for ( var w = 0; w < width; w++ )
                    {
                        int bit = ( buf[ idx + ( w / 8 ) ] >> ( 7 - ( w % 8 ) ) ) & 1;

                        if ( bit == 1 )
                        {
                            int p = ( ( h * mainPixmap.Width ) + w ) * 4;
                            pixels[ p ]     = 0xff;
                            pixels[ p + 1 ] = 0xff;
                            pixels[ p + 2 ] = 0xff;
                            pixels[ p + 3 ] = 0xff;
                        }
                    }
                }
            }
        }

        Rectangle? rect = packer.Pack( mainPixmap );
        glyph.Page = packer.Pages.Count - 1; // Glyph is always packed into the last page for now.
        glyph.SrcX = ( int )rect!.X;
        glyph.SrcY = ( int )rect.Y;

        // If a page was added, create a new texture region for the incrementally added glyph.
        if ( parameter.Incremental && ( data.Regions != null ) && ( data.Regions.Count <= glyph.Page ) )
        {
            packer.UpdateTextureRegions( data.Regions, parameter.MinFilter, parameter.MagFilter, parameter.GenMipMaps );
        }

        mainPixmap.Dispose();
        mainGlyph.Dispose();

        return glyph;
    }

    /// <summary>
    /// Check the font glyph exists for single UTF-32 code point
    /// </summary>
    public bool HasGlyph( int charCode )
    {
        // 0 stands for undefined character code
        return _face.GetCharIndex( charCode ) != 0;
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return _name;
    }

    /// <summary>
    /// Sets the maximum size that will be used when generating texture atlases for glyphs
    /// with <see cref="GenerateData(int)"/>. The default is 1024.
    /// By specifying <see cref="NoMaximum"/>, the texture atlas will scale as needed.
    /// The power-of-two square texture size will be capped to the given <see cref="texSize"/>.
    /// It is recommended that a power-of-two value be used here.
    /// Multiple pages may be used to fit all the generated glyphs.
    /// </summary>
    /// <param name="texSize"> the maximum texture size for one page of glyphs </param>
    public static void SetMaxTextureSize( int texSize )
    {
        _maxTextureSize = texSize;
    }

    /// <summary>
    /// Returns the maximum texture size that will be used by generateData() when creating
    /// a texture atlas for the glyphs.
    /// </summary>
    /// <returns> the power-of-two max texture size </returns>
    public static int GetMaxTextureSize()
    {
        return _maxTextureSize;
    }

    private static int GetLoadingFlags( FreeTypeFontParameter parameter )
    {
        int loadingFlags = FreeType.FtLoadDefault;

        loadingFlags |= parameter.Hinting switch
                        {
                            Hinting.None       => FreeType.FtLoadNoHinting,
                            Hinting.Slight     => FreeType.FtLoadTargetLight,
                            Hinting.Medium     => FreeType.FtLoadTargetNormal,
                            Hinting.Full       => FreeType.FtLoadTargetMono,
                            Hinting.AutoSlight => FreeType.FtLoadForceAutohint | FreeType.FtLoadTargetLight,
                            Hinting.AutoMedium => FreeType.FtLoadForceAutohint | FreeType.FtLoadTargetNormal,
                            Hinting.AutoFull   => FreeType.FtLoadForceAutohint | FreeType.FtLoadTargetMono,
                            _                  => 0
                        };

        return loadingFlags;
    }

    private void SetPixelSizes( int width, int height )
    {
        _pixelWidth  = width;
        _pixelHeight = height;

        if ( !_bitmapped && !_face.SetPixelSizes( _pixelWidth, _pixelHeight ) )
        {
            throw new LughRuntimeException( "Couldn't set size for font" );
        }
    }

    private bool LoadChar( int c )
        => _face.LoadChar( c, FreeType.FtLoadDefault | FreeType.FtLoadForceAutohint );

    private bool LoadChar( int c, int flags ) => _face.LoadChar( c, flags );

    private bool CheckForBitmapFont()
    {
        int faceFlags = _face.GetFaceFlags();

        if ( ( ( faceFlags & FreeType.FtFaceFlagFixedSizes ) == FreeType.FtFaceFlagFixedSizes )
          && ( ( faceFlags & FreeType.FtFaceFlagHorizontal ) == FreeType.FtFaceFlagHorizontal ) )
        {
            if ( LoadChar( 32 ) ) //TODO: constant needed
            {
                FreeType.GlyphSlot slot = _face.GetGlyph();

                if ( slot.GetFormat() == 1651078259 ) //TODO: constant needed
                {
                    _bitmapped = true;
                }
            }
        }

        return _bitmapped;
    }

    /// <summary>
    /// Cleans up all resources of the generator. Call this if you no longer use the generator.
    /// </summary>
    public void Dispose()
    {
        Dispose( true );
        GC.SuppressFinalize( this );
    }

    protected virtual void Dispose( bool disposing )
    {
        if ( disposing )
        {
            _face.Dispose();
            _library.Dispose();
        }
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class GlyphAndBitmap
    {
        public Glyph?           Glyph  { get; set; }
        public FreeType.Bitmap? Bitmap { get; set; }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// <see cref="BitmapFontData"/> used for fonts generated via the
    /// <see cref="FreeTypeFontGenerator"/>. The texture storing the glyphs is held in
    /// memory, thus the <see cref="BitmapFontData.ImagePaths"/> and
    /// <see cref="BitmapFontData.FontFile"/> methods will return null.
    /// </summary>
    [PublicAPI]
    public class FreeTypeBitmapFontData : BitmapFontData, IDisposable
    {
        public List< TextureRegion >? Regions    { get; set; }
        public FreeTypeFontGenerator? Generator  { get; set; }
        public FreeTypeFontParameter  Parameter  { get; set; } = new();
        public FreeType.Stroker?      Stroker    { get; set; }
        public PixmapPacker?          Packer     { get; set; }
        public List< Glyph >          GlyphsList { get; set; } = [ ];

        private bool _dirty;

        // ====================================================================

        public override Glyph? GetGlyph( char ch )
        {
            Glyph? glyph = base.GetGlyph( ch );

            if ( ( glyph == null ) && ( Generator != null ) )
            {
                Guard.Against.Null( Stroker );
                Guard.Against.Null( Packer );
                Guard.Against.Null( Regions );

                Generator.SetPixelSizes( 0, Parameter.Size );
                float baseline = ( ( Flipped ? -Ascent : Ascent ) + CapHeight ) / ScaleY;
                glyph = Generator.CreateGlyph( ch, this, Parameter, Stroker, baseline, Packer );

                if ( glyph == null )
                {
                    return MissingGlyph;
                }

                SetGlyphRegion( glyph, Regions[ glyph.Page ] );
                SetGlyph( ch, glyph );

                GlyphsList.Add( glyph );
                _dirty = true;

                FreeType.Face face = Generator._face;

                if ( Parameter.Kerning )
                {
                    int glyphIndex = face.GetCharIndex( ch );

                    for ( int i = 0, n = GlyphsList.Count; i < n; i++ )
                    {
                        Glyph other      = GlyphsList[ i ];
                        int   otherIndex = face.GetCharIndex( other.ID );

                        int kerning = face.GetKerning( glyphIndex, otherIndex, FreeType.FtKerningDefault );

                        if ( kerning != 0 )
                        {
                            glyph.SetKerning( other.ID, NumberUtils.ToInt( kerning ) );
                        }

                        kerning = face.GetKerning( otherIndex, glyphIndex, FreeType.FtKerningDefault );

                        if ( kerning != 0 )
                        {
                            other.SetKerning( ch, NumberUtils.ToInt( kerning ) );
                        }
                    }
                }
            }

            return glyph;
        }

        public override void GetGlyphs( GlyphLayout.GlyphRun? glyphRun, string str, int start, int end,
                                        Glyph? lastGlyph )
        {
            if ( Packer != null )
            {
                // All glyphs added after this are packed directly to the texture.
                Packer.PackToTexture = true;
            }

            base.GetGlyphs( glyphRun, str, start, end, lastGlyph );

            if ( _dirty )
            {
                _dirty = false;

                Packer?.UpdateTextureRegions( Regions!,
                                              Parameter.MinFilter,
                                              Parameter.MagFilter,
                                              Parameter.GenMipMaps );
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if ( Stroker != null )
            {
                Stroker.Dispose();
                Stroker = null;
            }

            if ( Packer != null )
            {
                Packer.Dispose();
                Packer = null;
            }

            GC.SuppressFinalize( this );
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Parameter container class that helps configure how <see cref="FreeTypeBitmapFontData"/>
    /// and <see cref="BitmapFont"/> instances are generated.
    /// <para>
    /// The packer field is for advanced usage, where it is necessary to pack multiple BitmapFonts
    /// (i.e. styles, sizes, families) into a single Texture atlas. If no packer is specified, the
    /// generator will use its own PixmapPacker to pack the glyphs into a power-of-two sized texture,
    /// and the resulting <see cref="FreeTypeBitmapFontData"/> will have a valid <see cref="TextureRegion"/>
    /// which can be used to construct a new <see cref="BitmapFont"/>.
    /// </para>
    /// </summary>
    [PublicAPI]
    public class FreeTypeFontParameter
    {
        /// <summary>
        /// The size in pixels.
        /// </summary>
        public int Size { get; set; } = 16;

        /// <summary>
        /// If true, font smoothing is disabled.
        /// </summary>
        public bool Mono { get; set; }

        /// <summary>
        /// Strength of hinting
        /// </summary>
        public Hinting Hinting { get; set; } = Hinting.AutoMedium;

        /// <summary>
        /// Foreground color (required for non-black borders)
        /// </summary>
        public Color Color { get; set; } = Color.White;

        /// <summary>
        /// Glyph gamma. Values &gt; 1 reduce antialiasing.
        /// </summary>
        public float Gamma { get; set; } = 1.8f;

        /// <summary>
        /// Number of times to render the glyph. Useful with a shadow or border,
        /// so it doesn't show through the glyph.
        /// </summary>
        public int RenderCount { get; set; } = 2;

        /// <summary>
        /// Border width in pixels, 0 to disable
        /// </summary>
        public float BorderWidth { get; set; }

        /// <summary>
        /// Border color; only used if borderWidth &gt; 0
        /// </summary>
        public Color BorderColor { get; set; } = Color.Black;

        /// <summary>
        /// true for straight (mitered), false for rounded borders
        /// </summary>
        public bool BorderStraight { get; set; }

        /// <summary>
        /// Values &lt; 1 increase the border size.
        /// </summary>
        public float BorderGamma { get; set; } = 1.8f;

        /// <summary>
        /// Offset of text shadow on X axis in pixels, 0 to disable
        /// </summary>
        public int ShadowOffsetX { get; set; }

        /// <summary>
        /// Offset of text shadow on Y axis in pixels, 0 to disable
        /// </summary>
        public int ShadowOffsetY { get; set; }

        /// <summary>
        /// Shadow color; only used if shadowOffset > 0. If alpha component is 0, no shadow
        /// is drawn but characters are still offset by shadowOffset.
        /// </summary>
        public Color ShadowColor { get; set; } = new( 0, 0, 0, 0.75f );

        /// <summary>
        /// Pixels to add to glyph spacing when text is rendered. Can be negative.
        /// </summary>
        public int SpaceX { get; set; }

        /// <summary>
        /// Pixels to add to glyph spacing when text is rendered. Can be negative.
        /// </summary>
        public int SpaceY { get; set; }

        /// <summary>
        /// Pixels to add to the glyph in the texture. Cannot be negative.
        /// </summary>

        public int PadTop { get; set; }

        public int PadLeft   { get; set; }
        public int PadBottom { get; set; }
        public int PadRight  { get; set; }

        /// <summary>
        /// The characters the font should contain.
        /// If '\0' is not included then <see cref="BitmapFontData.MissingGlyph"/>
        /// is not set.
        /// </summary>
        public string Characters { get; set; } = DefaultChars;

        /// <summary>
        /// Whether the font should include kerning
        /// </summary>
        public bool Kerning { get; set; } = true;

        /// <summary>
        /// The optional PixmapPacker to use for packing multiple fonts into a single texture.
        /// </summary>
        public PixmapPacker? Packer { get; set; }

        /// <summary>
        /// Whether to flip the font vertically
        /// </summary>
        public bool Flip { get; set; }

        /// <summary>
        /// Whether to generate mip maps for the resulting texture
        /// </summary>
        public bool GenMipMaps { get; set; }

        /// <summary>
        /// Minification filter
        /// </summary>
        public TextureFilterMode MinFilter { get; set; } = TextureFilterMode.Nearest;

        /// <summary>
        /// Magnification filter
        /// </summary>
        public TextureFilterMode MagFilter { get; set; } = TextureFilterMode.Nearest;

        /// <summary>
        /// When true, glyphs are rendered on the fly to the font's glyph page textures as
        /// they are needed. The FreeTypeFontGenerator must not be Disposed until the font is
        /// no longer needed. The FreeTypeBitmapFontData must be Disposed (separately from the
        /// generator) when the font is no longer needed. The FreeTypeFontParameter should not
        /// be modified after creating a font. If a PixmapPacker is not specified, the font
        /// glyph page textures will use <see cref="FreeTypeFontGenerator.GetMaxTextureSize()"/>.
        /// </summary>
        public bool Incremental { get; set; }
    }
}

// ============================================================================
// ============================================================================

