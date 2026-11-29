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

using LughSharp.Source.Graphics.Atlases;
using LughSharp.Source.Graphics.Images;
using LughSharp.Source.Graphics.OpenGL.Enums;
using LughSharp.Source.Graphics.Utils;

namespace LughSharp.Source.Graphics.Fonts;

/// <summary>
/// Backing data for a <see cref="BitmapFont"/>.
/// </summary>
[PublicAPI]
public class BitmapFontData
{
    /// <summary>
    /// Additional characters besides whitespace where text is wrapped. Eg, a hypen (-).
    /// </summary>
    public readonly char[]? BreakChars;

    /// <summary>
    /// Characters used to determine the cap height of a font. These are typically uppercase letters
    /// that span the full height of a font's capital letter glyphs.
    /// </summary>
    public readonly char[] CapChars =
    [
        'M', 'N', 'B', 'D', 'C', 'E', 'F', 'K', 'A', 'G', 'H', 'I', 'J',
        'L', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
    ];

    /// <summary>
    /// Characters typically used to determine the height of lowercase letters,
    /// often referred to as the x-height of the font. These characters are
    /// utilized in font metrics calculations to establish the relative size
    /// and alignment of text.
    /// </summary>
    public readonly char[] XChars =
    [
        'x', 'e', 'a', 'o', 'n', 's', 'r', 'c', 'u', 'm', 'v', 'w', 'z'
    ];

    // ====================================================================

    public string      Name          { get; set; } = string.Empty;
    public string[]?   ImagePaths    { get; set; }
    public FileInfo    FontFile      { get; set; }
    public bool        Flipped       { get; set; }
    public float       PadTop        { get; set; }
    public float       PadRight      { get; set; }
    public float       PadBottom     { get; set; }
    public float       PadLeft       { get; set; }
    public float       ScaleX        { get; set; } = 1;
    public float       ScaleY        { get; set; } = 1;
    public bool        MarkupEnabled { get; set; }
    public Glyph?[]?[] Glyphs        { get; set; } = new Glyph[ BitmapFont.Pages ][];

    /// <summary>
    /// The distance from one line of text to the next.
    /// </summary>
    public float LineHeight { get; set; }

    /// <summary>
    /// The distance from the top of most uppercase characters to the baseline.
    /// Since the drawing position is the cap height of the first line, the cap
    /// height can be used to get the location of the baseline.
    /// </summary>
    public float CapHeight { get; set; } = 1;

    /// <summary>
    /// The distance from the cap height to the top of the tallest glyph.
    /// </summary>
    public float Ascent { get; set; }

    /// <summary>
    /// The distance from the bottom of the glyph that extends the lowest
    /// to the baseline. This number is negative.
    /// </summary>
    public float Descent { get; set; }

    /// <summary>
    /// The distance to move down when \n is encountered.
    /// </summary>
    public float Down { get; set; }

    /// <summary>
    /// Multiplier for the line height of blank lines. down * blankLineHeight is
    /// used as the distance to move down for a blank line.
    /// </summary>
    public float BlankLineScale { get; set; } = 1;

    /// <summary>
    /// The amount to add to the glyph X position when drawing a cursor between
    /// glyphs. This field is not set by the BMFont file, it needs to be set
    /// manually depending on how the glyphs are rendered on the backing textures.
    /// </summary>
    public float CursorX { get; set; }

    /// <summary>
    /// The glyph to display for characters not in the font. May be null.
    /// </summary>
    public Glyph? MissingGlyph { get; set; }

    /// <summary>
    /// The width of the space character.
    /// </summary>
    public float SpaceXadvance { get; set; }

    /// <summary>
    /// The x-height, which is the distance from the top of most lowercase
    /// characters to the baseline.
    /// </summary>
    public float XHeight { get; set; } = 1;

    // ====================================================================

    /// <summary>
    /// Creates an empty BitmapFontData for configuration before calling
    /// <see cref="Load(FileInfo, bool)"/>, to subclass, or to populate
    /// yourself, e.g. using stb-truetype or FreeType.
    /// </summary>
    public BitmapFontData()
    {
        FontFile = null!;
        Flipped  = false;
    }

    /// <summary>
    /// Creates a new BitmapFontData instance, using the provided fontfile.
    /// </summary>
    /// <param name="fontFile"></param>
    /// <param name="flip"></param>
    public BitmapFontData( FileInfo fontFile, bool flip = false )
    {
        FontFile = fontFile;
        Flipped  = flip;

        Load( fontFile, flip );
    }

    /// <summary>
    /// Creates a deep copy of the specified <see cref="BitmapFontData"/>.
    /// </summary>
    public BitmapFontData( BitmapFontData other )
    {
        BreakChars = ( char[]? )other.BreakChars?.Clone();
        CapChars   = ( char[] )other.CapChars.Clone();
        XChars     = ( char[] )other.XChars.Clone();

        Name           = other.Name;
        FontFile       = new FileInfo( other.FontFile.FullName );
        ImagePaths     = ( string[]? )other.ImagePaths?.Clone();
        Flipped        = other.Flipped;
        PadTop         = other.PadTop;
        PadRight       = other.PadRight;
        PadBottom      = other.PadBottom;
        PadLeft        = other.PadLeft;
        ScaleX         = other.ScaleX;
        ScaleY         = other.ScaleY;
        MarkupEnabled  = other.MarkupEnabled;
        LineHeight     = other.LineHeight;
        CapHeight      = other.CapHeight;
        Ascent         = other.Ascent;
        Descent        = other.Descent;
        Down           = other.Down;
        BlankLineScale = other.BlankLineScale;
        CursorX        = other.CursorX;
        SpaceXadvance  = other.SpaceXadvance;
        XHeight        = other.XHeight;
        MissingGlyph   = other.MissingGlyph != null ? CopyGlyph( other.MissingGlyph ) : null;

        Glyphs = new Glyph?[]?[ other.Glyphs.Length ];

        for ( var i = 0; i < other.Glyphs.Length; i++ )
        {
            if ( other.Glyphs[ i ] == null )
            {
                continue;
            }

            Glyphs[ i ] = new Glyph?[ other.Glyphs[ i ]!.Length ];

            for ( var j = 0; j < other.Glyphs[ i ]!.Length; j++ )
            {
                if ( other.Glyphs[ i ]![ j ] != null )
                {
                    Glyphs[ i ]![ j ] = CopyGlyph( other.Glyphs[ i ]![ j ]! );
                }
            }
        }
    }

    // ====================================================================

    /// <summary>
    /// Creates a new BitmapFontData instance from this one.
    /// </summary>
    public BitmapFontData Copy() => new( this );

    /// <summary>
    /// Loads the font data from the specified file for processing.
    /// </summary>
    /// <param name="file"> The file to load. </param>
    /// <param name="flip"> Whether to flip the font.  </param>
    /// <exception cref="InvalidOperationException"> If the font is already loaded. </exception>
    /// <exception cref="LughRuntimeException"> If an error occurs while loading the font. </exception>
    public void Load( FileInfo file, bool flip )
    {
        //TODO: This method is horrible. Refactor it.
        
        if ( ImagePaths != null )
        {
            TraceLog.Error( "BitmapFont Already loaded." );

            return;
        }

        Name = Path.GetFileNameWithoutExtension( file.Name );

        var reader = new StreamReader( file.FullName );

        try
        {
            string? line = reader.ReadLine();

            if ( line == null )
            {
                throw new LughRuntimeException( "File is empty." );
            }

            line = line.Substring( line.IndexOf( "padding=", StringComparison.Ordinal ) + 8 );

            string[] padding = line.Substring( 0, line.IndexOf( ' ' ) ).Split( ",", 4 );

            if ( padding.Length != 4 )
            {
                throw new LughRuntimeException( "Invalid padding." );
            }

            PadTop    = int.Parse( padding[ 0 ] );
            PadRight  = int.Parse( padding[ 1 ] );
            PadBottom = int.Parse( padding[ 2 ] );
            PadLeft   = int.Parse( padding[ 3 ] );

            float padY = PadTop + PadBottom;

            line = reader.ReadLine();

            if ( line == null )
            {
                throw new LughRuntimeException( "Missing common header." );
            }

            string[] common = line.Split( " ", 9 ); // At most we want the 6th element; i.e. "page=N"

            // At least lineHeight and base are required.
            if ( common.Length < 3 )
            {
                throw new LughRuntimeException( "Invalid common header." );
            }

            if ( !common[ 1 ].StartsWith( "lineHeight=" ) )
            {
                throw new LughRuntimeException( "Missing: lineHeight" );
            }

            LineHeight = int.Parse( common[ 1 ].Substring( 11 ) );

            if ( !common[ 2 ].StartsWith( "base=" ) )
            {
                throw new LughRuntimeException( "Missing: base" );
            }

            float baseLine = int.Parse( common[ 2 ].Substring( 5 ) );

            var pageCount = 1;

            if ( common[ 5 ].StartsWith( "pages=" ) )
            {
                try
                {
                    pageCount = Math.Max( 1, int.Parse( common[ 5 ].Substring( 6 ) ) );
                }
                catch ( Exception e )
                {
                    TraceLog.Error( $"IGNORED NumberFormatException: {e.Message}" );
                }
            }

            ImagePaths = new string[ pageCount ];

            // Read each page definition.
            for ( var p = 0; p < pageCount; p++ )
            {
                // Read each "page" info line.
                line = reader.ReadLine();

                if ( line == null )
                {
                    throw new LughRuntimeException( "Missing additional page definitions." );
                }

                // Expect ID to mean "index".
                var             rx      = new Regex( ".*id=(\\d+)" );
                MatchCollection matches = rx.Matches( line );

                if ( matches.Count > 0 )
                {
                    rx = new Regex( "\\d+" );
                    Match id = rx.Matches( matches[ 0 ].Value )[ 0 ];

                    try
                    {
                        int pageID = int.Parse( id.Value );

                        if ( pageID != p )
                        {
                            throw new LughRuntimeException( $"Page IDs must be indices starting at 0: {id}" );
                        }
                    }
                    catch ( Exception ex )
                    {
                        throw new LughRuntimeException( $"Invalid page id: {id}", ex );
                    }
                }

                rx = new Regex( ".*file=\"?([^\"]+)\"?" );

                matches = rx.Matches( line );

                if ( matches.Count <= 0 )
                {
                    throw new LughRuntimeException( "Missing: file" );
                }

                string fileName = matches[ 0 ].Groups[ 1 ].Value;

                ImagePaths[ p ] = string.Join( "\\", FontFile.DirectoryName, fileName );
            }

            Descent = 0;

            while ( true )
            {
                line = reader.ReadLine();

                if ( line == null )
                {
                    break; // EOF
                }

                if ( line.StartsWith( "kernings " ) )
                {
                    break; // Starting kernings block.
                }

                if ( line.StartsWith( "metrics " ) )
                {
                    break; // Starting metrics block.
                }

                if ( !line.StartsWith( "char " ) )
                {
                    continue;
                }

                var glyph = new Glyph();

                // Split the line by spaces and '=' characters.
                // StringSplitOptions.RemoveEmptyEntries will skip any empty strings
                // that result from multiple delimiters next to each other (e.g., "id==").
                string[] parts = line.Split( [ ' ', '=' ], StringSplitOptions.RemoveEmptyEntries );

                // Based on the 'char id=N' format, the parts array should look like:
                // ["char", "id", "N", "x", "X_VAL", "y", "Y_VAL", ...]
                // So, "char" is parts[0], "id" is parts[1], and the char ID is parts[2].
                if ( ( parts.Length < 3 ) || ( parts[ 0 ] != "char" ) || ( parts[ 1 ] != "id" ) )
                {
                    // Handle unexpected format, maybe throw an exception
                    TraceLog.Error( $"Unexpected 'char' line format: {line}" );

                    continue;
                }

                if ( !int.TryParse( parts[ 2 ], out int ch ) )
                {
                    TraceLog.Error( $"Skipping malformed 'char' line (invalid ID): {line}" );

                    continue;
                }

                switch ( ch )
                {
                    case <= 0:
                        MissingGlyph = glyph;

                        break;

                    case <= char.MaxValue:
                        SetGlyph( ch, glyph );

                        break;

                    default:
                        continue;
                }

                glyph.ID = ch;

                // Now, map the remaining parts to glyph properties.
                // This assumes a strict order as in the original `tokens.NextToken()` calls.
                var currentPartIndex = 3; // Start after "char id N"

                glyph.SrcX    = GetNextInt(); // Gets the value after "x="
                glyph.SrcY    = GetNextInt(); // Gets the value after "y="
                glyph.Width   = GetNextInt(); // Gets the value after "width="
                glyph.Height  = GetNextInt(); // Gets the value after "height="
                glyph.Xoffset = GetNextInt(); // Gets the value after "xoffset="

                int yoffsetValue = GetNextInt(); // Get the raw yoffset value

                if ( flip )
                {
                    glyph.Yoffset = yoffsetValue;
                }
                else
                {
                    glyph.Yoffset = -( glyph.Height + yoffsetValue );
                }

                glyph.Xadvance = GetNextInt(); // Gets the value after "xadvance="

                // We need to check if there are enough 'parts' left and if the next key is "page"
                if ( currentPartIndex < parts.Length )
                {
                    // Check if the current token is "page"
                    if ( parts[ currentPartIndex ] == "page" )
                    {
                        currentPartIndex++; // Move past "page"

                        if ( currentPartIndex < parts.Length )
                        {
                            try
                            {
                                if ( !int.TryParse( parts[ currentPartIndex ], out int parsedPage ) )
                                {
                                    TraceLog.Error( $"IGNORED NumberFormatException: Invalid page ID: " +
                                                  $"{parts[ currentPartIndex ]} on line: {line}" );
                                }

                                glyph.Page = parsedPage;
                            }
                            catch ( Exception ignored )
                            {
                                TraceLog.Error( $"IGNORED Exception parsing page ID: {ignored.Message}" );
                            }

                            currentPartIndex++; // Move past the page value
                        }
                    }

                    // We might also have "chnl" after "page" or "xadvance"
                    // If we need "chnl", add similar logic here:
                    if ( ( currentPartIndex < parts.Length ) && ( parts[ currentPartIndex ] == "chnl" ) )
                    {
                        // Handle chnl if needed, e.g., currentPartIndex + 1 for its value
                        // currentPartIndex += 2; // Move past key and value
                    }
                }

                if ( glyph is { Width: > 0, Height: > 0 } )
                {
                    Descent = Math.Min( baseLine + glyph.Yoffset, Descent );
                }

                continue;

                // ========================================================
                // Helper to safely get and parse the next token
                int GetNextInt()
                {
                    if ( ( currentPartIndex + 1 ) >= parts.Length )
                    {
                        throw new LughRuntimeException( $"Missing expected value on char line: {line}" );
                    }

                    // Skip the key (e.g., "x", "y")
                    currentPartIndex++;

                    if ( !int.TryParse( parts[ currentPartIndex ], out int val ) )
                    {
                        throw new LughRuntimeException( $"Invalid number format on char " +
                                                    $"line for {parts[ currentPartIndex - 1 ]}: " +
                                                    $"{parts[ currentPartIndex ]} in {line}" );
                    }

                    currentPartIndex++; // Move past the value

                    return val;
                }
            }

            Descent += PadBottom;

            while ( true )
            {
                line = reader.ReadLine();

                if ( line == null )
                {
                    break;
                }

                if ( !line.StartsWith( "kerning " ) )
                {
                    break;
                }

                string[] parts  = line.Split( [ ' ', '=' ], StringSplitOptions.RemoveEmptyEntries );
                int      first  = int.Parse( parts[ 2 ] );
                int      second = int.Parse( parts[ 4 ] );

                if ( ( first < 0 )
                  || ( first > CharacterUtils.MaxValue )
                  || ( second < 0 )
                  || ( second > CharacterUtils.MaxValue ) )
                {
                    continue;
                }

                Glyph? glyph  = GetGlyph( ( char )first );
                int    amount = int.Parse( parts[ 6 ] );

                // Kernings may exist for glyph pairs not contained in the font.
                glyph?.SetKerning( second, amount );
            }

            var hasMetricsOverride    = false;
            var overrideAscent        = 0.0f;
            var overrideDescent       = 0.0f;
            var overrideDown          = 0.0f;
            var overrideCapHeight     = 0.0f;
            var overrideLineHeight    = 0.0f;
            var overrideSpaceXAdvance = 0.0f;
            var overrideXHeight       = 0.0f;

            // Metrics override
            if ( ( line != null ) && line.StartsWith( "metrics " ) )
            {
                hasMetricsOverride = true;

                string[] parts = line.Split( [ ' ', '=' ], StringSplitOptions.RemoveEmptyEntries );

                overrideAscent        = float.Parse( parts[ 2 ], CultureInfo.InvariantCulture );
                overrideDescent       = float.Parse( parts[ 4 ], CultureInfo.InvariantCulture );
                overrideDown          = float.Parse( parts[ 6 ], CultureInfo.InvariantCulture );
                overrideCapHeight     = float.Parse( parts[ 8 ], CultureInfo.InvariantCulture );
                overrideLineHeight    = float.Parse( parts[ 10 ], CultureInfo.InvariantCulture );
                overrideSpaceXAdvance = float.Parse( parts[ 12 ], CultureInfo.InvariantCulture );
                overrideXHeight       = float.Parse( parts[ 14 ], CultureInfo.InvariantCulture );
            }

            Glyph? spaceGlyph = GetGlyph( ' ' );

            if ( spaceGlyph == null )
            {
                spaceGlyph = new Glyph { ID = ' ' };

                Glyph xadvanceGlyph = GetGlyph( 'l' ) ?? GetFirstGlyph();

                spaceGlyph.Xadvance = xadvanceGlyph.Xadvance;

                SetGlyph( ' ', spaceGlyph );
            }

            if ( spaceGlyph.Width == 0 )
            {
                spaceGlyph.Width   = ( int )( PadLeft + spaceGlyph.Xadvance + PadRight );
                spaceGlyph.Xoffset = ( int )-PadLeft;
            }

            SpaceXadvance = spaceGlyph.Xadvance;

            Glyph? xGlyph = null;

            foreach ( char xChar in XChars )
            {
                xGlyph = GetGlyph( xChar );

                if ( xGlyph != null )
                {
                    break;
                }
            }

            xGlyph  ??= GetFirstGlyph();
            XHeight =   xGlyph.Height - padY;

            Glyph? capGlyph = null;

            foreach ( char capChar in CapChars )
            {
                capGlyph = GetGlyph( capChar );

                if ( capGlyph != null )
                {
                    break;
                }
            }

            if ( capGlyph == null )
            {
                foreach ( Glyph?[]? page in Glyphs )
                {
                    if ( page == null )
                    {
                        continue;
                    }

                    foreach ( Glyph? glyph in page )
                    {
                        if ( ( glyph == null )
                          || ( glyph.Height == 0 )
                          || ( glyph.Width == 0 ) )
                        {
                            continue;
                        }

                        CapHeight = Math.Max( CapHeight, glyph.Height );
                    }
                }
            }
            else
            {
                CapHeight = capGlyph.Height;
            }

            CapHeight -= padY;
            Ascent    =  baseLine - CapHeight;
            Down      =  -LineHeight;

            if ( flip )
            {
                Ascent = -Ascent;
                Down   = -Down;
            }

            if ( hasMetricsOverride )
            {
                Ascent        = overrideAscent;
                Descent       = overrideDescent;
                Down          = overrideDown;
                CapHeight     = overrideCapHeight;
                LineHeight    = overrideLineHeight;
                SpaceXadvance = overrideSpaceXAdvance;
                XHeight       = overrideXHeight;
            }
        }
        catch ( Exception ex )
        {
            throw new LughRuntimeException( "Error loading font file: " + file, ex );
        }
        finally
        {
            reader.Close();
        }
    }

    /// <summary>
    /// Sets the texture region for the provided glyph. This calculates the texture
    /// coordinates for the glyph based on its position within the texture region
    /// and adjusts for any offsets or clipping due to whitespace stripping.
    /// </summary>
    /// <param name="glyph">
    /// A reference to the <see cref="Glyph"/> object whose texture region will be updated.
    /// </param>
    /// <param name="region">
    /// The <see cref="TextureRegion"/> object that defines the texture area used by the glyph.
    /// </param>
    /// <returns>
    /// The updated <see cref="Glyph"/> instance with modified texture coordinates.
    /// </returns>
    public Glyph SetGlyphRegion( Glyph glyph, TextureRegion region )
    {
        if ( region.Texture == null )
        {
            throw new LughRuntimeException( "Texture is null." );
        }

        float invTexWidth  = 1.0f / region.Texture.Width;
        float invTexHeight = 1.0f / region.Texture.Height;
        float u            = region.U;
        float v            = region.V;
        var   offsetX      = 0;
        var   offsetY      = 0;

        if ( region is AtlasRegion atlasRegion )
        {
            // Compensate for whitespace stripped from left and top edges.
            offsetX = ( int )atlasRegion.OffsetX;

            offsetY = ( int )( atlasRegion.OriginalHeight
                             - atlasRegion.PackedHeight
                             - atlasRegion.OffsetY );
        }

        int x  = glyph.SrcX;
        int x2 = glyph.SrcX + glyph.Width;
        int y  = glyph.SrcY;
        int y2 = glyph.SrcY + glyph.Height;

        // Shift glyph for left and top edge stripped whitespace.
        // Clip glyph for right and bottom edge stripped whitespace.
        // Note: if the font region has padding, whitespace stripping must not be used.
        if ( offsetX > 0 )
        {
            x -= offsetX;

            if ( x < 0 )
            {
                glyph.Width   += x;
                glyph.Xoffset -= x;

                x = 0;
            }

            x2 -= offsetX;

            if ( x2 > region.GetRegionWidth() )
            {
                glyph.Width -= x2 - region.GetRegionWidth();

                x2 = region.GetRegionWidth();
            }
        }

        if ( offsetY > 0 )
        {
            y -= offsetY;

            if ( y < 0 )
            {
                glyph.Height += y;

                if ( glyph.Height < 0 )
                {
                    glyph.Height = 0;
                }

                y = 0;
            }

            y2 -= offsetY;

            if ( y2 > region.GetRegionHeight() )
            {
                int amount = y2 - region.GetRegionHeight();

                glyph.Height  -= amount;
                glyph.Yoffset += amount;

                y2 = region.GetRegionHeight();
            }
        }

        glyph.U  = u + ( x * invTexWidth );
        glyph.U2 = u + ( x2 * invTexWidth );

        if ( Flipped )
        {
            glyph.V  = v + ( y * invTexHeight );
            glyph.V2 = v + ( y2 * invTexHeight );
        }
        else
        {
            glyph.V2 = v + ( y * invTexHeight );
            glyph.V  = v + ( y2 * invTexHeight );
        }

        return glyph;
    }

    /// <summary>
    /// Sets the line height, which is the distance from one line of text to the next.
    /// </summary>
    public void SetLineHeight( float height )
    {
        LineHeight = height * ScaleY;
        Down       = Flipped ? LineHeight : -LineHeight;
    }

    /// <summary>
    /// Assigns a glyph to the glyph collection for the specified character.
    /// Updates the internal glyph lookup table to associate the character code with the specified glyph.
    /// </summary>
    /// <param name="ch">The character code for which the glyph is being assigned.</param>
    /// <param name="glyph">The glyph to associate with the specified character code.</param>
    public void SetGlyph( int ch, Glyph glyph )
    {
        Glyph?[]? page = Glyphs[ ch / BitmapFont.PageSize ];

        if ( page == null )
        {
            page = new Glyph[ BitmapFont.PageSize ];

            Glyphs[ ch / BitmapFont.PageSize ] = page;
        }

        page[ ch & ( BitmapFont.PageSize - 1 ) ] = glyph;
    }

    /// <summary>
    /// Retrieves the first valid glyph from the collection of glyphs.
    /// A valid glyph is one that is non-null and has both non-zero width and height.
    /// </summary>
    /// <returns>The first valid <see cref="Glyph"/> found in the glyph collection.</returns>
    /// <exception cref="LughRuntimeException">
    /// Thrown when no valid glyphs are found in the glyph collection.
    /// </exception>
    public Glyph GetFirstGlyph()
    {
        foreach ( Glyph?[]? page in Glyphs )
        {
            if ( page != null )
            {
                foreach ( Glyph? glyph in page )
                {
                    if ( ( glyph == null ) || ( glyph.Height == 0 ) || ( glyph.Width == 0 ) )
                    {
                        continue;
                    }

                    return glyph;
                }
            }
        }

        throw new LughRuntimeException( "No glyphs found." );
    }

    /// <summary>
    /// Returns true if the font has the glyph, or if the font has a <see cref="MissingGlyph"/>.
    /// </summary>
    public bool HasGlyph( char ch )
    {
        if ( MissingGlyph != null )
        {
            return true;
        }

        return GetGlyph( ch ) != null;
    }

    /// <summary>
    /// Returns the glyph for the specified character, or null if no such glyph exists.
    /// Note that <see cref="GetGlyphs"/> should be be used to shape a string of
    /// characters into a list of glyphs.
    /// </summary>
    public virtual Glyph? GetGlyph( char ch )
    {
        return Glyphs[ ch / BitmapFont.PageSize ]?[ ch & ( BitmapFont.PageSize - 1 ) ];
    }

    /// <summary>
    /// Using the specified string, populates the glyphs and positions of the
    /// specified glyph run.
    /// </summary>
    /// <param name="glyphRun"></param>
    /// <param name="str">
    /// Characters to convert to glyphs. Will not contain newline or color tags.
    /// May contain "[[" for an escaped left square bracket.
    /// </param>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="lastGlyph">
    /// The glyph immediately before this run, or null if this is run is the
    /// first on a line of text.
    /// </param>
    public virtual void GetGlyphs( GlyphLayout.GlyphRun? glyphRun,
                                   string str, int start, int end,
                                   Glyph? lastGlyph )
    {
        Guard.Against.Null( glyphRun );

        int max = end - start;

        if ( max == 0 )
        {
            return;
        }

        bool  markupEnabled = MarkupEnabled;
        float scaleX        = ScaleX;

        List< Glyph > glyphs    = glyphRun.Glyphs;
        List< float > xAdvances = glyphRun.XAdvances;

        // Guess at number of glyphs needed.
        glyphs.EnsureCapacity( max );
        glyphRun.XAdvances.EnsureCapacity( max + 1 );

        do
        {
            char ch = str[ start++ ];

            if ( ch == '\r' )
            {
                continue; // Ignore.
            }

            Glyph? glyph = GetGlyph( ch );

            if ( glyph == null )
            {
                if ( MissingGlyph == null )
                {
                    continue;
                }

                glyph = MissingGlyph;
            }

            glyphs.Add( glyph );

            // Note: 'lastGlyph == null' means first glyph on line, adjust
            // the position so it isn't drawn left of 0.
            xAdvances.Add( lastGlyph == null
                               ? glyph.FixedWidth ? 0 : ( -glyph.Xoffset * scaleX ) - PadLeft
                               : ( lastGlyph.Xadvance + lastGlyph.GetKerning( ch ) ) * scaleX );

            lastGlyph = glyph;

            // "[[" is an escaped left square bracket, skip second character.
            if ( markupEnabled && ( ch == '[' ) && ( start < end ) && ( str[ start ] == '[' ) )
            {
                start++;
            }
        }
        while ( start < end );

        if ( lastGlyph != null )
        {
            float lastGlyphWidth = lastGlyph.FixedWidth
                ? lastGlyph.Xadvance * scaleX
                : ( ( lastGlyph.Width + lastGlyph.Xoffset ) * scaleX ) - PadRight;

            xAdvances.Add( lastGlyphWidth );
        }
    }

    /// <summary>
    /// Returns the first valid glyph index to use to wrap to the next line,
    /// starting at the specified start index and (typically) moving toward
    /// the beginning of the glyphs array.
    /// </summary>
    public int GetWrapIndex( List< Glyph > glyphList, int start )
    {
        int i  = start - 1;
        var ch = ( char )glyphList[ i ].ID;

        if ( IsWhitespace( ch ) )
        {
            return i;
        }

        if ( IsBreakChar( ch ) )
        {
            i--;
        }

        for ( ; i > 0; i-- )
        {
            ch = ( char )glyphList[ i ].ID;

            if ( IsWhitespace( ch ) || IsBreakChar( ch ) )
            {
                return i + 1;
            }
        }

        return 0;
    }

    private Dictionary< string, string > ParseKeyValueLine( string line )
    {
        var      dict  = new Dictionary< string, string >( StringComparer.OrdinalIgnoreCase );
        string[] parts = line.Split( ' ', StringSplitOptions.RemoveEmptyEntries ); // Split by space

        // Skip the first token (e.g., "info", "common")
        for ( var i = 1; i < parts.Length; i++ )
        {
            string[] keyValue = parts[ i ].Split( '=', 2 ); // Split each part by the first '='

            if ( keyValue.Length == 2 )
            {
                dict[ keyValue[ 0 ] ] = keyValue[ 1 ];
            }
        }

        return dict;
    }

    /// <summary>
    /// Determines whether the specified character is a break character
    /// based on the predefined set of break characters.
    /// </summary>
    /// <param name="c">The character to check.</param>
    /// <returns>True if the character is a break character; otherwise, false.</returns>
    public bool IsBreakChar( char c )
    {
        if ( BreakChars == null )
        {
            return false;
        }

        foreach ( char br in BreakChars )
        {
            if ( c == br )
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the specified character is considered a whitespace character.
    /// Whitespace characters include newline ('\n'), carriage return ('\r'), tab ('\t'), and space (' ').
    /// </summary>
    /// <param name="c">The character to check for being whitespace.</param>
    /// <returns>True if the character is a whitespace character; otherwise, false.</returns>
    public bool IsWhitespace( char c )
    {
        switch ( c )
        {
            case '\n':
            case '\r':
            case '\t':
            case ' ':
                return true;

            default:
                return false;
        }
    }

    /// <summary>
    /// Scales the font by the specified amounts on both axes
    /// <para>
    /// Note that smoother scaling can be achieved if the texture backing
    /// the BitmapFont is using <see cref="TextureFilterMode.Linear"/>.
    /// The default is Nearest, so use a BitmapFont constructor that takes
    /// a <see cref="TextureRegion"/>.
    /// </para>
    /// </summary>
    /// <exception cref="ArgumentException">if scaleX or scaleY is zero.</exception>
    public void SetScale( float scalex, float scaley )
    {
        if ( scalex == 0 )
        {
            throw new ArgumentException( "scaleX cannot be 0." );
        }

        if ( scaley == 0 )
        {
            throw new ArgumentException( "scaleY cannot be 0." );
        }

        float x = scalex / ScaleX;
        float y = scaley / ScaleY;

        ScaleX = scalex;
        ScaleY = scaley;

        LineHeight    *= y;
        SpaceXadvance *= x;
        XHeight       *= y;
        CapHeight     *= y;
        Ascent        *= y;
        Descent       *= y;
        Down          *= y;
        PadLeft       *= x;
        PadRight      *= x;
        PadTop        *= y;
        PadBottom     *= y;
    }

    /// <summary>
    /// Scales the font by the specified amount in both directions.
    /// </summary>
    /// See also
    /// <see cref="SetScale(float, float)"/>
    /// <exception cref="ArgumentException">if scaleX or scaleY is zero.</exception>
    public void SetScale( float scaleXy )
    {
        SetScale( scaleXy, scaleXy );
    }

    /// <summary>
    /// Sets the font's scale relative to the current scale.
    /// </summary>
    /// See also
    /// <see cref="SetScale(float, float)"/>
    /// <exception cref="ArgumentException">if the resulting scale is zero.</exception>
    public void Scale( float amount )
    {
        SetScale( ScaleX + amount, ScaleY + amount );
    }

    /// <summary>
    /// Returns a List of the images files holding the glyphs for each page of the font.
    /// </summary>
    public List< TextureRegion > GetPageRegions()
    {
        var pageRegions = new List< TextureRegion >();

        if ( ImagePaths?.Length > 0 )
        {
            foreach ( string path in ImagePaths )
            {
                pageRegions.Add( new TextureRegion( new Texture2D( path ) ) );
            }
        }

        return pageRegions;
    }

    /// <summary>
    /// Retturns a new <see cref="Glyph"/> which is a copy of the specified glyph.
    /// </summary>
    /// <param name="src"> The Glyph to copy. </param>
    private static Glyph CopyGlyph( Glyph src )
    {
        return new Glyph
        {
            ID         = src.ID,
            SrcX       = src.SrcX,
            SrcY       = src.SrcY,
            Width      = src.Width,
            Height     = src.Height,
            U          = src.U,
            U2         = src.U2,
            V          = src.V,
            V2         = src.V2,
            Xoffset    = src.Xoffset,
            Yoffset    = src.Yoffset,
            Xadvance   = src.Xadvance,
            Page       = src.Page,
            FixedWidth = src.FixedWidth,
            Kerning    = CopyKerning( src.Kerning ),
        };
    }

    /// <summary>
    /// Creates a deep copy of the provided kerning data array, duplicating each sub-array if it exists.
    /// </summary>
    /// <param name="source">The source kerning data array to copy. Can be null.</param>
    /// <returns>A deep copy of the provided kerning data array, or null if the source is null.</returns>
    private static byte[]?[]? CopyKerning( byte[]?[]? source )
    {
        if ( source == null )
        {
            return null;
        }

        byte[]?[] copy = new byte[]?[ source.Length ];

        for ( var i = 0; i < source.Length; i++ )
        {
            copy[ i ] = source[ i ] != null ? ( byte[] )source[ i ]!.Clone() : null;
        }

        return copy;
    }

    /// <inheritdoc/>
    public override string? ToString()
    {
        return Name ?? base.ToString();
    }
}

// ============================================================================
// ============================================================================