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

namespace LughSharp.Source.Utils.Logging;

[PublicAPI]
public class BuildInfo
{
//    private readonly Assembly _asm = typeof( BuildInfo ).Assembly;
    private readonly Assembly? _asm;

    // ========================================================================
    
    /// <summary>
    /// Creates a new instance of <see cref="BuildInfo"/>.
    /// </summary>
    /// <param name="asm"> The assembly to get build information from. </param>
    public BuildInfo( Assembly asm )
    {
        //TODO: I haven't made this a primary constructor yet as this constructor
        // may do more than just set the assembly.
        _asm = asm;
    }
    
    // <AssemblyVersion> -> System.Version (Major.Minor.Build.Revision)

    public Version? GetAssemblyVersion()
    {
        Assembly asm = _asm ?? typeof( BuildInfo ).Assembly;
        
        return asm.GetName().Version;
    }

    // <FileVersion>
    public string? GetFileVersion()
    {
        Assembly asm = _asm ?? typeof( BuildInfo ).Assembly;

        return asm.GetCustomAttribute< AssemblyFileVersionAttribute >()?.Version;
    }

    // <Version> / <InformationalVersion>  (the "product version", can include text like -beta)
    public string? GetProductVersion()
    {
        Assembly asm = _asm ?? typeof( BuildInfo ).Assembly;

        return asm.GetCustomAttribute< AssemblyInformationalVersionAttribute >()?.InformationalVersion;
    }

    // The custom build number from the .csproj file

    public string GetBuildNumber()
    {
        Assembly asm = _asm ?? typeof( BuildInfo ).Assembly;

        return asm.GetCustomAttributes< AssemblyMetadataAttribute >()
                   .FirstOrDefault( a => a.Key == "BuildNumber" )?.Value ?? "dev";
    }
}

// ============================================================================
// ============================================================================
