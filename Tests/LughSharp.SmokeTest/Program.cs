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

using System.Runtime.InteropServices;

using LughSharp.Source.Config;
using LughSharp.Source.Graphics.Fonts.Freetype;

namespace LughSharp.SmokeTest;

/// <summary>
/// Exercises every native dependency of the framework in the current process architecture.
/// <para>
/// Exit code 0 = everything passed (skips allowed), 1 = at least one failure.
/// </para>
/// <para>
/// Arguments:
/// <list type="bullet">
/// <item><c>--window</c> : also open a real window and make OpenGL calls (needs a GPU / GL driver).</item>
/// <item><c>--require-openal</c> : treat a missing OpenAL install as a failure rather than a skip.</item>
/// </list>
/// </para>
/// </summary>
internal static class Program
{
    private static int Main( string[] args )
    {
        if ( args.Contains( WindowTest.ChildSwitch ) )
        {
            return WindowTest.RunChild();
        }

        bool window        = args.Contains( "--window" );
        bool requireOpenAL = args.Contains( "--require-openal" );

        var results = new SmokeResults();

        Console.WriteLine( $"LughSharp smoke test" );
        Console.WriteLine( $"  Process : {RuntimeInformation.ProcessArchitecture} ({IntPtr.Size * 8}-bit)" );
        Console.WriteLine( $"  OS      : {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})" );
        Console.WriteLine( $"  Runtime : {RuntimeInformation.FrameworkDescription}" );
        Console.WriteLine();

        results.Run( "LughPlatform.Is64Bit matches process", () =>
        {
            Check( LughPlatform.Is64Bit == Environment.Is64BitProcess,
                   $"Is64Bit={LughPlatform.Is64Bit}, Is64BitProcess={Environment.Is64BitProcess}" );
        } );

        // ------------------------------------------------------------------
        // Bundled natives, resolved exactly as the framework's [DllImport]s would be.

        results.Run( "freetype loads and exports symbols", () =>
        {
            RequireExports( "freetype", "FT_Init_FreeType", "FT_Done_FreeType", "FT_New_Memory_Face" );
        } );

        results.Run( "gdx2d loads and exports symbols", () =>
        {
            RequireExports( "gdx2d", "gdx2d_new", "gdx2d_load", "gdx2d_clear" );
        } );

        results.Run( "FreeType init / done round-trip", () =>
        {
            using FreeType.Library library = FreeType.InitFreeType();
            Check( library.Address != IntPtr.Zero, "FT_Init_FreeType returned a null library" );
        } );

        // ------------------------------------------------------------------
        // GLFW (DotGLFW ships its own natives).

        results.Run( "GLFW init / terminate", () =>
        {
            Check( DotGLFW.Glfw.Init(), "glfwInit returned false" );
            DotGLFW.Glfw.Terminate();
        } );

        // ------------------------------------------------------------------
        // OpenAL is a system install, not bundled, so a missing library is a skip by default.

//        results.Run( "OpenAL open / close default device", () =>
//        {
//            IntPtr device;
//
//            try
//            {
//                device = ALC.OpenDevice( null! );
//            }
//            catch ( DllNotFoundException ) when ( !requireOpenAL )
//            {
//                throw new SkipException( "OpenAL is not installed" );
//            }
//
//            if ( device == IntPtr.Zero )
//            {
//                throw new SkipException( "OpenAL loaded, but no audio device is available" );
//            }
//
//            ALC.CloseDevice( device );
//        } );

        // ------------------------------------------------------------------

        if ( window )
        {
            results.Run( "Window + OpenGL calls", WindowTest.Run );
        }
        else
        {
            results.Skip( "Window + OpenGL calls", "pass --window to enable" );
        }

        return results.Report();
    }

    // ========================================================================

    private static void RequireExports( string library, params string[] exports )
    {
        // Resolves exactly as the framework's [DllImport]s do (runtimes/<rid>/native/ first).
        IntPtr handle = NativeLibraryResolver.Load( library );

        Check( handle != IntPtr.Zero, $"{library} not found for {RuntimeInformation.ProcessArchitecture}" );

        string[] missing = exports.Where( e => !NativeLibrary.TryGetExport( handle, e, out _ ) ).ToArray();

        Check( missing.Length == 0, $"missing exports: {string.Join( ", ", missing )}" );
    }

    internal static void Check( bool condition, string message )
    {
        if ( !condition )
        {
            throw new InvalidOperationException( message );
        }
    }
}

// ============================================================================

internal sealed class SkipException( string reason ) : Exception( reason );

internal sealed class SmokeResults
{
    private int _passed;
    private int _failed;
    private int _skipped;

    public void Run( string name, Action test )
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine( $"  PASS  {name}" );
        }
        catch ( SkipException e )
        {
            Skip( name, e.Message );
        }
        catch ( Exception e )
        {
            _failed++;
            Console.WriteLine( $"  FAIL  {name}" );
            Console.WriteLine( $"        {e.GetType().Name}: {e.Message}" );

            if ( e.InnerException != null )
            {
                Console.WriteLine( $"        inner {e.InnerException.GetType().Name}: {e.InnerException.Message}" );
            }
        }
    }

    public void Skip( string name, string reason )
    {
        _skipped++;
        Console.WriteLine( $"  SKIP  {name} ({reason})" );
    }

    public int Report()
    {
        Console.WriteLine();
        Console.WriteLine( $"{_passed} passed, {_failed} failed, {_skipped} skipped" );

        return _failed == 0 ? 0 : 1;
    }
}

// ============================================================================
// ============================================================================

