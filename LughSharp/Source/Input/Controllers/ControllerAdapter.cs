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
/// A base implementation for IControllerListener. Subclass this if you are only
/// interested in a few specific events.
/// </summary>
[PublicAPI]
public class ControllerAdapter : IControllerListener
{
    /// <summary>
    /// A Controller was connected.
    /// </summary>
    /// <param name="controller"></param>
    public virtual void Connected( IController controller )
    {
    }

    /// <summary>
    /// A Controller was disconnected.
    /// </summary>
    /// <param name="controller"></param>
    public virtual void Disconnected( IController controller )
    {
    }

    /// <summary>
    /// A button on the Controller was pressed. The buttonCode is controller specific.
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts button
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="buttonCode"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool ButtonDown( IController controller, int buttonCode )
    {
        return false;
    }

    /// <summary>
    /// A button on the Controller was released. The buttonCode is controller specific.
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts button
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="buttonCode"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool ButtonUp( IController controller, int buttonCode )
    {
        return false;
    }

    /// <summary>
    /// An axis on the Controller moved. The axisCode is controller specific. The
    /// axis value is in the range [-1, 1].
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts axes
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="axisCode"></param>
    /// <param name="value"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool AxisMoved( IController controller, int axisCode, float value )
    {
        return false;
    }

    /// <summary>
    /// An POV on the Controller moved. The sliderCode is controller specific.
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts POV
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="povCode"></param>
    /// <param name="value"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool PovMoved( IController controller, int povCode, PovDirection value )
    {
        return false;
    }

    /// <summary>
    /// An x-slider on the Controller moved. The sliderCode is controller specific.
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts slider
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="sliderCode"></param>
    /// <param name="value"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool XSliderMoved( IController controller, int sliderCode, bool value )
    {
        return false;
    }

    /// <summary>
    /// An y-slider on the Controller moved. The sliderCode is controller specific.
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts slider
    /// constants for known controllers.
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="sliderCode"></param>
    /// <param name="value"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool YSliderMoved( IController controller, int sliderCode, bool value )
    {
        return false;
    }

    /// <summary>
    /// An accelerometer value on the <see cref="IController"/> changed. The accelerometerCode
    /// is controller specific.
    /// <para>
    /// The <c>LughSharp.Source.Input.Controllers.Mappings</c> folder hosts slider
    /// constants for known controllers. The value is a Vector3 representing the
    /// acceleration on a 3-axis accelerometer in m/s^2.
    /// </para>
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="accelerometerCode"></param>
    /// <param name="value"></param>
    /// <returns> Whether to hand the event to other listeners. </returns>
    public virtual bool AccelerometerMoved( IController controller, int accelerometerCode, Vector3 value )
    {
        return false;
    }
}

// ============================================================================
// ============================================================================

