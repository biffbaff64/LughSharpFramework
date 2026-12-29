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

namespace LughSharp.Source.Input.Controllers.Mappings;

/// <summary>
/// Default Game Controller button mappings.May work nicely with generic controllers,
/// and provides a good base for adapting for local controller data.
/// </summary>
[PublicAPI]
public class DefaultControllerMap : IControlMapData
{
    public const string Name = "Default Controller Map";

    public const float MinRange         = -1.0f;
    public const float MaxRange         = 1.0f;
    public const float DeadZone         = 0.5f;
    public const int   ButtonX          = 2;
    public const int   ButtonY          = 3;
    public const int   ButtonA          = 0;
    public const int   ButtonB          = 1;
    public const int   ButtonBack       = 6;
    public const int   ButtonStart      = 7;
    public const int   ButtonLb         = 4;
    public const int   ButtonL3         = 8;
    public const int   ButtonRb         = 5;
    public const int   ButtonR3         = 9;
    public const int   AxisLeftX        = 1; // -1 is left | +1 is right
    public const int   AxisLeftY        = 0; // -1 is up | +1 is down
    public const int   AxisRightX       = 3; // -1 is left | +1 is right
    public const int   AxisRightY       = 2; // -1 is up | +1 is down
    public const int   AxisLeftTrigger  = 4; // value 0 to 1f
    public const int   AxisRightTrigger = 4; // value 0 to -1f
    public const int   DpadUp           = 11;
    public const int   DpadDown         = 12;
    public const int   DpadLeft         = 13;
    public const int   DpadRight        = 14;
    public const int   LeftTrigger      = 4;
    public const int   RightTrigger     = 4;
}

// ============================================================================
// ============================================================================
