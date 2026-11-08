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

namespace LughSharp.Source.Input;

/// <summary>
/// A simple button that can be pressed and released. This button is not drawable,
/// and can be used to trigger actions in response to user input.
/// </summary>
[PublicAPI]
public class LughSwitch : ILughButton
{
    /// <inheritdoc />
    public bool IsPressed  { get; set; } = false;

    /// <inheritdoc />
    public bool IsDisabled { get; set; } = false;

    /// <summary>
    /// Is this button drawable. In this case, it is always false.
    /// </summary>
    public bool IsDrawable
    {
        get => false;
        set { }
    }

    // ========================================================================

    public LughSwitch()
    {
    }
    
    /// <inheritdoc/>
    public virtual bool CheckPress( int touchX, int touchY )
    {
        // Always return false, as this button has no visual component.
        return false;
    }

    /// <inheritdoc/>
    public virtual bool CheckRelease( int touchX, int touchY )
    {
        // Always return false, as this button has no visual component.
        return false;
    }

    /// <inheritdoc/>
    public virtual void Press()
    {
        if ( !IsDisabled )
        {
            IsPressed = true;
        }
    }

    /// <inheritdoc/>
    public virtual void PressConditional( bool condition )
    {
        IsPressed = condition;
    }

    /// <inheritdoc/>
    public virtual void Release()
    {
        if ( !IsDisabled )
        {
            IsPressed = false;
        }
    }

    /// <inheritdoc/>
    public virtual void ToggleDisabled()
    {
        IsDisabled = !IsDisabled;
    }

    /// <inheritdoc/>
    public virtual void TogglePressed()
    {
        IsPressed = !IsPressed;
    }

    /// <inheritdoc/>
    public virtual ILughButton.LughButtonType GetButtonType()
    {
        return ILughButton.LughButtonType.Switch;
    }
}

// ============================================================================
// ============================================================================
