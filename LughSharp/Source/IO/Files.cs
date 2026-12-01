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

using LughSharp.Source.Scene2D.UI;

namespace LughSharp.Source.IO;

//TODO: Remove ClassPath

/// <summary>
/// Implementation of <see cref="IFiles"/> providing convenience methods for
/// resolving file paths.
/// </summary>
[PublicAPI]
public class Files : IFiles
{
    /// <summary>
    /// The root directory for all assets.
    /// Defaults to [InternalPath+Assets], but can be changed to suit your project's
    /// needs.All Asset Management classes will use this path as the root for all assets.
    /// </summary>
    public static string ContentRoot { get; set; } = @$"{InternalPath}Assets\";

    /// <summary>
    /// Path relative to the asset directory on Android and to the application's root
    /// directory on the desktop. On the desktop, if the file is not found, then the
    /// classpath is checked.
    /// <para>
    /// This is not the root folder of this framework, it is the root folder of the
    /// application that is using this framework. An example Internal path would be:-
    /// <code>
    /// C:\Development\Projects\CSharp\TestProject\bin\Debug\net9.0\
    /// </code>
    /// </para>
    /// <para>
    /// <b>Internal files are always readonly.</b>
    /// </para>
    /// </summary>
    public static string InternalPath => @$"{Directory.GetCurrentDirectory()}\";

    /// <summary>
    /// Path relative to the root of the app external storage on Android and
    /// to the home directory of the current user on the desktop.
    /// <para>
    /// This property includes a trailing backslash.
    /// </para>
    /// An example External path would be:-
    /// <code>
    /// C:\Users\joe_blogs\
    /// </code>
    /// </summary>
    public static string ExternalPath => @$"{Environment.GetFolderPath( Environment.SpecialFolder.UserProfile )}\";

    /// <summary>
    /// Path relative to the private files directory on Android and to the
    /// application's root directory on the desktop.
    /// </summary>
    public static string LocalPath => @"\";

    /// <summary>
    /// Gets the full path of the currently executing assembly. This value is derived
    /// from the location of the assembly file on disk, provided as a normalized path
    /// with consistent separators.
    /// </summary>
    public static string AssemblyPath => System.Reflection.Assembly.GetExecutingAssembly().Location;

    /// <summary>
    /// The full path to a framework specific folder in the user profile folder.
    /// <para>
    /// An example External path would be:-
    /// <code>
    /// C:\Users\joe_blogs\.lughsharp
    /// </code>
    /// </para>
    /// </summary>
    public static string LughSharpUser => @$"{ExternalPath}.lughsharp";

    // ========================================================================
    // ========================================================================

    private static string _defaultSkinPath = @$"{ContentRoot}Skins\uiskin.json";

    // ========================================================================
    // ========================================================================

    #region Internal storage

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.Internal"/> file handle.
    /// </summary>
    public virtual FileInfo Internal( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "Internal path cannot be null or empty.\n" +
                                             "Example: 'Assets/Config/settings.json'" );
        }

        if ( !IsInternalStorageAvailable() )
        {
            throw new LughRuntimeException( $"Internal storage is not available for path: {path}\n" +
                                            "Example valid path: 'Assets/Config/settings.json'\n" +
                                            "Note: Check if the application has proper permissions " +
                                            "and storage is mounted." );
        }

        if ( path.Contains( ".." ) )
        {
            throw new LughRuntimeException( $"Path traversal is not allowed in internal storage: {path}\n" +
                                            "Example valid path: 'Assets/Config/settings.json'\n" +
                                            "Note: '../' is not allowed for security reasons. " +
                                            "Use paths relative to internal storage root." );
        }

        return new FileInfo( @$"{InternalPath}\{path}" );
    }

    /// <summary>
    /// Returns the internal storage path directory. This is the app asset directory
    /// on Android and the Applications root directory on the desktop.
    /// </summary>
    public virtual string GetInternalStoragePath()
    {
        string path = InternalPath;

        return string.IsNullOrEmpty( path )
                   ? throw new LughRuntimeException( "Could not determine internal storage path" )
                   : path;
    }

    /// <summary>
    /// Returns true if the internal storage is ready for file IO. The return value
    /// is true by default, but backends may override this to return false if the
    /// internal storage is not available.
    /// </summary>
    public virtual bool IsInternalStorageAvailable()
    {
        try
        {
            string path = GetInternalStoragePath();

            return Directory.Exists( path );
        }
        catch
        {
            return false;
        }
    }

    #endregion Internal storage

    // ========================================================================
    // ========================================================================

    #region Content storage

    /// <summary>
    /// Convenience method that returns a <see cref="FileInfo"/> pointing at
    /// <see cref="ContentRoot"/> + path.
    /// </summary>
    public virtual FileInfo Content( string path )
    {
        string contentRoot = GetContentStoragePath();

        return new FileInfo( $"{contentRoot}{path}" );
    }

    /// <summary>
    /// Returns the internal storage path directory. This is the app asset directory
    /// on Android and the Applications root directory on the desktop.
    /// </summary>
    public virtual string GetContentStoragePath()
    {
        string path = ContentRoot;

        return string.IsNullOrEmpty( path )
                   ? throw new LughRuntimeException( "Could not determine content storage path" )
                   : path;
    }

    #endregion Content storage

    // ========================================================================
    // ========================================================================

    #region Class path

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.Classpath"/> file handle.
    /// </summary>
    public virtual FileInfo ClassPath( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "Classpath path cannot be null or empty.\n" +
                                             "Example: 'Resources/Textures/sprite.png'" );
        }

        // Prevent path traversal attacks
        if ( path.Contains( ".." ) )
        {
            throw new LughRuntimeException( $"Path traversal is not allowed in classpath resources: {path}\n" +
                                            "Example valid path: 'Resources/Textures/sprite.png'\n" +
                                            "Note: '../' is not allowed for security reasons. Use absolute " +
                                            "paths or paths relative to the classpath root." );
        }

        try
        {
            // First try to find the resource in the executing assembly
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();

            // Convert path separators to dots for resource name format
            string resourcePath = path.TrimStart( '/' ).Replace( '/', '.' ).Replace( '\\', '.' );

            // Try to find the resource in the assembly's manifest
            string[] manifestResourceNames = assembly.GetManifestResourceNames();

            string? matchingResource = manifestResourceNames
               .FirstOrDefault( r => r.EndsWith( resourcePath, StringComparison.OrdinalIgnoreCase ) );

            if ( matchingResource != null )
            {
                // If found in assembly resources, create a FileInfo pointing to the assembly location
                string assemblyLocation = Path.GetDirectoryName( assembly.Location )
                                       ?? throw new LughRuntimeException( "Unable to determine assembly location" );

                return new FileInfo( Path.Combine( assemblyLocation, path ) );
            }

            // If not found in assembly resources, try to find it in the application's classpath
            var classpathFile = new FileInfo( Path.Combine( AppDomain.CurrentDomain.BaseDirectory, path ) );

            if ( classpathFile.Exists )
            {
                return classpathFile;
            }

            throw new LughRuntimeException( $"Classpath resource not found: {path}\n" +
                                            "Example valid path: 'Resources/Textures/sprite.png'\n" +
                                            "Note: Make sure the file exists and is included " +
                                            "as an embedded resource." );
        }
        catch ( Exception ex ) when ( ex is not LughRuntimeException )
        {
            throw new LughRuntimeException( $"Error accessing classpath resource: {path}\n" +
                                            "Example valid path: 'Resources/Textures/sprite.png'",
                                            ex );
        }
    }

    /// <summary>
    /// Returns a <see cref="Stream"/> for the embedded resource at the given path,
    /// searching the <b>framework assembly</b> (i.e. the assembly that contains
    /// <see cref="Files"/>). Returns <c>null</c> if no matching resource is found.
    /// </summary>
    /// <param name="path">
    /// Path relative to the embedded resource root, using forward or back slashes.
    /// Example: <c>"Assets/Skins/uiskin.json"</c>
    /// </param>
    public virtual Stream? GetClassPathStream( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ) );
        }

        // Use typeof(Files).Assembly so we always search the framework assembly,
        // regardless of which assembly is currently executing.
        Assembly assembly = typeof( Files ).Assembly;

        string resourcePath = path.TrimStart( '/' ).Replace( '/', '.' ).Replace( '\\', '.' );

        string? match = assembly.GetManifestResourceNames()
                                .FirstOrDefault
                                     ( r => r.EndsWith
                                           (
                                            resourcePath,
                                            StringComparison.OrdinalIgnoreCase
                                           )
                                     );

        return match != null ? assembly.GetManifestResourceStream( match ) : null;
    }

    #endregion Class path

    // ========================================================================
    // ========================================================================

    #region Absolute path

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.Absolute"/> file handle.
    /// </summary>
    public virtual FileInfo Absolute( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "Absolute path cannot be null or empty.\n" +
                                             "Example Windows: 'C:/Games/MyGame/config.json'\n" +
                                             "Example Unix: '/usr/local/share/game/config.json'" );
        }

        if ( !Path.IsPathRooted( path ) )
        {
            throw new LughRuntimeException( $"Invalid absolute path: {path}\n" +
                                            "Example Windows: 'C:/Games/MyGame/config.json'\n" +
                                            "Example Unix: '/usr/local/share/game/config.json'\n" +
                                            "Note: Absolute paths must be fully qualified from the root directory." );
        }

        return new FileInfo( path );
    }

    #endregion Absolute path

    // ========================================================================
    // ========================================================================

    #region External storage

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.External"/> file handle.
    /// </summary>
    public virtual FileInfo External( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "External path cannot be null or empty.\n" +
                                             "Example: 'Documents/GameData/saves/save1.dat'" );
        }

        if ( !IsExternalStorageAvailable() )
        {
            throw new LughRuntimeException( $"External storage is not available for path: {path}\n" +
                                            "Example valid path: 'Documents/GameData/saves/save1.dat'\n" +
                                            "Note: Check if external storage is mounted and accessible." );
        }

        if ( path.Contains( ".." ) )
        {
            throw new LughRuntimeException( $"Path traversal is not allowed in external storage: {path}\n" +
                                            "Example valid path: 'Documents/GameData/saves/save1.dat'\n" +
                                            "Note: '../' is not allowed for security reasons. " +
                                            "Use paths relative to external storage root." );
        }

        string externalPath = GetExternalStoragePath();

        return new FileInfo( Path.Combine( externalPath, path ) );
    }

    /// <summary>
    /// Returns the external storage path directory. This is the app external storage
    /// on Android and the home directory of the current user on the desktop.
    /// </summary>
    public virtual string GetExternalStoragePath()
    {
        string path = ExternalPath;

        return string.IsNullOrEmpty( path )
                   ? throw new LughRuntimeException( "Could not determine external storage path" )
                   : path;
    }

    /// <summary>
    /// Returns true if the external storage is ready for file IO. The return value
    /// is true by default, but backends may override this to return false if the
    /// external storage is not available.
    /// </summary>
    public virtual bool IsExternalStorageAvailable()
    {
        try
        {
            string path = GetExternalStoragePath();

            return Directory.Exists( path );
        }
        catch
        {
            return false;
        }
    }

    #endregion External storage

    // ========================================================================
    // ========================================================================

    #region Assembly path

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.Assembly"/> file handle.
    /// </summary>
    public virtual FileInfo Assembly( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "Assembly path cannot be null or empty.\n" +
                                             "Example: 'Resources/Shaders/default.glsl'" );
        }

        if ( path.Contains( ".." ) )
        {
            throw new LughRuntimeException( $"Path traversal is not allowed in assembly resources: {path}\n" +
                                            "Example valid path: 'Resources/Shaders/default.glsl'\n" +
                                            "Note: '../' is not allowed for security reasons. " +
                                            "Use paths relative to assembly location." );
        }

        string assemblyPath = GetAssemblyStoragePath();

        return new FileInfo( Path.Combine( assemblyPath, path ) );
    }

    /// <summary>
    /// Returns the internal storage path directory. This is the app asset directory
    /// on Android and the Applications root directory on the desktop.
    /// </summary>
    public virtual string GetAssemblyStoragePath()
    {
        string path = Path.GetDirectoryName( AssemblyPath ) + @"\";

        return string.IsNullOrEmpty( path )
                   ? throw new LughRuntimeException( "Could not determine assembly storage path" )
                   : path;
    }

    /// <summary>
    /// Returns true if the internal storage is ready for file IO. The return value
    /// is true by default, but backends may override this to return false if the
    /// internal storage is not available.
    /// </summary>
    public virtual bool IsAssemblyStorageAvailable()
    {
        try
        {
            string path = GetAssemblyStoragePath();

            return Directory.Exists( path );
        }
        catch
        {
            return false;
        }
    }

    #endregion Assembly path

    // ========================================================================
    // ========================================================================

    #region Local storage

    /// <summary>
    /// Convenience method that returns a <see cref="PathType.Local"/> file handle.
    /// </summary>
    public virtual FileInfo Local( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException
                (
                 nameof( path ),
                 "Local path cannot be null or empty.\n" +
                 "Example: 'UserData/preferences.xml'"
                );
        }

        if ( !IsLocalStorageAvailable() )
        {
            throw new LughRuntimeException( $"Local storage is not available for path: {path}\n" +
                                            "Example valid path: 'UserData/preferences.xml'\n" +
                                            "Note: Check if local storage directory exists and is accessible." );
        }

        if ( path.Contains( ".." ) )
        {
            throw new LughRuntimeException( $"Path traversal is not allowed in local storage: {path}\n" +
                                            "Example valid path: 'UserData/preferences.xml'\n" +
                                            "Note: '../' is not allowed for security reasons. " +
                                            "Use paths relative to local storage root." );
        }

        string localPath = GetLocalStoragePath();

        return new FileInfo( Path.Combine( localPath, path ) );
    }

    /// <summary>
    /// Returns the local storage path directory. This is the private files directory
    /// on Android and the directory of the jar on the desktop.
    /// </summary>
    public virtual string GetLocalStoragePath()
    {
        string path = LocalPath;

        return string.IsNullOrEmpty( path )
                   ? throw new LughRuntimeException( "Could not determine local storage path" )
                   : path;
    }

    /// <summary>
    /// Returns true if the local storage is ready for file IO. The return value
    /// is true by default, but backends may override this to return false if the
    /// local storage is not available.
    /// </summary>
    public virtual bool IsLocalStorageAvailable()
    {
        try
        {
            string path = GetLocalStoragePath();

            return Directory.Exists( path );
        }
        catch
        {
            return false;
        }
    }

    #endregion Local storage

    // ========================================================================
    // ========================================================================
    // General Utility Methods

    /// <summary>
    /// Retrieves a file handle based on the specified path and path type.
    /// </summary>
    /// <param name="path">The file path to be used for creating the file handle.</param>
    /// <param name="type">
    /// The type of the path, indicating how the file should be resolved (e.g.,
    /// Classpath, Internal, Absolute, External, or Local).
    /// </param>
    /// <returns>
    /// A <see cref="FileInfo"/> object that represents the file handle for the
    /// specified path and path type.
    /// </returns>
    public virtual FileInfo GetFileHandle( string path, PathType type )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            throw new ArgumentNullException( nameof( path ),
                                             "Path cannot be null or empty.\n" +
                                             "Example: 'Assets/Textures/sprite.png'" );
        }

        return type switch
               {
                   PathType.Classpath => ClassPath( path ),
                   PathType.Internal  => Internal( path ),
                   PathType.Absolute  => Absolute( path ),
                   PathType.Assembly  => Assembly( path ),
                   PathType.External  => External( path ),
                   PathType.Local     => Local( path ),

                   // ----------------------------------

                   var _ => throw new LughRuntimeException( $"Invalid path type: {type}\nValid types are: " +
                                                            $"Classpath, Internal, Absolute, " +
                                                            $"Assembly, External, Local" )
               };
    }

    /// <summary>
    /// Determines whether the specified <see cref="FileSystemInfo"/> represents a directory.
    /// </summary>
    /// <param name="inputFileOrDir">The <see cref="FileSystemInfo"/> to evaluate.</param>
    /// <returns>
    /// True if the specified <see cref="FileSystemInfo"/> represents a directory;
    /// otherwise, false.
    /// </returns>
    public static bool IsDirectory( FileSystemInfo inputFileOrDir )
    {
        return ( inputFileOrDir.Attributes & FileAttributes.Directory ) != 0;
    }

    /// <summary>
    /// Determines if the specified file system entry is a file.
    /// </summary>
    /// <param name="inputFileOrDir">The file system entry to check.</param>
    /// <returns>True if the entry is a file; otherwise, false.</returns>
    public static bool IsFile( FileSystemInfo inputFileOrDir )
    {
        return ( inputFileOrDir.Attributes & FileAttributes.Directory ) == 0;
    }

    /// <summary>
    /// Indicate if an path is a file or folder. If the path does not exists the
    /// method returns false.
    /// </summary>
    /// <param name="path"> The path to check. </param>
    /// <returns>
    /// ( true, true ) if the path is a folder, ( false, true ) if the path is a file,
    /// ( false, false ) if the path does not exists.
    /// </returns>
    public static (bool isFolder, bool success) IsFileOrFolder( string path )
    {
        try
        {
            var attr = File.GetAttributes( path );

            return attr.HasFlag( FileAttributes.Directory )
                       ? ( true, true )
                       : ( false, true );
        }
        catch ( FileNotFoundException )
        {
            return ( false, false );
        }
    }

    /// <summary>
    /// Removes the specified file extension from the given file name, if it exists.
    /// </summary>
    /// <param name="filename">
    /// The file name or path from which the extension should be removed.
    /// </param>
    /// <param name="extension">
    /// The extension to be removed, including the leading dot (e.g., ".txt").
    /// </param>
    /// <returns>
    /// The file name without the specified extension, or the original file name if the
    /// extension does not match.
    /// </returns>
    public static string StripExtension( string filename, string extension )
    {
        var cultureInfo = new CultureInfo( CultureInfo.InvariantCulture.Name );

        if ( filename.ToLower( cultureInfo ).EndsWith
                (
                 extension.ToLower( cultureInfo ),
                 StringComparison.OrdinalIgnoreCase
                ) )
        {
            filename = filename[ ..^extension.Length ];
        }

        return filename;
    }

    /// <summary>
    /// Removes the portion of the specified path before the "Assets" directory,
    /// leaving the path starting from the "Assets" directory.
    /// </summary>
    /// <param name="path">
    /// The full path from which the "Assets" directory path will be extracted.
    /// </param>
    /// <returns>
    /// The path stripped to start from the "Assets" directory. For example, If
    /// the supplied path is <c>"C:\Projects\MyProject\Assets\Animations\"</c>, the
    /// returned path will be <c>"Assets\Animations\"</c>.
    /// </returns>
    public static string StripAssetsPath( string path )
    {
        int position = path.IndexOf( ContentRoot, StringComparison.Ordinal );
        int length   = path.Length - position;

        return path.Substring( position, length );
    }

    /// <summary>
    /// Strips the leading file separator character from the provided path.
    /// </summary>
    /// <param name="path">The path from which to remove the leading file separator.</param>
    /// <returns>The path with the leading file separator removed.</returns>
    public static string StripLeadingFileSeparator( string path )
    {
        return path.StartsWith( '\\' ) ? path[ 1 .. ] : path;
    }

    /// <summary>
    /// Determines the type of a given path, identifying whether it is a file, a directory,
    /// does not exist, or is invalid.
    /// </summary>
    /// <param name="path">The path to evaluate.</param>
    /// <returns>
    /// A value from the <see cref="PathType"/> enumeration indicating the type of the path:
    /// <list type="bullet">
    /// <item><term>PathTypes.Directory</term> - The path is a directory.</item>
    /// <item><term>PathTypes.File</term> - The path is a file.</item>
    /// <item><term>PathTypes.DoesNotExist</term> - The path does not exist.</item>
    /// <item><term>PathTypes.Invalid</term> - The path is invalid due to exceptions or other errors.</item>
    /// <item><term>PathTypes.Unknown</term> - The path is null or empty.</item>
    /// </list>
    /// </returns>
    public static PathType GetPathType( string path )
    {
        if ( string.IsNullOrEmpty( path ) )
        {
            return PathType.Unknown;
        }

        try
        {
            if ( Directory.Exists( path ) )
            {
                return PathType.Directory;
            }

            return File.Exists( path ) ? PathType.File : PathType.DoesNotExist;
        }

        // Handle potential exceptions like PathTooLongException, SecurityException, etc.
        catch ( Exception e )
        {
            TraceLog.Error( $"Exception ignored: {e.Message}" );

            return PathType.Invalid;
        }
    }

    /// <summary>
    /// Creates a new file at the specified path and ensures that all necessary directories
    /// in the path are created beforehand.
    /// </summary>
    /// <param name="filePath">The full path, including file name, where the file should be created.</param>
    /// <returns>A <see cref="FileStream"/> object for the created file.</returns>
    public static FileStream CreateFullPath( string filePath )
    {
        string? directoryPath = Path.GetDirectoryName( filePath );

        if ( !string.IsNullOrEmpty( directoryPath ) )
        {
            Directory.CreateDirectory( directoryPath );
        }

        return File.Create( filePath );
    }

    /// <summary>
    /// Creates a directory if it does not exist or clears all files if the
    /// directory already exists.
    /// </summary>
    /// <param name="dir"> The directory to create or empty. </param>
    public static void CreateOrEmptyFolder( DirectoryInfo dir )
    {
        // If the directory does not exist, create it.
        if ( !Directory.Exists( dir.FullName ) )
        {
            Directory.CreateDirectory( dir.FullName );
        }
        else
        {
            // If the directory exists, remove all files in it.
            FileInfo[] files = dir.GetFiles( "*" );

            foreach ( FileInfo file in files )
            {
                file.Delete();
            }
        }
    }

    /// <summary>
    /// Returns the default Lugh skin, which is stored in <see cref="ContentRoot"/>\Skins
    /// </summary>
    public Skin GetDefaultLughSkin()
    {
        Skin skin = new Skin( new FileInfo( Internal( _defaultSkinPath ).FullName ) )
                 ?? throw new LughRuntimeException( "Could not find default skin" );

        return skin;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Writes a list of all files in the supplied directory path to console.
    /// </summary>
    public static void ListFiles( string directoryPath )
    {
        TraceLog.Debug( $"Listing files in directory: {directoryPath}" );
        TraceLog.Debug( "--------------------------------" );

        Directory.GetFiles( directoryPath ).ToList().ForEach( f => TraceLog.Debug( f ) );
    }

    /// <summary>
    /// Logs debug information for various application paths, including external paths,
    /// internal paths, assembly paths, and asset paths. This method is primarily used
    /// for troubleshooting and verifying path configurations during development.
    /// </summary>
    public static void DebugPaths()
    {
        try
        {
            TraceLog.Checkpoint();

            TraceLog.Debug( $"ExternalPath        : {ExternalPath}" );
            TraceLog.Debug( $"InternalPath        : {InternalPath}" );
            TraceLog.Debug( $"LocalPath           : {LocalPath}" );
            TraceLog.Debug( $"AssemblyPath        : {AssemblyPath}" );
            TraceLog.Debug( $"ContentRoot         : {ContentRoot}" );
            // --------------------------------------------------------------------
//            TraceLog.Debug( $"ClassPath           : {Engine.Files.ClassPath( ContentRoot )}" );
//            TraceLog.Debug( $"Internal            : {Engine.Files.Internal( ContentRoot )}" );
//            TraceLog.Debug( $"Absolute            : {Engine.Files.Absolute( ContentRoot )}" );
//            TraceLog.Debug( $"External            : {Engine.Files.External( ContentRoot )}" );
            // --------------------------------------------------------------------
            TraceLog.Debug( $"LughSharpUser       : {LughSharpUser}" );
            TraceLog.Checkpoint();
        }
        catch ( Exception )
        {
            // ignore
        }
    }

    // ========================================================================
    // ========================================================================

    /// <inheritdoc/>
    public virtual void Dispose()
    {
        GC.SuppressFinalize( this );
    }
}

// ========================================================================
// ========================================================================
