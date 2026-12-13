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
using LughSharp.Source.Scene2D.UI;

namespace LughSharp.Source.Scene2D.Utils;

/// <summary>
/// Manages drag and drop operations through registered drag sources and drop targets.
/// </summary>
[PublicAPI]
public class DragAndDrop
{
    /// <summary>
    /// Time in milliseconds that a drag must take before a drop will be
    /// considered valid. This ignores an accidental drag and drop that
    /// was meant to be a click. Default is 250ms.
    /// </summary>
    public int DragTime { get; set; } = 250;

    public DragSource? Source          { get; set; }
    public DragTarget? Target          { get; set; }
    public Actor?      DragActor       { get; set; }
    public Payload?    DragPayload     { get; set; }
    public bool        KeepWithinStage { get; set; } = true;
    public int         Button          { get; set; }

    /// <summary>
    /// When true (default), the touch focus (<see cref="Stage.CancelTouchFocus()"/>) is
    /// cancelled if <see cref="DragAndDrop.DragSource.DragStart(InputEvent, float, float, int)"/>
    /// returns non-null. This ensures the DragAndDrop is the only touch focus listener, eg when
    /// the source is inside a <see cref="ScrollPane"/> with flick scroll enabled.
    /// </summary>
    public bool CancelTouchFocus { get; set; } = true;

    // ========================================================================

    protected int ActivePointer { get; set; } = -1;

    // ========================================================================

    private readonly Dictionary< DragSource, DragListener > _sourceListeners = new();
    private readonly List< DragTarget >                     _targets         = [ ];

    private static readonly Vector2 _tmpVector = new();

    private float         _dragActorX;
    private float         _dragActorY;
    private DragListener? _dragListener;
    private long          _dragValidTime;
    private bool          _isValidTarget;
    private bool          _removeDragActor;
    private float         _tapSquareSize = 8;
    private float         _touchOffsetX;
    private float         _touchOffsetY;

    // ========================================================================

    /// <summary>
    /// Adds the specified source to the drag-and-drop system.
    /// </summary>
    /// <param name="source">The drag source to add to the system.</param>
    public void AddSource( DragSource source )
    {
        _dragListener = new DragListenerImpl( this, source );

        _dragListener.TapSquareSize = _tapSquareSize;
        _dragListener.Button        = Button;

        source.Actor.AddCaptureListener( _dragListener );

        _sourceListeners[ source ] = _dragListener;
    }

    /// <summary>
    /// Removes the specified source from the list of sources.
    /// </summary>
    /// <param name="source"> The source to remove from the list of sources. </param>
    public void RemoveSource( DragSource source )
    {
        _sourceListeners.Remove( source, out DragListener? dragListener );

        source.Actor.RemoveCaptureListener( dragListener! );
    }

    /// <summary>
    /// Adds a target to the list of targets.
    /// </summary>
    /// <param name="target"> The target to add to the list of targets. </param>
    public void AddTarget( DragTarget target )
    {
        _targets.Add( target );
    }

    /// <summary>
    /// Removes the specified target from the list of targets.
    /// </summary>
    /// <param name="target"></param>
    public void RemoveTarget( DragTarget target )
    {
        _targets.Remove( target );
    }

    /// <summary>
    /// Removes all targets and sources.
    /// </summary>
    public void Clear()
    {
        _targets.Clear();

        foreach ( KeyValuePair< DragSource, DragListener > entry in _sourceListeners )
        {
            entry.Key.Actor.RemoveCaptureListener( entry.Value );
        }

        _sourceListeners.Clear();
    }

    /// <summary>
    /// Cancels the touch focus for everything except the specified source.
    /// </summary>
    public void CancelTouchFocusExcept( DragSource except )
    {
        DragListener listener;

        if ( ( listener = _sourceListeners[ except ] ) == null )
        {
            return;
        }

        Stage? stage = except.Actor.GetStage();

        stage?.CancelTouchFocusExcept( listener, except.Actor );
    }

    /// <summary>
    /// Sets the distance a touch must travel before being considered a drag.
    /// </summary>
    public void SetTapSquareSize( float halfTapSquareSize )
    {
        _tapSquareSize = halfTapSquareSize;
    }

    /// <summary>
    /// Sets the position of the drag actor relative to its current location.
    /// </summary>
    /// <param name="dragActorX">The horizontal offset to set for the drag actor.</param>
    /// <param name="dragActorY">The vertical offset to set for the drag actor.</param>
    public void SetDragActorPosition( float dragActorX, float dragActorY )
    {
        _dragActorX = dragActorX;
        _dragActorY = dragActorY;
    }

    /// <summary>
    /// Sets an offset in stage coordinates from the touch position which
    /// is used to determine the drop location. Default is 0,0.
    /// </summary>
    /// <param name="touchOffsetX">The horizontal offset to set for touch position.</param>
    /// <param name="touchOffsetY">The vertical offset to set for touch position.</param>
    public void SetTouchOffset( float touchOffsetX, float touchOffsetY )
    {
        _touchOffsetX = touchOffsetX;
        _touchOffsetY = touchOffsetY;
    }

    /// <summary>
    /// Returns <c>true</c> if the <see cref="DragPayload"/> object for this
    /// DragAndDrop instance is not null and, therefore, being dragged.
    /// </summary>
    public bool IsDragging()
    {
        return DragPayload != null;
    }

    /// <summary>
    /// Returns true if a drag is in progress and the <see cref="DragTime"/>
    /// has elapsed since the drag started.
    /// </summary>
    public bool IsDragValid()
    {
        return ( DragPayload != null ) && ( TimeUtils.Millis() >= _dragValidTime );
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Class which extends the <see cref="DragListener"/> for drag and drop operations.
    /// </summary>
    [PublicAPI]
    public class DragListenerImpl : DragListener
    {
        private readonly DragAndDrop _parent;
        private readonly DragSource  _source;

        // ====================================================================

        /// <summary>
        /// Creates a new DragListenerImpl instance, setting the DragAndDrop object parent,
        /// and the <see cref="DragSource"/> source.
        /// </summary>
        public DragListenerImpl( DragAndDrop parent, DragSource source )
        {
            _parent = parent;
            _source = source;
        }

        /// <inheritdoc/>
        public override void DragStart( InputEvent ev, float x, float y, int pointer )
        {
            if ( _parent.ActivePointer != -1 )
            {
                ev.Stop();

                return;
            }

            _parent.ActivePointer  = pointer;
            _parent._dragValidTime = TimeUtils.Millis() + _parent.DragTime;
            _parent.Source         = _source;
            _parent.DragPayload    = _source.DragStart( ev, TouchDownX, TouchDownY, pointer )!;

            ev.Stop();

            if ( _parent is { CancelTouchFocus: true, DragPayload: not null } )
            {
                Stage? stage = _source.Actor.GetStage();

                stage?.CancelTouchFocusExcept( this, _source.Actor );
            }
        }

        /// <inheritdoc/>
        public override void Drag( InputEvent ev, float x, float y, int pointer )
        {
            if ( ( _parent.DragPayload == null ) || ( pointer != _parent.ActivePointer ) )
            {
                return;
            }

            _source.Drag( ev, x, y, pointer );

            Stage? stage = ev.Stage;

            // Move the drag actor away, so it cannot be hit.
            Actor? oldDragActor  = _parent.DragActor;
            float  oldDragActorX = 0;
            float  oldDragActorY = 0;

            if ( oldDragActor != null )
            {
                oldDragActorX = oldDragActor.GetX();
                oldDragActorY = oldDragActor.GetY();
                oldDragActor.SetPosition( int.MaxValue, int.MaxValue );
            }

            float stageX = ev.StageX + _parent._touchOffsetX;
            float stageY = ev.StageY + _parent._touchOffsetY;

            Actor? hit = ev.Stage?.Hit( stageX, stageY, true )
                      ?? ev.Stage?.Hit( stageX, stageY, false );

            oldDragActor?.SetPosition( oldDragActorX, oldDragActorY );

            // Find target.
            DragTarget? newTarget = null;

            _parent._isValidTarget = false;

            if ( hit != null )
            {
                for ( int i = 0, n = _parent._targets.Count; i < n; i++ )
                {
                    DragTarget target = _parent._targets[ i ];

                    if ( !target.Actor.IsAscendantOf( hit ) )
                    {
                        continue;
                    }

                    newTarget = target;
                    target.Actor.StageToLocalCoordinates( _tmpVector.Set( stageX, stageY ) );

                    break;
                }
            }

            // If over a new target, notify the former target that it's being left behind.
            if ( newTarget != _parent.Target )
            {
                _parent.Target?.Reset( _source, _parent.DragPayload );

                _parent.Target = newTarget;
            }

            // Notify new target of drag.
            if ( newTarget != null )
            {
                _parent._isValidTarget = newTarget.Drag( _source,
                                                         _parent.DragPayload,
                                                         _tmpVector.X,
                                                         _tmpVector.Y,
                                                         pointer );
            }

            // Determine the drag actor, remove the old one if it
            // was added by DragAndDrop, and add the new one.
            Actor? actor = null;

            if ( _parent.Target != null )
            {
                actor = _parent._isValidTarget
                            ? _parent.DragPayload.ValidDragActor
                            : _parent.DragPayload.InvalidDragActor;
            }

            actor ??= _parent.DragPayload.DragActor;

            if ( actor != oldDragActor )
            {
                if ( ( oldDragActor != null ) && _parent._removeDragActor )
                {
                    oldDragActor.RemoveFromParent();
                }

                _parent.DragActor        = actor;
                _parent._removeDragActor = actor?.GetStage() == null; // Only remove later if not already in the stage now.

                if ( _parent._removeDragActor )
                {
                    stage?.AddActor( actor ?? throw new NullReferenceException() );
                }
            }

            if ( actor == null )
            {
                return;
            }

            // Position the drag actor.
            float actorX = ev.StageX - actor.GetWidth() + _parent._dragActorX;
            float actorY = ev.StageY + _parent._dragActorY;

            if ( _parent.KeepWithinStage )
            {
                actorX = Math.Max( actorX, 0 );
                actorY = Math.Max( actorY, 0 );

                if ( stage != null )
                {
                    actorX = Math.Min( actorX, stage.Width - actor.GetWidth() );
                    actorY = Math.Min( actorY, stage.Height - actor.GetHeight() );
                }
            }

            actor.SetPosition( actorX, actorY );
        }

        /// <inheritdoc/>
        public override void DragStop( InputEvent ev, float x, float y, int pointer )
        {
            if ( pointer != _parent.ActivePointer )
            {
                return;
            }

            _parent.ActivePointer = -1;

            if ( _parent.DragPayload == null )
            {
                return;
            }

            if ( TimeUtils.Millis() < _parent._dragValidTime )
            {
                _parent._isValidTarget = false;
            }

            if ( _parent is { DragActor: not null, _removeDragActor: true } )
            {
                _parent.DragActor.RemoveFromParent();
            }

            if ( _parent._isValidTarget )
            {
                float stageX = ev.StageX + _parent._touchOffsetX;
                float stageY = ev.StageY + _parent._touchOffsetY;

                _parent.Target?.Actor.StageToLocalCoordinates( _tmpVector.Set( stageX, stageY ) );
                _parent.Target?.Drop( _parent.Source, _parent.DragPayload, _tmpVector.X, _tmpVector.Y, pointer );
            }

            _parent.Source?.DragStop( ev,
                                      x,
                                      y,
                                      pointer,
                                      _parent.DragPayload,
                                      _parent._isValidTarget ? _parent.Target : null );

            _parent.Target?.Reset( _parent.Source, _parent.DragPayload );

            _parent.Source         = null;
            _parent.DragPayload    = null;
            _parent.Target         = null;
            _parent._isValidTarget = false;
            _parent.DragActor      = null;
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// A source where a payload can be dragged from.
    /// </summary>
    [PublicAPI]
    public class DragSource
    {
        public Actor Actor { get; set; }

        // ====================================================================
        
        /// <summary>
        /// Creates a new DragSource instance using the supplied Actor.
        /// </summary>
        public DragSource( Actor actor )
        {
            Guard.Against.Null( actor );

            Actor = actor;
        }

        /// <summary>
        /// Called when a drag is started on the source. The coordinates
        /// are in the source's local coordinate system.
        /// </summary>
        /// <returns> If null the drag will not affect any targets. </returns>
        public virtual Payload? DragStart( InputEvent ev, float x, float y, int pointer )
        {
            return null;
        }

        /// <summary>
        /// Called repeatedly during a drag which started on this source.
        /// </summary>
        public virtual void Drag( InputEvent ev, float x, float y, int pointer )
        {
        }

        /// <summary>
        /// Called when a drag for the source is stopped. The coordinates are
        /// in the source's local coordinate system.
        /// </summary>
        /// <param name="ev"> The input event that triggered the drag stop. </param>
        /// <param name="x"> The horizontal position of the drag stop event. </param>
        /// <param name="y"> The vertical position of the drag stop event. </param>
        /// <param name="pointer"> The pointer index associated with the drag stop event. </param>
        /// <param name="payload"> null if dragStart returned null. </param>
        /// <param name="target"> null if not dropped on a valid target. </param>
        public virtual void DragStop( InputEvent ev,
                                      float x,
                                      float y,
                                      int pointer,
                                      Payload? payload,
                                      DragTarget? target )
        {
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// A target where a payload can be dropped to.
    /// </summary>
    [PublicAPI]
    public abstract class DragTarget
    {
        public Actor Actor { get; set; }

        // ====================================================================
        
        /// <summary>
        /// Constructor, creates a new Drag Target.
        /// </summary>
        /// <param name="actor"> The actor associated with this drag target. </param>
        /// <exception cref="ArgumentException"></exception>
        protected DragTarget( Actor actor )
        {
            Guard.Against.Null( actor );

            Actor = actor;
            Stage? stage = actor.GetStage();

            if ( ( stage != null ) && ( actor == stage.RootGroup ) )
            {
                throw new ArgumentException( "The stage root cannot be a drag and drop target." );
            }
        }

        /// <summary>
        /// Called when the payload is dragged over the target. The coordinates
        /// are in the target's local coordinate system.
        /// </summary>
        /// <returns> true if this is a valid target for the payload. </returns>
        public virtual bool Drag( DragSource source, Payload payload, float x, float y, int pointer )
        {
            return false;
        }

        /// <summary>
        /// Called when the payload is no longer over the target, whether because the touch
        /// was moved or a drop occurred.
        /// <para>
        /// This is called even if <see cref="Drag(DragSource, Payload, float, float, int)"/>
        /// returned false.
        /// </para>
        /// </summary>
        public virtual void Reset( DragSource? source, Payload payload )
        {
        }

        /// <summary>
        /// Called when the payload is dropped on the target. The coordinates are in the
        /// target's local coordinate system.
        /// <para>
        /// This is not called if <see cref="Drag(DragSource, Payload, float, float, int)"/>
        /// returned false.
        /// </para>
        /// </summary>
        public virtual void Drop( DragSource? source, Payload payload, float x, float y, int pointer )
        {
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// The payload of a drag and drop operation. Actors can be optionally provided to
    /// follow the cursor and change when over a target. Such actors will be added the
    /// stage automatically during the drag operation as necessary and they will only be
    /// removed from the stage if they were added automatically.
    /// <para>
    /// A source actor can be used a payload drag actor.
    /// </para>
    /// </summary>
    [PublicAPI]
    public class Payload
    {
        public Actor?  DragActor        { get; set; }
        public Actor?  ValidDragActor   { get; set; }
        public Actor?  InvalidDragActor { get; set; }
        public object? Object           { get; set; }
    }
}

// ============================================================================
// ============================================================================


