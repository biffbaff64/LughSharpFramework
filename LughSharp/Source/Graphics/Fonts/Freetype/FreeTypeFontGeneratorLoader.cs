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

using System.Runtime.InteropServices.JavaScript;

using LughSharp.Source.Assets.Loaders;
using LughSharp.Source.Assets.Loaders.Resolvers;
using LughSharp.Source.IO;

namespace LughSharp.Source.Graphics.Fonts.Freetype;

/// <summary>
/// Makes <see cref="FreeTypeFontGenerator"/> managable via <see cref="AssetManager"/>.
/// </summary>
[PublicAPI]
public class FreeTypeFontGeneratorLoader( IFileHandleResolver resolver )
    : SynchronousAssetLoader< FreeTypeFontGenerator >( resolver )
{
    /// <inheritdoc />
    public override FreeTypeFontGenerator Load( AssetManager assetManager,
                                       FileInfo file,
                                       AssetLoaderParameters parameter )
    {
        FreeTypeFontGenerator? generator;

        if ( file.Extension.Equals( ".gen" ) )
        {
            string sibling = Path.GetDirectoryName( file.FullName ) ?? string.Empty;
            generator = new FreeTypeFontGenerator( new FileInfo( sibling ) );
        }
        else
        {
            generator = new FreeTypeFontGenerator( file );
        }

        return generator;
    }

    /// <inheritdoc />
    public override List< AssetDescriptor > GetDependencies< TP >( string fileName,
                                                                   FileInfo file,
                                                                   TP? parameter ) where TP : class
    {
        return null!;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Parameters for loading a <see cref="FreeTypeFontGenerator"/>
    /// </summary>
    public class FreeTypeFontGeneratorParameters : AssetLoaderParameters
    {
    }
}

// ============================================================================
// ============================================================================
