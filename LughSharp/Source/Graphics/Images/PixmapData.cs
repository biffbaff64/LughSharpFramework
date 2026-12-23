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

namespace LughSharp.Source.Graphics.Images;

/// <summary>
/// Simple pixmap struct holding the pixel data, the dimensions and the
/// format of the pixmap.
/// </summary>
[PublicAPI]
[StructLayout( LayoutKind.Sequential )]
public struct PixmapData()
{
    /// <summary>
    /// The Width of the pixmap in pixels.
    /// </summary>
    public int Width { get; set; } = 0;

    /// <summary>
    /// The Height of the pixmap in pixels.
    /// </summary>
    public int Height { get; set; } = 0;

    /// <summary>
    /// The Color type of the pixmap.
    /// </summary>
    public int ColorFormat { get; set; } = 0;

    /// <summary>
    /// The Number of bits per pixel.
    /// </summary>
    public byte BitDepth { get; set; } = 0;

    /// <summary>
    /// The Number of bytes per pixel.
    /// </summary>
    public int BytesPerPixel { get; set; } = 0;

    /// <summary>
    /// The Blend mode.
    /// </summary>
    public uint Blend { get; set; } = 0;

    /// <summary>
    /// The Scale mode.
    /// </summary>
    public uint Scale { get; set; } = 0;

    /// <summary>
    /// The Pixel data.
    /// </summary>
    public byte[] Pixels { get; set; } = [ ];

    // ========================================================================

    public void DebugPrint()
    {
        TraceLog.Debug( $"Width        : {Width}" );
        TraceLog.Debug( $"Height       : {Height}" );
        TraceLog.Debug( $"ColorType    : {ColorFormat}" );
        TraceLog.Debug( $"Blend        : {Blend}" );
        TraceLog.Debug( $"Scale        : {Scale}" );
        TraceLog.Debug( $"BitDepth     : {BitDepth}" );
        TraceLog.Debug( $"BytesPerPixel: {BytesPerPixel}" );
    }
}

// ============================================================================
// ============================================================================
