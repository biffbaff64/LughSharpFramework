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

using LughSharp.Source.Graphics.OpenGL.Enums;

namespace LughSharp.Source.Graphics.Images;

/// <summary>
/// A 3x3 grid of texture regions. Any of the regions may be omitted.
/// Padding may be set as a hint on how to inset content on top of the ninepatch
/// (by default the eight "edge" textures of the ninepatch define the padding).
/// When drawn, the four corner patches will not be scaled, the interior patch will
/// be scaled in both directions, and the middle patch for each edge will be scaled
/// in only one direction.
/// <para>
/// Note this class does not accept ".9.png" textures that include the metadata
/// border pixels describing the splits (and padding) for the ninepatch. That
/// information is either passed to a constructor or defined implicitly by the
/// size of the individual patch textures. TextureAtlas is one way to generate
/// a postprocessed ninepatch texture regions from ".9.png" files.
/// </para>
/// </summary>
[PublicAPI]
public class NinePatch
{
    public const int PosTopLeft      = 0;
    public const int PosTopCenter    = 1;
    public const int PosTopRight     = 2;
    public const int PosMiddleLeft   = 3;
    public const int PosMiddleCenter = 4;
    public const int PosMiddleRight  = 5;
    public const int PosBottomLeft   = 6;
    public const int PosBottomCenter = 7;
    public const int PosBottomRight  = 8;

    // ========================================================================

    public float[]    Vertices     { get; set; } = new float[ 9 * 4 * 5 ];
    public Color      Color        { get; set; } = new( ( Color )Color.White );
    public Texture2D? Texture      { get; set; }
    public int        Idx          { get; set; }
    public int        BottomLeft   { get; set; }
    public int        BottomCenter { get; set; }
    public int        BottomRight  { get; set; }
    public int        MiddleLeft   { get; set; }
    public int        MiddleCenter { get; set; }
    public int        MiddleRight  { get; set; }
    public int        TopLeft      { get; set; }
    public int        TopCenter    { get; set; }
    public int        TopRight     { get; set; }
    public float      LeftWidth    { get; set; }
    public float      RightWidth   { get; set; }
    public float      MiddleWidth  { get; set; }
    public float      MiddleHeight { get; set; }
    public float      TopHeight    { get; set; }
    public float      BottomHeight { get; set; }

    public float PadLeft
    {
        get => _padLeft <= 0.0001f ? LeftWidth : _padLeft;
        set => _padLeft = value;
    }

    public float PadRight
    {
        get => _padRight <= 0.0001f ? RightWidth : _padRight;
        set => _padRight = value;
    }

    public float PadTop
    {
        get => _padTop <= 0.0001f ? TopHeight : _padTop;
        set => _padTop = value;
    }

    public float PadBottom
    {
        get => _padBottom <= 0.0001f ? BottomHeight : _padBottom;
        set => _padBottom = value;
    }

    // ========================================================================

    private static readonly Color _tmpDrawColor = new();

    private float _padBottom = -1;
    private float _padLeft   = -1;
    private float _padRight  = -1;
    private float _padTop    = -1;

    // ========================================================================

    /// <summary>
    /// Create a ninepatch by cutting up the given texture into nine patches.
    /// The subsequent parameters define the 4 lines that will cut the texture
    /// region into 9 pieces.
    /// </summary>
    /// <param name="texture"> The texture to cut up. </param>
    /// <param name="left"> Pixels from left edge. </param>
    /// <param name="right"> Pixels from right edge. </param>
    /// <param name="top"> Pixels from top edge. </param>
    /// <param name="bottom"> Pixels from bottom edge. </param>
    public NinePatch( Texture2D texture, int left, int right, int top, int bottom )
        : this( new TextureRegion( texture ), left, right, top, bottom )
    {
    }

    /// <summary>
    /// Create a ninepatch by cutting up the given texture region into nine patches.
    /// The subsequent parameters define the 4 lines that will cut the texture region
    /// into 9 pieces.
    /// </summary>
    /// <param name="region"> The texture region to cut up. </param>
    /// <param name="left"> Pixels from left edge. </param>
    /// <param name="right"> Pixels from right edge. </param>
    /// <param name="top"> Pixels from top edge. </param>
    /// <param name="bottom"> Pixels from bottom edge.  </param>
    public NinePatch( TextureRegion region, int left, int right, int top, int bottom )
    {
        Guard.Against.Null( region );

        int middleWidth  = region.GetRegionWidth() - left - right;
        int middleHeight = region.GetRegionHeight() - top - bottom;
        var patches      = new TextureRegion?[ 9 ];

        if ( top > 0 )
        {
            if ( left > 0 )
            {
                patches[ PosTopLeft ] = new TextureRegion( region, 0, 0, left, top );
            }

            if ( middleWidth > 0 )
            {
                patches[ PosTopCenter ] = new TextureRegion( region, left, 0, middleWidth, top );
            }

            if ( right > 0 )
            {
                patches[ PosTopRight ] = new TextureRegion( region, left + middleWidth, 0, right, top );
            }
        }

        if ( middleHeight > 0 )
        {
            if ( left > 0 )
            {
                patches[ PosMiddleLeft ] = new TextureRegion( region, 0, top, left, middleHeight );
            }

            if ( middleWidth > 0 )
            {
                patches[ PosMiddleCenter ] = new TextureRegion( region, left, top, middleWidth, middleHeight );
            }

            if ( right > 0 )
            {
                patches[ PosMiddleRight ] = new TextureRegion( region, left + middleWidth, top, right, middleHeight );
            }
        }

        if ( bottom > 0 )
        {
            if ( left > 0 )
            {
                patches[ PosBottomLeft ] = new TextureRegion( region, 0, top + middleHeight, left, bottom );
            }

            if ( middleWidth > 0 )
            {
                patches[ PosBottomCenter ] = new TextureRegion( region, left, top + middleHeight, middleWidth, bottom );
            }

            if ( right > 0 )
            {
                patches[ PosBottomRight ] = new TextureRegion( region,
                                                               left + middleWidth,
                                                               top + middleHeight,
                                                               right,
                                                               bottom );
            }
        }

        // If split only vertical, move splits from right to center.
        if ( ( left == 0 ) && ( middleWidth == 0 ) )
        {
            patches[ PosTopCenter ]    = patches[ PosTopRight ];
            patches[ PosMiddleCenter ] = patches[ PosMiddleRight ];
            patches[ PosBottomCenter ] = patches[ PosBottomRight ];
            patches[ PosTopRight ]     = null;
            patches[ PosMiddleRight ]  = null;
            patches[ PosBottomRight ]  = null;
        }

        // If split only horizontal, move splits from bottom to center.
        if ( ( top == 0 ) && ( middleHeight == 0 ) )
        {
            patches[ PosMiddleLeft ]   = patches[ PosBottomLeft ];
            patches[ PosMiddleCenter ] = patches[ PosBottomCenter ];
            patches[ PosMiddleRight ]  = patches[ PosBottomRight ];
            patches[ PosBottomLeft ]   = null;
            patches[ PosBottomCenter ] = null;
            patches[ PosBottomRight ]  = null;
        }

        Load( patches );
    }

    /// <summary>
    /// Construct a degenerate ninepatch with only a center component.
    /// </summary>
    public NinePatch( Texture2D texture, Color color )
        : this( texture )
    {
        Color = color;
    }

    /// <summary>
    /// Construct a degenerate ninepatch with only a center component.
    /// </summary>
    public NinePatch( Texture2D texture )
        : this( new TextureRegion( texture ) )
    {
    }

    /// <summary>
    /// Construct a degenerate ninepatch with only a center component.
    /// </summary>
    public NinePatch( TextureRegion region, Color color )
        : this( region )
    {
        Color = color;
    }

    /// <summary>
    /// Construct a degenerate ninepatch with only a center component.
    /// </summary>
    /// <param name="region"> The texture region to use for the center component. </param>
    public NinePatch( TextureRegion region )
    {
        Load( [
            null, null, null,
            null, region, null,
            null, null, null
        ] );
    }

    /// <summary>
    /// Construct a nine patch from the given nine texture regions. The provided
    /// patches must be consistently sized (e.g., any left edge textures must have
    /// the same width, etc). Patches may be <tt>null</tt>. Patch indices are
    /// specified via the public members <see cref="TopLeft"/>, <see cref="TopCenter"/>,
    /// etc.
    /// </summary>
    public NinePatch( params TextureRegion?[] patches )
    {
        if ( patches is not { Length: 9 } )
        {
            throw new ArgumentException( "NinePatch needs nine TextureRegions" );
        }

        Load( patches );

        if ( ( ( patches[ PosTopLeft ] != null )
            && ( Math.Abs( patches[ PosTopLeft ]!.GetRegionWidth() - LeftWidth ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosMiddleLeft ] != null )
            && ( Math.Abs( patches[ PosMiddleLeft ]!.GetRegionWidth() - LeftWidth ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosBottomLeft ] != null )
            && ( Math.Abs( patches[ PosBottomLeft ]!.GetRegionWidth() - LeftWidth ) > NumberUtils.FloatTolerance ) ) )
        {
            throw new LughRuntimeException( "Left side patches must have the same width" );
        }

        if ( ( ( patches[ PosTopRight ] != null )
            && ( Math.Abs( patches[ PosTopRight ]!.GetRegionWidth() - RightWidth ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosMiddleRight ] != null )
            && ( Math.Abs( patches[ PosMiddleRight ]!.GetRegionWidth() - RightWidth ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosBottomRight ] != null )
            && ( Math.Abs( patches[ PosBottomRight ]!.GetRegionWidth() - RightWidth ) > NumberUtils.FloatTolerance ) ) )
        {
            throw new LughRuntimeException( "Right side patches must have the same width" );
        }

        if ( ( ( patches[ PosBottomLeft ] != null )
            && ( Math.Abs( patches[ PosBottomLeft ]!.GetRegionHeight() - BottomHeight ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosBottomCenter ] != null )
            && ( Math.Abs( patches[ PosBottomCenter ]!.GetRegionHeight() - BottomHeight )
               > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosBottomRight ] != null )
            && ( Math.Abs( patches[ PosBottomRight ]!.GetRegionHeight() - BottomHeight )
               > NumberUtils.FloatTolerance ) ) )
        {
            throw new LughRuntimeException( "Bottom side patches must have the same height" );
        }

        if ( ( ( patches[ PosTopLeft ] != null )
            && ( Math.Abs( patches[ PosTopLeft ]!.GetRegionHeight() - TopHeight ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosTopCenter ] != null )
            && ( Math.Abs( patches[ PosTopCenter ]!.GetRegionHeight() - TopHeight ) > NumberUtils.FloatTolerance ) )
          || ( ( patches[ PosTopRight ] != null )
            && ( Math.Abs( patches[ PosTopRight ]!.GetRegionHeight() - TopHeight ) > NumberUtils.FloatTolerance ) ) )
        {
            throw new LughRuntimeException( "Top side patches must have the same height" );
        }
    }

    /// <summary>
    /// Constructs a ninepatch from the supplied ninepatch.
    /// </summary>
    /// <param name="ninePatch"> The ninepatch to construct from. </param>
    public NinePatch( NinePatch ninePatch )
        : this( ninePatch, ninePatch.Color )
    {
    }

    /// <summary>
    /// Creates a ninepatch from the supplied ninepatch and sets
    /// it to the supplied Color.
    /// </summary>
    /// <param name="ninePatch"> The ninepatch to construct from. </param>
    /// <param name="color"> The color to set the ninepatch to. </param>
    public NinePatch( NinePatch ninePatch, Color color )
    {
        Texture = ninePatch.Texture;

        BottomLeft   = ninePatch.BottomLeft;
        BottomCenter = ninePatch.BottomCenter;
        BottomRight  = ninePatch.BottomRight;
        MiddleLeft   = ninePatch.MiddleLeft;
        MiddleCenter = ninePatch.MiddleCenter;
        MiddleRight  = ninePatch.MiddleRight;
        TopLeft      = ninePatch.TopLeft;
        TopCenter    = ninePatch.TopCenter;
        TopRight     = ninePatch.TopRight;

        LeftWidth    = ninePatch.LeftWidth;
        RightWidth   = ninePatch.RightWidth;
        MiddleWidth  = ninePatch.MiddleWidth;
        MiddleHeight = ninePatch.MiddleHeight;
        TopHeight    = ninePatch.TopHeight;
        BottomHeight = ninePatch.BottomHeight;

        _padLeft   = ninePatch._padLeft;
        _padTop    = ninePatch._padTop;
        _padBottom = ninePatch._padBottom;
        _padRight  = ninePatch._padRight;

        Vertices = new float[ ninePatch.Vertices.Length ];

        Array.Copy( ninePatch.Vertices,
                    0,
                    Vertices,
                    0,
                    ninePatch.Vertices.Length );

        Idx = ninePatch.Idx;
        Color.Set( color );
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="patches"></param>
    private void Load( IReadOnlyList< TextureRegion? > patches )
    {
        if ( patches[ PosBottomLeft ] != null )
        {
            BottomLeft   = Add( patches[ PosBottomLeft ], false, false );
            LeftWidth    = patches[ PosBottomLeft ]!.GetRegionWidth();
            BottomHeight = patches[ PosBottomLeft ]!.GetRegionHeight();
        }
        else
        {
            BottomLeft = -1;
        }

        if ( patches[ PosBottomCenter ] != null )
        {
            BottomCenter = Add( patches[ PosBottomCenter ],
                                ( patches[ PosBottomLeft ] != null ) || ( patches[ PosBottomRight ] != null ),
                                false );

            MiddleWidth  = Math.Max( MiddleWidth, patches[ PosBottomCenter ]!.GetRegionWidth() );
            BottomHeight = Math.Max( BottomHeight, patches[ PosBottomCenter ]!.GetRegionHeight() );
        }
        else
        {
            BottomCenter = -1;
        }

        if ( patches[ PosBottomRight ] != null )
        {
            BottomRight  = Add( patches[ PosBottomRight ], false, false );
            RightWidth   = Math.Max( RightWidth, patches[ PosBottomRight ]!.GetRegionWidth() );
            BottomHeight = Math.Max( BottomHeight, patches[ PosBottomRight ]!.GetRegionHeight() );
        }
        else
        {
            BottomRight = -1;
        }

        if ( patches[ PosMiddleLeft ] != null )
        {
            MiddleLeft = Add( patches[ PosMiddleLeft ],
                              false,
                              ( patches[ PosTopLeft ] != null ) || ( patches[ PosBottomLeft ] != null ) );

            LeftWidth    = Math.Max( LeftWidth, patches[ PosMiddleLeft ]!.GetRegionWidth() );
            MiddleHeight = Math.Max( MiddleHeight, patches[ PosMiddleLeft ]!.GetRegionHeight() );
        }
        else
        {
            MiddleLeft = -1;
        }

        if ( patches[ PosMiddleCenter ] != null )
        {
            MiddleCenter = Add( patches[ PosMiddleCenter ],
                                ( patches[ PosMiddleLeft ] != null ) || ( patches[ PosMiddleRight ] != null ),
                                ( patches[ PosTopCenter ] != null ) || ( patches[ PosBottomCenter ] != null ) );

            MiddleWidth  = Math.Max( MiddleWidth, patches[ PosMiddleCenter ]!.GetRegionWidth() );
            MiddleHeight = Math.Max( MiddleHeight, patches[ PosMiddleCenter ]!.GetRegionHeight() );
        }
        else
        {
            MiddleCenter = -1;
        }

        if ( patches[ PosMiddleRight ] != null )
        {
            MiddleRight = Add( patches[ PosMiddleRight ],
                               false,
                               ( patches[ PosTopRight ] != null ) || ( patches[ PosBottomRight ] != null ) );

            RightWidth   = Math.Max( RightWidth, patches[ PosMiddleRight ]!.GetRegionWidth() );
            MiddleHeight = Math.Max( MiddleHeight, patches[ PosMiddleRight ]!.GetRegionHeight() );
        }
        else
        {
            MiddleRight = -1;
        }

        if ( patches[ PosTopLeft ] != null )
        {
            TopLeft   = Add( patches[ PosTopLeft ], false, false );
            LeftWidth = Math.Max( LeftWidth, patches[ PosTopLeft ]!.GetRegionWidth() );
            TopHeight = Math.Max( TopHeight, patches[ PosTopLeft ]!.GetRegionHeight() );
        }
        else
        {
            TopLeft = -1;
        }

        if ( patches[ PosTopCenter ] != null )
        {
            TopCenter = Add( patches[ PosTopCenter ],
                             ( patches[ PosTopLeft ] != null )
                          || ( patches[ PosTopRight ] != null ),
                             false );

            MiddleWidth = Math.Max( MiddleWidth, patches[ PosTopCenter ]!.GetRegionWidth() );
            TopHeight   = Math.Max( TopHeight, patches[ PosTopCenter ]!.GetRegionHeight() );
        }
        else
        {
            TopCenter = -1;
        }

        if ( patches[ PosTopRight ] != null )
        {
            TopRight   = Add( patches[ PosTopRight ], false, false );
            RightWidth = Math.Max( RightWidth, patches[ PosTopRight ]!.GetRegionWidth() );
            TopHeight  = Math.Max( TopHeight, patches[ PosTopRight ]!.GetRegionHeight() );
        }
        else
        {
            TopRight = -1;
        }

        if ( Idx < Vertices.Length )
        {
            var newVertices = new float[ Idx ];

            Array.Copy( Vertices,
                        0,
                        newVertices,
                        0,
                        Idx );

            Vertices = newVertices;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="region"></param>
    /// <param name="isStretchW"></param>
    /// <param name="isStretchH"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private int Add( TextureRegion? region, bool isStretchW, bool isStretchH )
    {
        Guard.Against.Null( region );

        if ( Texture == null )
        {
            Texture = region.Texture;
        }
        else if ( Texture != region.Texture )
        {
            throw new ArgumentException( "All regions must be from the same texture." );
        }

        // Add half pixel offsets on stretchable dimensions to avoid color bleeding when GL_LINEAR
        // filtering is used for the texture. This nudges the texture coordinate to the center
        // of the texel where the neighboring pixel has 0% contribution in linear blending mode.
        float u  = region.U;
        float v  = region.V2;
        float u2 = region.U2;
        float v2 = region.V;

        if ( ( Texture?.MagFilter == TextureFilterMode.Linear )
          || ( Texture?.MinFilter == TextureFilterMode.Linear ) )
        {
            if ( isStretchW )
            {
                float halfTexelWidth = 0.5f * 1f / Texture.Width;
                u  += halfTexelWidth;
                u2 -= halfTexelWidth;
            }

            if ( isStretchH )
            {
                float halfTexelHeight = 0.5f * 1f / Texture.Height;
                v  -= halfTexelHeight;
                v2 += halfTexelHeight;
            }
        }

        int i = Idx;

        Vertices[ i + 3 ] = u;
        Vertices[ i + 4 ] = v;

        Vertices[ i + 8 ] = u;
        Vertices[ i + 9 ] = v2;

        Vertices[ i + 13 ] = u2;
        Vertices[ i + 14 ] = v2;

        Vertices[ i + 18 ] = u2;
        Vertices[ i + 19 ] = v;

        Idx += 20;

        return i;
    }

    /// <summary>
    /// Set the coordinates and color of a ninth of the patch.
    /// </summary>
    private void Set( int idx, float x, float y, float width, float height, float color )
    {
        float fx2 = x + width;
        float fy2 = y + height;

        Vertices[ idx ]     = x;
        Vertices[ idx + 1 ] = y;
        Vertices[ idx + 2 ] = color;

        Vertices[ idx + 5 ] = x;
        Vertices[ idx + 6 ] = fy2;
        Vertices[ idx + 7 ] = color;

        Vertices[ idx + 10 ] = fx2;
        Vertices[ idx + 11 ] = fy2;
        Vertices[ idx + 12 ] = color;

        Vertices[ idx + 15 ] = fx2;
        Vertices[ idx + 16 ] = y;
        Vertices[ idx + 17 ] = color;
    }

    private void PrepareVertices( IBatch batch, float x, float y, float width, float height )
    {
        float centerX      = x + LeftWidth;
        float centerY      = y + BottomHeight;
        float centerWidth  = width - RightWidth - LeftWidth;
        float centerHeight = height - TopHeight - BottomHeight;
        float rightX       = x + width - RightWidth;
        float topY         = y + height - TopHeight;
        float c            = _tmpDrawColor.Set( Color ).Mul( batch.Color ).ToFloatBitsAbgr();

        if ( BottomLeft != -1 )
        {
            Set( BottomLeft, x, y, LeftWidth, BottomHeight, c );
        }

        if ( BottomCenter != -1 )
        {
            Set( BottomCenter, centerX, y, centerWidth, BottomHeight, c );
        }

        if ( BottomRight != -1 )
        {
            Set( BottomRight, rightX, y, RightWidth, BottomHeight, c );
        }

        if ( MiddleLeft != -1 )
        {
            Set( MiddleLeft, x, centerY, LeftWidth, centerHeight, c );
        }

        if ( MiddleCenter != -1 )
        {
            Set( MiddleCenter, centerX, centerY, centerWidth, centerHeight, c );
        }

        if ( MiddleRight != -1 )
        {
            Set( MiddleRight, rightX, centerY, RightWidth, centerHeight, c );
        }

        if ( TopLeft != -1 )
        {
            Set( TopLeft, x, topY, LeftWidth, TopHeight, c );
        }

        if ( TopCenter != -1 )
        {
            Set( TopCenter, centerX, topY, centerWidth, TopHeight, c );
        }

        if ( TopRight != -1 )
        {
            Set( TopRight, rightX, topY, RightWidth, TopHeight, c );
        }
    }

    public void Draw( IBatch batch, float x, float y, float width, float height )
    {
        if ( Texture != null )
        {
            PrepareVertices( batch, x, y, width, height );
            batch.Draw( Texture, Vertices, 0, Idx );
        }
    }

    public void Draw( IBatch batch,
                      float x,
                      float y,
                      float originX,
                      float originY,
                      float width,
                      float height,
                      float scaleX,
                      float scaleY,
                      float rotation )
    {
        PrepareVertices( batch, x, y, width, height );

        float worldOriginX = x + originX, worldOriginY = y + originY;

        int     n        = Idx;
        float[] vertices = Vertices;

        if ( rotation != 0 )
        {
            for ( var i = 0; i < n; i += 5 )
            {
                float vx = ( vertices[ i ] - worldOriginX ) * scaleX;
                float vy = ( vertices[ i + 1 ] - worldOriginY ) * scaleY;

                float cos = MathUtils.CosDeg( rotation ), sin = MathUtils.SinDeg( rotation );

                vertices[ i ]     = ( cos * vx ) - ( sin * vy ) + worldOriginX;
                vertices[ i + 1 ] = ( sin * vx ) + ( cos * vy ) + worldOriginY;
            }
        }
        else if ( ( Math.Abs( scaleX - 1 ) > NumberUtils.FloatTolerance )
               || ( Math.Abs( scaleY - 1 ) > NumberUtils.FloatTolerance ) )
        {
            for ( var i = 0; i < n; i += 5 )
            {
                vertices[ i ]     = ( ( vertices[ i ] - worldOriginX ) * scaleX ) + worldOriginX;
                vertices[ i + 1 ] = ( ( vertices[ i + 1 ] - worldOriginY ) * scaleY ) + worldOriginY;
            }
        }

        if ( Texture != null )
        {
            batch.Draw( Texture, vertices, 0, n );
        }
    }

    /// <summary>
    /// Set the padding for content inside this ninepatch. By default the padding
    /// is set to match the exterior of the ninepatch, so the content should fit
    /// exactly within the middle patch.
    /// </summary>
    /// <param name="left"> The left padding amount. </param>
    /// <param name="right"> The right padding amount. </param>
    /// <param name="top"> The top padding amount. </param>
    /// <param name="bottom"> The bottom padding amount. </param>
    public void SetPadding( float left, float right, float top, float bottom )
    {
        PadLeft   = left;
        PadRight  = right;
        PadTop    = top;
        PadBottom = bottom;
    }

    /// <summary>
    /// Multiplies the top/left/bottom/right sizes and padding by the specified amount.
    /// </summary>
    /// <param name="scaleX"> The X scale amount. </param>
    /// <param name="scaleY"> The Y scale amount. </param>
    public void Scale( float scaleX, float scaleY )
    {
        LeftWidth    *= scaleX;
        RightWidth   *= scaleX;
        TopHeight    *= scaleY;
        BottomHeight *= scaleY;
        MiddleWidth  *= scaleX;
        MiddleHeight *= scaleY;

        if ( PadLeft is not -1f ) PadLeft    *= scaleX;
        if ( PadRight is not -1 ) PadRight   *= scaleX;
        if ( PadTop is not -1 ) PadTop       *= scaleY;
        if ( PadBottom is not -1 ) PadBottom *= scaleY;
    }

    /// <summary>
    /// The total width of the nine patch image.
    /// </summary>
    public float TotalWidth => LeftWidth + MiddleWidth + RightWidth;

    /// <summary>
    /// The total height of the nine patch image.
    /// </summary>
    public float TotalHeight => TopHeight + MiddleHeight + BottomHeight;
}

// ============================================================================
// ============================================================================
