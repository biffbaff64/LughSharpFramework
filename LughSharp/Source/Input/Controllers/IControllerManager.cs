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

[PublicAPI]
public interface IControllerManager
{
    List< IController >         ControllerList { get; set; }
    List< IControllerListener > Listeners   { get; set; }

    /// <summary>
    /// Adds a <see cref="IControllerListener"/> to the controller manager.
    /// </summary>
    /// <param name="listener"> The listener to add. </param>
    void AddListener( IControllerListener listener );

    /// <summary>
    /// Removes a <see cref="IControllerListener"/> from the controller manager.
    /// </summary>
    /// <param name="listener"> The listener to remove. </param>
    void RemoveListener( IControllerListener listener );

    /// <summary>
    /// Clears all <see cref="IControllerListener"/>s from the controller manager.
    /// </summary>
    void ClearListeners();

    /// <summary>
    /// Adds a <see cref="IController"/> to the controller manager.
    /// </summary>
    /// <param name="controller"> The controller to add. </param>
    void AddController( IController controller );

    /// <summary>
    /// Removes a <see cref="IController"/> from the controller manager.
    /// </summary>
    /// <param name="controller"> The controller to remove. </param>
    void RemoveController( IController controller );

    /// <summary>
    /// Clears all <see cref="IController"/>s from the controller manager.
    /// </summary>
    void ClearControllers();
}

// ============================================================================
// ============================================================================

