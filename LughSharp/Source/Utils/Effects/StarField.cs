// // /////////////////////////////////////////////////////////////////////////////
// //  MIT License
// //
// //  Copyright (c) 2024 Richard Ikin
// //
// //  Permission is hereby granted, free of charge, to any person obtaining a copy
// //  of this software and associated documentation files (the "Software"), to deal
// //  in the Software without restriction, including without limitation the rights
// //  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// //  copies of the Software, and to permit persons to whom the Software is
// //  furnished to do so, subject to the following conditions:
// //
// //  The above copyright notice and this permission notice shall be included in all
// //  copies or substantial portions of the Software.
// //
// //  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// //  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// //  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// //  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// //  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// //  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// //  SOFTWARE.
// // /////////////////////////////////////////////////////////////////////////////

using LughSharp.Source.Graphics.Images;

namespace LughSharp.Source.Utils.Effects;

[PublicAPI]
public class StarField : IDisposable
{
    private const int DefaultStars = 500;

    private readonly List< StarObject > _stars;

    private StarFieldMode _mode;
    private float         _speed;
    private float         _maxDepth = 1000f;
    private int           _screenWidth;
    private int           _screenHeight;

    // ========================================================================

    /// <summary>
    /// Creates a new <see cref="StarField"/> instance.
    /// </summary>
    /// <param name="starTexture">
    /// The TextureRegion to use for the stars.
    /// <br/>
    /// The <paramref name="starTexture"/> must be a non-null <see cref="TextureRegion"/> instance.
    /// </param>
    /// <param name="screenWidth">The width of the screen.</param>
    /// <param name="screenHeight">The height of the screen.</param>
    /// <param name="speed">The speed of the stars.</param>
    /// <param name="numStars">The number of stars to create.</param>
    /// <param name="mode">The <see cref="StarFieldMode"/> to use for the star field.
    /// <br/>
    /// <see cref="StarFieldMode.Parallax2DVertical"/> and <see cref="StarFieldMode.Parallax2DHorizontal"/>
    /// movement is currently in development and is VERY unstable. These modes are currently disabled.
    /// </param>
    public StarField( TextureRegion? starTexture,
                      int screenWidth,
                      int screenHeight,
                      float speed = 300.0f,
                      int numStars = DefaultStars,
                      StarFieldMode mode = StarFieldMode.Perspective3D )
    {
        Guard.Against.Null( starTexture );

        _mode         = mode;
        _screenWidth  = screenWidth;
        _screenHeight = screenHeight;
        _speed        = speed;
        _stars        = new List< StarObject >( numStars );

        for ( int i = 0; i < numStars; i++ )
        {
            var star = new StarObject( starTexture );
            star.Reset( _mode, _screenWidth, _screenHeight, _maxDepth, isInitialSpawn: true );
            _stars.Add( star );
        }
    }

    /// <summary>
    /// Updates and renders all stars.
    /// </summary>
    public void Render( float deltaTime, SpriteBatch spriteBatch )
    {
        foreach ( StarObject star in _stars )
        {
            star.UpdateAndRender( _mode,
                                  _speed,
                                  deltaTime,
                                  _screenWidth,
                                  _screenHeight,
                                  _maxDepth,
                                  spriteBatch );
        }
    }

    /// <summary>
    /// Resizes the field when the window/viewport changes resolution.
    /// </summary>
    public void Resize( int width, int height )
    {
        _screenWidth  = width;
        _screenHeight = height;

        foreach ( StarObject star in _stars )
        {
            star.Reset( _mode,
                        _screenWidth,
                        _screenHeight,
                        _maxDepth,
                        isInitialSpawn: true );
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach ( StarObject star in _stars )
        {
            star.Dispose();
        }

        _stars.Clear();

        GC.SuppressFinalize( this );
    }
}

// ============================================================================
// ============================================================================
