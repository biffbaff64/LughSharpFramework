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

using LughSharp.Source.Input.Mobile;

namespace LughSharp.Source.Scene2D.Listeners;

/// <summary>
/// Detects tap, long press, fling, pan, zoom, and pinch gestures on an actor.
/// If there is only a need to detect tap, use <see cref="ClickListener"/>.
/// </summary>
/// <remarks>
/// Generally used with mobile applications. Derive from this class and override
/// the <c>On...</c> methods for the gestures of interest.
/// </remarks>
[PublicAPI]
public class ActorGestureListener : IEventListener
{
    /// <summary>
    /// Gets or sets the detector which processes touch input into gestures.
    /// </summary>
    public ActorGestureDetector GestureDetector { get; set; }

    /// <summary>
    /// Gets or sets the target actor of the most recent touch down event, or
    /// <c>null</c> if none has been recorded.
    /// </summary>
    public Actor? TouchDownTarget { get; set; }

    // ========================================================================

    private const float DefaultHalfTapSquareSize = 20;
    private const float DefaultTapCountInterval  = 0.4f;
    private const float DefaultLongPressDuration = 1.1f;
    private const float DefaultMaxFlingDelay     = int.MaxValue;

    private static readonly Vector2 _tmpCoords  = new();
    private static readonly Vector2 _tmpCoords2 = new();

    private Actor?      _actor;
    private InputEvent? _inputEvent;

    // ========================================================================

    /// <summary>
    /// Constructs a new GestureListener for Actors.
    /// </summary>
    /// <param name="halfTapSquareSize">
    /// Half the width of the square around the initial touch position, within which
    /// the pointer can move and still be treated as a tap or long press.
    /// </param>
    /// <param name="tapCountInterval">
    /// Maximum time in seconds between two touch down/up sequences for them to be
    /// counted as consecutive taps.
    /// </param>
    /// <param name="longPressDuration">
    /// Time in seconds that the pointer must be held down to trigger a long press.
    /// </param>
    /// <param name="maxFlingDelay">
    /// No fling is reported if the time in seconds the pointer was dragged is larger
    /// than this.
    /// </param>
    public ActorGestureListener( float halfTapSquareSize = DefaultHalfTapSquareSize,
                                 float tapCountInterval = DefaultTapCountInterval,
                                 float longPressDuration = DefaultLongPressDuration,
                                 float maxFlingDelay = DefaultMaxFlingDelay )
    {
        GestureDetector = new ActorGestureDetector( halfTapSquareSize,
                                                    tapCountInterval,
                                                    longPressDuration,
                                                    maxFlingDelay,
                                                    this );
    }

    /// <summary>
    /// Passes touch events to the <see cref="GestureDetector"/> and calls
    /// <see cref="OnTouchDown"/> or <see cref="OnTouchUp"/> where appropriate.
    /// </summary>
    /// <param name="e"> The <see cref="Event"/> to handle. </param>
    /// <returns>
    /// <c>true</c> for touch down, touch dragged, and uncancelled touch up events;
    /// otherwise <c>false</c>. A cancelled touch up resets the detector.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The event is an <see cref="InputEvent"/> with an unrecognised type.
    /// </exception>
    public virtual bool Handle( Event e )
    {
        if ( e is not InputEvent ev )
        {
            return false;
        }

        switch ( ev.Type )
        {
            case InputEvent.EventType.TouchDown:
            {
                _actor          = ev.ListenerActor;
                TouchDownTarget = ev.TargetActor;

                GestureDetector.OnTouchDown( ev.StageX, ev.StageY, ev.Pointer, ev.Button );
                _actor?.StageToLocalCoordinates( _tmpCoords.Set( ev.StageX, ev.StageY ) );

                OnTouchDown( ev, _tmpCoords.X, _tmpCoords.Y, ev.Pointer, ev.Button );

                if ( ev.TouchFocus )
                {
                    ev.Stage?.AddTouchFocus( this,
                                             ev.ListenerActor,
                                             ev.TargetActor,
                                             ev.Pointer,
                                             ev.Button );
                }

                return true;
            }

            case InputEvent.EventType.TouchUp:
            {
                if ( ev.TouchFocusCancel )
                {
                    GestureDetector.Reset();

                    return false;
                }

                _inputEvent = ev;
                _actor      = ev.ListenerActor;

                GestureDetector.OnTouchUp( ev.StageX, ev.StageY, ev.Pointer, ev.Button );
                _actor?.StageToLocalCoordinates( _tmpCoords.Set( ev.StageX, ev.StageY ) );
                OnTouchUp( ev, _tmpCoords.X, _tmpCoords.Y, ev.Pointer, ev.Button );

                return true;
            }

            case InputEvent.EventType.TouchDragged:
            {
                _inputEvent = ev;
                _actor      = ev.ListenerActor;
                GestureDetector.OnTouchDragged( ev.StageX, ev.StageY, ev.Pointer );

                return true;
            }

            case InputEvent.EventType.MouseMoved:
            case InputEvent.EventType.Enter:
            case InputEvent.EventType.Exit:
            case InputEvent.EventType.Scrolled:
            case InputEvent.EventType.KeyDown:
            case InputEvent.EventType.KeyUp:
            case InputEvent.EventType.KeyTyped:
            case null:
                break;

            default:
                throw new ArgumentOutOfRangeException();
        }

        return false;
    }

    /// <summary>
    /// Called when a touch down event is received.
    /// </summary>
    /// <param name="ev"> The touch down event. </param>
    /// <param name="x"> The X position of the touch, in the actor's local coordinates. </param>
    /// <param name="y"> The Y position of the touch, in the actor's local coordinates. </param>
    /// <param name="pointerId"> The index of the pointer which touched down. </param>
    /// <param name="button"> The button which was pressed. </param>
    public virtual void OnTouchDown( InputEvent ev, float x, float y, int pointerId, int button )
    {
    }

    /// <summary>
    /// Called when a touch up event is received, unless touch focus was cancelled.
    /// </summary>
    /// <param name="ev"> The touch up event. </param>
    /// <param name="x"> The X position of the release, in the actor's local coordinates. </param>
    /// <param name="y"> The Y position of the release, in the actor's local coordinates. </param>
    /// <param name="pointerId"> The index of the pointer which was lifted. </param>
    /// <param name="button"> The button which was released. </param>
    public virtual void OnTouchUp( InputEvent ev, float x, float y, int pointerId, int button )
    {
    }

    /// <summary>
    /// Called when a tap is detected.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="x"> The X position of the tap, in the actor's local coordinates. </param>
    /// <param name="y"> The Y position of the tap, in the actor's local coordinates. </param>
    /// <param name="count"> The number of consecutive taps. </param>
    /// <param name="button"> The button used to tap. </param>
    public virtual void OnTap( InputEvent ev, float x, float y, int count, int button )
    {
    }

    /// <summary>
    /// Called when a long press is detected. No <see cref="InputEvent"/> is provided
    /// because a long press is triggered by time passing, not by an input event.
    /// </summary>
    /// <param name="actor"> The listener actor. </param>
    /// <param name="x"> The X position of the press, in the actor's local coordinates. </param>
    /// <param name="y"> The Y position of the press, in the actor's local coordinates. </param>
    /// <returns>
    /// <c>true</c> to prevent further gestures from being triggered by this touch;
    /// otherwise <c>false</c>. The default implementation returns <c>false</c>.
    /// </returns>
    public virtual bool OnLongPress( Actor actor, float x, float y )
    {
        return false;
    }

    /// <summary>
    /// Called when a fling is detected.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="velocityX"> The X velocity, converted to the actor's local axes. </param>
    /// <param name="velocityY"> The Y velocity, converted to the actor's local axes. </param>
    /// <param name="button"> The button used to fling. </param>
    public virtual void OnFling( InputEvent ev, float velocityX, float velocityY, int button )
    {
    }

    /// <summary>
    /// Called while the pointer is being panned.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="x"> The current X position, in the actor's local coordinates. </param>
    /// <param name="y"> The current Y position, in the actor's local coordinates. </param>
    /// <param name="deltaX"> The X movement since the last pan, in the actor's local axes. </param>
    /// <param name="deltaY"> The Y movement since the last pan, in the actor's local axes. </param>
    public virtual void OnPan( InputEvent ev, float x, float y, float deltaX, float deltaY )
    {
    }

    /// <summary>
    /// Called when a pan ends.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="x"> The final X position, in the actor's local coordinates. </param>
    /// <param name="y"> The final Y position, in the actor's local coordinates. </param>
    /// <param name="pointerId"> The index of the pointer which was panning. </param>
    /// <param name="button"> The button used to pan. </param>
    public virtual void OnPanStop( InputEvent ev, float x, float y, int pointerId, int button )
    {
    }

    /// <summary>
    /// Called when a zoom gesture is performed with two pointers.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="initialDistance">
    /// The distance between the pointers when the gesture started, in stage units.
    /// </param>
    /// <param name="distance"> The current distance between the pointers, in stage units. </param>
    public virtual void OnZoom( InputEvent ev, float initialDistance, float distance )
    {
    }

    /// <summary>
    /// Called when a pinch gesture is performed with two pointers.
    /// </summary>
    /// <param name="ev"> The input event associated with the gesture. </param>
    /// <param name="initialPointer1"> Starting position of the first pointer, in local coordinates. </param>
    /// <param name="initialPointer2"> Starting position of the second pointer, in local coordinates. </param>
    /// <param name="pointer1"> Current position of the first pointer, in local coordinates. </param>
    /// <param name="pointer2"> Current position of the second pointer, in local coordinates. </param>
    /// <remarks>
    /// The vectors are reused between calls; copy them if the values need to be kept.
    /// </remarks>
    public virtual void OnPinch( InputEvent ev,
                                 Vector2 initialPointer1,
                                 Vector2 initialPointer2,
                                 Vector2 pointer1,
                                 Vector2 pointer2 )
    {
    }

    // ========================================================================

    /// <summary>
    /// Forwards gestures from the base detector to the listener's
    /// <see cref="ActorGestureDetector"/>, which converts them to local coordinates.
    /// </summary>
    /// <param name="parent"> The listener which owns the detector. </param>
    private sealed class GestureForwarder( ActorGestureListener parent ) : GestureDetector.GestureAdapter
    {
        /// <inheritdoc/>
        public override bool Tap( float x, float y, int count, int button )
        {
            return parent.GestureDetector.OnTap( x, y, count, button );
        }

        /// <inheritdoc/>
        public override bool LongPress( float x, float y )
        {
            return parent.GestureDetector.OnLongPress( x, y );
        }

        /// <inheritdoc/>
        public override bool Fling( float velocityX, float velocityY, int button )
        {
            return parent.GestureDetector.OnFling( velocityX, velocityY, button );
        }

        /// <inheritdoc/>
        public override bool Pan( float x, float y, float deltaX, float deltaY )
        {
            return parent.GestureDetector.OnPan( x, y, deltaX, deltaY );
        }

        /// <inheritdoc/>
        public override bool PanStop( float x, float y, int pointerId, int button )
        {
            return parent.GestureDetector.PanStop( x, y, pointerId, button );
        }

        /// <inheritdoc/>
        public override bool Zoom( float initialDistance, float distance )
        {
            return parent.GestureDetector.OnZoom( initialDistance, distance );
        }

        /// <inheritdoc/>
        public override bool Pinch( Vector2 initialPointer1,
                                    Vector2 initialPointer2,
                                    Vector2 pointer1,
                                    Vector2 pointer2 )
        {
            return parent.GestureDetector.OnPinch( initialPointer1, initialPointer2, pointer1, pointer2 );
        }
    }

    // ========================================================================

    /// <summary>
    /// A <see cref="GestureDetector"/> which converts stage coordinates to the local
    /// coordinates of an actor and forwards gestures to an <see cref="ActorGestureListener"/>.
    /// </summary>
    /// <param name="halfTapSquareSize"> Half the width of the tap square. </param>
    /// <param name="tapCountInterval"> Maximum seconds between consecutive taps. </param>
    /// <param name="longPressDuration"> Seconds required to trigger a long press. </param>
    /// <param name="maxFlingDelay"> Maximum drag time in seconds for a fling. </param>
    /// <param name="parent"> The listener which receives the gestures. </param>
    [PublicAPI]
    public class ActorGestureDetector(
        float halfTapSquareSize,
        float tapCountInterval,
        float longPressDuration,
        float maxFlingDelay,
        ActorGestureListener parent )
        : GestureDetector( halfTapSquareSize,
                           tapCountInterval,
                           longPressDuration,
                           maxFlingDelay,
                           new GestureForwarder( parent ) )
    {
        private readonly Vector2 _initialPointer1 = new();
        private readonly Vector2 _initialPointer2 = new();
        private readonly Vector2 _pointer1        = new();
        private readonly Vector2 _pointer2        = new();

        /// <summary>
        /// Forwards a tap to <see cref="ActorGestureListener.OnTap"/>.
        /// </summary>
        /// <param name="stageX"> The X position in stage coordinates. </param>
        /// <param name="stageY"> The Y position in stage coordinates. </param>
        /// <param name="count"> The number of consecutive taps. </param>
        /// <param name="button"> The button used to tap. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool OnTap( float stageX, float stageY, int count, int button )
        {
            parent._actor?.StageToLocalCoordinates( _tmpCoords.Set( stageX, stageY ) );

            parent.OnTap( parent._inputEvent!, _tmpCoords.X, _tmpCoords.Y, count, button );

            return true;
        }

        /// <summary>
        /// Forwards a long press to <see cref="ActorGestureListener.OnLongPress"/>.
        /// </summary>
        /// <param name="stageX"> The X position in stage coordinates. </param>
        /// <param name="stageY"> The Y position in stage coordinates. </param>
        /// <returns> The value returned by the listener. </returns>
        public bool OnLongPress( float stageX, float stageY )
        {
            parent._actor?.StageToLocalCoordinates( _tmpCoords.Set( stageX, stageY ) );

            return parent.OnLongPress( parent._actor!, _tmpCoords.X, _tmpCoords.Y );
        }

        /// <summary>
        /// Forwards a fling to <see cref="ActorGestureListener.OnFling"/>.
        /// </summary>
        /// <param name="velocityX"> The X velocity in stage axes. </param>
        /// <param name="velocityY"> The Y velocity in stage axes. </param>
        /// <param name="button"> The button used to fling. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool OnFling( float velocityX, float velocityY, int button )
        {
            StageToLocalAmount( _tmpCoords.Set( velocityX, velocityY ) );
            parent.OnFling( parent._inputEvent!, _tmpCoords.X, _tmpCoords.Y, button );

            return true;
        }

        /// <summary>
        /// Forwards a pan to <see cref="ActorGestureListener.OnPan"/>.
        /// </summary>
        /// <param name="stageX"> The X position in stage coordinates. </param>
        /// <param name="stageY"> The Y position in stage coordinates. </param>
        /// <param name="deltaX"> The X movement in stage axes. </param>
        /// <param name="deltaY"> The Y movement in stage axes. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool OnPan( float stageX, float stageY, float deltaX, float deltaY )
        {
            StageToLocalAmount( _tmpCoords.Set( deltaX, deltaY ) );

            deltaX = _tmpCoords.X;
            deltaY = _tmpCoords.Y;

            parent._actor!.StageToLocalCoordinates( _tmpCoords.Set( stageX, stageY ) );
            parent.OnPan( parent._inputEvent!, _tmpCoords.X, _tmpCoords.Y, deltaX, deltaY );

            return true;
        }

        /// <summary>
        /// Forwards the end of a pan to <see cref="ActorGestureListener.OnPanStop"/>.
        /// </summary>
        /// <param name="stageX"> The X position in stage coordinates. </param>
        /// <param name="stageY"> The Y position in stage coordinates. </param>
        /// <param name="pointerId"> The index of the pointer which was panning. </param>
        /// <param name="button"> The button used to pan. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool PanStop( float stageX, float stageY, int pointerId, int button )
        {
            parent._actor!.StageToLocalCoordinates( _tmpCoords.Set( stageX, stageY ) );
            parent.OnPanStop( parent._inputEvent!, _tmpCoords.X, _tmpCoords.Y, pointerId, button );

            return true;
        }

        /// <summary>
        /// Forwards a zoom to <see cref="ActorGestureListener.OnZoom"/>.
        /// </summary>
        /// <param name="initialDistance"> The distance between the pointers at the start. </param>
        /// <param name="distance"> The current distance between the pointers. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool OnZoom( float initialDistance, float distance )
        {
            parent.OnZoom( parent._inputEvent!, initialDistance, distance );

            return true;
        }

        /// <summary>
        /// Converts the pointer positions to local coordinates and forwards them to
        /// <see cref="ActorGestureListener.OnPinch"/>.
        /// </summary>
        /// <param name="stageInitialPointer1"> Starting position of the first pointer. </param>
        /// <param name="stageInitialPointer2"> Starting position of the second pointer. </param>
        /// <param name="stagePointer1"> Current position of the first pointer. </param>
        /// <param name="stagePointer2"> Current position of the second pointer. </param>
        /// <returns> Always <c>true</c>. </returns>
        public bool OnPinch( Vector2 stageInitialPointer1,
                             Vector2 stageInitialPointer2,
                             Vector2 stagePointer1,
                             Vector2 stagePointer2 )
        {
            parent._actor!.StageToLocalCoordinates( _initialPointer1.Set( stageInitialPointer1 ) );
            parent._actor!.StageToLocalCoordinates( _initialPointer2.Set( stageInitialPointer2 ) );
            parent._actor!.StageToLocalCoordinates( _pointer1.Set( stagePointer1 ) );
            parent._actor!.StageToLocalCoordinates( _pointer2.Set( stagePointer2 ) );

            parent.OnPinch( parent._inputEvent!, _initialPointer1, _initialPointer2, _pointer1, _pointer2 );

            return true;
        }

        /// <summary>
        /// Converts a relative amount, such as a delta or velocity, from stage axes to
        /// the actor's local axes. The vector is modified in place.
        /// </summary>
        /// <param name="amount"> The amount to convert. </param>
        private void StageToLocalAmount( Vector2 amount )
        {
            parent._actor!.StageToLocalCoordinates( amount );
            amount.Sub( parent._actor.StageToLocalCoordinates( _tmpCoords2.Set( 0, 0 ) ) );
        }
    }
}

// ============================================================================
// ============================================================================