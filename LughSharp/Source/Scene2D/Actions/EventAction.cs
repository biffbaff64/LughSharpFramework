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

using LughSharp.Source.Scene2D.Listeners;

namespace LughSharp.Source.Scene2D.Actions;

/// <summary>
/// Adds a listener to the actor for a specific event type and does not complete
/// until <see cref="Handle"/> returns true.
/// </summary>
[PublicAPI]
public abstract class EventAction< T >( T eventClass ) : SceneAction, IEventListener
    where T : Event
{
    public bool Active     { get; set; }
    public T    EventClass { get; set; } = eventClass;
    public bool Result     { get; set; }

    // ========================================================================
    
    /// <summary>
    /// Called when the specific type of event occurs on the actor.
    /// </summary>
    /// <returns>
    /// true if the event should be considered handled by <see cref="Event.SetHandled"/>
    /// and this EventAction considered complete.
    /// </returns>
    public bool Handle( Event e )
    {
        if ( !Active || ( e.GetType() != EventClass.GetType() ) )
        {
            return false;
        }

        Result = HandleDelegate( e );

        return Result;
    }

    /// <summary>
    /// Restarts the action.
    /// </summary>
    public override void Restart()
    {
        Result = false;
        Active = false;
    }

    /// <summary>
    /// The actor this action targets. Setting this moves this action's event
    /// listener from the previous target to the new one.
    /// </summary>
    public override Actor? Target
    {
        get => base.Target;
        set
        {
            base.Target?.RemoveListener( this );
            base.Target = value;
            base.Target?.AddListener( this );
        }
    }

    /// <summary>
    /// Updates the action based on time.
    /// Typically this is called each frame by <see cref="Actor"/>.
    /// </summary>
    /// <param name="delta">Time in seconds since the last frame.</param>
    /// <returns>
    /// true if the action is done. This method may continue to be called after
    /// the action is done.
    /// </returns>
    public override bool Act( float delta )
    {
        Active = true;

        return Result;
    }

    /// <summary>
    /// Handles the delegated event and evaluates whether the conditions for completion
    /// are met. Increments the internal event count upon handling the provided event.
    /// </summary>
    /// <param name="e">The event instance to handle.</param>
    /// <returns>
    /// A bool value indicating whether the required count of events has been reached.
    /// Returns <c>true</c> if the number of handled events is equal to or greater than
    /// the specified count; otherwise, <c>false</c>.
    /// </returns>
    public abstract bool HandleDelegate( Event e );
}

// ============================================================================
// ============================================================================

