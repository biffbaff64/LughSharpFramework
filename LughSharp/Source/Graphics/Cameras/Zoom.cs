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

namespace LughSharp.Source.Graphics.Cameras;

[PublicAPI]
public class Zoom
{
    public const float DefaultZoom = 1.0f;
    public const float InitialZoom = 0.0f;

    public  float ZoomValue { get; set; } = InitialZoom;

    // ========================================================================
    
    private bool  _bounce     = false;
    private int   _direction  = Movement.DirectionStill;
    private float _resetValue = InitialZoom;
    private float _target     = DefaultZoom;
    
    // ========================================================================

    /// <summary>
    /// Updates the zoom value.
    /// </summary>
    /// <param name="zoom"> The amount to zoom by. </param>
    /// <returns> True if the zoom is done, false otherwise. </returns>
    public bool Update( float zoom )
    {
        bool done = false;

        if ( _direction == Movement.DirectionUp )
        {
            if ( ZoomValue < _target )
            {
                ZoomValue += zoom;
            }
            else
            {
                if ( _bounce )
                {
                    _direction = Movement.DirectionDown;
                }
                else
                {
                    _direction = Movement.DirectionStill;
                }

                done = true;
            }
        }
        else if ( _direction == Movement.DirectionDown )
        {
            if ( ZoomValue > _target )
            {
                ZoomValue -= zoom;
            }
            else
            {
                if ( _bounce )
                {
                    _direction = Movement.DirectionUp;
                }
                else
                {
                    _direction = Movement.DirectionStill;
                }

                done = true;
            }
        }

        return done;
    }

    /// <summary>
    /// Stops the zoom.
    /// </summary>
    public void Stop()
    {
        ZoomValue = _resetValue;
    }

    /// <summary>
    /// Zooms in by the specified amount.
    /// </summary>
    /// <param name="zoom"> The amount to zoom in by. </param>
    public void ZoomIn( float zoom )
    {
        ZoomValue += zoom;
    }

    /// <summary>
    /// Zooms out by the specified amount.
    /// </summary>
    /// <param name="zoom"> The amount to zoom out by. </param>
    public void ZoomOut( float zoom )
    {
        ZoomValue -= zoom;
    }

    /// <summary>
    /// Sets the target zoom value.
    /// </summary>
    /// <param name="target"> The target zoom value. </param>
    public void SetTarget( float target )
    {
        this._target = target;
    }

    /// <summary>
    /// Sets the reset value for the zoom. This is the zoom value that will be set
    /// when the zoom is stopped.
    /// </summary>
    /// <param name="reset"> The reset value for the zoom. </param>
    public void SetResetValue( float reset )
    {
        _resetValue = reset;
    }
}

// ============================================================================
// ============================================================================
