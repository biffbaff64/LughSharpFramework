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
/// BMP Header Structure.
/// <br/>Bytes 0 - 1: File signature/identifier; must be 0x4D42 in hex or "BM" in ASCII.
/// <br/>Bytes 2 - 5: Size of the file in bytes.
/// <br/>Bytes 6 - 7: Reserved, must be 0.
/// <br/>Bytes 8 - 9: Reserved, must be 0.
/// <br/>Bytes 10 - 13: Offset to the pixel array from the beginning of the file.
/// </summary>
[PublicAPI]
[StructLayout( LayoutKind.Sequential )]
public struct BitmapFileHeader
{
    public ushort FileType           { get; set; } // 2 bytes, 'BM'
    public uint   FileSize           { get; set; } // 4 bytes, size of the file in bytes
    public ushort Reserved1          { get; set; } // 2 bytes, always 0
    public ushort Reserved2          { get; set; } // 2 bytes, always 0
    public uint   OffsetToPixelArray { get; set; } // 4 bytes, offset to the pixel array from the beginning of the file
}

// ============================================================================
// ============================================================================

