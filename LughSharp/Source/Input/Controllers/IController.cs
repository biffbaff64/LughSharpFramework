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


namespace LughSharp.Source.Input.Controllers;

/// <summary>
/// Represents a connected controller. Provides methods to query the state of buttons,
/// axes, POVs, sliders and accelerometers on the controller.
/// <para>
/// Multiple ControllerListener instances can be registered with the Controller to
/// receive events in case the controller's state changes.
/// </para>
/// <para>
/// Listeners will be invoked on the rendering thread.
/// </para>
/// </summary>
[PublicAPI]
public interface IController
{
    /// <summary>
    /// Returns whether the button is pressed.
    /// </summary>
    public bool GetButton( int buttonCode );

    /// <summary>
    /// Returns the value of the axis, between -1 and 1.
    /// </summary>
    public float GetAxis( int axisCode );

    /// <summary>
    /// Returns the <see cref="PovDirection"/>.
    /// </summary>
    public PovDirection GetPov( int povCode );

    /// <summary>
    /// Returns whether the slider is pressed.
    /// </summary>
    /// <param name="sliderCode"></param>
    /// <returns></returns>
    public bool GetSliderX( int sliderCode );

    /// <summary>
    /// Returns whether the slider is pressed.
    /// </summary>
    /// <param name="sliderCode"></param>
    /// <returns></returns>
    public bool GetSliderY( int sliderCode );

    /// <summary>
    /// Returns the accelerometer values on the 3 axis
    /// </summary>
    public Vector3 GetAccelerometer( int accelerometerCode );

    /// <summary>
    /// Sets the accelerometer sensitivity, 0 (lowest) to 1 (highest)
    /// </summary>
    public void SetAccelerometerSensitivity( float sensitivity );

    /// <summary>
    /// Returns the device name.
    /// </summary>
    public String DeviceName();

    /// <summary>
    /// Adds a new <see cref="IControllerListener"/> to this <see cref="IController"/>.
    /// The listener will receive calls in case the state of the controller changes.
    /// The listener will be invoked on the rendering thread.
    /// </summary>
    public void AddListener( IControllerListener listener );

    /// <summary>
    /// Removes the given <see cref="IControllerListener"/>.
    /// </summary>
    public void RemoveListener( IControllerListener listener );
}

// ============================================================================
// ============================================================================

