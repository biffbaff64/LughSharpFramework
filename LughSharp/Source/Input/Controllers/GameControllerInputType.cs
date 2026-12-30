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


namespace LughSharp.Source.Input.Controllers;

/// <summary>
/// Specifies the type of an input on a game controller.
/// </summary>
[PublicAPI]
public enum GameControllerInputType
{
    /// <summary>
    /// A digital input which is either pressed or released.
    /// </summary>
    Button,

    /// <summary>
    /// An analogue input reporting a value within a range, such as one direction
    /// of a thumbstick or a trigger.
    /// </summary>
    Axis,

    /// <summary>
    /// A sliding control, separate from the standard axes.
    /// </summary>
    Slider,

    /// <summary>
    /// A point-of-view (POV) hat or directional pad, reporting a direction.
    /// </summary>
    Pov,

    /// <summary>
    /// A motion sensor which measures acceleration.
    /// </summary>
    Accelerometer
}

// ============================================================================
// ============================================================================

