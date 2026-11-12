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

namespace LughSharp.Source;

/// <summary>
/// An ApplicationListener that delegates to a Screen. This allows an application
/// to easily have multiple screens.
/// <para><b>
/// Screens are not disposed automatically. You must handle whether you want to
/// keep screens around or dispose of them when another screen is set.
/// </b></para>
/// <para>
/// This class also provides a mechanism for transitioning between different game
/// states. The current game state can be accessed through the <see cref="CurrentGameState"/>
/// property, and is set or changed by calling <see cref="SetGameState"/>. Two
/// methods, <see cref="EnterGameState"/> and <see cref="ExitGameState"/>, are
/// provided for transitioning between game states.
/// </para>
/// </summary>
[PublicAPI]
public abstract class LughGame : IApplicationListener
{
    /// <summary>
    /// Property to read the current state publicly
    /// </summary>
    public LughGameState CurrentGameState { get; private set; }
    
    // ========================================================================

    private bool _isDisposed;

    // ========================================================================

    /// <summary>
    /// Sets the current screen. Screen.hide() is called on the old screen, if any,
    /// and Screen.show() is called on the new screen, if any.
    /// </summary>
    public IScreen? Screen
    {
        get;
        set
        {
            field?.Hide();
            field = value;

            if ( field != null )
            {
                field.Show();
                field.Resize( Engine.Graphics.WindowWidth, Engine.Graphics.WindowHeight );
            }
        }
    }

    /// <inheritdoc />
    public virtual void Create()
    {
    }

    /// <inheritdoc />
    public virtual void Update( float delta )
    {
        Screen?.Update( delta );
    }

    /// <inheritdoc />
    public virtual void Render( float delta )
    {
        Screen?.Render( delta );
    }

    /// <inheritdoc />
    public virtual void Resize( int width, int height )
    {
        Screen?.Resize( width, height );
    }

    /// <inheritdoc />
    public virtual void Pause()
    {
        Screen?.Pause();
    }

    /// <inheritdoc />
    public virtual void Resume()
    {
        Screen?.Resume();
    }

    // ========================================================================

    /// <inheritdoc />
    public virtual void SetGameState( LughGameState newState )
    {
        // Clean up or exit the current state
        ExitGameState( CurrentGameState );

        TraceLog.Debug( $"--- Transitioned to: {newState} from {CurrentGameState}---" );

        CurrentGameState = newState;

        // Initialize or enter the new state
        EnterGameState( CurrentGameState );
    }

    /// <inheritdoc />
    public virtual void EnterGameState( LughGameState state )
    {
    }

    /// <inheritdoc />
    public virtual void ExitGameState( LughGameState state )
    {
    }

    /// <inheritdoc />
    public int CompareToCurrent( LughGameState suppliedState )
    {
        // Enums implement IComparable natively
        return suppliedState.CompareTo( CurrentGameState );
    }

    /// <inheritdoc />
    public bool IsSuppliedStateGreater( LughGameState suppliedState )
    {
        return ( int )suppliedState > ( int )CurrentGameState;
    }

    /// <inheritdoc />
    public bool IsSuppliedStateLess( LughGameState suppliedState )
    {
        return ( int )suppliedState < ( int )CurrentGameState;
    }

    /// <inheritdoc />
    public bool IsSuppliedStateEqual( LughGameState suppliedState )
    {
        return CurrentGameState == suppliedState;
    }

    // ========================================================================

    /// <inheritdoc />
    public virtual void Dispose()
    {
        Dispose( true );
        GC.SuppressFinalize( this );
    }

    protected virtual void Dispose( bool disposing )
    {
        if ( !_isDisposed )
        {
            if ( disposing )
            {
                Screen?.Hide();
            }

            _isDisposed = true;
        }
    }
}

// ============================================================================
// ============================================================================
