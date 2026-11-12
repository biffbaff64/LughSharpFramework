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
/// Defines the interface for an application listener, used to manage
/// the lifecycle events and operations of an application.
/// </summary>
[PublicAPI]
public interface IApplicationListener : IDisposable
{
    /// <summary>
    /// Called when the <see cref="IApplication"/> is first created.
    /// </summary>
    void Create();

    /// <summary>
    /// Called when the <see cref="IApplication"/> should update itself.
    /// </summary>
    void Update( float delta );

    /// <summary>
    /// Called when the <see cref="IApplication"/> should draw itself.
    /// </summary>
    void Render( float delta );

    /// <summary>
    /// Called when the <see cref="IApplication"/> is resized. This can
    /// happen at any point during a non-paused state but will never happen
    /// before a call to <see cref="Create"/>
    /// </summary>
    /// <param name="width">The new width in pixels.</param>
    /// <param name="height">The new height in pixels.</param>
    void Resize( int width, int height );

    /// <summary>
    /// Called when the <see cref="IApplication"/> is paused, usually when
    /// it's not active or visible on-screen. An Application is also
    /// paused before it is destroyed.
    /// </summary>
    void Pause();

    /// <summary>
    /// Called when the <see cref="IApplication"/> is resumed from a paused state,
    /// usually when it regains focus.
    /// </summary>
    void Resume();
    
    // ========================================================================

    /// <summary>
    /// Changes the current game state to the new state.
    /// </summary>
    /// <param name="newState"> The new game state to transition to. </param>
    void SetGameState( LughGameState newState );

    /// <summary>
    /// Initializes or enters the specified game state. The default method does
    /// nothing and should be overridden by derived classes if necessary.
    /// </summary>
    /// <param name="state"> The new game state to enter. </param>
    void EnterGameState( LughGameState state );

    /// <summary>
    /// Handle cleanup when leaving a state if necessary. The default method does
    /// nothing and should be overridden by derived classes if necessary.
    /// </summary>
    /// <param name="state"> The state to exit. </param>
    void ExitGameState( LughGameState state );

    /// <summary>
    /// Compares a supplied state against the current state.
    /// Returns 0 if equal, 1 if supplied is greater, -1 if supplied is less.
    /// </summary>
    int CompareToCurrent( LughGameState suppliedState );

    /// <summary>
    /// Helper method to quickly check if a supplied state is greater than the current state.
    /// </summary>
    bool IsSuppliedStateGreater( LughGameState suppliedState );

    /// <summary>
    /// Helper method to quickly check if a supplied state is less than the current state.
    /// </summary>
    bool IsSuppliedStateLess( LughGameState suppliedState );

    /// <summary>
    /// Helper method to quickly check if a supplied state is equal to the current state.
    /// </summary>
    bool IsSuppliedStateEqual( LughGameState suppliedState );
}

// ============================================================================
// ============================================================================