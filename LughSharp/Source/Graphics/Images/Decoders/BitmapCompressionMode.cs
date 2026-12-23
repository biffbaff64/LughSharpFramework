// // /////////////////////////////////////////////////////////////////////////////
// //  MIT License
// //
// //  Copyright (c) 2024 Richard Ikin
// //
// //  Permission is hereby granted, free of charge, to any person obtaining a copy
// //  of this software and associated documentation files (the "Software"), to deal
// //  in the Software without restriction, including without limitation the rights
// //  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// //  copies of the Software, and to permit persons to whom the Software is
// //  furnished to do so, subject to the following conditions:
// //
// //  The above copyright notice and this permission notice shall be included in all
// //  copies or substantial portions of the Software.
// //
// //  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// //  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// //  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// //  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// //  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// //  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// //  SOFTWARE.
// // /////////////////////////////////////////////////////////////////////////////

namespace LughSharp.Source.Graphics.Images.Decoders;

/// <summary>
/// 
/// </summary>
[PublicAPI]
public enum BitmapCompressionMode : uint
{
    /// <summary>
    ///  The standard uncompressed mode used for most BMP files. It stores raw
    /// pixel data sequentially without any compression.
    /// </summary>
    BiRGB = 0,

    /// <summary>
    /// Run-Length Encoding (RLE) used exclusively for 8-bit (256-color) paletted
    /// bitmaps. It compresses consecutive matching color indices into pairs of
    /// count and color data.
    /// </summary>
    BiRle8 = 1,

    /// <summary>
    /// Run-Length Encoding used exclusively for 4-bit (16-color) paletted bitmaps,
    /// working on the same repetition-counting principle for 4-bit nibbles.
    /// </summary>
    BiRle4 = 2,

    /// <summary>
    /// Used for 16-bit or 32-bit high-color and true-color images. Instead of
    /// compression, it uses explicit red, green, and blue bit masks in the header
    /// to define how color channels are packed into each pixel.
    /// </summary>
    BiBitfields = 3,

    /// <summary>
    /// Later extension in certain device/driver specs allowing embedded JPEG streams
    /// directly inside a BMP wrapper, though rarely used in standard file creation.
    /// </summary>
    BiJpeg = 4,

    /// <summary>
    /// Later extension in certain device/driver specs allowing embedded PNG streams
    /// directly inside a BMP wrapper, though rarely used in standard file creation.
    /// </summary>
    BiPNG = 5
}

// ============================================================================
// ============================================================================

