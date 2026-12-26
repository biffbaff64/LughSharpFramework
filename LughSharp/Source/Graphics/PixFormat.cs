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

using System.Runtime.Versioning;

using LughSharp.Source.Graphics.Images;
using LughSharp.Source.Graphics.OpenGL;

namespace LughSharp.Source.Graphics;

/// <summary>
/// Pixel formats used in graphics rendering. These formats describe the arrangement
/// and size of color channels in an image.
/// <para>
/// Also:-
/// <br/>
/// Provides utility methods for converting between various pixel format representations
/// and OpenGL-specific formats. Includes helpers for determining format names, data types,
/// buffer alignment, and conversions between custom and system pixel formats.
/// </para>
/// </summary>
/// <remarks>
/// The methods in this class are primarily used to facilitate interoperability between
/// custom pixel format identifiers (such as LughFormat) and OpenGL or system-defined
/// formats. This is useful when uploading textures, allocating buffers, or interpreting 
/// image data in graphics applications.
/// All methods are static and do not require instantiation of the class.
/// </remarks>
[PublicAPI]
public static class PixFormat
{
    /// <summary>
    /// Represents a pixel format consisting solely of an 8-bit Alpha component.
    /// Often used for transparency or masking, where the Alpha channel defines
    /// the opacity level of the pixel.
    /// </summary>
    public const int Alpha = 1;

    /// <summary>
    /// A pixel format consisting of 8 bits for Luminance and 8 bits for Alpha.
    /// <br/>
    /// Stored as [LLLL] [LLLL] [AAAA] [AAAA], where the Luminance component is used
    /// for brightness and the Alpha component for transparency.
    /// </summary>
    public const int LuminanceAlpha = 2;

    /// <summary>
    /// 8 bits each for Red, Green, and Blue, with no Alpha.
    /// <br/>
    /// Stored as [RRRR] [RRRR] [GGGG] [GGGG] [BBBB] [BBBB].
    /// </summary>
    public const int RGB888 = 3;

    /// <summary>
    /// The standard format, with 8 bits each for Red, Green, Blue, and Alpha.
    /// <br/>
    /// Stored as [RRRR] [RRRR] [GGGG] [GGGG] [BBBB] [BBBB] [AAAA] [AAAA].
    /// </summary>
    public const int RGBA8888 = 4;

    /// <summary>
    /// 5 bits for Red, 6 bits for Green, and 5 bits for Blue, with no Alpha.
    /// <br/>
    /// Stored as [RRRR] [RGGG] [GGGB] [BBBB].
    /// </summary>
    public const int RGB565 = 5;

    /// <summary>
    /// Similar to RGBA888 but with 4 bits each for Red, Green, Blue, and Alpha,
    /// resulting in a lower color resolution.
    /// <br/>
    /// Stored as [RRRR] [GGGG] [BBBB] [AAAA].
    /// </summary>
    public const int RGBA4444 = 6;

    /// <summary>
    /// Represents an 8-bit indexed color format where each pixel value is used
    /// as an index into a color palette. This format is compact and suitable
    /// for images with a limited number of distinct colors.
    /// </summary>
    public const int IndexedColor = 7;

    public const int Default   = RGBA8888;
    public const int Invalid   = -1;
    public const int Undefined = 0;

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Returns the Internal Format (how GPU stores the data).
    /// Modern GL requires sized formats for consistency.
    /// </summary>
    public static int ToGLInternalFormat( int format )
    {
        return format switch
               {
                   // Color data should use SRGB for automatic gamma correction
                   RGB888   => IGL.GLSrgb8,
                   RGBA8888 => IGL.GLSrgb8Alpha8,

                   // Modern GL Core uses R8 for single channel. 
                   // We use Swizzle on the texture unit to treat Red as Alpha.
                   Alpha          => IGL.GLR8,
                   LuminanceAlpha => IGL.GLRg8, // R=Luminance, G=Alpha

                   // Legacy packed formats (Optional, but better as RGBA8)
                   RGB565   => IGL.GLRGB565,
                   RGBA4444 => IGL.GLRGBA4,

                   // ---------------------------

                   var _ => throw new LughRuntimeException( $"Unsupported internal format: {format}" )
               };
    }

    /// <summary>
    /// Returns the External Format (how the C# data is laid out).
    /// </summary>
    public static int ToGLFormat( int format )
    {
        return format switch
               {
                   RGB888         => IGL.GLRGB,
                   RGBA8888       => IGL.GLRGBA,
                   Alpha          => IGL.GLRed, // Data comes in as 1 channel
                   LuminanceAlpha => IGL.GLRg,  // Data comes in as 2 channels
                   RGB565         => IGL.GLRGB,
                   RGBA4444       => IGL.GLRGBA,

                   // ---------------------------

                   var _ => throw new LughRuntimeException( $"Unsupported data format: {format}" )
               };
    }

    /// <summary>
    /// Returns the OpenGL Data Type (the "bucket" size for each channel).
    /// </summary>
    public static int ToGLDataType( int format )
    {
        return format switch
               {
                   RGB565   => IGL.GLUnsignedShort565,
                   RGBA4444 => IGL.GLUnsignedShort4444,

                   // ---------------------------

                   // Standard 8-bit per channel
                   var _ => IGL.GLUnsignedByte
               };
    }

    /// <summary>
    /// Gets the number of bytes required for 1 pixel.
    /// Used for buffer allocation and stride calculations.
    /// </summary>
    public static int BytesPerPixel( int format )
    {
        return format switch
               {
                   Alpha          => 1,
                   LuminanceAlpha => 2,
                   RGB565         => 2,
                   RGBA4444       => 2,
                   RGB888         => 3,
                   RGBA8888       => 4,

                   // ---------------------------

                   var _ => throw new LughRuntimeException( $"PixFormat.BytesPerPixel: Invalid format: {format}" )
               };
    }

    /// <summary>
    /// Calculates the memory alignment, in bytes, required for the specified pixmap.
    /// </summary>
    /// <param name="pixmap">
    /// The pixmap for which to determine the required memory alignment. Cannot be null.
    /// </param>
    /// <returns>The number of bytes required to align the pixmap's data in memory.</returns>
    public static int GetAlignment( Pixmap pixmap )
    {
        return GetAlignment( pixmap.Width * BytesPerPixel( pixmap.GetColorFormat() ) );
    }

    /// <summary>
    /// Computes the GL_UNPACK_ALIGNMENT. 
    /// Very important for textures with 3 bytes per pixel (RGB888).
    /// </summary>
    public static int GetAlignment( int rowStrideBytes )
    {
        if ( ( rowStrideBytes % 8 ) == 0 )
        {
            return 8;
        }

        if ( ( rowStrideBytes % 4 ) == 0 )
        {
            return 4;
        }

        return ( rowStrideBytes % 2 ) == 0 ? 2 : 1;
    }

    /// <summary>
    /// Retrieves the OpenGL data type name corresponding to the given format.
    /// </summary>
    /// <param name="format">The OpenGL format represented as an integer.</param>
    /// <returns>
    /// A string representing the OpenGL data type name. Returns "Invalid format: {format}"
    /// if the format is unrecognized.
    /// </returns>
    public static string GetGLTypeName( int format )
    {
        return format switch
               {
                   IGL.GLUnsignedByte      => "IGL.GL_UNSIGNED_BYTE",
                   IGL.GLUnsignedShort565  => "IGL.GL_UNSIGNED_SHORT_5_6_5",
                   IGL.GLUnsignedShort4444 => "IGL.GL_UNSIGNED_SHORT_4_4_4_4",

                   // ----------------------------------

                   var _ => $"Invalid format: {format}"
               };
    }

    /// <summary>
    /// Retrieves the OpenGL target name corresponding to the given target integer value.
    /// </summary>
    /// <param name="target">The integer value representing the OpenGL target.</param>
    /// <returns>
    /// A string representing the name of the OpenGL target, or "UNKNOWN TARGET: {target}" if not recognized.
    /// </returns>
    public static string GetGLTargetName( int target )
    {
        return target switch
               {
                   IGL.GLTexture1D                 => "GL_TEXTURE_1D",
                   IGL.GLTexture2D                 => "GL_TEXTURE_2D",
                   IGL.GLTexture3D                 => "GL_TEXTURE_3D",
                   IGL.GLTextureCubeMap            => "GL_TEXTURE_CUBE_MAP",
                   IGL.GLTextureRectangle          => "GL_TEXTURE_RECTANGLE",
                   IGL.GLTextureBuffer             => "GL_TEXTURE_BUFFER",
                   IGL.GLTexture2DArray            => "GL_TEXTURE_2D_ARRAY",
                   IGL.GLTextureCubeMapArray       => "GL_TEXTURE_CUBE_MAP_ARRAY",
                   IGL.GLTexture2DMultisample      => "GL_TEXTURE_2D_MULTISAMPLE",
                   IGL.GLTexture2DMultisampleArray => "GL_TEXTURE_2D_MULTISAMPLE_ARRAY",

                   // ----------------------------------

                   var _ => $"UNKNOWN TARGET: {target}"
               };
    }

    /// <summary>
    /// Retrieves the name of the PixelFormat format based on the provided
    /// LughFormat identifier.
    /// </summary>
    public static string LughFormatAsString( int format )
    {
        return format switch
               {
                   Alpha          => "Alpha",
                   LuminanceAlpha => "LuminanceAlpha",
                   RGB565         => "RGB565",
                   RGBA4444       => "RGBA4444",
                   RGB888         => "RGB888",
                   RGBA8888       => "RGBA8888 ( DEFAULT )",
                   IndexedColor   => "IndexedColor",

                   // ----------------------------------

                   Invalid   => "Invalid",
                   Undefined => "Undefined",

                   // ----------------------------------

                   var _ => throw new LughRuntimeException( $"Unknown Format: {format}" )
               };
    }

    /// <summary>
    /// Retrieves the name of the OpenGL pixel format based on the provided format identifier.
    /// </summary>
    /// <param name="format">The integer identifier of the OpenGL pixel format.</param>
    /// <returns>A string representing the name of the corresponding OpenGL pixel format.</returns>
    public static string GLFormatAsString( int format )
    {
        return format switch
               {
                   // Unsigned normalized ( filterable, colour )
                   IGL.GLR8          => "IGL.GL_R8",
                   IGL.GLRg8         => "IGL.GL_RG8",
                   IGL.GLRGB8        => "IGL.GL_RGB8",
                   IGL.GLRGBA8       => "IGL.GL_RGBA8",
                   IGL.GLSrgb8       => "IGL.GL_SRGB8",
                   IGL.GLSrgb8Alpha8 => "IGL.GL_SRGB8_ALPHA8",

                   // Signed normalized
                   IGL.GLR8Snorm     => "IGL.GL_R8_SNORM",
                   IGL.GLRg8Snorm    => "IGL.GL_RG8_SNORM",
                   IGL.GLRGB8Snorm   => "IGL.GL_RGB8_SNORM",
                   IGL.GLRGBA8Snorm  => "GL_RGBA8_SNORM",
                   IGL.GLR16Snorm    => "IGL.GL_R16_SNORM",
                   IGL.GLRg16Snorm   => "IGL.GL_RG16_SNORM",
                   IGL.GLRGB16Snorm  => "IGL.GL_RGB16_SNORM",
                   IGL.GLRGBA16Snorm => "GL_RGBA16_SNORM",

                   IGL.GLR16F              => "IGL.GL_R16F",
                   IGL.GLRg16F             => "IGL.GL_RG16F",
                   IGL.GLRGBA16F           => "IGL.GL_RGBA16F",
                   IGL.GLR32F              => "IGL.GL_R32F",
                   IGL.GLRg32F             => "IGL.GL_RG32F",
                   IGL.GLRGBA32F           => "IGL.GL_RGBA32F",
                   IGL.GLR11FG11FB10F      => "IGL.GL_R11F_G11F_B10F",
                   IGL.GLRGB9E5            => "IGL.GL_RGB9_E5 ",
                   IGL.GLR8I               => "IGL.GL_R8I",
                   IGL.GLR8UI              => "IGL.GL_R8UI",
                   IGL.GLRg8I              => "IGL.GL_RG8I",
                   IGL.GLRg8UI             => "IGL.GL_RG8UI",
                   IGL.GLRGBA8I            => "IGL.GL_RGBA8I",
                   IGL.GLRGBA8UI           => "IGL.GL_RGBA8UI",
                   IGL.GLR16I              => "IGL.GL_R16I",
                   IGL.GLR16UI             => "IGL.GL_R16UI",
                   IGL.GLRg16I             => "IGL.GL_RG16I",
                   IGL.GLRg16UI            => "IGL.GL_RG16UI",
                   IGL.GLRGBA16I           => "IGL.GL_RGBA16I",
                   IGL.GLRGBA16UI          => "IGL.GL_RGBA16UI",
                   IGL.GLR32I              => "IGL.GL_R32I",
                   IGL.GLR32UI             => "IGL.GL_R32UI",
                   IGL.GLRg32I             => "IGL.GL_RG32I",
                   IGL.GLRg32UI            => "IGL.GL_RG32UI",
                   IGL.GLRGBA32I           => "IGL.GL_RGBA32I",
                   IGL.GLRGBA32UI          => "IGL.GL_RGBA32UI",
                   IGL.GLDepthComponent24  => "IGL.GL_DEPTH_COMPONENT24 ",
                   IGL.GLDepthComponent32F => "IGL.GL_DEPTH_COMPONENT32F",
                   IGL.GLStencilIndex8     => "IGL.GL_STENCIL_INDEX8",
                   IGL.GLDepth24Stencil8   => "IGL.GL_DEPTH24_STENCIL8",
                   IGL.GLDepth32FStencil8  => "IGL.GL_DEPTH32F_STENCIL8",
                   IGL.GLColorIndex        => "IGL.GL_COLOR_INDEX",

                   // ----------------------------------

                   var _ => $"Invalid format: {format}"
               };
    }

    /// <summary>
    /// Converts a PNG Color Type value to a LughFormat value. The color type value
    /// is retrieved from the PNG image and is used to determine the corresponding
    /// LughFormat value.
    /// </summary>
    /// <seealso cref="Images.Decoders.PNGDecoder"/>
    public static int PNGColorToLughFormat( int colorType )
    {
        return colorType switch
               {
                   1 => Alpha,
                   2 => LuminanceAlpha,
                   3 => RGB888,
                   4 => RGBA8888,
                   5 => RGB565,
                   6 => RGBA4444,

                   // ----------------------------------

                   var _ => throw new LughRuntimeException( $"Unknown PNG Color Type: {colorType}" )
               };
    }

    /// <summary>
    /// Converts a <see cref="LughFormat"/> value to the corresponding
    /// <see cref="System.Drawing.Imaging.PixelFormat"/>.
    /// </summary>
    /// <param name="format">The pixel format of type <c>LughFormat</c>.</param>
    /// <returns>The corresponding <see cref="System.Drawing.Imaging.PixelFormat"/>.</returns>
    /// <exception cref="LughRuntimeException">
    /// Thrown if the provided format is invalid or unsupported.
    /// </exception>
    [SupportedOSPlatform( "windows" )]
    public static System.Drawing.Imaging.PixelFormat ToSystemPixelFormat( int format )
    {
        return format switch
               {
                   Alpha          => System.Drawing.Imaging.PixelFormat.Alpha,
                   LuminanceAlpha => System.Drawing.Imaging.PixelFormat.Alpha,
                   RGB565         => System.Drawing.Imaging.PixelFormat.Format16bppRgb565,
                   RGB888         => System.Drawing.Imaging.PixelFormat.Format32bppRgb,
                   RGBA8888       => System.Drawing.Imaging.PixelFormat.Format32bppArgb,
                   RGBA4444       => System.Drawing.Imaging.PixelFormat.Format32bppArgb,

                   // ----------------------------------

                   var _ => throw new LughRuntimeException( $"Invalid format: {format}" )
               };
    }

    /// <summary>
    /// Converts a PNG color type and bit depth to a LughFormat value. If an
    /// invalid color type or bit depth is provided, the function returns
    /// <see cref="Invalid"/>, and this must be handled by the caller.
    /// <br/>
    /// For example:
    /// <code>
    /// var colorType = 6;<br/>
    /// var bitDepth = 8;<br/>
    /// var format = LughFormat.FromPNGColorAndBitDepth( colorType, bitDepth );<br/>
    /// </code>
    /// This code will result in the <see cref="RGBA8888"/> format
    /// being assigned to the <c>format</c> variable.
    /// <br/>
    /// </summary>
    public static int FromPNGColorAndBitDepth( byte colorType, byte bitDepth )
    {
        // Map PNG color type and bit depth to the format
        int format = ( colorType, bitDepth ) switch
                     {
                         (6, 8) => RGBA8888,       // Truecolor with alpha, 8 bits
                         (6, 4) => RGBA4444,       // Truecolor with alpha, 4 bits
                         (2, 8) => RGB888,         // Truecolor, 8 bits
                         (0, 8) => Alpha,          // Grayscale, 8 bits
                         (4, 8) => LuminanceAlpha, // Grayscale with alpha, 8 bits
                         (2, 5) => RGB565,         // Truecolor, 5 bits
                         (3, 8) => IndexedColor,   // Indexed color, 8 bits

                         // ----------------------------------

                         // Invalid format, handled by caller
                         var _ => Invalid
                     };

        return format;
    }

    /// <summary>
    /// Determines whether the given format is valid.
    /// </summary>
    /// <param name="format">The format to check.</param>
    /// <returns>True if the format is valid; otherwise, false.</returns>
    public static bool IsValidFormat( int format )
    {
        return format is >= Alpha and <= IndexedColor;
    }
}

// ========================================================================
// ========================================================================
