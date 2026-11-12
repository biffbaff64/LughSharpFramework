// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Richard Ikin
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

using LughSharp.Source;
using LughSharp.Source.Graphics.Atlases;
using LughSharp.Source.Graphics.Images;

namespace LughSharp.Tests;

[TestFixture]
public class AssetManagerTest( AssetManager? assetManager )
{
    // ========================================================================

    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Run()
    {
        TraceLog.Divider();
        TraceLog.Debug( "Loading assets...", true );
        TraceLog.Divider();

        if ( assetManager == null )
        {
            return;
        }

        var files = new List< FileInfo >
        {
            Engine.Files.Assets( "PackedImages/input/button_a.png" ),
            Engine.Files.Assets( "PackedImages/input/button_b.png" ),
            Engine.Files.Assets( "PackedImages/input/button_x.png" ),
            Engine.Files.Assets( "PackedImages/input/button_y.png" ),
            Engine.Files.Assets( "title_background.png" )
        };

        assetManager.Load< Texture2D >( files );
        assetManager.FinishLoading();

        TraceLog.Debug( "Checking loaded assets...", true );

        foreach ( FileInfo file in files )
        {
            CheckAsset( file );
        }

        // ====================================================================

        TraceLog.Debug( "Checking TextureAtlas assets...", true );

        const string ObjectsAtlas = @"Assets\PackedImages\output\objects.atlas";

        TraceLog.Debug( $"Loading atlas: {Engine.Files.Internal( ObjectsAtlas )}" );

        var objectsAtlas = new TextureAtlas( Engine.Files.Internal( ObjectsAtlas ) );

        TraceLog.Debug( "Fetching atlas region..." );

        AtlasRegion? region = objectsAtlas.FindRegion( "bar9" );

        if ( region == null )
        {
            TraceLog.Error( "Unable to find requested region in objects.atlas" );
        }

        TraceLog.Debug( $"region size: {region?.GetRegionWidth()}, {region?.GetRegionHeight()}" );

        TraceLog.Debug( "Finished!", true );
    }

    [TearDown]
    public void TearDown()
    {
    }

    private void CheckAsset( FileInfo asset )
    {
        if ( assetManager == null )
        {
            return;
        }

        TraceLog.Divider();
        TraceLog.Divider();
        TraceLog.Divider();
        TraceLog.Debug( $"########## Checking asset {asset.Name}... ##########" );

        if ( assetManager.Contains( asset.FullName ) )
        {
            TraceLog.Debug( $"AssetManager contains {asset.Name}" );

            var texture = assetManager.Get< Texture2D >( asset.FullName );

            TraceLog.Debug( texture != null
                              ? $"Texture loaded and retrieved: {asset.Name}"
                              : $"Unable to retrieve {asset.Name} from AssetManager" );
        }
        else
        {
            TraceLog.Debug( $"AssetManager does not contain {asset.Name}" );
        }

        TraceLog.Debug( $"########## Completed {asset.Name}... ##########" );
        TraceLog.Divider();
        TraceLog.Divider();
        TraceLog.Divider();
    }
}

// ============================================================================
// ============================================================================
