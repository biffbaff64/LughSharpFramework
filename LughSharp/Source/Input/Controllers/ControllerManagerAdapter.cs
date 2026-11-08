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
public class ControllerManagerAdapter : IControllerManager
{
    public List< IController >         Controllers { get; set; } = [ ];
    public List< IControllerListener > Listeners   { get; set; } = [ ];

    // ========================================================================
    
    /// <summary>
    /// Adds an <see cref="IControllerListener"/> to the controller manager.
    /// </summary>
    /// <param name="listener"> The listener to add. </param>
    public virtual void AddListener( IControllerListener listener )
    {
        Listeners.Add( listener );
    }

    /// <summary>
    /// Removes an <see cref="IControllerListener"/> from the controller manager.
    /// </summary>
    /// <param name="listener"> The listener to remove. </param>
    public virtual void RemoveListener( IControllerListener listener )
    {
        Listeners.Remove( listener );
    }

    /// <summary>
    /// Clears all <see cref="IControllerListener"/>s from the controller manager.
    /// </summary>
    public virtual void ClearListeners()
    {
        Listeners.Clear();
    }
}

// ============================================================================
// ============================================================================
