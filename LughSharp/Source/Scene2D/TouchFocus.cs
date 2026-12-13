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

using LughSharp.Source.Scene2D.Listeners;
using LughSharp.Source.Utils.Pooling;

namespace LughSharp.Source.Scene2D;

/// <summary>
/// Represents a focus management structure used to track touch input interactions
/// in a 2D scene graph. TouchFocus stores information about an input event, including
/// the target actor, the associated listener, and touch-specific attributes such as
/// pointer and button. This class is used by the Stage to manage and dispatch
/// touch-based input events to the appropriate listeners.
/// </summary>
/// <remarks>
/// This class is designed for use in a pooling system and implements the
/// <see cref="IPoolable"/> interface. The implemented <c>Reset</c> method clears
/// the internal state of the instance to prepare it for reuse.
/// </remarks>
[PublicAPI]
public class TouchFocus : IPoolable //IComparable< TouchFocus >
{
    public IEventListener? Listener      { get; set; }
    public Actor?          ListenerActor { get; set; }
    public Actor?          Target        { get; set; }
    public int             Button        { get; set; }
    public int             Pointer       { get; set; }

    /// <summary>
    /// Resets the touch focus state to default values.
    /// </summary>
    public void Reset()
    {
        ListenerActor = null;
        Listener      = null;
        Target        = null;
        Pointer       = 0;
        Button        = 0;
    }
}

// ============================================================================
// ============================================================================


