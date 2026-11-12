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

using LughSharp.Source.Graphics.Utils;
using LughSharp.Source.IO;

namespace LughSharp.Source.Config;

/// <summary>
/// Provides configuration for an application, including settings for graphics, audio,
/// window properties, and more.
/// This class supports extensive customization of the application runtime environment.
/// </summary>
[PublicAPI]
public class ApplicationConfiguration
{
    // ========================================================================
    // General Application Configuration
    // ========================================================================

    /// <inheritdoc cref="HdpiMode.Logical"/>
    public HdpiMode HdpiMode { get; set; } = HdpiMode.Logical;

    // ------------------------------------------

    /// <summary>
    /// The directory where the applications Preferences file will be held. This folder will
    /// be created in the users home directory.
    /// </summary>
    public string PreferencesDirectory { get; set; } = ".prefs/";

    public PathType PreferencesFileType { get; set; } = PathType.External;

    // ------------------------------------------

    public int IdleFPS       { get; set; } = 60;
    public int ForegroundFPS { get; set; } = 60;

    // ------------------------------------------

    public int  AudioDeviceSimultaneousSources { get; set; } = 16;
    public int  AudioDeviceBufferSize          { get; set; } = 512;
    public int  AudioDeviceBufferCount         { get; set; } = 9;
    public bool DisableAudio                   { get; set; } = false;

    // ------------------------------------------

    public int  Depth                  { get; set; } = 16;
    public int  Stencil                { get; set; }
    public int  Samples                { get; set; }
    public int  Red                    { get; set; } = 0b1000;
    public int  Green                  { get; set; } = 0b0100;
    public int  Blue                   { get; set; } = 0b0010;
    public int  Alpha                  { get; set; } = 0b0001;
    public bool TransparentFramebuffer { get; set; }

    // ------------------------------------------

    public int GLContextMajorVersion { get; set; }
    public int GLContextMinorVersion { get; set; }
    public int GLContextRevision     { get; set; }

    // ------------------------------------------

    public GLEmulationType GLEmulation { get; set; } = GLEmulationType.GL20;
    public bool            GLDebug     { get; set; } = false;
    
    /// <summary>
    /// Determines whether the application should pause when it loses focus.
    /// Default is <c>true</c>.
    /// </summary>
    public bool PauseWhenFocusLost { get; set; } = true;

    /// <summary>
    /// Determines whether the application should pause when it is minimized.
    /// Default is <c>true</c>.
    /// </summary>
    public bool PauseWhenMinimized { get; set; } = true;

    /// <summary>
    /// Enable / Disable GL Profiling tests.
    /// </summary>
    public bool GLProfilingEnabled { get; set; } = true;

    /// <summary>
    /// The maximum number of threads to use for network requests.
    /// Default is <see cref="int.MaxValue"/>.
    /// </summary>
    public int MaxNetThreads { get; set; } = int.MaxValue;

    // ========================================================================
    // Window Specific Configuration
    // ========================================================================

    public int       WindowX            { get; set; } = DefaultWindowX;
    public int       WindowY            { get; set; } = DefaultWindowY;
    public int       WindowWidth        { get; set; } = DefaultWindowWidth;
    public int       WindowHeight       { get; set; } = DefaultWindowHeight;
    public int       WindowMinWidth     { get; set; } = DefaultWindowMinWidth;
    public int       WindowMinHeight    { get; set; } = DefaultWindowMinHeight;
    public int       WindowMaxWidth     { get; set; } = DefaultWindowMaxWidth;
    public int       WindowMaxHeight    { get; set; } = DefaultWindowMaxHeight;
    public PathType  WindowIconPathType { get; set; }
    public string[]? WindowIconPaths    { get; set; }

    /// <summary>
    /// Whether the window will be visible on creation. (default true)
    /// </summary>
    public bool InitialVisibility { get; set; } = true;

    /// <summary>
    /// Sets whether to use VSync. This is set to <c>true</c> by default.
    /// <para>
    /// This setting can be changed anytime at runtime via <see cref="IGraphicsDevice.SetVSync(bool)"/>.
    /// </para>
    /// <para>
    /// For multi-window applications, only one (the main) window should enable vsync. Otherwise,
    /// every window will wait for the vertical blank on swap individually, effectively cutting
    /// the frame rate to (refreshRate / numberOfWindows).
    /// </para>
    /// </summary>
    public bool VSyncEnabled { get; set; } = true;

    /// <summary>
    /// Whether the windowed mode window is resizable (default true)
    /// </summary>
    public bool WindowResizable { get; set; } = true;

    /// <summary>
    /// Whether the windowed mode window is decorated, i.e. displaying the title bars.
    /// (default true)
    /// </summary>
    public bool WindowDecorated { get; set; } = true;

    /// <summary>
    /// Whether the window starts maximized. Ignored if the window is full screen.
    /// (default false)
    /// </summary>
    public bool WindowMaximized { get; set; }

    /// <summary>
    /// Whether the window should automatically iconify and restore previous video mode
    /// on input focus loss. (default false). Does nothing in windowed mode.
    /// (default false)
    /// </summary>
    public bool AutoIconify { get; set; }

    /// <summary>
    /// The initial window background color. Defaults to blue.
    /// </summary>
    public Color InitialBackgroundColor { get; set; } = Color.Blue;

    /// <summary>
    /// Sets the window title. Defaults to empty string.
    /// </summary>
    public string? Title { get; set; } = string.Empty;

    // ========================================================================
    // Default window size and position settings.

    protected const int DefaultWindowWidth     = 640;
    protected const int DefaultWindowHeight    = 480;
    protected const int DefaultWindowX         = 80;
    protected const int DefaultWindowY         = 80;
    protected const int DefaultWindowMinWidth  = 320;
    protected const int DefaultWindowMinHeight = 240;
    protected const int DefaultWindowMaxWidth  = 1280;
    protected const int DefaultWindowMaxHeight = 960;

    // ========================================================================
    // Default display mode settings.

    protected const int DefaultRefreshRate  = 60;
    protected const int DefaultBitsPerPixel = 32;

    // ========================================================================

    [PublicAPI]
    public enum GLEmulationType
    {
        AngleGles20,
        GL20,
        GL30,
        GL31,
        GL32
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Creates, and returns, a new ApplicationConfiguration, using settings
    /// from the supplied ApplicationConfiguration object.
    /// </summary>
    public static ApplicationConfiguration Copy( ApplicationConfiguration config )
    {
        var copy = new ApplicationConfiguration();

        copy.Set( config );

        return copy;
    }

    /// <summary>
    /// Sets this ApplicationConfiguration settings, using settings from
    /// the supplied ApplicationConfiguration object.
    /// </summary>
    public void Set( ApplicationConfiguration config )
    {
        DisableAudio                   = config.DisableAudio;
        AudioDeviceSimultaneousSources = config.AudioDeviceSimultaneousSources;
        AudioDeviceBufferSize          = config.AudioDeviceBufferSize;
        AudioDeviceBufferCount         = config.AudioDeviceBufferCount;
        // --------------------------------------
        GLDebug                        = config.GLDebug;
        GLEmulation                    = config.GLEmulation;
        GLContextMajorVersion          = config.GLContextMajorVersion;
        GLContextMinorVersion          = config.GLContextMinorVersion;
        GLContextRevision              = config.GLContextRevision;
        GLProfilingEnabled             = config.GLProfilingEnabled;
        // --------------------------------------
        InitialBackgroundColor         = config.InitialBackgroundColor;
        Red                            = config.Red;
        Green                          = config.Green;
        Blue                           = config.Blue;
        Alpha                          = config.Alpha;
        // --------------------------------------
        PreferencesDirectory           = config.PreferencesDirectory;
        PreferencesFileType            = config.PreferencesFileType;
        // --------------------------------------
        Title                          = config.Title;
        WindowX                        = config.WindowX;
        WindowY                        = config.WindowY;
        WindowWidth                    = config.WindowWidth;
        WindowHeight                   = config.WindowHeight;
        WindowMinWidth                 = config.WindowMinWidth;
        WindowMinHeight                = config.WindowMinHeight;
        WindowMaxWidth                 = config.WindowMaxWidth;
        WindowMaxHeight                = config.WindowMaxHeight;
        WindowIconPathType             = config.WindowIconPathType;
        WindowIconPaths                = config.WindowIconPaths;
        WindowResizable                = config.WindowResizable;
        WindowDecorated                = config.WindowDecorated;
        WindowMaximized                = config.WindowMaximized;
        InitialVisibility              = config.InitialVisibility;
        VSyncEnabled                   = config.VSyncEnabled;
        AutoIconify                    = config.AutoIconify;
        // --------------------------------------
        TransparentFramebuffer         = config.TransparentFramebuffer;
        HdpiMode                       = config.HdpiMode;
        Depth                          = config.Depth;
        Stencil                        = config.Stencil;
        Samples                        = config.Samples;
        IdleFPS                        = config.IdleFPS;
        ForegroundFPS                  = config.ForegroundFPS;
        MaxNetThreads                  = config.MaxNetThreads;
    }

    /// <summary>
    /// Sets the audio device configuration.
    /// </summary>
    /// <param name="simultaniousSources">
    /// the maximum number of sources that can be played simultaniously (default 16)
    /// </param>
    /// <param name="bufferSize">the audio device buffer size in samples (default 512)</param>
    /// <param name="bufferCount">the audio device buffer count (default 9)</param>
    public void SetAudioConfig( int simultaniousSources, int bufferSize, int bufferCount )
    {
        AudioDeviceSimultaneousSources = simultaniousSources;
        AudioDeviceBufferSize          = bufferSize;
        AudioDeviceBufferCount         = bufferCount;
    }

    /// <summary>
    /// Sets which OpenGL version to use to emulate OpenGL ES. If the given major/minor version
    /// is not supported, the backend falls back to OpenGL ES 2.0 emulation through OpenGL 2.0.
    /// The default parameters for major and minor should be 3 and 2 respectively to be compatible
    /// with Mac OS X. Specifying major version 4 and minor version 2 will ensure that all OpenGL ES
    /// 3.0 features are supported. Note however that Mac OS X does only support 3.2.
    /// </summary>
    /// <param name="glVersion"> which OpenGL ES emulation version to use </param>
    /// <param name="glesMajorVersion"> OpenGL ES major version. </param>
    /// <param name="glesMinorVersion"> OpenGL ES minor version. </param>
    public void SetOpenGLEmulation( GLEmulationType glVersion, int glesMajorVersion, int glesMinorVersion )
    {
        GLEmulation           = glVersion;
        GLContextMajorVersion = glesMajorVersion;
        GLContextMinorVersion = glesMinorVersion;
    }

    /// <summary>
    /// Sets the bit depth of the color, depth and stencil buffer as well as multi-sampling.
    /// </summary>
    /// <param name="r"> red bits (default 8) </param>
    /// <param name="g"> green bits (default 8) </param>
    /// <param name="b"> blue bits (default 8) </param>
    /// <param name="a"> alpha bits (default 8) </param>
    /// <param name="depth"> depth bits (default 16) </param>
    /// <param name="stencil"> stencil bits (default 0) </param>
    /// <param name="samples"> MSAA samples (default 0) </param>
    public void SetBackBufferConfig( int r = 0b1000,
                                     int g = 0b1000,
                                     int b = 0b1000,
                                     int a = 0b1000,
                                     int depth = 16,
                                     int stencil = 0,
                                     int samples = 0 )
    {
        Red     = r;
        Green   = g;
        Blue    = b;
        Alpha   = a;
        Depth   = depth;
        Stencil = stencil;
        Samples = samples;
    }

    /// <summary>
    /// Sets the directory where <see cref="IPreferences"/> will be stored, as well as
    /// the file type to be used to store them. Defaults to "$USER_HOME/.prefs/"
    /// and <see cref="PathType"/>.
    /// </summary>
    /// <param name="preferencesDirectory"> The directory where <see cref="IPreferences"/> will be stored. </param>
    /// <param name="preferencesPathType"> See <see cref="PathType"/>. </param>
    public void SetPreferencesConfig( string preferencesDirectory, PathType preferencesPathType )
    {
        PreferencesDirectory = preferencesDirectory;
        PreferencesFileType  = preferencesPathType;
    }

    /// <summary>
    /// Sets the correct values for <see cref="GLContextMajorVersion"/> and
    /// <see cref="GLContextMinorVersion"/>.
    /// </summary>
    /// <param name="major"> The major version of the OpenGL context to use. </param>
    /// <param name="minor"> The minor version of the OpenGL context to use. </param>
    public void SetGLContextVersion( int major, int minor )
    {
        GLContextMajorVersion = major;
        GLContextMinorVersion = minor;
    }

    /// <summary>
    /// Gets the currently active display mode for the primary monitor.
    /// </summary>
    /// <returns>The display mode of the primary monitor.</returns>
    public virtual IGraphicsDevice.DisplayMode GetDisplayMode()
    {
        return GetDisplayMode( DotGLFW.Glfw.GetPrimaryMonitor() );
    }

    /// <summary>
    /// Gets the currently active display mode for the given monitor.
    /// </summary>
    /// <param name="monitor">The monitor to get the display mode for.</param>
    /// <returns>The display mode of the given monitor.</returns>
    /// <returns>
    /// The default implementation returns a default DisplayMode. This method should be
    /// overridden by implementations that provide a properly suitable display mode.
    /// </returns>
    public virtual IGraphicsDevice.DisplayMode GetDisplayMode( DotGLFW.Monitor monitor )
    {
        return new IGraphicsDevice.DisplayMode( DefaultWindowWidth,
                                                DefaultWindowHeight,
                                                DefaultRefreshRate,
                                                DefaultBitsPerPixel );
    }

    /// <summary>
    /// Return the available <see cref="IGraphicsDevice.DisplayMode"/>s of the primary monitor
    /// </summary>
    /// <returns>A list of the available display modes of the primary monitor.</returns>
    /// <remarks>
    /// <b>
    /// The default implementation returns an empty DisplayMode array. This method should be
    /// overridden by implementations that provide a list of available display modes.
    /// </b>
    /// </remarks>
    public virtual IGraphicsDevice.DisplayMode[] GetDisplayModes()
    {
        return Array.Empty< IGraphicsDevice.DisplayMode >();
    }

    /// <summary>
    /// Returns a list of the available <see cref="IGraphicsDevice.DisplayMode"/>s of the given monitor.
    /// </summary>
    /// <param name="monitor">The monitor to get the display modes list for.</param>
    /// <returns>
    /// <b>
    /// The default implementation returns an empty DisplayMode array. This method should be
    /// overridden by implementations that provide a list of available display modes.
    /// </b>
    /// </returns>
    public virtual IGraphicsDevice.DisplayMode[] GetDisplayModes( DotGLFW.Monitor monitor )
    {
        return Array.Empty< IGraphicsDevice.DisplayMode >();
    }

    // ========================================================================

    /// <summary>
    /// Configures the window settings based on the provided configuration.
    /// </summary>
    /// <param name="config">The window configuration to apply.</param>
    public void SetWindowConfiguration( ApplicationConfiguration config )
    {
        WindowX            = config.WindowX;
        WindowY            = config.WindowY;
        WindowWidth        = config.WindowWidth;
        WindowHeight       = config.WindowHeight;
        WindowMinWidth     = config.WindowMinWidth;
        WindowMinHeight    = config.WindowMinHeight;
        WindowMaxWidth     = config.WindowMaxWidth;
        WindowMaxHeight    = config.WindowMaxHeight;
        WindowResizable    = config.WindowResizable;
        WindowDecorated    = config.WindowDecorated;
        WindowMaximized    = config.WindowMaximized;
        AutoIconify        = config.AutoIconify;
        WindowIconPathType = config.WindowIconPathType;

        if ( config.WindowIconPaths != null )
        {
            WindowIconPaths = new string[ config.WindowIconPaths.Length ];

            Array.Copy( config.WindowIconPaths, WindowIconPaths, config.WindowIconPaths.Length );
        }

        Title                  = config.Title;
        InitialBackgroundColor = config.InitialBackgroundColor;
        InitialVisibility      = config.InitialVisibility;
        VSyncEnabled           = config.VSyncEnabled;
    }

    /// <summary>
    /// Sets the app to use windowed mode.
    /// </summary>
    /// <param name="width"> the width of the window (default 640) </param>
    /// <param name="height">the height of the window (default 480) </param>
    public void SetWindowedMode( int width = 640, int height = 480 )
    {
        WindowWidth  = width;
        WindowHeight = height;
    }

    /// <summary>
    /// Sets the position of the window in windowed mode.
    /// Default -1 for both coordinates for centered on primary monitor.
    /// </summary>
    /// <param name="x"> The x coordinate of the window. </param>
    /// <param name="y"> The y coordinate of the window. </param>
    public void SetWindowPosition( int x, int y )
    {
        WindowX = x;
        WindowY = y;
    }

    /// <summary>
    /// Sets minimum and maximum size limits for the window. If the window is full
    /// screen or not resizable, these limits are ignored. The default for all four
    /// parameters is -1, which means unrestricted.
    /// </summary>
    /// <param name="minWidth"> The minimum width of the window. </param>
    /// <param name="minHeight"> The minimum height of the window. </param>
    /// <param name="maxWidth"> The maximum width of the window. </param>
    /// <param name="maxHeight"> The maximum height of the window. </param>
    public void SetWindowSizeLimits( int minWidth, int minHeight, int maxWidth, int maxHeight )
    {
        WindowMinWidth  = minWidth;
        WindowMinHeight = minHeight;
        WindowMaxWidth  = maxWidth;
        WindowMaxHeight = maxHeight;
    }

    /// <summary>
    /// Sets the icon that will be used in the window's title bar. Has no effect in
    /// macOS, which doesn't use window icons.
    /// </summary>
    /// <param name="filePaths">
    /// One or more internal image paths. Must be JPEG, PNG, or BMP format. The one
    /// closest to the system's desired size will be scaled. Good sizes include 16x16,
    /// 32x32 and 48x48.
    /// </param>
    public void SetWindowIcon( params string[] filePaths )
    {
        SetWindowIcon( PathType.Internal, filePaths );
    }

    /// <summary>
    /// Sets the icon that will be used in the window's title bar.Has no effect in macOS,
    /// which doesn't use window icons.
    /// </summary>
    /// <param name="fileType"> The type of file handle the paths are relative to. </param>
    /// <param name="filePaths">
    /// One or more image paths, relative to the given <see cref="PathType"/>. Must be JPEG,
    /// PNG, or BMP format. The one closest to the system's desired size will be scaled.
    /// Good sizes include 16x16, 32x32 and 48x48.
    /// </param>
    public void SetWindowIcon( PathType fileType, params string[] filePaths )
    {
        WindowIconPathType = fileType;
        WindowIconPaths    = filePaths;
    }
}

// ============================================================================
// ============================================================================
