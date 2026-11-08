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

namespace LughSharp.Source.Maths;

[PublicAPI]
public class Polyline : IShape2D
{
    /// <summary>
    /// Returns vertices without scaling or rotation and without
    /// being offset by the polyline position.
    /// </summary>
    public float[] LocalVertices { get; private set; }

    public float X        { get; private set; }
    public float Y        { get; private set; }
    public float OriginX  { get; private set; }
    public float OriginY  { get; private set; }
    public float Rotation { get; private set; }
    public float ScaleX   { get; private set; } = 1;
    public float ScaleY   { get; private set; } = 1;

    // ========================================================================

    private bool     _calculateLength       = true;
    private bool     _calculateScaledLength = true;
    private bool     _dirty                 = true;
    private float    _length;
    private float    _scaledLength;
    private float[]? _worldVertices;

    // ========================================================================

    /// <summary>
    /// Creates a new polyline with no vertices.
    /// </summary>
    public Polyline()
    {
        LocalVertices = [ ];
    }

    /// <summary>
    /// Creates a new polyline with the given vertices.
    /// </summary>
    /// <param name="vertices"> The vertices of the polyline. </param>
    /// <exception cref="ArgumentException">
    /// Thrown if the given vertices do not contain at least 2 points.
    /// </exception>
    public Polyline( float[] vertices )
    {
        if ( vertices.Length < 4 )
        {
            throw new ArgumentException( "polylines must contain at least 2 points." );
        }

        LocalVertices = vertices;
    }

    /// <summary>
    /// Returns true if the given point is inside the polyline.
    /// </summary>
    /// <param name="point"> The point to check. </param>
    /// <returns> True if the given point is inside the polyline. </returns>
    public bool Contains( Vector2 point )
    {
        return false;
    }

    /// <summary>
    /// Returns true if the given point is inside the polyline.
    /// </summary>
    /// <param name="x"> The x coordinate of the point to check. </param>
    /// <param name="y"> The y coordinate of the point to check. </param>
    /// <returns> True if the given point is inside the polyline. </returns>
    public bool Contains( float x, float y )
    {
        return false;
    }

    /// <summary>
    /// Returns vertices scaled, rotated, and offset by the polygon position.
    /// </summary>
    public float[]? GetTransformedVertices()
    {
        if ( !_dirty )
        {
            return _worldVertices;
        }

        _dirty = false;

        float[] localVertices = LocalVertices;

        if ( ( _worldVertices == null ) || ( _worldVertices.Length < localVertices.Length ) )
        {
            _worldVertices = new float[ localVertices.Length ];
        }

        float[]? worldVertices = _worldVertices;
        float    positionX     = X;
        float    positionY     = Y;
        float    originX       = OriginX;
        float    originY       = OriginY;
        float    scaleX        = ScaleX;
        float    scaleY        = ScaleY;
        bool     scale         = scaleX is not 1 || scaleY is not 1;
        float    rotation      = Rotation;
        float    cos           = MathUtils.CosDeg( rotation );
        float    sin           = MathUtils.SinDeg( rotation );

        for ( int i = 0, n = localVertices.Length; i < n; i += 2 )
        {
            float x = localVertices[ i ] - originX;
            float y = localVertices[ i + 1 ] - originY;

            // scale if needed
            if ( scale )
            {
                x *= scaleX;
                y *= scaleY;
            }

            // rotate if needed
            if ( rotation != 0 )
            {
                float oldX = x;
                x = ( cos * x ) - ( sin * y );
                y = ( sin * oldX ) + ( cos * y );
            }

            worldVertices[ i ]     = positionX + x + originX;
            worldVertices[ i + 1 ] = positionY + y + originY;
        }

        return worldVertices;
    }

    /// <summary>
    /// Returns the euclidean length of the polyline without scaling
    /// </summary>
    public float GetLength()
    {
        if ( !_calculateLength )
        {
            return _length;
        }

        _calculateLength = false;

        _length = 0;

        for ( int i = 0, n = LocalVertices.Length - 2; i < n; i += 2 )
        {
            float x = LocalVertices[ i + 2 ] - LocalVertices[ i ];
            float y = LocalVertices[ i + 1 ] - LocalVertices[ i + 3 ];
            _length += ( float )Math.Sqrt( ( x * x ) + ( y * y ) );
        }

        return _length;
    }

    /// <summary>
    /// Returns the euclidean length of the polyline
    /// </summary>
    public float GetScaledLength()
    {
        if ( !_calculateScaledLength )
        {
            return _scaledLength;
        }

        _calculateScaledLength = false;

        _scaledLength = 0;

        for ( int i = 0, n = LocalVertices.Length - 2; i < n; i += 2 )
        {
            float x = ( LocalVertices[ i + 2 ] * ScaleX ) - ( LocalVertices[ i ] * ScaleX );
            float y = ( LocalVertices[ i + 1 ] * ScaleY ) - ( LocalVertices[ i + 3 ] * ScaleY );
            _scaledLength += ( float )Math.Sqrt( ( x * x ) + ( y * y ) );
        }

        return _scaledLength;
    }

    /// <summary>
    /// Sets the origin of the polyline.
    /// </summary>
    /// <param name="originX"> The x coordinate of the origin. </param>
    /// <param name="originY"> The y coordinate of the origin. </param>
    public void SetOrigin( float originX, float originY )
    {
        OriginX = originX;
        OriginY = originY;
        _dirty  = true;
    }

    /// <summary>
    /// Sets the position of the polyline.
    /// </summary>
    /// <param name="x"> The x coordinate of the position. </param>
    /// <param name="y"> The y coordinate of the position. </param>
    public void SetPosition( float x, float y )
    {
        X      = x;
        Y      = y;
        _dirty = true;
    }

    /// <summary>
    /// Sets the vertices of the polyline.
    /// </summary>
    /// <param name="vertices"> The vertices of the polyline. </param>
    /// <exception cref="ArgumentException">
    /// Thrown if the given vertices array contains less than 2 points.
    /// </exception>
    public void SetVertices( float[] vertices )
    {
        if ( vertices.Length < 4 )
        {
            throw new ArgumentException( "polylines must contain at least 2 points." );
        }

        LocalVertices = vertices;
        _dirty        = true;
    }

    /// <summary>
    /// Sets the rotation of the polyline.
    /// </summary>
    /// <param name="degrees"> The rotation of the polyline in degrees. </param>
    public void SetRotation( float degrees )
    {
        Rotation = degrees;
        _dirty   = true;
    }

    /// <summary>
    /// Rotates the polyline by the given amount of degrees.
    /// </summary>
    /// <param name="degrees"> The amount of degrees to rotate the polyline by. </param>
    public void Rotate( float degrees )
    {
        Rotation += degrees;
        _dirty   =  true;
    }

    /// <summary>
    /// Sets the scale of the polyline.
    /// </summary>
    /// <param name="scaleX"> The x scale of the polyline. </param>
    /// <param name="scaleY"> The y scale of the polyline. </param>
    public void SetScale( float scaleX, float scaleY )
    {
        ScaleX                 = scaleX;
        ScaleY                 = scaleY;
        _dirty                 = true;
        _calculateScaledLength = true;
    }

    /// <summary>
    /// Scales the polyline by the given amount.
    /// </summary>
    /// <param name="amount"> The amount to scale the polyline by. </param>
    public void Scale( float amount )
    {
        ScaleX                 += amount;
        ScaleY                 += amount;
        _dirty                 =  true;
        _calculateScaledLength =  true;
    }

    /// <summary>
    /// Sets whether the length of the polyline should be calculated.
    /// </summary>
    public void SetCalculateLength()
    {
        _calculateLength = true;
    }

    /// <summary>
    /// Sets whether the scaled length of the polyline should be calculated.
    /// </summary>
    public void SetCalculateScaledLength()
    {
        _calculateScaledLength = true;
    }

    /// <summary>
    /// Sets whether the polyline should be marked as dirty.
    /// </summary>
    public void SetDirty()
    {
        _dirty = true;
    }

    /// <summary>
    /// Translates the polyline by the given amount.
    /// </summary>
    /// <param name="x"> The amount to translate the polyline by on the x-axis. </param>
    /// <param name="y"> The amount to translate the polyline by on the y-axis. </param>
    public void Translate( float x, float y )
    {
        X      += x;
        Y      += y;
        _dirty =  true;
    }
}

// ========================================================================
// ========================================================================

