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

namespace LughSharp.Source.Graphics.Cameras;

/// <summary>
/// A static class containing default values for camera properties, such as near and
/// far planes, pixels per meter (PPM), zoom level, scene dimensions, and default Z
/// position. These values can be used as defaults when creating or configuring cameras
/// in the graphics system.
/// </summary>
[PublicAPI]
public static class CameraData
{
    public const float DefaultNearPlane   = -100.0f;
    public const float DefaultFarPlane    = 100.0f;
    public const float DefaultPPM         = 1.0f;
    public const float DefaultZoom        = 1.0f;
    public const float DefaultSceneWidth  = 640.0f;
    public const float DefaultSceneHeight = 480.0f;
    public const float DefaultZ           = 1.0f;
    public const float InitialZoom        = 0.0f;
    public const float NoZoom             = 0.0f;
}

// ========================================================================
// ========================================================================