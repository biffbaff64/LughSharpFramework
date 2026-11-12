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

using LughSharp.Source.Config;
using LughSharp.Source.Graphics.OpenGL.Bindings;
using LughSharp.Source.Graphics.Shaders;
using LughSharp.Source.IO;

using GLBindings = LughSharp.Source.Graphics.OpenGL.Bindings.GLBindings;

namespace LughSharp.Source;

/// <summary>
/// The Engine class serves as the central hub linking multiple interfaces and systems
/// within the framework, such as application, audio, input, files, graphics, and
/// network operations.
/// <para>
/// It provides global accessibility to these subsystems and offers essential
/// configurations and tools for managing framework behavior.
/// </para>
/// </summary>
[PublicAPI]
public static class Engine
{
    /// <inheritdoc cref="IApplication"/>
    public static IApplication App { get; set; } = null!;

    /// <inheritdoc cref="IAudio"/>
    public static IAudio Audio { get; set; } = null!;

    /// <inheritdoc cref="IInput"/>
    public static IInput Input { get; set; } = null!;

    /// <inheritdoc cref="IFiles"/>
    public static IFiles Files { get; set; } = null!;

    /// <inheritdoc cref="IGraphicsDevice"/>
    public static IGraphicsDevice Graphics { get; set; } = null!;

    /// <inheritdoc cref="INet"/>
    public static INet Net { get; set; } = null!;

    // ========================================================================

    public static IGLBindings GL => Bindings;

    // ========================================================================

    /// <summary>
    /// Developer mode flag which, when TRUE, means that all developer options are enabled.
    /// This must, however, mean that software with this enabled cannot be published.
    /// <para>
    /// Note: Only the flag is provided by this library. It is intended for use in
    /// local game code.
    /// </para>
    /// Defaults to FALSE and, on non-debug builds this will be enforced.
    /// </summary>
    public static bool DevMode
    {
        get
        {
            #if DEBUG
            return field;
            #else
            return false;
            #endif
        }
        set;
    }

    /// <summary>
    /// From Wiktionary...
    /// <para>
    /// "1. (video games) A game mode where the player character is invulnerable to
    /// damage, typically activated by entering a cheat code."
    /// </para>
    /// <para>
    /// "2. (video games) A mode of play in (mostly) roguelike games, allowing the
    /// player to create objects on demand, to be resurrected in the case of death,
    /// etc."
    /// </para>
    /// <para>
    /// Note: Only the flag is provided by this library. It is intended for use in
    /// local game code. Paragraph 2 above is not governed by this flag. Only paragraph
    /// 1 applies.
    /// </para>
    /// Defaults to FALSE and, on non-debug builds this will be enforced.
    /// </summary>
    public static bool GodMode
    {
        get
        {
            #if DEBUG
            return field;
            #else
            return false;
            #endif
        }
        set;
    }

    /// <summary>
    /// Developer mode flag which can be used, when TRUE, to enable emulation of
    /// mobile platforms on a desktop build. For instance, it could be used to enable
    /// on-screen virtual controllers for testing on a desktop build.
    /// This must, however, mean that software with this enabled cannot be published.
    /// <para>
    /// Note: Only the flag is provided by this library. It is intended for use in
    /// local game code.
    /// </para>
    /// Defaults to FALSE and, on non-debug builds this will be enforced.
    /// </summary>
    public static bool IsMobileOnDesktop
    {
        get
        {
            #if DEBUG
            return field;
            #else
            return false;
            #endif
        }
        set;
    } = false;

    // ========================================================================

    /// <summary>
    /// The time, in seconds, that has elapsed since the last frame was rendered.
    /// <para>
    /// This property provides a way to track time progression in an application,
    /// allowing for operations that depend on frame-to-frame timing, such as animations
    /// or physics simulations, to properly account for frame delays or variable update rates.
    /// </para>
    /// <para>
    /// The underlying value is retrieved from the associated <see cref="Graphics"/> instance.
    /// </para>
    /// </summary>
    public static float DeltaTime => Graphics.DeltaTime;

    /// <summary>
    /// Globally accessible instance of classes inheriting from the <see cref="IGLBindings"/>
    /// interface. Initially initialised as an instance of <see cref="GLBindings"/>, it can be
    /// modified to reference any class inheriting from IGLBindings.
    /// The property will check internally for null, and initialise itself to reference
    /// GLBindings by default if that is the case.
    /// </summary>
    public static IGLBindings Bindings
    {
        get => field ??= new GLBindings();
        set;
    }

    /// <summary>
    /// Performs essential tasks, which MUST be performed to allow the
    /// framework to work correctly.
    /// <para>
    /// This method will also check for the existence of the environment variable
    /// <c>DEV_MODE</c> or <c>DEVMODE</c>, and set the <see cref="DevMode"/> flag
    /// accordingly.
    /// </para>
    /// <para>
    /// A check for the environment variable <c>GOD_MODE</c> or <c>GODMODE</c> will
    /// also be performed, and the flag <see cref="GodMode"/> will also be set accordingly.
    /// </para>
    /// <para>
    /// A check for the environment variable <c>MOBILE_EMU</c> or <c>MOBILEEMU</c> will
    /// also be performed, and the flag <see cref="IsMobileOnDesktop"/> will also be set
    /// accordingly.
    /// </para>
    /// </summary>
    public static void Initialise( IApplication app,
                                   ApplicationType appType,
                                   string assetsRoot = "Assets" )
    {
        App = app;

        TraceLog.Initialise();
        TraceLog.EnableDebugLogging();
        TraceLog.EnableErrorLogging();

        CheckEnableDevMode();
        CheckEnableGodMode();
        CheckEnableMobileEmu();

        Bindings = new GLBindings();

        // Generate the shader constants header. This is required for any shaders
        // defined in .glsl files to be parsed correctly.
        //TODO: Is this still needed?
        ShaderConstants.ParseGlslHeader();

        // Set the target platform for the users application.
        LughPlatform.TargetPlatform = appType;
    }

    /// <summary>
    /// Enables <see cref="DevMode"/> if the relevant environment variable is
    /// available and is set to "TRUE" or "true". This environment variable must
    /// be named DEVMODE or DEV_MODE.
    /// </summary>
    /// <seealso cref="DevMode"/>
    public static void CheckEnableDevMode()
    {
        DevMode = CheckEnvironmentVar( "DEV_MODE", "TRUE" );

        if ( !DevMode )
        {
            DevMode = CheckEnvironmentVar( "DEVMODE", "TRUE" );
        }

        TraceLog.Debug( $"DevMode: {( DevMode ? "Enabled" : "Disabled" )}" );
    }

    /// <summary>
    /// Enables <see cref="GodMode"/> if the relevant environment variable is
    /// available and is set to "TRUE" or "true". This environment variable must
    /// be named GODMODE or GOD_MODE.
    /// </summary>
    /// <seealso cref="GodMode"/>
    public static void CheckEnableGodMode()
    {
        GodMode = false;

        if ( DevMode )
        {
            GodMode = CheckEnvironmentVar( "GOD_MODE", "TRUE" );

            if ( !GodMode )
            {
                GodMode = CheckEnvironmentVar( "GODMODE", "TRUE" );
            }
        }

        TraceLog.Debug( $"GodMode: {( GodMode ? "Enabled" : "Disabled" )}" );
    }

    /// <summary>
    /// Forces God Mode on or off. Works only in development mode.
    /// </summary>
    /// <param name="state"> True to enable God Mode, false to disable it. </param>
    public static void ForceGodMode( bool state )
    {
        if ( DevMode )
        {
            GodMode = state;

            TraceLog.Debug( $"GodMode: {( GodMode ? "Enabled" : "Disabled" )}" );
        }
    }

    /// <summary>
    /// Enables <see cref="IsMobileOnDesktop"/> if the relevant environment variable is
    /// available and is set to "TRUE" or "true". This environment variable must
    /// be named MOBILE_EMU or MOBILEEMU.
    /// </summary>
    /// <seealso cref="IsMobileOnDesktop"/>
    public static void CheckEnableMobileEmu()
    {
        IsMobileOnDesktop = false;

        if ( DevMode )
        {
            IsMobileOnDesktop = CheckEnvironmentVar( "MOBILE_EMU", "TRUE" );

            if ( !IsMobileOnDesktop )
            {
                IsMobileOnDesktop = CheckEnvironmentVar( "MOBILEEMU", "TRUE" );
            }
        }

        TraceLog.Debug( $"MobileEmu: {( IsMobileOnDesktop ? "Enabled" : "Disabled" )}" );
    }

    /// <summary>
    /// Forces the mobile emulator on or off. Works only in development mode.
    /// </summary>
    /// <param name="state"> True to enable the mobile emulator, false to disable it. </param>
    public static void ForceMobileEmu( bool state )
    {
        if ( DevMode )
        {
            IsMobileOnDesktop = state;

            TraceLog.Debug( $"MobileEmu: {( IsMobileOnDesktop ? "Enabled" : "Disabled" )}" );
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Checks if the specified environment variable a) exists, and b) is set to
    /// the specified value.
    /// </summary>
    /// <param name="envVar"> The name of the environment variable. </param>
    /// <param name="value"> The value to check for. </param>
    /// <returns> True if a match is found. </returns>
    private static bool CheckEnvironmentVar( string envVar, string value )
    {
        if ( Environment.GetEnvironmentVariables().Contains( envVar ) )
        {
            string? match = Environment.GetEnvironmentVariable( envVar );

            if ( match != null )
            {
                return match.Equals( value, StringComparison.CurrentCultureIgnoreCase );
            }
        }

        return false;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Performs Engine Shutdown operations.
    /// </summary>
    public static void Shutdown()
    {
        Graphics.Dispose();
        Audio.Dispose();
        Input.Dispose();
        App.Dispose();
        Net.Dispose();
        Files.Dispose();
    }

    // ========================================================================
    // ========================================================================

    public const string APrayerToTheGoddess =
        "Oh Blessed Goddess, "
      + "Enlighten what is dark in me, "
      + "Strengthen what is weak in me, "
      + "Mend what is broken in me, "
      + "Bind what is bruised in me, "
      + "Heal what is sick in me, "
      + "Revive whatever peace & love has died in me.";
}

// ============================================================================
// ============================================================================
