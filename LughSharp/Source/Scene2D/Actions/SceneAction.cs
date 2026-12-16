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

using LughSharp.Source.Scene2D.Utils;
using LughSharp.Source.Utils.Pooling;

namespace LughSharp.Source.Scene2D.Actions;

/// <summary>
/// Base class for all scene actions.
/// </summary>
[PublicAPI]
public abstract class SceneAction : IAction, IPoolable, IResetable
{
    /// <summary>
    /// The pool of actions.
    /// </summary>
    public IScenePool? Pool { get; set; }

    /// <summary>
    /// The actor this action targets, or null if a target has not been set.
    /// </summary>
    public virtual Actor? Target { get; set; }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// The actor this action is attached to, or null if it is not attached.
    /// </summary>
    public virtual Actor? Actor
    {
        // Returns null if the action is not attached to an actor.
        get;

        // Sets the actor this action is attached to. This also sets the target actor if it
        // is null. This method is called automatically when an action is added to an actor.
        // This method is also called with null when an action is removed from an actor.
        // When set to null, if the action has a pool then the action is returned to the pool
        // (which calls reset()) and the pool is set to null. If the action does not have a
        // pool, reset() is not called. This method is not typically a good place for an action
        // subclass to query the actor's state because the action may not be executed for some
        // time, eg it may be delayed. The actor's state is best queried in the first call to
        // Act(float). For a TemporalAction, use TemporalAction#begin().
        set
        {
            field = value;

            Target ??= value;

            if ( ( value == null ) && ( Pool != null ) )
            {
                // Clear Pool BEFORE freeing. Free() -> Reset() -> Actor = null would
                // otherwise re-enter this setter, see a non-null Pool and recurse.
                IScenePool pool = Pool;
                Pool = null;

                pool.Free( this );
            }
        }
    }

    /// <summary>
    /// Updates the action based on time.
    /// Typically this is called each frame by <see cref="SceneAction.Actor"/>.
    /// </summary>
    /// <param name="delta">Time in seconds since the last frame.</param>
    /// <returns>
    /// true if the action is done. This method may continue to be called after
    /// the action is done.
    /// </returns>
    public abstract bool Act( float delta );

    /// <summary>
    /// Sets the state of the action so it can be run again.
    /// Default implementation does nothing.
    /// </summary>
    public virtual void Restart()
    {
    }

    /// <summary>
    /// Resets the optional state of this action as if it were newly created,
    /// allowing the action to be pooled and reused. The State required to be set
    /// for every usage of this action, or computed during the action, does not
    /// need to be reset.
    /// <para>
    /// The default implementation should call <see cref="SceneAction.Restart"/>
    /// </para>
    /// <para>
    /// If a subclass has an optional state, it must override this method, call base,
    /// and reset the optional state.
    /// </para>
    /// </summary>
    public virtual void Reset()
    {
        // Pool must be cleared first so that setting Actor to null below cannot
        // trigger another Pool.Free() of this (already freed) action.
        Pool   = null;
        Actor  = null;
        Target = null;

        Restart();
    }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        string name     = GetType().Name;
        int    dotIndex = name.LastIndexOf( '.' );

        if ( dotIndex != -1 )
        {
            // Note: equivalent to name.SubString(startIndex: dotIndex+1)
            name = name[ ( dotIndex + 1 ).. ];
        }

        if ( name.EndsWith( "Action" ) )
        {
            // Note: equivalent to name.Substring( 0, name.Length - 6 );
            name = name[ ..^6 ];
        }

        return name;
    }
}

// ============================================================================
// ============================================================================