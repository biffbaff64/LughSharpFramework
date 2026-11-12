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

using LughSharp.Source.Graphics.Images;

using Rectangle = LughSharp.Source.Maths.Rectangle;

namespace LughSharp.Source.Graphics.G2D;

/// <summary>
/// Represents a 2D sprite that can be drawn using a <see cref="Texture2D"/> or
/// a <see cref="TextureRegion"/>. A Sprite2D contains properties such as position,
/// size, scale, rotation, and color, and provides methods to manipulate and control
/// its rendering.
/// </summary>
[PublicAPI]
public class Sprite2D : TextureRegion
{
    public const int VertexSize = ( 2 + 1 + 2 );
    public const int SpriteSize = ( 4 * VertexSize );

    // ========================================================================

    /// <summary>
    /// The vertex data of the sprite, represented as a float array.
    /// This array contains positional, color, and texture coordinate information
    /// for each of the sprite's four corners.
    /// </summary>
    public float[] Vertices { get; set; } = new float[ SpriteSize ];

    /// <summary>
    /// The width of the sprite, in pixels, not accounting for scale.
    /// </summary>
    public virtual float Width { get; set; }

    /// <summary>
    /// The height of the sprite, in pixels, not accounting for scale.
    /// </summary>
    public virtual float Height { get; set; }

    /// <summary>
    /// The origin influences <see cref="SetPosition(float, float)"/>,
    /// <see cref="Rotation"/> and the expansion direction of scaling
    /// <see cref="SetScale(float, float)"/>
    /// </summary>
    public virtual float OriginX { get; set; }

    /// <summary>
    /// The origin influences <see cref="SetPosition(float, float)"/>,
    /// <see cref="Rotation"/> and the expansion direction of scaling
    /// <see cref="SetScale(float, float)"/>
    /// </summary>
    public virtual float OriginY { get; set; }

    /// <summary>
    /// X scale of the sprite, independent of size set
    /// by <see cref="SetSize(float, float)"/>
    /// </summary>
    public virtual float ScaleX { get; set; } = 1f;

    /// <summary>
    /// Y scale of the sprite, independent of size set
    /// by <see cref="SetSize(float, float)"/>
    /// </summary>
    public virtual float ScaleY { get; set; } = 1f;

    // ========================================================================

    private Rectangle? _bounds;
    private float      _x;
    private float      _y;
    private bool       _isDirty     = true;
    private Color      _color       = Color.White;
    private float      _packedColor = Color.WhiteFloatBits;

    // ========================================================================

    /// <summary>
    /// Creates an uninitialized sprite. The sprite will need a texture region
    /// and bounds set before it can be drawn.
    /// </summary>
    public Sprite2D()
    {
        SetColorUnchecked( Color.White );
    }

    /// <summary>
    /// Creates a sprite with width, height, and texture region equal to the
    /// size of the texture.
    /// </summary>
    public Sprite2D( Texture2D texture )
        : this( texture, 0, 0, texture.Width, texture.Height )
    {
    }

    /// <summary>
    /// Creates a sprite with width, height, and texture region equal to the
    /// specified size. The texture region's upper left corner will be 0,0.
    /// </summary>
    /// <param name="texture"> The source texture. </param>
    /// <param name="srcWidth">
    /// The width of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    /// <param name="srcHeight">
    /// The height of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    public Sprite2D( Texture2D texture, int srcWidth, int srcHeight )
        : this( texture, 0, 0, srcWidth, srcHeight )
    {
    }

    /// <summary>
    /// Creates a sprite with width, height, and texture region equal to the
    /// specified size.
    /// </summary>
    /// <param name="texture"> The source texture. </param>
    /// <param name="srcX"> X coordinate of the source region (bottom left corner). </param>
    /// <param name="srcY"> Y coordinate of the source region (bottom left corner). </param>
    /// <param name="srcWidth">
    /// The width of the texture region, may be negative to flip the sprite when drawn.
    /// </param>
    /// <param name="srcHeight">
    /// The height of the texture region, may be negative to flip the sprite when drawn.
    /// </param>
    public Sprite2D( Texture2D? texture, int srcX, int srcY, int srcWidth, int srcHeight )
    {
        Texture = texture ?? throw new ArgumentException( "texture cannot be null." );

        SetRegion( srcX, srcY, srcWidth, srcHeight );
        SetColorUnchecked( Color.White );

        SetSizeAndOrigin( Math.Abs( srcWidth ), Math.Abs( srcHeight ) );
    }

    /// <summary>
    /// Creates a sprite based on a specific TextureRegion. The new sprite's region
    /// is a copy of the parameter region - altering one does not affect the other.
    /// </summary>
    public Sprite2D( TextureRegion region )
    {
        SetRegion( region, 0, 0, region.GetRegionWidth(), region.GetRegionHeight() );
        SetColorUnchecked( Color.White );

        SetSizeAndOrigin( region.GetRegionWidth(), region.GetRegionHeight() );
    }

    /// <summary>
    /// Creates a sprite with width, height, and texture region equal to the
    /// specified size, relative to specified sprite's texture region.
    /// </summary>
    /// <param name="region"></param>
    /// <param name="srcX"></param>
    /// <param name="srcY"></param>
    /// <param name="srcWidth">
    /// The width of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    /// <param name="srcHeight">
    /// The height of the texture region. May be negative to flip the sprite when drawn.
    /// </param>
    public Sprite2D( TextureRegion region, int srcX, int srcY, int srcWidth, int srcHeight )
    {
        SetRegion( region, srcX, srcY, srcWidth, srcHeight );
        SetColorUnchecked( Color.White );

        SetSizeAndOrigin( Math.Abs( srcWidth ), Math.Abs( srcHeight ) );
    }

    /// <summary>
    /// Creates a sprite that is a copy in every way of the specified sprite.
    /// </summary>
    public Sprite2D( Sprite2D sprite )
    {
        Clone( sprite );
    }

    /// <summary>
    /// Sets the size and origin of the sprite based on the provided width and height.
    /// The origin is set to the center of the sprite.
    /// </summary>
    /// <param name="srcWidth">The width of the sprite in pixels.</param>
    /// <param name="srcHeight">The height of the sprite in pixels.</param>
    private void SetSizeAndOrigin( int srcWidth, int srcHeight )
    {
        SetSize( srcWidth, srcHeight );
        SetOrigin( srcWidth / 2f, srcHeight / 2f );
    }

    /// <summary>
    /// Updates the texture region coordinates for this sprite. This determines
    /// which portion of the texture is used when rendering the sprite. The method
    /// modifies the UV coordinates stored in the sprite's vertex data array.
    /// </summary>
    /// <param name="u">The U coordinate of the top-left corner of the region.</param>
    /// <param name="v">The V coordinate of the top-left corner of the region.</param>
    /// <param name="u2">The U coordinate of the bottom-right corner of the region.</param>
    /// <param name="v2">The V coordinate of the bottom-right corner of the region.</param>
    public override void SetRegion( float u, float v, float u2, float v2 )
    {
        base.SetRegion( u, v, u2, v2 );

        Vertices[ IBatch.U1 ] = u;
        Vertices[ IBatch.V1 ] = v2;

        Vertices[ IBatch.U2 ] = u;
        Vertices[ IBatch.V2 ] = v;

        Vertices[ IBatch.U3 ] = u2;
        Vertices[ IBatch.V3 ] = v;

        Vertices[ IBatch.U4 ] = u2;
        Vertices[ IBatch.V4 ] = v2;
    }

    /// <summary>
    /// Make this sprite a copy in every way of the specified sprite
    /// Sets the properties of this Sprite to match those of the provided Sprite.
    /// </summary>
    /// <param name="sprite">The Sprite whose properties will be copied.</param>
    /// <exception cref="ArgumentNullException">Thrown if the provided sprite is null.</exception>
    public virtual void Set( Sprite2D sprite )
    {
        Clone( sprite );
    }

    /// <summary>
    /// Copies the properties and state from the specified source sprite into the current sprite.
    /// </summary>
    /// <param name="sprite">The source <see cref="Sprite2D"/> to copy data from. Must not be null.</param>
    /// <exception cref="InvalidOperationException">Thrown when the vertices array cannot be copied.</exception>
    private void Clone( Sprite2D sprite )
    {
        Guard.Against.Null( sprite );

        try
        {
            Array.Copy( sprite.Vertices, 0, Vertices, 0, SpriteSize );
        }
        catch ( ArgumentException ex )
        {
            throw new InvalidOperationException( "Failed to copy vertices array.", ex );
        }

        Texture  = sprite.Texture;
        U        = sprite.U;
        V        = sprite.V;
        U2       = sprite.U2;
        V2       = sprite.V2;
        _x       = sprite.GetX();
        _y       = sprite.GetY();
        Width    = sprite.Width;
        Height   = sprite.Height;
        OriginX  = sprite.OriginX;
        OriginY  = sprite.OriginY;
        Rotation = sprite.Rotation;
        ScaleX   = sprite.ScaleX;
        ScaleY   = sprite.ScaleY;
        _isDirty = sprite._isDirty;

        _color.Set( sprite.GetColor() );

        SetRegionWidth( sprite.GetRegionWidth() );
        SetRegionHeight( sprite.GetRegionHeight() );
    }
    
    /// <summary>
    /// Sets the position and size of the sprite when drawn, before scaling and
    /// rotation are applied, using the current values for <c>X</c>, <c>Y</c>,
    /// <c>Width</c>, and <c>Height</c>. If origin, rotation, or scale are changed,
    /// it is slightly more efficient to set the bounds after those operations.
    /// </summary>
    public virtual void SetBounds()
    {
        SetBounds( _x, _y, Width, Height );
    }

    /// <summary>
    /// Sets the position and size of the sprite when drawn, before scaling
    /// and rotation are applied. If origin, rotation, or scale are changed,
    /// it is slightly more efficient to set the bounds after those operations.
    /// </summary>
    public virtual void SetBounds( float x, float y, float width, float height )
    {
        _x     = x;
        _y     = y;
        Width  = width;
        Height = height;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        float x2 = x + width;
        float y2 = y + height;

        Vertices[ IBatch.X1 ] = x; // Bottom left
        Vertices[ IBatch.Y1 ] = y;

        Vertices[ IBatch.X2 ] = x; // Top left
        Vertices[ IBatch.Y2 ] = y2;

        Vertices[ IBatch.X3 ] = x2; // Top right
        Vertices[ IBatch.Y3 ] = y2;

        Vertices[ IBatch.X4 ] = x2; // Bottom right
        Vertices[ IBatch.Y4 ] = y;
    }

    /// <summary>
    /// Sets the size of the sprite when drawn, before scaling and rotation are
    /// applied. If origin, rotation, or scale are changed, it is slightly more
    /// efficient to set the size after those operations.
    /// <para>
    /// If both position and size are to be changed, it is better to use
    /// <see cref="SetBounds(float, float, float, float)"/>.
    /// </para>
    /// </summary>
    public virtual void SetSize( float width, float height )
    {
        Width  = width;
        Height = height;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        float x2 = _x + width;
        float y2 = _y + height;

        Vertices[ IBatch.X1 ] = _x; // Bottom left
        Vertices[ IBatch.Y1 ] = _y;

        Vertices[ IBatch.X2 ] = _x; // Top left
        Vertices[ IBatch.Y2 ] = y2;

        Vertices[ IBatch.X3 ] = x2; // Top right
        Vertices[ IBatch.Y3 ] = y2;

        Vertices[ IBatch.X4 ] = x2; // Bottom right
        Vertices[ IBatch.Y4 ] = _y;
    }

    /// <summary>
    /// Sets the position where the sprite will be drawn. If origin, rotation,
    /// or scale are changed, it is slightly more efficient to set the position
    /// after those operations. If both position and size are to be changed,
    /// it is better to use <see cref="SetBounds(float, float, float, float)"/>.
    /// </summary>
    public virtual void SetPosition( Vector2 position )
    {
        SetPosition( position.X, position.Y );
    }

    /// <summary>
    /// Sets the position where the sprite will be drawn. If origin, rotation,
    /// or scale are changed, it is slightly more efficient to set the position
    /// after those operations. If both position and size are to be changed,
    /// it is better to use <see cref="SetBounds(float, float, float, float)"/>.
    /// </summary>
    public virtual void SetPosition( float x, float y )
    {
        _x = x;
        _y = y;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        float x2 = x + Width;
        float y2 = y + Height;

        Vertices[ IBatch.X1 ] = x; // Bottom left
        Vertices[ IBatch.Y1 ] = y;

        Vertices[ IBatch.X2 ] = x; // Top left
        Vertices[ IBatch.Y2 ] = y2;

        Vertices[ IBatch.X3 ] = x2; // Top right
        Vertices[ IBatch.Y3 ] = y2;

        Vertices[ IBatch.X4 ] = x2; // Bottom right
        Vertices[ IBatch.Y4 ] = y;
    }

    /// <summary>
    /// Sets the position where the sprite will be drawn, relative to its current origin.
    /// </summary>
    public virtual void SetOriginBasedPosition( float x, float y )
    {
        SetPosition( x - OriginX, y - OriginY );
    }

    /// <summary>
    /// Sets the position so that the sprite is centered on (x, y)
    /// </summary>
    public virtual void SetCenter( float x, float y )
    {
        SetPosition( x - ( Width / 2 ), y - ( Height / 2 ) );
    }

    /// <summary>
    /// Sets the x position so that it is centered on the given x parameter
    /// </summary>
    public virtual void SetCenterX( float value )
    {
        _x = value - ( Width / 2 );
    }

    /// <summary>
    /// Sets the y position so that it is centered on the given y parameter
    /// </summary>
    public virtual void SetCenterY( float value )
    {
        _y = value - ( Height / 2 );
    }

    /// <summary>
    /// Sets the x position relative to the current position where the sprite will
    /// be drawn. If origin, rotation, or scale are changed, it is slightly more
    /// efficient to translate after those operations.
    /// </summary>
    public virtual void TranslateX( float xAmount )
    {
        _x += xAmount;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        Vertices[ IBatch.X1 ] += xAmount;
        Vertices[ IBatch.X2 ] += xAmount;
        Vertices[ IBatch.X3 ] += xAmount;
        Vertices[ IBatch.X4 ] += xAmount;
    }

    /// <summary>
    /// Sets the y position relative to the current position where the sprite will
    /// be drawn. If origin, rotation, or scale are changed, it is slightly more
    /// efficient to translate after those operations.
    /// </summary>
    public virtual void TranslateY( float yAmount )
    {
        _y += yAmount;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        Vertices[ IBatch.Y1 ] += yAmount;
        Vertices[ IBatch.Y2 ] += yAmount;
        Vertices[ IBatch.Y3 ] += yAmount;
        Vertices[ IBatch.Y4 ] += yAmount;
    }

    /// <summary>
    /// Sets the position relative to the current position where the sprite will
    /// be drawn. If origin, rotation, or scale are changed, it is slightly more
    /// efficient to translate after those operations.
    /// </summary>
    public virtual void Translate( float xAmount, float yAmount )
    {
        _x += xAmount;
        _y += yAmount;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        Vertices[ IBatch.X1 ] += xAmount; // Bottom left
        Vertices[ IBatch.Y1 ] += yAmount;

        Vertices[ IBatch.X2 ] += xAmount; // Top left
        Vertices[ IBatch.Y2 ] += yAmount;

        Vertices[ IBatch.X3 ] += xAmount; // Top right
        Vertices[ IBatch.Y3 ] += yAmount;

        Vertices[ IBatch.X4 ] += xAmount; // Bottom right
        Vertices[ IBatch.Y4 ] += yAmount;
    }

    /// <summary>
    /// Sets the origin in relation to the sprite's position for scaling and rotation.
    /// </summary>
    public virtual void SetOrigin( float originX, float originY )
    {
        OriginX  = originX;
        OriginY  = originY;
        _isDirty = true;
    }

    /// <summary>
    /// Place origin in the center of the sprite
    /// </summary>
    public virtual void SetOriginCenter()
    {
        OriginX  = Width / 2;
        OriginY  = Height / 2;
        _isDirty = true;
    }

    /// <summary>
    /// Sets the sprite's rotation in degrees relative to the current rotation.
    /// Rotation is centered on the origin set in <see cref="SetOrigin(float, float)"/>
    /// </summary>
    public virtual void Rotate( float degrees )
    {
        if ( degrees == 0 )
        {
            return;
        }

        Rotation += degrees;
        _isDirty =  true;
    }

    /// <summary>
    /// Rotates this sprite 90 degrees in-place by rotating the texture coordinates.
    /// This rotation is unaffected by <see cref="Rotation"/> and
    /// <see cref="Rotate(float)"/>.
    /// </summary>
    public virtual void Rotate90( bool clockwise )
    {
        if ( clockwise )
        {
            float temp = Vertices[ IBatch.V1 ];

            Vertices[ IBatch.V1 ] = Vertices[ IBatch.V4 ];
            Vertices[ IBatch.V4 ] = Vertices[ IBatch.V3 ];
            Vertices[ IBatch.V3 ] = Vertices[ IBatch.V2 ];
            Vertices[ IBatch.V2 ] = temp;

            temp = Vertices[ IBatch.U1 ];

            Vertices[ IBatch.U1 ] = Vertices[ IBatch.U4 ];
            Vertices[ IBatch.U4 ] = Vertices[ IBatch.U3 ];
            Vertices[ IBatch.U3 ] = Vertices[ IBatch.U2 ];
            Vertices[ IBatch.U2 ] = temp;
        }
        else
        {
            float temp = Vertices[ IBatch.V1 ];

            Vertices[ IBatch.V1 ] = Vertices[ IBatch.V2 ];
            Vertices[ IBatch.V2 ] = Vertices[ IBatch.V3 ];
            Vertices[ IBatch.V3 ] = Vertices[ IBatch.V4 ];
            Vertices[ IBatch.V4 ] = temp;

            temp = Vertices[ IBatch.U1 ];

            Vertices[ IBatch.U1 ] = Vertices[ IBatch.U2 ];
            Vertices[ IBatch.U2 ] = Vertices[ IBatch.U3 ];
            Vertices[ IBatch.U3 ] = Vertices[ IBatch.U4 ];
            Vertices[ IBatch.U4 ] = temp;
        }
    }

    /// <summary>
    /// Sets the sprite's scale for both X and Y uniformly. The sprite scales
    /// out from the origin. This will not affect the values returned by
    /// <see cref="Width"/> and <see cref="Height"/>
    /// </summary>
    public virtual void SetScale( float scaleXY )
    {
        ScaleX   = scaleXY;
        ScaleY   = scaleXY;
        _isDirty = true;
    }

    /// <summary>
    /// Sets the sprite's scale for both X and Y. The sprite scales out from
    /// the origin. This will not affect the values returned by
    /// <see cref="Width"/> and <see cref="Height"/>
    /// </summary>
    public virtual void SetScale( float scaleX, float scaleY )
    {
        ScaleX   = scaleX;
        ScaleY   = scaleY;
        _isDirty = true;
    }

    /// <summary>
    /// Sets the sprite's scale relative to the current scale. for example:
    /// <c>original scale 2 -> sprite.scale(4) -> final scale 6.</c>
    /// <para>
    /// The sprite scales out from the origin. This will not affect the values
    /// returned by <see cref="Width"/> and <see cref="Height"/>
    /// </para>
    /// </summary>
    public virtual void AddScale( float amount )
    {
        ScaleX   += amount;
        ScaleY   += amount;
        _isDirty =  true;
    }

    /// <summary>
    /// Returns the packed vertices, colors, and texture coordinates
    /// for this sprite.
    /// </summary>
    public virtual float[] GetVertices()
    {
        if ( !_isDirty )
        {
            return Vertices;
        }

        _isDirty = false;

        float originX = Width / 2f;
        float originY = Height / 2f;

        // Local corners relative to center
        float localX1      = -originX;
        float localY1      = -originY;
        float localX2      = localX1 + Width;
        float localY2      = localY1 + Height;
        float worldOriginX = _x - localX1;
        float worldOriginY = _y - localY1;

        if ( ScaleX is not 1 || ScaleY is not 1 )
        {
            localX1 *= ScaleX;
            localY1 *= ScaleY;
            localX2 *= ScaleX;
            localY2 *= ScaleY;
        }

        if ( Rotation != 0 )
        {
            float cos = MathUtils.CosDeg( Rotation );
            float sin = MathUtils.SinDeg( Rotation );

            float localXCos  = localX1 * cos;
            float localXSin  = localX1 * sin;
            float localYCos  = localY1 * cos;
            float localYSin  = localY1 * sin;
            float localX2Cos = localX2 * cos;
            float localX2Sin = localX2 * sin;
            float localY2Cos = localY2 * cos;
            float localY2Sin = localY2 * sin;

            float x1 = localXCos - localYSin + worldOriginX;
            float y1 = localYCos + localXSin + worldOriginY;
            Vertices[ IBatch.X1 ] = x1;
            Vertices[ IBatch.Y1 ] = y1;

            float x2 = localXCos - localY2Sin + worldOriginX;
            float y2 = localY2Cos + localXSin + worldOriginY;
            Vertices[ IBatch.X2 ] = x2;
            Vertices[ IBatch.Y2 ] = y2;

            float x3 = localX2Cos - localY2Sin + worldOriginX;
            float y3 = localY2Cos + localX2Sin + worldOriginY;
            Vertices[ IBatch.X3 ] = x3;
            Vertices[ IBatch.Y3 ] = y3;

            Vertices[ IBatch.X4 ] = x1 + ( x3 - x2 );
            Vertices[ IBatch.Y4 ] = y3 - ( y2 - y1 );
        }
        else
        {
            float x1 = localX1 + worldOriginX;
            float y1 = localY1 + worldOriginY;
            float x2 = localX2 + worldOriginX;
            float y2 = localY2 + worldOriginY;

            Vertices[ IBatch.X1 ] = x1;
            Vertices[ IBatch.Y1 ] = y1;
            Vertices[ IBatch.X2 ] = x1;
            Vertices[ IBatch.Y2 ] = y2;
            Vertices[ IBatch.X3 ] = x2;
            Vertices[ IBatch.Y3 ] = y2;
            Vertices[ IBatch.X4 ] = x2;
            Vertices[ IBatch.Y4 ] = y1;
        }

        return Vertices;
    }

    /// <summary>
    /// Draws the sprite using the specified batch. This method must be called to render
    /// the sprite on the screen. It sends the vertices data to the batch, which handles
    /// the drawing process.
    /// </summary>
    /// <param name="batch">
    /// The batch used to draw the sprite. It must be an implementation of the <see cref="IBatch"/>
    /// interface and should be properly initialized beforehand.
    /// </param>
    public virtual void Draw( IBatch batch )
    {
        if ( Texture != null )
        {
            batch.Draw( Texture, GetVertices(), 0, SpriteSize );
        }
    }

    /// <summary>
    /// Draws the sprite using the specified batch. This method must be called to render
    /// the sprite on the screen. It sends the vertices data to the batch, which handles
    /// the drawing process.
    /// </summary>
    /// <param name="batch">
    /// The batch used to draw the sprite. It must be an implementation of the <see cref="IBatch"/>
    /// interface and should be properly initialized beforehand.
    /// </param>
    /// <param name="alphaModulation"> The alpha modulation value to apply to the sprite's color. </param>
    public virtual void Draw( IBatch batch, float alphaModulation )
    {
        float oldAlpha = Alpha;

        Alpha = oldAlpha * alphaModulation;

        Draw( batch );

        Alpha = oldAlpha;
    }

    /// <summary>
    /// Set the sprite's flip state regardless of current condition.
    /// </summary>
    /// <param name="flipx"> the desired horizontal flip state </param>
    /// <param name="flipy"> the desired vertical flip state  </param>
    public virtual void SetFlip( bool flipx, bool flipy )
    {
        var performX = false;
        var performY = false;

        if ( IsFlipX() != flipx )
        {
            performX = true;
        }

        if ( IsFlipY() != flipy )
        {
            performY = true;
        }

        Flip( performX, performY );
    }

    /// <summary>
    /// Flips the sprite along the specified axes. If the sprite is already flipped
    /// on the given axis, no changes are made.
    /// </summary>
    /// <param name="flipx">If true, flips the sprite horizontally.</param>
    /// <param name="flipy">If true, flips the sprite vertically.</param>
    public override void Flip( bool flipx, bool flipy )
    {
        base.Flip( flipx, flipy );

        if ( flipx )
        {
            float temp = Vertices[ IBatch.U1 ];

            Vertices[ IBatch.U1 ] = Vertices[ IBatch.U3 ];
            Vertices[ IBatch.U3 ] = temp;

            temp = Vertices[ IBatch.U2 ];

            Vertices[ IBatch.U2 ] = Vertices[ IBatch.U4 ];
            Vertices[ IBatch.U4 ] = temp;
        }

        if ( flipy )
        {
            float temp = Vertices[ IBatch.V1 ];

            Vertices[ IBatch.V1 ] = Vertices[ IBatch.V3 ];
            Vertices[ IBatch.V3 ] = temp;

            temp = Vertices[ IBatch.V2 ];

            Vertices[ IBatch.V2 ] = Vertices[ IBatch.V4 ];
            Vertices[ IBatch.V4 ] = temp;
        }
    }

    /// <summary>
    /// Offsets the region relative to the current region. Generally the regions size should be
    /// the entire size of the texture in the direction(s) it is scrolled.
    /// This method does not perform wrapping.
    /// </summary>
    /// <param name="xAmount">The percentage to offset horizontally.</param>
    /// <param name="yAmount">
    /// The percentage to offset vertically. This is done in texture space, so up is negative.
    /// </param>
    public override void Scroll( float xAmount, float yAmount )
    {
        Guard.Against.Null( Texture );

        if ( xAmount != 0 )
        {
            float u  = ( Vertices[ IBatch.U1 ] + xAmount ) % 1f;
            float u2 = u + ( Width / Texture.Width );

            this.U  = u;
            this.U2 = u2;

            Vertices[ IBatch.U1 ] = u;
            Vertices[ IBatch.U2 ] = u;
            Vertices[ IBatch.U3 ] = u2;
            Vertices[ IBatch.U4 ] = u2;
        }

        if ( yAmount != 0 )
        {
            float v  = ( Vertices[ IBatch.V2 ] + yAmount ) % 1f;
            float v2 = v + ( Height / Texture.Height );

            this.V  = v;
            this.V2 = v2;

            Vertices[ IBatch.V1 ] = v2;
            Vertices[ IBatch.V2 ] = v;
            Vertices[ IBatch.V3 ] = v;
            Vertices[ IBatch.V4 ] = v2;
        }
    }

    // ========================================================================

    /// <summary>
    /// Sets the U-coordinate for the texture region and updates the corresponding vertex positions.
    /// </summary>
    /// <param name="u">The U-coordinate value to be set for the texture region.</param>
    public override void SetU( float u )
    {
        base.SetU( u );

        Vertices[ IBatch.U1 ] = u;
        Vertices[ IBatch.U2 ] = u;
    }

    /// <summary>
    /// Sets the V-coordinate for the texture region and updates the corresponding vertex positions.
    /// </summary>
    /// <param name="v"> The V-coordinate value to be set for the texture region. </param>
    public override void SetV( float v )
    {
        base.SetV( v );

        Vertices[ IBatch.V2 ] = v;
        Vertices[ IBatch.V3 ] = v;
    }

    /// <summary>
    /// Sets the U2-coordinate for the texture region and updates the corresponding vertex positions.
    /// </summary>
    /// <param name="u2">The U2-coordinate value to be set for the texture region.</param>
    public override void SetU2( float u2 )
    {
        base.SetU2( u2 );

        Vertices[ IBatch.U3 ] = u2;
        Vertices[ IBatch.U4 ] = u2;
    }

    /// <summary>
    /// Sets the V2-coordinate for the texture region and updates the corresponding vertex positions.
    /// </summary>
    /// <param name="v2"> The V2-coordinate value to be set for the texture region. </param>
    public override void SetV2( float v2 )
    {
        base.SetV2( v2 );

        Vertices[ IBatch.V1 ] = v2;
        Vertices[ IBatch.V4 ] = v2;
    }

    /// <summary>
    /// Returns the bounding axis aligned <see cref="Rectangle"/> that bounds this sprite.
    /// The rectangles x and y coordinates describe its bottom left corner. If you change
    /// the position or size of the sprite, you have to fetch the triangle again for it to
    /// be recomputed.
    /// </summary>
    /// <returns> the bounding Rectangle </returns>
    public virtual Rectangle GetBoundingRectangle()
    {
        float[] vertices = GetVertices();

        float minx = vertices[ IBatch.X1 ];
        float miny = vertices[ IBatch.Y1 ];
        float maxx = vertices[ IBatch.X1 ];
        float maxy = vertices[ IBatch.Y1 ];

        minx = minx > vertices[ IBatch.X2 ] ? vertices[ IBatch.X2 ] : minx;
        minx = minx > vertices[ IBatch.X3 ] ? vertices[ IBatch.X3 ] : minx;
        minx = minx > vertices[ IBatch.X4 ] ? vertices[ IBatch.X4 ] : minx;

        maxx = maxx < vertices[ IBatch.X2 ] ? vertices[ IBatch.X2 ] : maxx;
        maxx = maxx < vertices[ IBatch.X3 ] ? vertices[ IBatch.X3 ] : maxx;
        maxx = maxx < vertices[ IBatch.X4 ] ? vertices[ IBatch.X4 ] : maxx;

        miny = miny > vertices[ IBatch.Y2 ] ? vertices[ IBatch.Y2 ] : miny;
        miny = miny > vertices[ IBatch.Y3 ] ? vertices[ IBatch.Y3 ] : miny;
        miny = miny > vertices[ IBatch.Y4 ] ? vertices[ IBatch.Y4 ] : miny;

        maxy = maxy < vertices[ IBatch.Y2 ] ? vertices[ IBatch.Y2 ] : maxy;
        maxy = maxy < vertices[ IBatch.Y3 ] ? vertices[ IBatch.Y3 ] : maxy;
        maxy = maxy < vertices[ IBatch.Y4 ] ? vertices[ IBatch.Y4 ] : maxy;

        _bounds ??= new Rectangle();

        _bounds.X      = minx;
        _bounds.Y      = miny;
        _bounds.Width  = maxx - minx;
        _bounds.Height = maxy - miny;

        return _bounds;
    }

    /// <summary>
    /// Sets the alpha portion of the color used to tint this sprite.
    /// </summary>
    public float Alpha
    {
        get => _color.A;
        set
        {
            _color.A = value;

            float color = _color.ToFloatBitsRgba();

            Vertices[ IBatch.C1 ] = color;
            Vertices[ IBatch.C2 ] = color;
            Vertices[ IBatch.C3 ] = color;
            Vertices[ IBatch.C4 ] = color;
        }
    }

    /// <summary>
    /// Sets the rotation of the sprite in degrees. Rotation is centered on the origin
    /// set in <see cref="SetOrigin(float, float)"/>
    /// </summary>
    public float Rotation
    {
        get;
        set
        {
            field    = value;
            _isDirty = true;
        }
    }

    /// <summary>
    /// Returns the color of this sprite. If the returned instance is manipulated,
    /// <see cref="SetColor(Color)"/> must be called afterward.
    /// </summary>
    public virtual Color GetColor()
    {
        return _color;
    }

    /// <summary>
    /// Sets the color used to tint this sprite. Default is <see cref="Color.White"/>.
    /// This method is used internally and should not be called directly. It is a
    /// non-virtual method and, therfore, is safe to call from constructors.
    /// </summary>
    /// <param name="tint">The color to tint the sprite with.</param>
    private void SetColorUnchecked( Color tint )
    {
        SetColor( tint );
    }
    
    /// <summary>
    /// Sets the color used to tint this sprite. Default is <see cref="Color.White"/>.
    /// </summary>
    /// <param name="tint">The color to tint the sprite with.</param>
    public virtual void SetColor( Color tint )
    {
        _color.Set( tint );

        float color = tint.ToFloatBitsRgba();

        Vertices[ IBatch.C1 ] = color;
        Vertices[ IBatch.C2 ] = color;
        Vertices[ IBatch.C3 ] = color;
        Vertices[ IBatch.C4 ] = color;
    }

    /// <summary>
    /// Sets the color used to tint this sprite.
    /// </summary>
    /// <param name="r"> The red component. </param>
    /// <param name="g"> The green component. </param>
    /// <param name="b"> The blue component. </param>
    /// <param name="a"> The alpha component. </param>
    public virtual void SetColor( float r, float g, float b, float a )
    {
        _color.Set( r, g, b, a );

        float color = _color.ToFloatBitsRgba();

        Vertices[ IBatch.C1 ] = color;
        Vertices[ IBatch.C2 ] = color;
        Vertices[ IBatch.C3 ] = color;
        Vertices[ IBatch.C4 ] = color;
    }

    /// <summary>
    /// Sets the color of this sprite, expanding the alpha from 0-254 to 0-255.
    /// </summary>
    public virtual void SetPackedColor( float packedColor )
    {
        if ( Math.Abs( packedColor - this._packedColor ) > NumberUtils.FloatTolerance
          || ( ( packedColor == 0f ) && ( this._packedColor == 0f )
                                     && ( NumberUtils.FloatToIntBits( packedColor )
                                       != NumberUtils.FloatToIntBits( this._packedColor ) ) ) )
        {
            this._packedColor = packedColor;

            Color.Rgba8888ToColor( ref _color, packedColor );

            Vertices[ IBatch.C1 ] = packedColor;
            Vertices[ IBatch.C2 ] = packedColor;
            Vertices[ IBatch.C3 ] = packedColor;
            Vertices[ IBatch.C4 ] = packedColor;
        }
    }

    /// <summary>
    /// The X co-ordinate of the bottom left corner of the sprite.
    /// </summary>
    public virtual float GetX()
    {
        return _x;
    }

    /// <summary>
    /// The Y co-ordinate of the bottom left corner of the sprite.
    /// </summary>
    public virtual float GetY()
    {
        return _y;
    }

    /// <summary>
    /// Sets the x position where the sprite will be drawn. If origin, rotation, or
    /// scale are changed, it is slightly more efficient to set the position after
    /// those operations. If both position and size are to be changed, it is better
    /// to use <see cref="SetBounds(float, float, float, float)"/>.
    /// </summary>
    public virtual void SetX( float x )
    {
        _x = x;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        Vertices[ IBatch.X1 ] = x;
        Vertices[ IBatch.X2 ] = x;
        Vertices[ IBatch.X3 ] = x + Width;
        Vertices[ IBatch.X4 ] = x + Width;
    }

    /// <summary>
    /// Sets the y position where the sprite will be drawn. If origin, rotation, or
    /// scale are changed, it is slightly more efficient to set the position after
    /// those operations. If both position and size are to be changed, it is better
    /// to use <see cref="SetBounds(float, float, float, float)"/>.
    /// </summary>
    public virtual void SetY( float y )
    {
        _y = y;

        if ( _isDirty )
        {
            return;
        }

        if ( ( Rotation != 0 ) || ScaleX is not 1 || ScaleY is not 1 )
        {
            _isDirty = true;

            return;
        }

        Vertices[ IBatch.Y1 ] = y;
        Vertices[ IBatch.Y2 ] = y + Height;
        Vertices[ IBatch.Y3 ] = y + Height;
        Vertices[ IBatch.Y4 ] = y;
    }

    // ========================================================================

    public void DebugVertices()
    {
        TraceLog.Divider();
        TraceLog.Debug( "Sprite Vertices:" );

        TraceLog.Debug( $"Vertices[  0 ]: {Vertices[ IBatch.X1 ]} : X1" );
        TraceLog.Debug( $"Vertices[  1 ]: {Vertices[ IBatch.Y1 ]} : Y1" );
        TraceLog.Debug( $"Vertices[  2 ]: {NumberUtils.FloatToUintBits( Vertices[ IBatch.C1 ] ):X} : C1" );
        TraceLog.Debug( $"Vertices[  3 ]: {Vertices[ IBatch.U1 ]} : U1" );
        TraceLog.Debug( $"Vertices[  4 ]: {Vertices[ IBatch.V1 ]} : V1" );

        TraceLog.Debug( $"Vertices[  5 ]: {Vertices[ IBatch.X2 ]} : X2" );
        TraceLog.Debug( $"Vertices[  6 ]: {Vertices[ IBatch.Y2 ]} : Y2" );
        TraceLog.Debug( $"Vertices[  7 ]: {NumberUtils.FloatToUintBits( Vertices[ IBatch.C2 ] ):X} : C2" );
        TraceLog.Debug( $"Vertices[  8 ]: {Vertices[ IBatch.U2 ]} : U2" );
        TraceLog.Debug( $"Vertices[  9 ]: {Vertices[ IBatch.V2 ]} : V2" );

        TraceLog.Debug( $"Vertices[ 10 ]: {Vertices[ IBatch.X3 ]} : X3" );
        TraceLog.Debug( $"Vertices[ 11 ]: {Vertices[ IBatch.Y3 ]} : Y3" );
        TraceLog.Debug( $"Vertices[ 12 ]: {NumberUtils.FloatToUintBits( Vertices[ IBatch.C3 ] ):X} : C3" );
        TraceLog.Debug( $"Vertices[ 13 ]: {Vertices[ IBatch.U3 ]} : U3" );
        TraceLog.Debug( $"Vertices[ 14 ]: {Vertices[ IBatch.V3 ]} : V3" );

        TraceLog.Debug( $"Vertices[ 15 ]: {Vertices[ IBatch.X4 ]} : X4" );
        TraceLog.Debug( $"Vertices[ 16 ]: {Vertices[ IBatch.Y4 ]} : Y4" );
        TraceLog.Debug( $"Vertices[ 17 ]: {NumberUtils.FloatToUintBits( Vertices[ IBatch.C4 ] ):X} : C4" );
        TraceLog.Debug( $"Vertices[ 18 ]: {Vertices[ IBatch.U4 ]} : U4" );
        TraceLog.Debug( $"Vertices[ 19 ]: {Vertices[ IBatch.V4 ]} : V4" );
    }
}

// ============================================================================
// ============================================================================