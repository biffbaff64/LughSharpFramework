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
public class StarObject( TextureRegion textureRegion ) : IDisposable
{
    private static readonly Random _randomSource = new();

    // World / Simulation state
    private float _x;
    private float _y;
    private float _z;

    /// <summary>
    /// Resets the star position based on the <see cref="StarFieldMode"/>.
    /// </summary>
    public void Reset( StarFieldMode mode, int screenWidth, int screenHeight, float maxDepth, bool isInitialSpawn )
    {
        switch ( mode )
        {
            case StarFieldMode.Perspective3D:
            {
                // Spread across a wide virtual plane in front of the camera
                _x = ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * screenWidth;
                _y = ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * screenHeight;

                // Scatter Z depth across the frustum on startup; spawn at max depth during gameplay
                _z = isInitialSpawn
                         ? ( ( float )_randomSource.NextDouble() * maxDepth ) + 1f
                         : maxDepth;

                break;
            }

            case StarFieldMode.Parallax2DVertical:
            {
                // Static depth layer between 0.1f (far/slow) and 1.0f (near/fast)
                _x = ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * screenWidth;
                _y = ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * screenHeight;
                _z = ( ( float )_randomSource.NextDouble() * 0.2f ) + 0.3f;

                break;
            }

            case StarFieldMode.Parallax2DHorizontal:
            {
                float halfWidth  = screenWidth * 0.5f;
                float halfHeight = screenHeight * 0.5f;

                _z = ( ( float )_randomSource.NextDouble() * 0.9f ) + 0.1f;
                _x = isInitialSpawn ? ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * halfWidth :
                         halfWidth + 10f;
                _y = ( ( ( float )_randomSource.NextDouble() * 2f ) - 1f ) * halfHeight;

                break;
            }

            default:
                throw new LughRuntimeException( $"Invalid star field mode: {mode}" );
        }
    }

    /// <summary>
    /// Updates position and renders the star to the sprite batch.
    /// </summary>
    public void UpdateAndRender( StarFieldMode mode,
                                 float speed,
                                 float deltaTime,
                                 int screenWidth,
                                 int screenHeight,
                                 float maxDepth,
                                 SpriteBatch spriteBatch )
    {
        switch ( mode )
        {
            case StarFieldMode.Perspective3D:
                UpdateAndRender3D( speed, deltaTime, screenWidth, screenHeight, maxDepth, spriteBatch );

                break;

            case StarFieldMode.Parallax2DVertical:
                UpdateAndRender2DVertical( speed, deltaTime, screenWidth, screenHeight, maxDepth, spriteBatch );

                break;

            case StarFieldMode.Parallax2DHorizontal:
                UpdateAndRender2DHorizontal( speed, deltaTime, screenWidth, screenHeight, maxDepth, spriteBatch );

                break;

            default:
                throw new LughRuntimeException( $"Invalid star field mode: {mode}" );
        }
    }

    /// <summary>
    /// Updates and renders the star object in 3D perspective mode.
    /// </summary>
    /// <param name="speed">The speed at which the star moves.</param>
    /// <param name="deltaTime">The time elapsed since the last update.</param>
    /// <param name="screenWidth">The width of the game screen.</param>
    /// <param name="screenHeight">The height of the game screen.</param>
    /// <param name="maxDepth">The maximum depth of the star field.</param>
    /// <param name="spriteBatch">The sprite batch used for rendering.</param>
    private void UpdateAndRender3D( float speed,
                                    float deltaTime,
                                    int screenWidth,
                                    int screenHeight,
                                    float maxDepth,
                                    SpriteBatch spriteBatch )
    {
        // Move star closer to the camera along Z
        _z -= speed * deltaTime;

        if ( _z <= 0.1f )
        {
            Reset( StarFieldMode.Perspective3D, screenWidth, screenHeight, maxDepth, isInitialSpawn: false );

            return;
        }

        float halfWidth  = screenWidth * 0.5f;
        float halfHeight = screenHeight * 0.5f;

        // Perspective projection
        float screenX = ( ( _x / _z ) * halfWidth ) + halfWidth;
        float screenY = ( ( _y / _z ) * halfHeight ) + halfHeight;

        // Boundary check: star exited view
        if ( screenX < 0 || screenX >= screenWidth || screenY < 0 || screenY >= screenHeight )
        {
            Reset( StarFieldMode.Perspective3D, screenWidth, screenHeight, maxDepth, isInitialSpawn: false );

            return;
        }

        // Near stars appear larger and brighter; distant stars appear small and dim
        float depthFactor = 1.0f - Math.Clamp( _z / maxDepth, 0f, 1f );
        float scale       = Math.Max( 0.03f, depthFactor * 0.2f );

        spriteBatch.Draw( textureRegion,
                          ( int )screenX,
                          ( int )screenY,
                          ( int )( textureRegion.GetRegionWidth() * 0.5f ),
                          ( int )( textureRegion.GetRegionHeight() * 0.5f ),
                          textureRegion.GetRegionWidth(),
                          textureRegion.GetRegionHeight(),
                          scale,
                          scale,
                          0f );
    }

    /// <summary>
    /// Updates and renders the star object in 2D vertical perspective mode.
    /// </summary>
    /// <param name="speed">The speed at which the star moves.</param>
    /// <param name="deltaTime">The time elapsed since the last update.</param>
    /// <param name="screenWidth">The width of the game screen.</param>
    /// <param name="screenHeight">The height of the game screen.</param>
    /// <param name="maxDepth">The maximum depth of the star field.</param>
    /// <param name="spriteBatch">The sprite batch used for rendering.</param>
    private void UpdateAndRender2DVertical(
        float speed,
        float deltaTime,
        int screenWidth,
        int screenHeight,
        float maxDepth,
        SpriteBatch spriteBatch )
    {
        // Speed and visual intensity scale by the static depth layer (_z)
        _y += speed * _z * deltaTime;

        if ( _y > screenHeight + 10f )
        {
            Reset( StarFieldMode.Parallax2DVertical, screenWidth, screenHeight, maxDepth, isInitialSpawn: false );
        }

        float scale   = _z;
        float originX = textureRegion.GetRegionWidth() * 0.5f;
        float originY = textureRegion.GetRegionHeight() * 0.5f;

        spriteBatch.Draw( textureRegion,
                          ( int )( _x - originX ),
                          ( int )( _y - originY ),
                          ( int )originX,
                          ( int )originY,
                          textureRegion.GetRegionWidth(),
                          textureRegion.GetRegionHeight(),
                          scale,
                          scale,
                          0f );
    }

    /// <summary>
    /// Updates and renders the star object in 2D horizontal perspective mode.
    /// </summary>
    /// <param name="speed">The speed at which the star moves.</param>
    /// <param name="deltaTime">The time elapsed since the last update.</param>
    /// <param name="screenWidth">The width of the game screen.</param>
    /// <param name="screenHeight">The height of the game screen.</param>
    /// <param name="maxDepth">The maximum depth of the star field.</param>
    /// <param name="spriteBatch">The sprite batch used for rendering.</param>
    private void UpdateAndRender2DHorizontal(
        float speed,
        float deltaTime,
        int screenWidth,
        int screenHeight,
        float maxDepth,
        SpriteBatch spriteBatch )
    {
        float halfWidth = screenWidth * 0.5f;

        _x -= speed * _z * deltaTime;

        if ( _x < -halfWidth - 10f )
        {
            Reset( StarFieldMode.Parallax2DHorizontal, screenWidth, screenHeight, maxDepth, isInitialSpawn: false );
        }

        float scale   = _z;
        float originX = textureRegion.GetRegionWidth() * 0.5f;
        float originY = textureRegion.GetRegionHeight() * 0.5f;

        spriteBatch.Draw( textureRegion,
                          ( int )( _x - originX ),
                          ( int )( _y - originY ),
                          ( int )originX,
                          ( int )originY,
                          textureRegion.GetRegionWidth(),
                          textureRegion.GetRegionHeight(),
                          scale,
                          scale,
                          0f
                        );
    }

    public void Dispose()
    {
    }
}

// ============================================================================
// ============================================================================
