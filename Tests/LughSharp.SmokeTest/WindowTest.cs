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

using System.Diagnostics;
using System.Runtime.InteropServices;

using LughSharp.Source;
using LughSharp.Source.Graphics.OpenGL;

using LughSharpDesktopGLBackend;

namespace LughSharp.SmokeTest;

/// <summary>
/// Opens a real window through the DesktopGL backend and drives a handful of frames,
/// making OpenGL calls through the framework's bindings each frame.
/// <para>
/// The test runs in a child process. On x86 a calling-convention mismatch on the native
/// bindings does not necessarily fail a call: the interop stub restores the stack pointer,
/// and the damage typically surfaces as a crash during shutdown. Running in a child lets
/// the parent see that abnormal exit and report it as a failure.
/// </para>
/// </summary>
internal static class WindowTest
{
    public const string ChildSwitch = "--window-child";

    private const int FramesToRender  = 30;
    private const int ExitPassed      = 0;
    private const int ExitTestFailed  = 2;
    private const int TimeoutMs       = 60_000;

    /// <summary>
    /// Parent side: launches this executable as the child and checks how it exited.
    /// </summary>
    public static void Run()
    {
        var startInfo = new ProcessStartInfo( Environment.ProcessPath!, ChildSwitch )
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
        };

        using Process child = Process.Start( startInfo )
                              ?? throw new InvalidOperationException( "could not start window test process" );

        // Read both streams asynchronously so a chatty child can't deadlock on a full pipe.
        Task< string > stdout = child.StandardOutput.ReadToEndAsync();
        Task< string > stderr = child.StandardError.ReadToEndAsync();

        if ( !child.WaitForExit( TimeoutMs ) )
        {
            child.Kill( true );

            throw new InvalidOperationException( $"window test did not finish within {TimeoutMs / 1000}s" );
        }

        // Only echo the child's result lines, not the framework's debug logging.
        foreach ( string line in stdout.Result.Split( '\n' ).Where( l => l.StartsWith( "        " ) ) )
        {
            Console.WriteLine( line.TrimEnd() );
        }

        switch ( child.ExitCode )
        {
            case ExitPassed:
                return;

            case ExitTestFailed:
                throw new InvalidOperationException( "window test reported a failure (see above)" );

            default:
                string error = stderr.Result.Trim();

                throw new InvalidOperationException( $"window test process terminated abnormally, exit code "
                                                     + $"{child.ExitCode} (0x{child.ExitCode:X8}). This usually means "
                                                     + "native stack corruption, e.g. a calling-convention mismatch."
                                                     + ( error.Length > 0 ? $" stderr: {error}" : "" ) );
        }
    }

    /// <summary>
    /// Child side: opens the window, renders, and returns an exit code for the parent.
    /// </summary>
    public static int RunChild()
    {
        var listener = new Listener();

        try
        {
            var config = new DesktopGLApplicationConfiguration
            {
                Title        = "LughSharp Smoke Test",
                WindowWidth  = 320,
                WindowHeight = 240,
            };

            new DesktopGLApplication( listener, config ).Run();
        }
        catch ( Exception e )
        {
            Console.WriteLine( $"        {e.GetType().Name}: {e.Message}" );

            return ExitTestFailed;
        }

        if ( listener.Failure != null )
        {
            Console.WriteLine( $"        GL call failed: {listener.Failure.GetType().Name}: {listener.Failure.Message}" );

            return ExitTestFailed;
        }

        if ( listener.Frames < FramesToRender )
        {
            Console.WriteLine( $"        only {listener.Frames} of {FramesToRender} frames rendered" );

            return ExitTestFailed;
        }

        Console.WriteLine( $"        GL_VERSION  : {listener.Version}" );
        Console.WriteLine( $"        GL_RENDERER : {listener.Renderer}" );

        return ExitPassed;
    }

    // ========================================================================

    private sealed class Listener : ApplicationAdapter
    {
        public int        Frames   { get; private set; }
        public Exception? Failure  { get; private set; }
        public string?    Version  { get; private set; }
        public string?    Renderer { get; private set; }

        public override void Render( float delta )
        {
            if ( ( Failure != null ) || ( Frames >= FramesToRender ) )
            {
                return;
            }

            try
            {
                if ( Frames == 0 )
                {
                    Version  = GetGLString( IGL.GLVersion );
                    Renderer = GetGLString( IGL.GLRenderer );

                    Program.Check( !string.IsNullOrEmpty( Version ), "glGetString(GL_VERSION) returned null" );
                }

                // Alternate colours so a visible window shows it is really rendering.
                float shade = ( Frames % 2 ) == 0 ? 0.2f : 0.4f;

                Engine.GL.Viewport( 0, 0, 320, 240 );
                Engine.GL.ClearColor( shade, 0.1f, shade, 1f );
                Engine.GL.Clear( IGL.GLColorBufferBit );

                int error = Engine.GL.GetError();
                Program.Check( error == 0, $"glGetError returned 0x{error:X}" );

                Frames++;
            }
            catch ( Exception e )
            {
                Failure = e;
            }

            if ( ( Failure != null ) || ( Frames >= FramesToRender ) )
            {
                Engine.App.ApplicationExit();
            }
        }

        private static unsafe string? GetGLString( int name )
        {
            return Marshal.PtrToStringAnsi( ( IntPtr )Engine.GL.GetString( name ) );
        }
    }
}
