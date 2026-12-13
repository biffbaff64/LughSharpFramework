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

namespace LughSharp.Source.Graphics.G2D;

/// <summary>
/// Defines possible playback modes for an <see cref="Animation{T}"/>.
/// </summary>
[PublicAPI]
public enum AnimationMode
{
    /// <summary>
    /// No animation mode set.
    /// </summary>
    None,

    /// <summary>
    /// Runs through the animation from frame 0 to the last frame, then stops.
    /// </summary>
    Normal,

    /// <summary>
    /// Runs through the animation from the last frame to frame 0, then stops.
    /// </summary>
    Reversed,

    /// <summary>
    /// As <see cref="Normal"/> but looped.
    /// </summary>
    Loop,

    /// <summary>
    /// As <see cref="Reversed"/> but looped.
    /// </summary>
    LoopReversed,

    /// <summary>
    /// Looped animation sequence that runs from frame 0 to the last frame, and then
    /// back down the frames to frame 0 again.
    /// </summary>
    LoopPingpong,

    /// <summary>
    /// Looped animation sequence that displays random frames from the animation#
    /// sequence.
    /// </summary>
    LoopRandom
}

// ============================================================================
// ============================================================================


