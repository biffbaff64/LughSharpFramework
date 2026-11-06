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

namespace LughSharp.Source.Graphics.Viewports;

/// <summary>
/// Enumeration of the supported viewport types.
/// </summary>
public enum ViewportType
{
    /// <summary>
    /// A viewport that keeps the world aspect ratio by extending the world in one direction.
    /// The world is first scaled to fit within the viewport, then the shorter dimension is
    /// lengthened to fill the viewport. A maximum size can be specified to limit how much the
    /// world is extended and black bars (letterboxing) are used for any remaining space.
    /// </summary>
    Extended,

    /// <summary>
    /// A ScalingViewport that uses <see cref="Scaling.Fill"/> so it keeps the aspect
    /// ratio by scaling the world up to take the whole screen (some of the world may
    /// be off screen).
    /// </summary>
    Fill,

    /// <summary>
    /// A ScalingViewport that uses <see cref="Scaling.Fit"/> so it keeps the aspect
    /// ratio by scaling the world up to fit the screen, adding black bars (letterboxing)
    /// for the remaining space.
    /// </summary>
    Fit,

    /// <summary>
    /// A ScalingViewport that uses <see cref="Scaling.Stretch"/> so it does not
    /// keep the aspect ratio, the world is scaled to take the whole screen.
    /// </summary>
    Stretch,

    /// <summary>
    /// A viewport where the world size is based on the size of the screen.
    /// By default 1 world unit == 1 screen pixel, but this ratio can be
    /// changed by modifying the Units Per Pixel, whioch would need to be
    /// supported in a ScreenViewport class.
    /// </summary>
    Screen,

    /// <summary>
    /// A viewport that scales the world using <see cref="Scaling"/>.
    /// <para>
    /// <see cref="Scaling.Fit"/> keeps the aspect ratio by scaling the world up to
    /// fit the screen, adding black bars (letterboxing) for the remaining space.
    /// </para>
    /// <para>
    /// <see cref="Scaling.Fill"/> keeps the aspect ratio by scaling the world up to
    /// take the whole screen (some of the world may be off screen).
    /// </para>
    /// <para>
    /// <see cref="Scaling.Stretch"/> does not keep the aspect ratio, the world is
    /// scaled to take the whole screen.
    /// </para>
    /// <para>
    /// <see cref="Scaling.None"/> keeps the aspect ratio by using a fixed size world
    /// (the world may not fill the screen or some of the world may be off screen).
    /// </para>
    /// </summary>
    Scaling
}

// ============================================================================
// ============================================================================


