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

namespace LughSharp.Source.Scene2D.Actions;

/// <summary>
/// Executes a number of actions one at a time.
/// </summary>
[PublicAPI]
public class SequenceAction() : ParallelAction
{
    private int _index;

    // ========================================================================
    
    /// <summary>
    /// Creates a new SceneAction sequence from the provided action(s).
    /// </summary>
    /// <param name="actions"> A variable length list of SceneActions. </param>
    public SequenceAction( params SceneAction[] actions ) : this()
    {
        foreach ( SceneAction action in actions )
        {
            AddAction( action );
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
    public override bool Act( float delta )
    {
        if ( _index >= GetActions().Count )
        {
            return true;
        }

        IScenePool? pool = Pool;

        // Ensure this action can't be returned to the pool while executings.
        Pool = null;

        try
        {
            if ( GetActions()[ _index ].Act( delta ) )
            {
                if ( Actor == null )
                {
                    return true; // This action was removed.
                }

                _index++;

                if ( _index >= GetActions().Count )
                {
                    return true;
                }
            }

            return false;
        }
        finally
        {
            Pool = pool;
        }
    }

    /// <summary>
    /// Sets the state of the action so it can be run again.
    /// Default implementation does nothing.
    /// </summary>
    public override void Restart()
    {
        base.Restart();
        _index = 0;
    }
}

// ============================================================================
// ============================================================================

