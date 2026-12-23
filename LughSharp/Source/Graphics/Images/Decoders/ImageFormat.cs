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

[PublicAPI]
public class ImageFormat
{
    public const int CimFormat = 0;
    public const int PngFormat = 1;

    /// <summary>
    /// Microsoft Composite IMage, or CIM, format.
    /// </summary>
    public static readonly ImageFormat CIM = new( ".cim", CimFormat );

    /// <summary>
    /// Portable Network Graphics, or PNG, format.
    /// </summary>
    public static readonly ImageFormat PNG = new( ".png", PngFormat );

    /// <summary>
    /// The file extension of the image format.
    /// </summary>
    public string Extension { get; }

    /// <summary>
    /// The file type of the image format, either CimFormat or PngFormat.
    /// </summary>
    public int FType { get; }

    // Private constructor for use by CIM and PNG.
    private ImageFormat( string extension, int ftype )
    {
        Extension = extension;
        FType     = ftype;
    }
}

// ============================================================================
// ============================================================================
