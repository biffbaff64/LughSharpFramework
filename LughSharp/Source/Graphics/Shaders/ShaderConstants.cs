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

namespace LughSharp.Source.Graphics.Shaders;

/// <summary>
/// Names of the standard vertex attributes, uniforms and varyings used by the
/// frameworks shaders.
/// <para>
/// These names must match the names written in the GLSL sources; if a name drifts,
/// <see cref="ShaderProgram"/> logs the missing attribute or uniform (Debug builds).
/// </para>
/// </summary>
[PublicAPI]
public class ShaderConstants
{
    // ----- Attributes -----
    public const string AColor     = "a_color";
    public const string APosition  = "a_position";
    public const string ATexCoord  = "a_texCoord";
    public const string ATexCoord0 = "a_texCoord0";

    // ----- Uniforms -----
    public const string UProjectionMatrix = "u_projectionMatrix";
    public const string UViewMatrix       = "u_viewMatrix";
    public const string UModelMatrix      = "u_modelMatrix";
    public const string UTexture          = "u_texture";
    public const string UCombinedMatrix   = "u_combinedMatrix";

    // ----- Varyings -----
    public const string VTextureCoordinates = "v_texCoords";
    public const string VVcolor             = "v_color";
    public const string VFragColor          = "fragColor";
}

// ============================================================================
// ============================================================================
