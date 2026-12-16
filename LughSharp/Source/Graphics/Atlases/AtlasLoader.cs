// ///////////////////////////////////////////////////////////////////////////////
// MIT License
// 
// Copyright (c) 2024 Richard Ikin.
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

using LughSharp.Source.IO;

namespace LughSharp.Source.Graphics.Atlases;

/// <summary>
/// The <c>AtlasLoader</c> class is responsible for managing and loading texture atlases
/// into an instance of <see cref="AssetManager"/>. It provides functionality to register
/// and load multiple atlases at runtime.
/// <para>
/// An example useage is:-
/// <code>
/// private AtlasLoader atlasLoader;
/// ...
/// ...
/// atlasLoader = new AtlasLoader( assetManager );
/// atlasLoader.RegisterAtlas( "path/to/atlas.atlas" )
///            .RegisterAtlas( "path/to/atlas2.atlas" )
///            .Load();
/// </code>
/// </para>
/// Once registered, the atlases can be loaded into the <see cref="AssetManager"/> using
/// the <see cref="Load"/> method. The full names of each loaded atlas can be found in
/// the <see cref="RegisteredAtlases"/> List.
/// </summary>
[PublicAPI]
public class AtlasLoader
{
    public List< string > RegisteredAtlases { get; set; } = [ ];

    // ========================================================================

    private readonly AssetManager _assetManager;
    private readonly AssetUtils   _assetUtils;

    // ========================================================================

    /// <summary>
    /// Creates a new AtlasLoader.
    /// </summary>
    /// <param name="assetManager"> The <see cref="AssetManager"/> to use. </param>
    public AtlasLoader( AssetManager assetManager )
    {
        _assetManager = assetManager;
        _assetUtils   = new AssetUtils( assetManager );
    }

    /// <summary>
    /// Gets a loader of the specified type for the given atlas name.
    /// </summary>
    /// <param name="atlasName"> The name of the atlas for which to get a loader. </param>
    /// <typeparam name="T"> The type of atlas the requested loader is for. </typeparam>
    /// <returns> The requested loader, or null if not found. </returns>
    /// <example>
    /// <code>
    /// var loader = atlasLoader.GetLoader&lt;TextureAtlas&gt;("my-atlas");
    /// </code>
    /// </example>
    public T? GetLoader< T >( string atlasName ) where T : class
    {
        return _assetManager.Get< T >( atlasName );
    }

    /// <summary>
    /// Registers an atlas to be loaded when <see cref="Load"/> is called. The atlas
    /// will not be registered if it has already been registered.
    /// </summary>
    /// <param name="path">
    /// The path to the atlas to register. This path should be relative to the library's
    /// content root, which will be added to the provided path when registering the atlas.
    /// <b>The provided path should NOT begin with a Directory Seperator Character.</b>
    /// <para>
    /// An example would be:
    /// <code>
    ///     @"PackedImages\output\animations.atlas"
    /// </code>
    /// </para>
    /// </param>
    /// <returns> This atlas loader for chaining. </returns>
    /// <exception cref="FileNotFoundException"> Thrown if the atlas cannot be found. </exception>
    /// <exception cref="ArgumentException"> Thrown if if the path does not end with .atlas. </exception>
    public AtlasLoader RegisterAtlas( string path )
    {
        VerifyOutputFolder( path );

        if ( !path.EndsWith( ".atlas" ) )
        {
            throw new ArgumentException( "The atlas path must end with .atlas" );
        }

        path = path.StartsWith( '\\' ) ? path[ 1 .. ] : path;
        path = $"{Files.ContentRoot}{path}";

        if ( !File.Exists( path ) )
        {
            throw new LughRuntimeException( $"Atlas file not found: {path}" );
        }

        if ( !RegisteredAtlases.Contains( path ) )
        {
            RegisteredAtlases.Add( path );
        }

        return this;
    }

    /// <summary>
    /// Registers multiple atlases at once.
    /// </summary>
    /// <param name="paths"> The paths to the atlases to register. </param>
    /// <returns> This atlas loader for chaining. </returns>
    public AtlasLoader RegisterAtlases( params string[] paths )
    {
        foreach ( string path in paths )
        {
            RegisterAtlas( path );
        }

        return this;
    }

    /// <summary>
    /// Loads all registered atlases into the AssetManager.
    /// </summary>
    public void Load()
    {
        if ( RegisteredAtlases.Count == 0 )
        {
            TraceLog.Debug( "No atlases to load." );

            return;
        }

        foreach ( string atlasPath in RegisteredAtlases )
        {
            var atlas = _assetUtils.LoadSingleAsset< TextureAtlas >( atlasPath );

            if ( atlas == null )
            {
                throw new AssetNotLoadedException( $"Could not find atlas at path: {atlasPath}" );
            }
            
            atlas.AtlasName = atlasPath;
        }
    }

    /// <summary>
    /// Prints a list of all registered atlases to the debug log.
    /// </summary>
    public void DebugAtlasList()
    {
        foreach ( var atlas in RegisteredAtlases )
        {
            TraceLog.Debug( atlas );
        }
    }

    /// <summary>
    /// Verifies that the output folder exists. If it doesn't, that means the atlases
    /// have not been built. An exception is thrown if the folder does not exist.
    /// </summary>
    /// <exception cref="DirectoryNotFoundException">
    /// Thrown if the output folder does not exist.
    /// </exception>
    private static void VerifyOutputFolder( string path )
    {
        path = Path.GetDirectoryName( path ) ?? throw new DirectoryNotFoundException( "The path is null." );
        
        if ( !Directory.Exists( @$"{Files.ContentRoot}{path}" ) )
        {
            throw new DirectoryNotFoundException( "The PackedImages\\output folder does not exist. "
                                                + "Please rebuild the atlases." );
        }
    }
}

// ============================================================================
// ============================================================================
