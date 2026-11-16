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
using LughSharp.Source.Graphics.OpenGL.Enums;
using LughSharp.Source.Graphics.Shaders;

namespace LughSharp.Source.Graphics.G2D;

/// <summary>
/// A Batch is used to draw 2D rectangles that reference a texture (region). The class will
/// batch the drawing commands and optimize them for processing by the GPU.
/// <para>
/// To draw something with a Batch one has to first call the <see cref="IBatch.Begin"/>
/// method which will setup appropriate render states. When you are done with drawing you
/// have to call <see cref="IBatch.End()"/> which will actually draw the things you specified.
/// </para>
/// <para>
/// All drawing commands of the Batch operate in screen coordinates. The screen coordinate
/// system has an x-axis pointing to the right, an y-axis pointing upwards and the origin
/// is in the lower left corner of the screen. You can also provide your own transformation
/// and projection matrices if you so wish.
/// </para>
/// <para>
/// A Batch is managed. In case the OpenGL context is lost all OpenGL resources a Batch uses
/// internally get invalidated. A context is lost when a user switches to another application
/// or receives an incoming call on Android. A Batch will be automatically reloaded after the
/// OpenGL context is restored.
/// </para>
/// <para>
/// A Batch is a pretty heavy object so you should only ever have one in your program.
/// </para>
/// <para>
/// A Batch works with OpenGL. It will use its own custom shader to draw all provided
/// sprites. You can set your own custom shader via the <see cref="Shader"/> property.
/// </para>
/// <para>
/// A Batch has to be disposed if it is no longer used.
/// </para>
/// </summary>
[PublicAPI]
public interface IBatch : IDisposable
{
    const int X1 = 0;
    const int Y1 = 1;
    const int C1 = 2;
    const int U1 = 3;
    const int V1 = 4;
    const int X2 = 5;
    const int Y2 = 6;
    const int C2 = 7;
    const int U2 = 8;
    const int V2 = 9;
    const int X3 = 10;
    const int Y3 = 11;
    const int C3 = 12;
    const int U3 = 13;
    const int V3 = 14;
    const int X4 = 15;
    const int Y4 = 16;
    const int C4 = 17;
    const int U4 = 18;
    const int V4 = 19;

    // ========================================================================
    // ========================================================================

    /// <returns>
    /// The rendering color of this Batch.
    /// </returns>
    Color Color { get; set; }

    /// <returns>
    /// the rendering color of this Batch in vertex format (alpha compressed to 0-254)
    /// </returns>
    float ColorPackedABGR { get; }

    /// <returns>
    /// the rendering color of this Batch in vertex format (alpha compressed to 0-254)
    /// </returns>
    float ColorPackedRGBA { get; }

    BlendMode BlendSrcFunc      { get; }
    BlendMode BlendDstFunc      { get; }
    BlendMode BlendSrcFuncAlpha { get; }
    BlendMode BlendDstFuncAlpha { get; }

    /// <summary>
    /// Returns the current projection matrix.
    /// Changing this within <see cref="Begin(bool)"/> / <see cref="End()"/> results in undefined behaviour.
    /// </summary>
    Matrix4 ProjectionMatrix { get; }

    /// <summary>
    /// Returns the current transform matrix.
    /// Changing this within <see cref="Begin(bool)"/> / <see cref="End()"/> results in undefined behaviour.
    /// </summary>
    Matrix4 TransformMatrix { get; }

    /// <summary>
    /// Sets the shader to be used in a GL environment. Vertex position attribute is
    /// called "a_position", the texture coordinates attribute is called "a_texCoord", the
    /// color attribute is called "a_color".
    /// <para>
    /// The combined transform and projection matrx is uploaded via a mat4 uniform called
    /// "u_combinedMatrix". The texture sampler is passed via a uniform called "u_texture".
    /// </para>
    /// <para>
    /// Call this method with a null argument to use the default shader.
    /// </para>
    /// <para>
    /// This method will flush the batch before setting the new shader.
    /// It can be called inbetween <see cref="Begin(bool)"/> and <see cref="End()"/>.
    /// </para>
    /// </summary>
    ShaderProgram? Shader { get; set; }

    /// <summary>
    /// Returns true if currently between <see cref="Begin(bool)"/> and <see cref="End()"/>.
    /// </summary>
    bool IsDrawing { get; }

    // ========================================================================

    /// <summary>
    /// Sets up the Batch for drawing. This will disable depth buffer writing. It enables blending
    /// and texturing. If you have more texture units enabled than the first one you have to disable
    /// them before calling this. Uses a screen coordinate system by default where everything is
    /// given in pixels. You can specify your own projection and modelview matrices via
    /// <see cref="SetProjectionMatrix(Matrix4)"/> and <see cref="SetTransformMatrix(Matrix4)"/>.
    /// </summary>
    /// <param name="depthMaskEnabled"> Enable or Disable DepthMask. Defaults to false. </param>
    void Begin( bool depthMaskEnabled = false );

    /// <summary>
    /// Finishes off rendering. Enables depth writes, disables blending and texturing.
    /// Must always be called after a call to <see cref="Begin(bool)"/>
    /// </summary>
    void End();

    void SetColor( float r, float g, float b, float a );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at regionX, regionX having the given width
    /// and height, from region.Width and region.Height, in pixels. The rectangle is offset by origin.X,
    /// origin.Y relative to the origin. Scale specifies the scaling factor by which the rectangle
    /// should be scaled around originX, originY. Rotation specifies the angle of counter clockwise
    /// rotation of the rectangle around originX, originY. The portion of the <see cref="Texture2D"/>
    /// given by srcX, srcY and srcWidth, srcHeight is used.
    /// <para>
    /// These coordinates and sizes are given in texels. FlipX and FlipY specify whether the texture
    /// portion should be flipped horizontally or vertically.
    /// </para>
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="region">
    /// the x &amp; y coordinates in screen space, and width &amp; height of the rectangle.
    /// </param>
    /// <param name="origin">
    /// the x &amp; y coordinates of the scaling and rotation origin relative to the screen space coordinates
    /// </param>
    /// <param name="scale"> the scale of the rectangle around originX/originY in x &amp; y </param>
    /// <param name="rotation">
    /// the angle of counter clockwise rotation of the rectangle around originX/originY
    /// </param>
    /// <param name="src">
    /// the x &amp; y coordinates in texel space, and source width &amp; height in texels.
    /// </param>
    /// <param name="flipX"> whether to flip the sprite horizontally </param>
    /// <param name="flipY"> whether to flip the sprite vertically </param>
    void Draw( Texture2D texture,
               GRect region,
               Point2D origin,
               Point2D scale,
               float rotation,
               GRect src,
               bool flipX,
               bool flipY );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at regionX, regionX having the given width
    /// and height, from region.Width and region.Height, in pixels. The rectangle is offset by origin.X,
    /// origin.Y relative to the origin. Scale specifies the scaling factor by which the rectangle
    /// should be scaled around originX, originY. Rotation specifies the angle of counter clockwise
    /// rotation of the rectangle around originX, originY. The portion of the <see cref="Texture2D"/>
    /// given by srcX, srcY and srcWidth, srcHeight is used.
    /// <para>
    /// These coordinates and sizes are given in texels. FlipX and FlipY specify whether the texture
    /// portion should be flipped horizontally or vertically.
    /// </para>
    /// </summary>
    /// <param name="texture"> The source <see cref="Texture2D"/>. </param>
    /// <param name="regionX"> The x-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionY"> The y-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionWidth"> The width of the destination rectangle. </param>
    /// <param name="regionHeight"> The height of the destination rectangle. </param>
    /// <param name="originX"> The x-coordinate of the scaling and rotation origin relative to the screen space coordinates. </param>
    /// <param name="originY"> The y-coordinate of the scaling and rotation origin relative to the screen space coordinates. </param>
    /// <param name="scaleX"> The scaling factor in the x-direction. </param>
    /// <param name="scaleY"> The scaling factor in the y-direction. </param>
    /// <param name="rotation"> The angle of counter clockwise rotation of the rectangle around originX, originY. </param>
    /// <param name="srcX"> The x-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcY"> The y-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcWidth"> The width of the source rectangle. </param>
    /// <param name="srcHeight"> The height of the source rectangle. </param>
    /// <param name="flipX"> Whether the texture portion should be flipped horizontally. </param>
    /// <param name="flipY"> Whether the texture portion should be flipped vertically. </param>
    void Draw( Texture2D texture,
               int regionX, int regionY, int regionWidth, int regionHeight,
               int originX, int originY,
               float scaleX, float scaleY,
               float rotation,
               int srcX, int srcY, int srcWidth, int srcHeight,
               bool flipX,
               bool flipY );
    
    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by srcX, srcY and srcWidth,
    /// srcHeight is used. These coordinates and sizes are given in texels. FlipX and flipY
    /// specify whether the texture portion should be flipped horizontally or vertically.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="region">
    /// the x &amp; y coordinates in screen space, and width &amp; height of the rectangle.
    /// </param>
    /// <param name="src">
    /// the x &amp; y coordinates in texel space, and source width &amp; height in texels.
    /// </param>
    /// <param name="flipX"> whether to flip the sprite horizontally </param>
    /// <param name="flipY"> whether to flip the sprite vertically </param>
    void Draw( Texture2D texture,
               GRect region,
               GRect src,
               bool flipX,
               bool flipY );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by srcX, srcY and srcWidth,
    /// srcHeight is used. These coordinates and sizes are given in texels. FlipX and flipY
    /// specify whether the texture portion should be flipped horizontally or vertically.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="regionX"> The x-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionY"> The y-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionWidth"> The width of the destination rectangle. </param>
    /// <param name="regionHeight"> The height of the destination rectangle. </param>
    /// <param name="srcX"> The x-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcY"> The y-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcWidth"> The width of the source rectangle. </param>
    /// <param name="srcHeight"> The height of the source rectangle. </param>
    /// <param name="flipX"> Whether the texture portion should be flipped horizontally. </param>
    /// <param name="flipY"> Whether the texture portion should be flipped vertically. </param>
    void Draw( Texture2D texture,
               int regionX, int regionY, int regionWidth, int regionHeight,
               int srcX, int srcY, int srcWidth, int srcHeight,
               bool flipX,
               bool flipY );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by srcX, srcY and srcWidth,
    /// srcHeight are used. These coordinates and sizes are given in texels.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="x"> the x-coordinate in screen space </param>
    /// <param name="y"> the y-coordinate in screen space </param>
    /// <param name="src">
    /// the x &amp; y coordinates in texel space, and source width &amp; height in texels.
    /// </param>
    void Draw( Texture2D texture, float x, float y, GRect src );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by srcX, srcY and srcWidth,
    /// srcHeight are used. These coordinates and sizes are given in texels.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="x"> the x-coordinate in screen space </param>
    /// <param name="y"> the y-coordinate in screen space </param>
    /// <param name="srcX"> The x-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcY"> The y-coordinate of the top left corner of the source rectangle. </param>
    /// <param name="srcWidth"> The width of the source rectangle. </param>
    /// <param name="srcHeight"> The height of the source rectangle. </param>
    void Draw( Texture2D texture, float x, float y, int srcX, int srcY, int srcWidth, int srcHeight );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by u, v and u2, v2 are used.
    /// These coordinates and sizes are given in texture size percentage. The rectangle will
    /// have the given tint <see cref="Color"/>.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="region">
    /// the x &amp; y coordinates in screen space, and width &amp; height of the rectangle.
    /// </param>
    /// <param name="u"></param>
    /// <param name="v"></param>
    /// <param name="u2"></param>
    /// <param name="v2"></param>
    void Draw( Texture2D texture, GRect region, float u, float v, float u2, float v2 );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the given width and height
    /// in pixels. The portion of the <see cref="Texture2D"/> given by u, v and u2, v2 are used.
    /// These coordinates and sizes are given in texture size percentage. The rectangle will
    /// have the given tint <see cref="Color"/>.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="regionX"> The x-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionY"> The y-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionWidth"> The width of the destination rectangle. </param>
    /// <param name="regionHeight"> The height of the destination rectangle. </param>
    /// <param name="u"></param>
    /// <param name="v"></param>
    /// <param name="u2"></param>
    /// <param name="v2"></param>
    void Draw( Texture2D texture,
               int regionX, int regionY, int regionWidth, int regionHeight,
               float u,
               float v,
               float u2,
               float v2 );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the width and
    /// height of the texture.
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="x"> the x-coordinate in screen space </param>
    /// <param name="y"> the y-coordinate in screen space  </param>
    void Draw( Texture2D texture, float x, float y );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y and stretching the region
    /// to cover the given width and height.
    /// </summary>
    void Draw( Texture2D texture, float posX, float posY, float width, float height );

    /// <summary>
    /// Renders a set of sprite vertices using the specified texture.
    /// </summary>
    /// <param name="texture">The texture to be used for rendering. Can be null if not needed.</param>
    /// <param name="spriteVertices">An array of vertex data describing the sprites to be rendered.</param>
    /// <param name="offset">The starting index in the vertex array from which to begin processing.</param>
    /// <param name="count">The number of vertices to process starting from the specified offset.</param>
    void Draw( Texture2D texture, float[] spriteVertices, int offset, int count );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y having the width and
    /// height of the region.
    /// </summary>
    void Draw( TextureRegion region, float x, float y );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y and stretching the region to cover
    /// the given width and height.
    /// </summary>
    void Draw( TextureRegion region, float x, float y, float width, float height );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y and stretching the region to
    /// cover the given width and height. The rectangle is offset by originX, originY relative
    /// to the origin. Scale specifies the scaling factor by which the rectangle should be scaled
    /// around originX, originY. Rotation specifies the angle of counter clockwise rotation
    /// of the rectangle around originX, originY.
    /// </summary>
    void Draw( TextureRegion textureRegion,
               GRect region,
               Point2D origin,
               Point2D scale,
               float rotation );

    /// <summary>
    /// Draws a rectangle with the bottom left corner at x,y and stretching the region to
    /// cover the given width and height. The rectangle is offset by originX, originY relative
    /// to the origin. Scale specifies the scaling factor by which the rectangle should be scaled
    /// around originX, originY. Rotation specifies the angle of counter clockwise rotation
    /// of the rectangle around originX, originY.
    /// </summary>
    void Draw( TextureRegion textureRegion,
               int regionX, int regionY, int regionWidth, int regionHeight,
               int originX, int originY,
               float scaleX, float scaleY,
               float rotation );

    /// <summary>
    /// Draws a rectangle with the texture coordinates rotated 90 degrees. The bottom
    /// left corner at x,y and stretching the region to cover the given width and height.
    /// The rectangle is offset by originX, originY relative to the origin. Scale specifies
    /// the scaling factor by which the rectangle should be scaled around originX, originY.
    /// Rotation specifies the angle of counter clockwise rotation of the rectangle around
    /// originX, originY.
    /// </summary>
    /// <param name="textureRegion"></param>
    /// <param name="region">
    /// the x &amp; y coordinates in screen space, and width &amp; height of the rectangle.
    /// </param>
    /// <param name="origin"></param>
    /// <param name="scale"></param>
    /// <param name="rotation"></param>
    /// <param name="clockwise">
    /// If true, the texture coordinates are rotated 90 degrees clockwise.
    /// If false, they are rotated 90 degrees counter clockwise.
    /// </param>
    void Draw( TextureRegion textureRegion,
               GRect region,
               Point2D origin,
               Point2D scale,
               float rotation,
               bool clockwise );

    /// <summary>
    /// Draws a rectangle with the texture coordinates rotated 90 degrees. The bottom
    /// left corner at x,y and stretching the region to cover the given width and height.
    /// The rectangle is offset by originX, originY relative to the origin. Scale specifies
    /// the scaling factor by which the rectangle should be scaled around originX, originY.
    /// Rotation specifies the angle of counter clockwise rotation of the rectangle around
    /// originX, originY.
    /// </summary>
    /// <param name="textureRegion"></param>
    /// <param name="regionX"> The x-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionY"> The y-coordinate of the bottom left corner of the destination rectangle. </param>
    /// <param name="regionWidth"> The width of the destination rectangle. </param>
    /// <param name="regionHeight"> The height of the destination rectangle. </param>
    /// <param name="originX"> The x-coordinate of the scaling and rotation origin relative to the screen space coordinates. </param>
    /// <param name="originY"> The y-coordinate of the scaling and rotation origin relative to the screen space coordinates. </param>
    /// <param name="scaleX"> The scaling factor in the x-direction. </param>
    /// <param name="scaleY"> The scaling factor in the y-direction. </param>
    /// <param name="rotation"> The angle of counter clockwise rotation of the rectangle around originX, originY. </param>
    /// <param name="clockwise"> Whether the rotation should be clockwise or counter clockwise. </param>
    void Draw( TextureRegion textureRegion,
               int regionX, int regionY, int regionWidth, int regionHeight,
               int originX, int originY,
               float scaleX, float scaleY,
               float rotation,
               bool clockwise );

    /// <summary>
    /// Draws a rectangle transformed by the given matrix.
    /// </summary>
    void Draw( TextureRegion region, float width, float height, Affine2 transform );

    /// <summary>
    /// Causes any pending sprites to be rendered, without ending the Batch.
    /// </summary>
    void Flush();

    /// <summary>
    /// Disables blending for drawing sprites. Calling this within <see cref="Begin(bool)"/>
    /// or <see cref="End()"/> will flush the batch.
    /// </summary>
    void DisableBlending();

    /// <summary>
    /// Enables blending for drawing sprites.
    /// Calling this within <see cref="Begin(bool)"/> / <see cref="End()"/> will flush the batch.
    /// </summary>
    void EnableBlending();

    /// <summary>
    /// Sets the blending function to be used when rendering sprites.
    /// </summary>
    /// <param name="srcFunc">
    /// the source function, e.g. GL20.GL_SRC_ALPHA.
    /// If set to -1, Batch won't change the blending function.
    /// </param>
    /// <param name="dstFunc"> the destination function, e.g. GL20.GL_ONE_MINUS_SRC_ALPHA </param>
    void SetBlendFunction( BlendMode srcFunc, BlendMode dstFunc );

    /// <summary>
    /// Sets separate (color/alpha) blending function to be used when rendering sprites.
    /// </summary>
    /// <param name="srcFuncColor">
    /// the source color function, e.g. GL20.GL_SRC_ALPHA. If set to -1, Batch won't
    /// change the blending function.
    /// </param>
    /// <param name="dstFuncColor">
    /// the destination color function, e.g. GL20.GL_ONE_MINUS_SRC_ALPHA.
    /// </param>
    /// <param name="srcFuncAlpha"> the source alpha function, e.g. GL20.GL_SRC_ALPHA. </param>
    /// <param name="dstFuncAlpha">
    /// the destination alpha function, e.g. GL20.GL_ONE_MINUS_SRC_ALPHA.
    /// </param>
    void SetBlendFunctionSeparate( BlendMode srcFuncColor,
                                   BlendMode dstFuncColor,
                                   BlendMode srcFuncAlpha,
                                   BlendMode dstFuncAlpha );

    /// <summary>
    /// Sets the projection matrix to be used by this Batch.
    /// If this is called inside a <see cref="Begin(bool)"/> / <see cref="End()"/> block,
    /// the current batch is flushed to the gpu.
    /// </summary>
    void SetProjectionMatrix( Matrix4 projection );

    /// <summary>
    /// Sets the transform matrix to be used by this Batch.
    /// </summary>
    void SetTransformMatrix( Matrix4 transform );
}

// ============================================================================
// ============================================================================

