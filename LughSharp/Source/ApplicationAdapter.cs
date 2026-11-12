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
/// Convenience implementation of <see cref="IApplicationListener"/>.
/// Derive from this and only override what you need.
/// </summary>
[PublicAPI]
public class ApplicationAdapter : IApplicationListener
{
    protected bool IsDisposed = false;

    // ========================================================================
    
    /// <summary>
    /// Called when the <see cref="IApplication"/> is first created.
    /// </summary>
    public virtual void Create()
    {
    }

    /// <summary>
    /// Called when the <see cref="IApplication"/> should update itself.
    /// </summary>
    /// <param name="delta"> The time elapsed since the last update. </param>
    public virtual void Update( float delta )
    {
    }

    /// <summary>
    /// Called when the <see cref="IApplication"/> should draw itself.
    /// </summary>
    /// <param name="delta"> The time elapsed since the last render call. </param>
    public virtual void Render( float delta )
    {
    }

    /// <summary>
    /// Called when the <see cref="IApplication"/> is paused, usually when it's not
    /// active or visible on-screen. An Application is also paused before it is destroyed.
    /// </summary>
    public virtual void Pause()
    {
    }

    /// <summary>
    /// Called when the <see cref="IApplication"/> is resumed from a paused state, usually
    /// when it regains focus.
    /// </summary>
    public virtual void Resume()
    {
    }

    /// <summary>
    /// Called when the <see cref="IApplication"/> is resized. This can happen at any point during
    /// a non-paused state but will never happen before a call to <see cref="IApplicationListener.Create"/>
    /// </summary>
    /// <param name="width">The new width in pixels.</param>
    /// <param name="height">The new height in pixels.</param>
    public virtual void Resize( int width, int height )
    {
    }

    // ========================================================================

    /// <summary>
    /// Property to read the current state publicly
    /// </summary>
    public LughGameState CurrentGameState { get; private set; }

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

    /// <summary>
    /// Called when the <see cref="IApplication"/> is destroyed. Preceded by a call to
    /// <see cref="IApplicationListener.Pause"/>.
    /// </summary>
    public virtual void Dispose()
    {
        Dispose( true );
        GC.SuppressFinalize( this );
    }

    /// <summary>
    /// Disposes of unmanaged resources. Default method does nothing, but can be
    /// overridden to perform cleanup.
    /// </summary>
    /// <param name="disposing">
    /// Whether the method is being called from <see cref="Dispose"/> or another source.
    /// </param>
    protected virtual void Dispose( bool disposing )
    {
        if ( disposing )
        {
            if ( !IsDisposed )
            {
            }
            
            IsDisposed = true;
        }
    }
}

// ============================================================================
// ============================================================================