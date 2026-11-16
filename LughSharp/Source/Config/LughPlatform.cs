// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Circa64 Software Projects / Richard Ikin.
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

using Environment = System.Environment;

namespace LughSharp.Source.Config;

/// <summary>
/// Platform specific flags and methods.
/// </summary>
/// <seealso cref="GraphicsDevice"/>
/// <seealso cref="LibraryVersion"/>
/// <seealso cref="ApplicationConfiguration"/>
/// <seealso cref="PlatformFamily"/>
[PublicAPI]
public static class LughPlatform
{
    public static bool IsWindows { get; private set; } = RuntimeInformation.IsOSPlatform( OSPlatform.Windows );
    public static bool Is64Bit   { get; private set; } = Environment.Is64BitOperatingSystem;
    public static bool IsLinux   { get; private set; } = RuntimeInformation.IsOSPlatform( OSPlatform.Linux );
    public static bool IsMac     { get; private set; } = RuntimeInformation.IsOSPlatform( OSPlatform.OSX );
    public static bool IsArm     { get; private set; } = IsArmArchitecture();

    // ========================================================================
    //TODO: For the future, concentrating on desktop for now.

    public static bool IsIos            { get; private set; } = false;
    public static bool IsAndroid        { get; private set; } = false;
    public static bool IsXBox           { get; private set; } = false;
    public static bool IsPlayStation    { get; private set; } = false;
    public static bool IsNintendoSwitch { get; private set; } = false;

    // ========================================================================

    /// <summary>
    /// Returns TRUE if the platform is mobile ( either iOS or Android ).
    /// </summary>
    public static bool IsMobile => IsIos || IsAndroid;

    /// <summary>
    /// Returns TRUE if the platform is a console ( Xbox, PlayStation, Nintendo Switch ).
    /// </summary>
    public static bool IsConsole => IsXBox || IsPlayStation || IsNintendoSwitch;

    /// <summary>
    /// Returns TRUE if the platform is a desktop ( Windows, Linux, MacOS ).
    /// </summary>
    public static bool IsDesktop => !IsMobile && !IsConsole;

    // ========================================================================

    public static bool ValidateApplicationAndPlatform()
    {
        bool valid = PlatformFamilyGroup switch
                     {
                         // TODO: Console support is not currently implemented. 14.11.26
                         PlatformFamily.Console => false,
                         PlatformFamily.Desktop => TargetApplicationType switch
                                                   {
                                                       ApplicationType.Desktop or ApplicationType.WebGL => true,
                                                       var _                                            => false
                                                   },
                         PlatformFamily.Mobile => TargetApplicationType switch
                                                  {
                                                      ApplicationType.Android or ApplicationType.IOS => true,
                                                      var _                                          => false
                                                  },

                         // ----------------------------------

                         PlatformFamily.Unknown => false,
                         _                      => false
                     };

        if ( !valid )
        {
            throw new LughRuntimeException( $"Platform/Application Type mismatch: "
                                          + $"{PlatformFamilyGroup}::{TargetApplicationType}" );
        }

        return valid;
    }

    /// <summary>
    /// The target platform. Must be a member of the enum <see cref="ApplicationType"/>
    /// </summary>
    /// <exception cref="LughRuntimeException">
    /// Thrown if the target platform is either undefined or unsupported. 
    /// </exception>
    public static ApplicationType TargetApplicationType
    {
        get
        {
            if ( ValidApplicationType( field ) )
            {
                return field;
            }

            throw new LughRuntimeException( $"Undefined/Unsupported Target Platform: {field.ToString()}" );
        }
        set
        {
            if ( ValidApplicationType( value ) )
            {
                field = value;
            }
            else
            {
                throw new LughRuntimeException( $"Undefined/Unsupported Target Platform: {field.ToString()}" );
            }
        }
    }

    /// <summary>
    /// Returns <c>true</c> if the provided type is a member of the
    /// <see cref="ApplicationType"/> enum.
    /// </summary>
    private static bool ValidApplicationType( ApplicationType type )
    {
        return Enum.IsDefined( typeof( ApplicationType ), type );
    }

    /// <summary>
    /// The target family group (mobile, console, desktop etc).
    /// Must be one of the enum <see cref="PlatformFamily"/>.
    /// </summary>
    /// <exception cref="LughRuntimeException"></exception>
    public static PlatformFamily PlatformFamilyGroup
    {
        get;
        set
        {
            if ( ( value != PlatformFamily.Unknown )
              && Enum.IsDefined( typeof( PlatformFamily ), value ) )
            {
                field = value;
            }
            else
            {
                throw new LughRuntimeException( $"Unsupported Platform Family Group: {value.ToString()}" );
            }
        }
    }

    /// <summary>
    /// Returns TRUE if the OS architecture is ARM based.
    /// </summary>
    public static bool IsArmArchitecture()
    {
        return RuntimeInformation.OSArchitecture switch
               {
                   Architecture.Arm   => true,
                   Architecture.Arm64 => true,

                   // ----------------------------------

                   var _ => false
               };
    }
}

// ============================================================================
// ============================================================================
