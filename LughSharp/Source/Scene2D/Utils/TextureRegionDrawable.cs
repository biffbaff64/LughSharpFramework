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

using LughSharp.Source.Graphics.Atlases;
using LughSharp.Source.Graphics.Images;

namespace LughSharp.Source.Scene2D.Utils;

/// <summary>
/// Drawable for a <see cref="TextureRegion"/>.
/// </summary>
[PublicAPI]
public class TextureRegionDrawable : BaseDrawable, ITransformDrawable
{
    /// <summary>
    /// Creates an uninitialized TextureRegionDrawable.
    /// The texture region must be set before use.
    /// </summary>
    public TextureRegionDrawable()
    {
    }

    /// <summary>
    /// Creates a new TextureRegionDrawable, initialised with a new <see cref="TextureRegion"/>
    /// from the supplied <see cref="Texture2D"/>
    /// </summary>
    /// <param name="texture"> The texture to use. </param>
    public TextureRegionDrawable( Texture2D? texture )
        : this( new TextureRegion( texture ) )
    {
    }

    /// <summary>
    /// Creates a new TextureRegionDrawable, initialised with the supplied <see cref="TextureRegion"/>
    /// </summary>
    /// <param name="region"> The texture region to use. </param>
    public TextureRegionDrawable( TextureRegion? region )
    {
        Region = region;
    }

    /// <summary>
    /// Creates a new TextureRegionDrawable using the <see cref="TextureRegion"/> from
    /// the given TextureRegionDrawable.
    /// </summary>
    /// <param name="drawable"> The source TextureRegionDrawable. </param>
    public TextureRegionDrawable( TextureRegionDrawable? drawable )
        : base( drawable )
    {
        Region = drawable?.Region;
    }

    /// <summary>
    /// Creates a new TextureRegionDrawable from the texture at the given path.
    /// </summary>
    /// <param name="path"> The path to the texture. </param>
    public TextureRegionDrawable( string path )
    {
        var texture = new Texture2D( path );
        Region = new TextureRegion( texture );
    }

    /// <summary>
    /// The <see cref="TextureRegion"/> component of this <see cref="ISceneDrawable"/>
    /// </summary>
    public TextureRegion? Region
    {
        get;
        private init
        {
            field = value;

            if ( field != null )
            {
                MinWidth  = field.GetRegionWidth();
                MinHeight = field.GetRegionHeight();
            }
        }
    }

    /// <summary>
    /// Draws this drawable at the specified bounds. The drawable should be tinted
    /// with <see cref="IBatch.Color"/>, possibly by mixing its own color.
    /// The default implementation does nothing.
    /// </summary>
    /// <param name="batch"> The batch to draw to. </param>
    /// <param name="x"> The x-coordinate of the drawable. </param>
    /// <param name="y"> The y-coordinate of the drawable. </param>
    /// <param name="width"> The width of the drawable. </param>
    /// <param name="height"> The height of the drawable. </param>
    public override void Draw( IBatch batch, float x, float y, float width, float height )
    {
        if ( Region != null )
        {
            batch.Draw( Region, x, y, width, height );
        }
    }

    /// <summary>
    /// Draws this drawable at the specified bounds.
    /// </summary>
    /// <param name="batch"> The batch to draw to. </param>
    /// <param name="region"> The destination rectangle in which to draw the drawable. </param>
    /// <param name="origin"> The origin of the drawable. </param>
    /// <param name="scale"> The scale of the drawable. </param>
    /// <param name="rotation"> The rotation of the drawable. </param>
    public virtual void Draw( IBatch batch, Rect region, Point2D origin, Point2D scale, float rotation )
    {
        if ( Region != null )
        {
            batch.Draw( Region, region, origin, scale, rotation );
        }
    }

    /// <summary>
    /// Creates a new drawable that renders the same as this drawable
    /// but tinted with the specified color.
    /// </summary>
    /// <param name="tint"> The color to tint the drawable with. </param>
    public virtual ISceneDrawable Tint( Color tint )
    {
        if ( Region == null )
        {
            throw new NullReferenceException();
        }

        Sprite2D sprite = Region is AtlasRegion region
                              ? new AtlasSprite( region )
                              : new Sprite2D( Region! );

        sprite.SetColor( tint );
        sprite.SetSize( MinWidth, MinHeight );

        var drawable = new SpriteDrawable( sprite )
        {
            LeftWidth    = LeftWidth,
            RightWidth   = RightWidth,
            TopHeight    = TopHeight,
            BottomHeight = BottomHeight
        };

        return drawable;
    }

    /// <summary>
    /// Creates a copy of this drawable.
    /// </summary>
    public override TextureRegionDrawable Copy() => new( this );
}

// ============================================================================
// ============================================================================
