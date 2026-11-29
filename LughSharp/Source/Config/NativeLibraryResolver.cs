// ///////////////////////////////////////////////////////////////////////////////
// MIT License
//
// Copyright (c) 2024 Circa64 Software Projects / Richard Ikin.
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// ///////////////////////////////////////////////////////////////////////////////

using LughSharp.Source.Audio.OpenAL;

namespace LughSharp.Source.Config;

/// <summary>
/// The single <see cref="NativeLibrary.SetDllImportResolver"/> registration for the
/// LughSharp assembly. Only one resolver may be registered per assembly, so every
/// native library mapping must live here.
/// <para>
/// Handles:
/// <list type="bullet">
/// <item>OpenAL: maps the logical "OpenAL" name to the platform specific system library.</item>
/// <item>
/// Bundled natives (gdx2d, freetype, ...): probes <c>runtimes/&lt;rid&gt;/native/</c> under the
/// application base directory, so the correct architecture is chosen when the framework is
/// consumed via ProjectReference (NuGet consumers get this from deps.json automatically).
/// </item>
/// </list>
/// Returning <see cref="IntPtr.Zero"/> falls back to the default runtime probing.
/// </para>
/// </summary>
internal static class NativeLibraryResolver
{
    // A library module initialiser is deliberate here: the resolver must be registered before
    // the first P/Invoke into any LughSharp native, regardless of which class triggers it.
#pragma warning disable CA2255
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void Initialise()
    {
        NativeLibrary.SetDllImportResolver( typeof( NativeLibraryResolver ).Assembly, Resolve );
    }

    /// <summary>
    /// Loads <paramref name="libraryName"/> exactly as a LughSharp <c>[DllImport]</c> would,
    /// returning <see cref="IntPtr.Zero"/> if it cannot be found. Used by the smoke test.
    /// </summary>
    internal static IntPtr Load( string libraryName )
    {
        Assembly assembly = typeof( NativeLibraryResolver ).Assembly;
        IntPtr   handle   = Resolve( libraryName, assembly, null );

        if ( handle == IntPtr.Zero )
        {
            NativeLibrary.TryLoad( libraryName, assembly, null, out handle );
        }

        return handle;
    }

    private static IntPtr Resolve( string libraryName, Assembly assembly, DllImportSearchPath? searchPath )
    {
        if ( libraryName == AL.OpenALDll )
        {
            return ResolveOpenAL( assembly );
        }

        return ResolveBundled( libraryName );
    }

    private static IntPtr ResolveOpenAL( Assembly assembly )
    {
        IntPtr handle;

        if ( OperatingSystem.IsWindows() )
        {
            NativeLibrary.TryLoad( "openal32.dll", assembly, DllImportSearchPath.System32, out handle );
        }
        else if ( OperatingSystem.IsMacOS() )
        {
            NativeLibrary.TryLoad( "/System/Library/Frameworks/OpenAL.framework/OpenAL", out handle );
        }
        else
        {
            NativeLibrary.TryLoad( "libopenal.so.1", assembly, DllImportSearchPath.System32, out handle );
        }

        return handle;
    }

    private static IntPtr ResolveBundled( string libraryName )
    {
        string? rid = GetRuntimeIdentifier();

        if ( rid == null )
        {
            return IntPtr.Zero;
        }

        string fileName = OperatingSystem.IsWindows() ? $"{libraryName}.dll"
                        : OperatingSystem.IsMacOS()   ? $"lib{libraryName}.dylib"
                                                      : $"lib{libraryName}.so";

        string path = Path.Combine( AppContext.BaseDirectory, "runtimes", rid, "native", fileName );

        if ( File.Exists( path ) && NativeLibrary.TryLoad( path, out IntPtr handle ) )
        {
            return handle;
        }

        return IntPtr.Zero;
    }

    private static string? GetRuntimeIdentifier()
    {
        string? os = OperatingSystem.IsWindows() ? "win"
                   : OperatingSystem.IsMacOS()   ? "osx"
                   : OperatingSystem.IsLinux()   ? "linux"
                                                 : null;

        string? arch = RuntimeInformation.ProcessArchitecture switch
                       {
                           Architecture.X64   => "x64",
                           Architecture.X86   => "x86",
                           Architecture.Arm64 => "arm64",
                           Architecture.Arm   => "arm",

                           // ----------------------------------

                           var _ => null
                       };

        return ( os == null ) || ( arch == null ) ? null : $"{os}-{arch}";
    }
}

// ============================================================================
// ============================================================================
