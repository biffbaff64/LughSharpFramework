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
/// Defines a rectangular area of a texture. The coordinate system used has its
/// origin in the upper left corner with the x-axis pointing to the right and the
/// y axis pointing downwards.
/// </summary>
[PublicAPI]
public class TextureRegion : IDisposable
{
    /// <summary>
    /// Represents the texture associated with a texture region.
    /// </summary>
    public Texture2D? Texture { get; set; }

    // ========================================================================

    private int   _regionWidth;
    private int   _regionHeight;
    private float _u;
    private float _v;
    private float _u2;
    private float _v2;

    // ========================================================================

    /// <summary>
    /// Constructs a region that cannot be used until a texture and texture
    /// coordinates are set.
    /// </summary>
    public TextureRegion()
    {
    }

    /// <summary>
    /// Represents a portion of a texture, defined by specific coordinates, width,
    /// and height. Used for rendering only a subsection of the original texture.
    /// </summary>
    public TextureRegion( Texture2D? texture )
    {
        Texture = texture
               ?? throw new LughRuntimeException( "Cannot create TextureRegion from null texture." );

        SetRegion( 0, 0, texture.Width, texture.Height );
    }

    /// <summary>
    /// Represents a rectangular region of a texture, defining texture coordinates and dimensions. Can
    /// be used to sample a sub-section of a texture image for rendering.
    /// </summary>
    /// <param name="texture"> The texture from which to extract the region. </param>
    /// <param name="width">
    /// The width of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    /// <param name="height">
    /// The height of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    public TextureRegion( Texture2D? texture, int width, int height )
    {
        Texture = texture
               ?? throw new LughRuntimeException( "Cannot create TextureRegion from null texture." );

        SetRegion( 0, 0, width, height );
    }

    /// <summary>
    /// Represents a section of a texture, defined by specific coordinates and dimensions.
    /// Can be used to render a portion of the texture or to create sprite animations.
    /// </summary>
    /// <param name="texture"> The texture from which to extract the region. </param>
    /// <param name="x"> X coordinate of the bottom left corner of the region. </param>
    /// <param name="y"> Y coordinate of the bottom left corner of the region. </param>
    /// <param name="width">
    /// The width of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    /// <param name="height">
    /// The height of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    public TextureRegion( Texture2D? texture, int x, int y, int width, int height )
    {
        Texture = texture
               ?? throw new LughRuntimeException( "Cannot create TextureRegion from null texture." );

        SetRegion( x, y, width, height );
    }

    /// <summary>
    /// Represents a section of a texture, defined by specific coordinates and dimensions.
    /// Can be used to render a portion of the texture or to create sprite animations.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="u"></param>
    /// <param name="v"></param>
    /// <param name="u2"></param>
    /// <param name="v2"></param>
    /// <exception cref="LughRuntimeException"></exception>
    public TextureRegion( Texture2D? texture, float u, float v, float u2, float v2 )
    {
        Texture = texture
               ?? throw new LughRuntimeException( "Cannot create TextureRegion from null texture." );

        SetRegionSafe( u, v, u2, v2 );
    }

    /// <summary>
    /// Creates a new TextureRegion with the same texture and coordinates as the given region.
    /// Represents a rectangular region within a texture, with properties and methods
    /// for manipulation such as flipping, scrolling, and splitting.
    /// </summary>
    public TextureRegion( TextureRegion region )
    {
        SetRegion( region );
    }

    /// <summary>
    /// Represents a region of a texture, defined by specific coordinates and dimensions.
    /// Provides functionality to manipulate these regions, such as flipping, scrolling,
    /// or splitting them into tiles.
    /// </summary>
    public TextureRegion( TextureRegion region, int x, int y, int width, int height )
    {
        SetRegion( region, x, y, width, height );
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Sets texture region coordinates and calculates region dimensions,
    /// ensuring the texture is not null and applying modifications to UVs
    /// to avoid filtering artifacts for 1x1 regions.
    /// </summary>
    /// <param name="u">The u-coordinate of the region's bottom-left corner in texture space.</param>
    /// <param name="v">The v-coordinate of the region's bottom-left corner in texture space.</param>
    /// <param name="u2">The u-coordinate of the region's top-right corner in texture space.</param>
    /// <param name="v2">The v-coordinate of the region's top-right corner in texture space.</param>
    /// <exception cref="LughRuntimeException">Thrown if the texture is null.</exception>
    protected void SetRegionSafe( float u, float v, float u2, float v2 )
    {
        SetRegion( u, v, u2, v2 );
    }

    /// <summary>
    /// </summary>
    /// <param name="texture"></param>
    public void SetRegion( Texture2D texture )
    {
        Texture = texture;
        SetRegion( 0, 0, texture.Width, texture.Height );
    }

    /// <summary>
    /// </summary>
    /// <param name="region"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    public void SetRegion( TextureRegion region, int x, int y, int width, int height )
    {
        Texture = region.Texture;
        SetRegion( region.RegionX + x, region.RegionY + y, width, height );
    }

    /// <summary>
    /// Sets the texture region using pixel coordinates. Note that the V coordinates
    /// are inverted to match OpenGL's texture coordinate system where V=0 is at the
    /// bottom and V=1 is at the top. This ensures textures are not rendered upside down.
    /// </summary>
    /// <param name="x">The x-coordinate in pixels from the left edge of the texture.</param>
    /// <param name="y">The y-coordinate in pixels from the top edge of the texture.</param>
    /// <param name="width">The width of the region in pixels.</param>
    /// <param name="height">The height of the region in pixels.</param>
    /// <exception cref="LughRuntimeException">Thrown when Texture is null.</exception>
    public void SetRegion( int x, int y, int width, int height )
    {
        if ( Texture == null )
        {
            throw new LughRuntimeException( "Texture cannot be null" );
        }

        if ( height < 0 )
        {
            TraceLog.Debug( $"Negative height: {height}, this region will be Y flipped" );
        }

        float invTexWidth  = 1f / Texture.Width;
        float invTexHeight = 1f / Texture.Height;

        SetRegion
            (
             x * invTexWidth,
             y * invTexHeight,
             ( x + width ) * invTexWidth,
             ( y + height ) * invTexHeight
            );

        _regionWidth  = Math.Abs( width );
        _regionHeight = Math.Abs( height );
    }

    /// <summary>
    /// </summary>
    /// <param name="region"></param>
    public void SetRegion( TextureRegion? region )
    {
        if ( region == null )
        {
            throw new LughRuntimeException( "Cannot set TextureRegion to null" );
        }

        Texture = region.Texture;
        SetRegion( region.U, region.V, region.U2, region.V2 );
    }

    /// <summary>
    /// Sets the texture region using normalized texture coordinates. Note that the V coordinates
    /// are inverted to match OpenGL's texture coordinate system where V=0 is at the
    /// bottom and V=1 is at the top. This ensures textures are not rendered upside down.'
    /// </summary>
    public virtual void SetRegion( float u, float v, float u2, float v2 )
    {
        if ( Texture == null )
        {
            throw new LughRuntimeException( "Texture cannot be null" );
        }

        int texWidth  = Texture.Width;
        int texHeight = Texture.Height;

        _regionWidth  = ( int )Math.Round( Math.Abs( u2 - u ) * texWidth );
        _regionHeight = ( int )Math.Round( Math.Abs( v2 - v ) * texHeight );

        // For a 1x1 region, adjust UVs toward pixel center to avoid filtering
        // artifacts on AMD GPUs when drawing very stretched.
        if ( ( _regionWidth == 1 ) && ( _regionHeight == 1 ) )
        {
            float xAdjustment = 0.25f / texWidth;

            u  += xAdjustment;
            u2 -= xAdjustment;

            float yAdjustment = 0.25f / texHeight;

            v  += yAdjustment;
            v2 -= yAdjustment;
        }

        this.U  = u;
        this.V  = v;
        this.U2 = u2;
        this.V2 = v2;

        if ( V > V2 )
        {
            TraceLog.Debug( $"V: {V} > V2: {V2}, this region will be Y flipped" );
        }
    }

    /// <summary>
    /// Flips this TextureRegion horizontally, vertically, or both.
    /// </summary>
    /// <param name="x"> TRUE to flip horizontally. </param>
    /// <param name="y"> TRUE to flip vertically. </param>
    public virtual void Flip( bool x, bool y )
    {
        if ( x )
        {
            ( U, U2 ) = ( U2, U );
        }

        if ( y )
        {
            ( V, V2 ) = ( V2, V );
        }
    }

    /// <summary>
    /// Returns true if this TextureRegion is flipped horizontally.
    /// </summary>
    public virtual bool IsFlipX()
    {
        return U > U2;
    }

    /// <summary>
    /// Returns true if this TextureRegion is flipped vertically.
    /// </summary>
    public virtual bool IsFlipY()
    {
        return V > V2;
    }

    /// <summary>
    /// Offsets the region relative to the current region. Generally the regions size should be
    /// the entire size of the texture in the direction(s) it is scrolled.
    /// </summary>
    /// <param name="xAmount">The percentage to offset horizontally.</param>
    /// <param name="yAmount">
    /// The percentage to offset vertically. This is done in texture space, so up is negative.
    /// </param>
    public virtual void Scroll( float xAmount, float yAmount )
    {
        Guard.Against.Null( Texture );

        if ( xAmount != 0 )
        {
            float width = ( U2 - U ) * Texture.Width;

            U  = ( U + xAmount ) % 1f;
            U2 = U + ( width / Texture.Width );
        }

        if ( yAmount != 0 )
        {
            float height = ( V2 - V ) * Texture.Height;

            V  = ( V + yAmount ) % 1f;
            V2 = V + ( height / Texture.Height );
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="tileWidth"></param>
    /// <param name="tileHeight"></param>
    /// <returns></returns>
    public TextureRegion[] SplitInto( int tileWidth, int tileHeight )
    {
        int x      = RegionX;
        int y      = RegionY;
        int width  = _regionWidth;
        int height = _regionHeight;

        int rows = height / tileHeight;
        int cols = width / tileWidth;

        int targetTiles = rows * cols;

        int startX  = x;
        var tiles   = new TextureRegion[ targetTiles ];
        var tileNum = 0;

        for ( var row = 0; row < rows; row++, y += tileHeight )
        {
            x = startX;

            for ( var col = 0; col < cols; col++, x += tileWidth )
            {
                tiles[ tileNum++ ] = new TextureRegion( Texture, x, y, tileWidth, tileHeight );
            }
        }

        return tiles;
    }

    /// <summary>
    /// Helper function to create tiles out of this TextureRegion starting from the
    /// top left corner going to the right and ending at the bottom right corner.
    /// Only complete tiles will be returned so if the region's width or height are
    /// not a multiple of the tile width and height not all of the region will be
    /// used. This will not work on texture regions returned form a TextureAtlas that
    /// either have whitespace removed or where flipped before the region is split.
    /// </summary>
    /// <param name="tileWidth">Required tile's width in pixels.</param>
    /// <param name="tileHeight">Required tile's height in pixels.</param>
    /// <returns>A 2D array of TextureRegions index by [row, column].</returns>
    public TextureRegion[ , ] Split( int tileWidth, int tileHeight )
    {
        int x      = RegionX;
        int y      = RegionY;
        int width  = _regionWidth;
        int height = _regionHeight;

        int rows = height / tileHeight;
        int cols = width / tileWidth;

        int startX = x;
        var tiles  = new TextureRegion[ rows, cols ];

        for ( var row = 0; row < rows; row++, y += tileHeight )
        {
            x = startX;

            for ( var col = 0; col < cols; col++, x += tileWidth )
            {
                tiles[ row, col ] = new TextureRegion( Texture, x, y, tileWidth, tileHeight );
            }
        }

        return tiles;
    }

    /// <summary>
    /// Helper function to create tiles out of the given Texture starting from the
    /// top left corner going to the right and ending at the bottom right corner.
    /// Only complete tiles will be returned so if the texture's width or height are
    /// not a multiple of the tile width and height not all of the texture will be used.
    /// </summary>
    /// <param name="texture">The texture to split.</param>
    /// <param name="tileWidth">Required tile's width in pixels.</param>
    /// <param name="tileHeight">Required tile's height in pixels.</param>
    /// <returns>A 2D array of TextureRegions index by [row, column].</returns>
    public static TextureRegion[ , ] Split( Texture2D texture, int tileWidth, int tileHeight )
    {
        var region = new TextureRegion( texture );

        return region.Split( tileWidth, tileHeight );
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Represents the horizontal texture coordinate of the region's
    /// starting point in the texture.
    /// </summary>
    public virtual float U
    {
        get => _u;
        set => _u = value;
    }

    public virtual void SetU( float u )
    {
        _u = u;

        if ( Texture != null )
        {
            _regionWidth = ( int )Math.Round( Math.Abs( U2 - u ) * Texture.Width );
        }
    }

    /// <summary>
    /// Represents the texture coordinate on the horizontal axis of the
    /// bottom-right corner of the texture region.
    /// </summary>
    public virtual float U2
    {
        get => _u2;
        set => _u2 = value;
    }

    public virtual void SetU2( float u2 )
    {
        _u2 = u2;

        if ( Texture != null )
        {
            _regionHeight = ( int )Math.Round( Math.Abs( u2 - U ) * Texture.Height );
        }
    }

    /// <summary>
    /// Represents the vertical coordinate of a texture region in normalized
    /// texture space.
    /// </summary>
    public virtual float V
    {
        get => _v;
        set => _v = value;
    }

    public virtual void SetV( float v )
    {
        _v = v;

        if ( Texture != null )
        {
            _regionHeight = ( int )Math.Round( Math.Abs( V2 - v ) * Texture.Height );
        }
    }

    /// <summary>
    /// Represents the V2 coordinate of a texture region.
    /// This property typically corresponds to the vertical texture coordinate
    /// used for rendering operations in graphical systems.
    /// The specific usage of this coordinate may vary depending on the rendering context.
    /// </summary>
    public virtual float V2
    {
        get => _v2;
        set => _v2 = value;
    }

    public virtual void SetV2( float v2 )
    {
        _v2 = v2;

        if ( Texture != null )
        {
            _regionWidth = ( int )Math.Round( Math.Abs( v2 - V ) * Texture.Height );
        }
    }

    /// <summary>
    /// </summary>
    public int RegionX
    {
        get
        {
            if ( ( Texture == null ) || ( Texture.Width == 0 ) )
            {
                // Handle cases where Texture or its Width is not valid yet
                TraceLog.Debug( "Texture, or its Width, is not valid yet" );

                return 0;
            }

            return ( int )Math.Round( U * Texture.Width );
        }
        set
        {
            if ( Texture != null )
            {
                SetU( value / ( float )Texture.Width );
            }
        }
    }

    /// <summary>
    /// </summary>
    public int RegionY
    {
        get
        {
            if ( ( Texture == null ) || ( Texture.Height == 0 ) )
            {
                // Handle cases where Texture or its Height is not valid yet
                TraceLog.Debug( "Texture, or its Height, is not valid yet" );

                return 0;
            }

            return ( int )Math.Round( V * Texture.Height );
        }
        set
        {
            if ( Texture != null )
            {
                SetV( value / ( float )Texture.Height );
            }
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// This TextureRegions Width property.
    /// </summary>
    public int GetRegionWidth()
    {
        return _regionWidth;
    }

    public void SetRegionWidth( int width )
    {
        _regionWidth = width;
    }

    /// <summary>
    /// Adjusts the width of the texture region to match the specified desired width.
    /// Updates the U and U2 coordinates of the region based on the desired width and flipping mode.
    /// </summary>
    /// <param name="desiredRegionWidth">The desired width of the texture region, in pixels.</param>
    /// <param name="isFlipX">Specifies whether the region should be flipped horizontally.</param>
    public void SetRegionWidth( int desiredRegionWidth, bool isFlipX )
    {
        if ( ( Texture == null ) || ( Texture.Width == 0 ) )
        {
            // Handle cases where Texture or its Width is not valid yet
            return;
        }

        // Calculate the difference in U coordinates needed
        float uDiff = ( float )desiredRegionWidth / Texture.Width;

        if ( isFlipX )
        {
            // Adjust U based on U2 and desired height
            U = U2 + uDiff; // Use the property setter for U
        }
        else
        {
            // Adjust U2 based on U and desired height
            U2 = U + uDiff; // Use the property setter for U2
        }

        // The property setters for U/U2 will then implicitly update RegionWidth
        // when its getter is called.
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// This TextureRegions Height property.
    /// </summary>
    public int GetRegionHeight()
    {
        return _regionHeight;
    }

    public void SetRegionHeight( int height )
    {
        _regionHeight = height;
    }

    /// <summary>
    /// Sets the height of the texture region and optionally flips the vertical coordinate.
    /// </summary>
    /// <param name="desiredRegionHeight">The desired height of the texture region in pixels.</param>
    /// <param name="isFlipY">Indicates whether the vertical coordinate (V) should be flipped.</param>
    public void SetRegionHeight( int desiredRegionHeight, bool isFlipY )
    {
        if ( ( Texture == null ) || ( Texture.Height == 0 ) )
        {
            // Handle cases where Texture or its Height is not valid yet
            return;
        }

        // Calculate the difference in V coordinates needed
        float vDiff = ( float )desiredRegionHeight / Texture.Height;

        if ( isFlipY )
        {
            // Adjust V based on V2 and desired height
            V = V2 + vDiff; // Use the property setter for V
        }
        else
        {
            // Adjust V2 based on V and desired height
            V2 = V + vDiff; // Use the property setter for V2
        }

        // The property setters for V/V2 will then implicitly update RegionHeight
        // when its getter is called.
    }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        return $"Width: {_regionWidth}, Height: {_regionHeight}, U: {U}, V: {V}, U2: {U2}, V2: {V2}";
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Texture?.Dispose();

        GC.SuppressFinalize( this );
    }
}

// ========================================================================
// ========================================================================
