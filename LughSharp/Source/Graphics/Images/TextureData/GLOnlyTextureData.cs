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

using LughSharp.Source.Graphics.FrameBuffers;
using LughSharp.Source.Graphics.OpenGL;

namespace LughSharp.Source.Graphics.Images.TextureData;

/// <summary>
/// A <see cref="ITextureData"/> implementation which should be used to create
/// GL only textures.
/// This TextureData fits perfectly for <see cref="FrameBuffer"/>s.
/// The data is not managed.
/// </summary>
[PublicAPI]
public class GLOnlyTextureData : ITextureData
{
    public int  InternalFormat { get; set; }
    public int  MipLevel       { get; set; }
    public int  Type           { get; set; }
    public int  Width          { get; set; }
    public int  Height         { get; set; }
    public int  BitDepth       { get; set; }
    public int  BytesPerPixel  { get; set; }
    public bool IsPrepared     { get; set; }
    public bool UseMipMaps     { get; set; }

    /// <inheritdoc/>
    public bool IsOwned { get; set; }

    /// <summary>
    /// GLOnlyTextureData objects are not Managed.
    /// </summary>
    public bool IsManaged => false;

    // ========================================================================

    private int _pixelFormat;

    // ========================================================================

    /// <summary>
    /// See <a href="https://www.khronos.org/opengles/sdk/docs/man/xhtml/glTexImage2D.xml">glTexImage2D</a>
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="mipMapLevel"></param>
    /// <param name="internalFormat">
    /// Specifies the internal format of the texture. Must be one of the following symbolic constants:
    /// <see cref="IGL.GLAlpha"/>, <see cref="IGL.GLLuminance"/>, <see cref="IGL.GLLuminanceAlpha"/>,
    /// <see cref="IGL.GLRGB"/>, <see cref="IGL.GLRGBA"/>.
    /// </param>
    /// <param name="format">
    /// Specifies the format of the texel data. Must match internalFormat.
    /// The following symbolic values are accepted:
    /// <see cref="IGL.GLAlpha"/>, <see cref="IGL.GLRGB"/>, <see cref="IGL.GLRGBA"/>,
    /// <see cref="IGL.GLLuminance"/>, and <see cref="IGL.GLLuminanceAlpha"/>.
    /// </param>
    /// <param name="type">
    /// Specifies the data type of the texel data. The following symbolic values are accepted:
    /// <see cref="IGL.GLUnsignedByte"/>, <see cref="IGL.GLUnsignedShort565"/>,
    /// <see cref="IGL.GLUnsignedShort4444"/>, and <see cref="IGL.GLUnsignedShort5551"/>.
    /// </param>
    public GLOnlyTextureData( int width,
                              int height,
                              int mipMapLevel,
                              int internalFormat,
                              int format,
                              int type )
    {
        Width          = width;
        Height         = height;
        MipLevel       = mipMapLevel;
        InternalFormat = internalFormat;
        _pixelFormat   = format;
        Type           = type;
    }

    /// <summary>
    /// Prepare the texture data for use.
    /// </summary>
    /// <exception cref="LughRuntimeException">
    /// Thrown if the texture data is already prepared.
    /// </exception>
    public void Prepare()
    {
        if ( IsPrepared )
        {
            throw new LughRuntimeException( "Already prepared" );
        }

        IsPrepared = true;
    }

    /// <summary>
    /// Uploads the pixel data to the OpenGL texture. The caller must bind an OpenGL
    /// texture. A call to ITextureData.Prepare must preceed a call to this method.
    /// Any internal data structures created in ITextureData.Prepare should be disposed
    /// of here.
    /// </summary>
    /// <param name="target"> The OpenGL texture target to upload the pixel data to. </param>
    public void ConsumeCustomData( int target )
    {
        Engine.GL.TexImage2D( target,
                              MipLevel,
                              InternalFormat,
                              Width,
                              Height,
                              0,
                              _pixelFormat,
                              Type,
                              IntPtr.Zero );
    }

    /// <inheritdoc/>
    public void DebugPrint()
    {
        // TODO: Implement DebugPrint
    }

    /// <summary>
    /// Returns the <see cref="ITextureData.TextureType"/> for this Texture Data.
    /// </summary>
    public ITextureData.TextureType TextureDataType => ITextureData.TextureType.Custom;

    /// <inheritdoc/>
    public int GetPixelFormat()
    {
        return LughFormat.RGBA8888;
    }

    /// <inheritdoc/>
    public Pixmap ConsumePixmap()
    {
        throw new LughRuntimeException( "This TextureData implementation does not return a Pixmap" );
    }

    /// <inheritdoc/>
    public bool ShouldDisposePixmap()
    {
        throw new LughRuntimeException( "This TextureData implementation does not return a Pixmap" );
    }
}

// ========================================================================
// ========================================================================