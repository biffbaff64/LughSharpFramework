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

namespace LughSharp.Source.Input.Mobile;

/// <summary>
/// <see cref="IInputProcessor"/> implementation that detects gestures
/// (tap, long press, fling, pan, zoom, pinch) and hands them to a
/// <see cref="IGestureListener"/>.
/// </summary>
/// <remarks> Only the first two pointers (indices 0 and 1) are processed. </remarks>
[PublicAPI]
public class GestureDetector : InputAdapter
{
    private readonly Vector2          _initialPointer1 = new();
    private readonly Vector2          _initialPointer2 = new();
    private readonly IGestureListener _listener;
    private readonly Vector2          _pointer1        = new();
    private readonly Vector2          _pointer2        = new();
    private readonly VelocityTracker  _velocityTracker = new();

    private CancellationTokenSource? _longPressTokenSource;

    private bool  _inTapRectangle;
    private int   _lastTapButton;
    private int   _lastTapPointer;
    private long  _lastTapTime;
    private float _lastTapX;
    private float _lastTapY;
    private bool  _longPressFired;
    private float _longPressSeconds;
    private long  _maxFlingDelay;
    private bool  _panning;
    private bool  _pinching;
    private int   _tapCount;
    private long  _tapCountInterval;
    private float _tapRectangleCenterX;
    private float _tapRectangleCenterY;
    private float _tapRectangleHeight;
    private float _tapRectangleWidth;
    private long  _touchDownTime;

    // ========================================================================

    /// <summary>
    /// Creates a new GestureDetector with default values: halfTapSquareSize=20,
    /// tapCountInterval=0.4f, longPressDuration=1.1f, maxFlingDelay=int.MaxValue.
    /// </summary>
    /// <param name="listener"> The listener which receives the detected gestures. </param>
    public GestureDetector( IGestureListener listener )
        : this( 20, 0.4f, 1.1f, int.MaxValue, listener )
    {
    }

    /// <summary>
    /// Creates a new GestureDetector with a square tap area.
    /// </summary>
    /// <param name="halfTapSquareSize">
    /// Half width in pixels of the square around an initial touch event, see
    /// <see cref="IGestureListener.Tap(float, float, int, int)"/>.
    /// </param>
    /// <param name="tapCountInterval">
    /// Maximum time in seconds between two taps for them to be counted as consecutive.
    /// </param>
    /// <param name="longPressDuration">
    /// Time in seconds that the pointer must be held down to trigger
    /// <see cref="IGestureListener.LongPress(float, float)"/>.
    /// </param>
    /// <param name="maxFlingDelay">
    /// No fling is reported if more than this many seconds have passed since touch
    /// down, see <see cref="IGestureListener.Fling(float, float, int)"/>.
    /// </param>
    /// <param name="listener"> The listener which receives the detected gestures. </param>
    public GestureDetector( float halfTapSquareSize,
                            float tapCountInterval,
                            float longPressDuration,
                            float maxFlingDelay,
                            IGestureListener listener )
        : this
            (
             halfTapSquareSize,
             halfTapSquareSize,
             tapCountInterval,
             longPressDuration,
             maxFlingDelay,
             listener
            )
    {
    }

    /// <summary>
    /// Creates a new GestureDetector with a rectangular tap area.
    /// </summary>
    /// <param name="halfTapRectangleWidth">
    /// Half width in pixels of the rectangle around an initial touch event,
    /// see <see cref="IGestureListener.Tap(float, float, int, int)"/>.
    /// </param>
    /// <param name="halfTapRectangleHeight">
    /// Half height in pixels of the rectangle around an initial touch event,
    /// see <see cref="IGestureListener.Tap(float, float, int, int)"/>.
    /// </param>
    /// <param name="tapCountInterval">
    /// Maximum time in seconds between two taps for them to be counted as consecutive.
    /// </param>
    /// <param name="longPressDuration">
    /// Time in seconds that the pointer must be held down to trigger
    /// <see cref="IGestureListener.LongPress(float, float)"/>.
    /// </param>
    /// <param name="maxFlingDelay">
    /// No fling is reported if more than this many seconds have passed since touch
    /// down, see <see cref="IGestureListener.Fling(float, float, int)"/>.
    /// </param>
    /// <param name="listener"> The listener which receives the detected gestures. </param>
    /// <exception cref="ArgumentException"> <paramref name="listener"/> is null. </exception>
    public GestureDetector( float halfTapRectangleWidth,
                            float halfTapRectangleHeight,
                            float tapCountInterval,
                            float longPressDuration,
                            float maxFlingDelay,
                            IGestureListener? listener )
    {
        _tapRectangleWidth    = halfTapRectangleWidth;
        _tapRectangleHeight   = halfTapRectangleHeight;
        _tapCountInterval     = ( long )( tapCountInterval * 1000000000L );
        _longPressSeconds     = longPressDuration;
        _maxFlingDelay        = ( long )( maxFlingDelay * 1000000000L );
        _listener             = listener ?? throw new ArgumentException( "listener cannot be null." );
    }

    /// <summary>
    /// Cancels any pending long press and schedules a new one.
    /// </summary>
    private void StartLongPressTask()
    {
        CancelLongPressTask();

        _longPressTokenSource = new CancellationTokenSource();
        _                     = RunLongPressAsync( _longPressTokenSource.Token );
    }

    /// <summary>
    /// Waits for the long press duration, then calls
    /// <see cref="IGestureListener.LongPress"/> on the application's main loop.
    /// </summary>
    /// <param name="token"> Cancels the pending long press. </param>
    private async Task RunLongPressAsync( CancellationToken token )
    {
        try
        {
            await Task.Delay( TimeSpan.FromSeconds( _longPressSeconds ), token ).ConfigureAwait( false );
        }
        catch ( OperationCanceledException )
        {
            return;
        }

        Engine.App.PostRunnable( () =>
        {
            // The touch may have ended while this was waiting to run.
            if ( !token.IsCancellationRequested && !_longPressFired )
            {
                _longPressFired = _listener.LongPress( _pointer1.X, _pointer1.Y );
            }
        } );
    }

    /// <summary>
    /// Cancels the pending long press, if there is one.
    /// </summary>
    private void CancelLongPressTask()
    {
        _longPressTokenSource?.Cancel();
        _longPressTokenSource?.Dispose();
        _longPressTokenSource = null;
    }

    /// <inheritdoc/>
    public override bool OnTouchDown( int screenX, int screenY, int ptrIndex, int button )
    {
        return OnTouchDown( ( float )screenX, ( float )screenY, ptrIndex, button );
    }

    /// <summary>
    /// Processes a touch down, starting a possible tap, long press or pinch, and then
    /// calls <see cref="IGestureListener.TouchDown"/>.
    /// </summary>
    /// <param name="x"> The X position of the touch. </param>
    /// <param name="y"> The Y position of the touch. </param>
    /// <param name="ptrIndex"> The pointer index. </param>
    /// <param name="button"> The button pressed. </param>
    /// <returns>
    /// The listener's result, or <c>false</c> if <paramref name="ptrIndex"/> is above 1.
    /// </returns>
    public bool OnTouchDown( float x, float y, int ptrIndex, int button )
    {
        if ( ptrIndex > 1 )
        {
            return false;
        }

        if ( ptrIndex == 0 )
        {
            _pointer1.Set( x, y );
            _touchDownTime = Engine.Input.GetCurrentEventTime();
            _velocityTracker.Start( x, y, _touchDownTime );

            if ( Engine.Input.IsTouched( 1 ) )
            {
                // Start pinch.
                _inTapRectangle = false;
                _pinching       = true;
                _initialPointer1.Set( _pointer1 );
                _initialPointer2.Set( _pointer2 );

                CancelLongPressTask();
            }
            else
            {
                // Normal touch down.
                _inTapRectangle      = true;
                _pinching            = false;
                _longPressFired      = false;
                _tapRectangleCenterX = x;
                _tapRectangleCenterY = y;

                StartLongPressTask();
            }
        }
        else
        {
            // Start pinch.
            _pointer2.Set( x, y );
            _inTapRectangle = false;
            _pinching       = true;
            _initialPointer1.Set( _pointer1 );
            _initialPointer2.Set( _pointer2 );

            CancelLongPressTask();
        }

        return _listener.TouchDown( x, y, ptrIndex, button );
    }

    /// <inheritdoc/>
    public override bool OnTouchDragged( int screenX, int screenY, int ptrIndex )
    {
        return OnTouchDragged( ( float )screenX, ( float )screenY, ptrIndex );
    }

    /// <summary>
    /// Processes a drag, reporting pinch and zoom gestures while pinching, or a pan
    /// once the pointer has left the tap rectangle.
    /// </summary>
    /// <param name="x"> The X position of the pointer. </param>
    /// <param name="y"> The Y position of the pointer. </param>
    /// <param name="ptrIndex"> The pointer index. </param>
    /// <returns> <c>true</c> if the listener handled a resulting gesture. </returns>
    public bool OnTouchDragged( float x, float y, int ptrIndex )
    {
        if ( ptrIndex > 1 )
        {
            return false;
        }

        if ( _longPressFired )
        {
            return false;
        }

        if ( ptrIndex == 0 )
        {
            _pointer1.Set( x, y );
        }
        else
        {
            _pointer2.Set( x, y );
        }

        // handle pinch zoom
        if ( _pinching )
        {
            bool result = _listener.Pinch( _initialPointer1, _initialPointer2, _pointer1, _pointer2 );

            return _listener.Zoom
                       (
                        _initialPointer1.Distance( _initialPointer2 ),
                        _pointer1.Distance( _pointer2 )
                       )
                || result;
        }

        // update tracker
        _velocityTracker.Update( x, y, Engine.Input.GetCurrentEventTime() );

        // check if we are still tapping.
        if ( _inTapRectangle && !IsWithinTapRectangle( x, y, _tapRectangleCenterX, _tapRectangleCenterY ) )
        {
            CancelLongPressTask();
            _inTapRectangle = false;
        }

        // if we have left the tap square, we are panning
        if ( !_inTapRectangle )
        {
            _panning = true;

            return _listener.Pan( x, y, _velocityTracker.DeltaX, _velocityTracker.DeltaY );
        }

        return false;
    }

    /// <inheritdoc/>
    public override bool OnTouchUp( int screenX, int screenY, int ptrIndex, int button )
    {
        return OnTouchUp( ( float )screenX, ( float )screenY, ptrIndex, button );
    }

    /// <summary>
    /// Processes a touch up, completing a tap, pinch, pan or fling.
    /// </summary>
    /// <param name="x"> The X position of the release. </param>
    /// <param name="y"> The Y position of the release. </param>
    /// <param name="ptrIndex"> The pointer index. </param>
    /// <param name="button"> The button released. </param>
    /// <returns> <c>true</c> if the listener handled a resulting gesture. </returns>
    public bool OnTouchUp( float x, float y, int ptrIndex, int button )
    {
        if ( ptrIndex > 1 )
        {
            return false;
        }

        // check if we are still tapping.
        if ( _inTapRectangle && !IsWithinTapRectangle( x, y, _tapRectangleCenterX, _tapRectangleCenterY ) )
        {
            _inTapRectangle = false;
        }

        bool wasPanning = _panning;
        _panning = false;

        CancelLongPressTask();

        if ( _longPressFired )
        {
            return false;
        }

        if ( _inTapRectangle )
        {
            // handle taps
            if ( ( _lastTapButton != button )
              || ( _lastTapPointer != ptrIndex )
              || ( ( TimeUtils.NanoTime() - _lastTapTime ) > _tapCountInterval )
              || !IsWithinTapRectangle( x, y, _lastTapX, _lastTapY ) )
            {
                _tapCount = 0;
            }

            _tapCount++;
            _lastTapTime    = TimeUtils.NanoTime();
            _lastTapX       = x;
            _lastTapY       = y;
            _lastTapButton  = button;
            _lastTapPointer = ptrIndex;
            _touchDownTime  = 0;

            return _listener.Tap( x, y, _tapCount, button );
        }

        if ( _pinching )
        {
            // handle pinch end
            _pinching = false;
            _listener.PinchStop();
            _panning = true;

            // we are in pan mode again, reset velocity tracker
            if ( ptrIndex == 0 )
            {
                // first pointer has lifted off, set up panning to use the second pointer...
                _velocityTracker.Start( _pointer2.X, _pointer2.Y, Engine.Input.GetCurrentEventTime() );
            }
            else
            {
                // second pointer has lifted off, set up panning to use the first pointer...
                _velocityTracker.Start( _pointer1.X, _pointer1.Y, Engine.Input.GetCurrentEventTime() );
            }

            return false;
        }

        // handle no longer panning
        var handled = false;

        if ( wasPanning && !_panning )
        {
            handled = _listener.PanStop( x, y, ptrIndex, button );
        }

        // handle fling
        long time = Engine.Input.GetCurrentEventTime();

        if ( ( time - _touchDownTime ) <= _maxFlingDelay )
        {
            _velocityTracker.Update( x, y, time );

            handled = _listener.Fling( _velocityTracker.GetVelocityX(), _velocityTracker.GetVelocityY(), button )
                   || handled;
        }

        _touchDownTime = 0;

        return handled;
    }

    /// <summary>
    /// No further gesture events will be triggered for the
    /// current touch, if any.
    /// </summary>
    public void Cancel()
    {
        CancelLongPressTask();

        _longPressFired = true;
    }

    /// <summary>
    /// Returns whether the user touched the screen long enough
    /// to trigger a long press event.
    /// </summary>
    public bool IsLongPressed()
    {
        return IsLongPressed( _longPressSeconds );
    }

    /// <summary>
    /// Returns whether the current touch has lasted longer than the given duration.
    /// </summary>
    /// <param name="duration"> The duration in seconds. </param>
    public bool IsLongPressed( float duration )
    {
        if ( _touchDownTime == 0 )
        {
            return false;
        }

        return ( TimeUtils.NanoTime() - _touchDownTime ) > ( long )( duration * 1000000000L );
    }

    /// <summary>
    /// Returns whether the detector is currently in a panning state.
    /// </summary>
    public bool IsPanning()
    {
        return _panning;
    }

    /// <summary>
    /// Cancels any pending long press and clears the touch down time, panning and tap rectangle states, and the velocity
    /// tracker's last timestamp.
    /// </summary>
    public void Reset()
    {
        CancelLongPressTask();

        _touchDownTime            = 0;
        _panning                  = false;
        _inTapRectangle           = false;
        _velocityTracker.LastTime = 0;
    }

    /// <summary>
    /// Returns whether a point lies within the tap rectangle around a centre point.
    /// </summary>
    /// <param name="x"> The X position to test. </param>
    /// <param name="y"> The Y position to test. </param>
    /// <param name="centerX"> The X position of the centre. </param>
    /// <param name="centerY"> The Y position of the centre. </param>
    private bool IsWithinTapRectangle( float x, float y, float centerX, float centerY )
    {
        return ( Math.Abs( x - centerX ) < _tapRectangleWidth )
            && ( Math.Abs( y - centerY ) < _tapRectangleHeight );
    }

    /// <summary>
    /// The tap square will no longer be used for the current touch.
    /// </summary>
    public void InvalidateTapSquare()
    {
        _inTapRectangle = false;
    }

    /// <summary>
    /// Sets the size of a square tap area.
    /// </summary>
    /// <param name="halfTapSquareSize"> Half the width of the square. </param>
    public void SetTapSquareSize( float halfTapSquareSize )
    {
        SetTapRectangleSize( halfTapSquareSize, halfTapSquareSize );
    }

    /// <summary>
    /// Sets the size of the tap rectangle.
    /// </summary>
    /// <param name="halfTapRectangleWidth"> Half the width of the rectangle. </param>
    /// <param name="halfTapRectangleHeight"> Half the height of the rectangle. </param>
    public void SetTapRectangleSize( float halfTapRectangleWidth, float halfTapRectangleHeight )
    {
        _tapRectangleWidth  = halfTapRectangleWidth;
        _tapRectangleHeight = halfTapRectangleHeight;
    }

    /// <summary>
    /// Sets the maximum time between consecutive taps.
    /// </summary>
    /// <param name="tapCountInterval"> The interval in seconds. </param>
    public void SetTapCountInterval( float tapCountInterval )
    {
        _tapCountInterval = ( long )( tapCountInterval * 1000000000L );
    }

    /// <summary>
    /// Sets the duration required for a long press.
    /// </summary>
    /// <param name="longPressSeconds"> The duration in seconds. </param>
    public void SetLongPressSeconds( float longPressSeconds )
    {
        _longPressSeconds = longPressSeconds;
    }

    /// <summary>
    /// Sets the maximum time after touch down in which a fling can be reported.
    /// </summary>
    /// <param name="maxFlingDelay">
    /// The delay in <b>nanoseconds</b> (the constructors take seconds).
    /// </param>
    public void SetMaxFlingDelay( long maxFlingDelay )
    {
        _maxFlingDelay = maxFlingDelay;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Register an instance of this class with a <see cref="GestureDetector"/> to receive
    /// gestures such as taps, long presses, flings, panning or pinch zooming. Each method
    /// returning a bool should return <c>true</c> if the event was handled, or <c>false</c>
    /// to let it be handed to the next input processor.
    /// </summary>
    [PublicAPI]
    public interface IGestureListener
    {
        /// <summary>
        /// Called when a pointer touches down.
        /// </summary>
        /// <param name="x"> The X position of the touch. </param>
        /// <param name="y"> The Y position of the touch. </param>
        /// <param name="pointerId"> The pointer index. </param>
        /// <param name="button"> The button pressed. </param>
        bool TouchDown( float x, float y, int pointerId, int button );

        /// <summary>
        /// Called when a tap occurred. A tap happens if a touch went down on the
        /// screen and was lifted again without moving outside of the tap square.
        /// The tap square is a rectangular area around the initial touch position
        /// as specified on construction time of the <see cref="GestureDetector"/>.
        /// </summary>
        /// <param name="x"> The X position of the tap. </param>
        /// <param name="y"> The Y position of the tap. </param>
        /// <param name="count"> The number of consecutive taps. </param>
        /// <param name="button"> The button used to tap. </param>
        bool Tap( float x, float y, int count, int button );

        /// <summary>
        /// Called when a long press is detected. Returning <c>true</c> suppresses
        /// further drag, tap, pan and fling handling for the touch.
        /// </summary>
        /// <param name="x"> The X position of the press. </param>
        /// <param name="y"> The Y position of the press. </param>
        bool LongPress( float x, float y );

        /// <summary>
        /// Called when the user dragged a finger over the screen and lifted it.
        /// Reports the last known velocity of the finger in pixels per second.
        /// </summary>
        /// <param name="velocityX"> Velocity on x in pixels per second. </param>
        /// <param name="velocityY"> Velocity on y in pixels per second. </param>
        /// <param name="button"> The button used to fling. </param>
        bool Fling( float velocityX, float velocityY, int button );

        /// <summary>
        /// Called when the user drags a finger over the screen.
        /// </summary>
        /// <param name="x"> The current X position. </param>
        /// <param name="y"> The current Y position. </param>
        /// <param name="deltaX"> The difference in pixels to the last drag event on x. </param>
        /// <param name="deltaY"> The difference in pixels to the last drag event on y. </param>
        bool Pan( float x, float y, float deltaX, float deltaY );

        /// <summary>
        /// Called when no longer panning.
        /// </summary>
        /// <param name="x"> The final X position. </param>
        /// <param name="y"> The final Y position. </param>
        /// <param name="pointerId"> The pointer index. </param>
        /// <param name="button"> The button released. </param>
        bool PanStop( float x, float y, int pointerId, int button );

        /// <summary>
        /// Called when the user performs a pinch zoom gesture. The original
        /// distance is the distance in pixels when the gesture started.
        /// </summary>
        /// <param name="initialDistance">
        /// Distance between fingers when the gesture started.
        /// </param>
        /// <param name="distance"> Current distance between fingers. </param>
        bool Zoom( float initialDistance, float distance );

        /// <summary>
        /// Called when a user performs a pinch zoom gesture. Reports the initial
        /// positions of the two involved fingers and their current positions.
        /// </summary>
        /// <param name="initialPointer1"> Starting position of the first finger. </param>
        /// <param name="initialPointer2"> Starting position of the second finger. </param>
        /// <param name="pointer1"> Current position of the first finger. </param>
        /// <param name="pointer2"> Current position of the second finger. </param>
        bool Pinch( Vector2 initialPointer1, Vector2 initialPointer2, Vector2 pointer1, Vector2 pointer2 );

        /// <summary>
        /// Called when no longer pinching.
        /// </summary>
        void PinchStop();
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// A do-nothing implementation of <see cref="IGestureListener"/>, in which every
    /// method returning a bool returns <c>false</c>.
    /// </summary>
    [PublicAPI]
    public class GestureAdapter : IGestureListener
    {
        /// <inheritdoc/>
        public virtual bool TouchDown( float x, float y, int pointerId, int button )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool Tap( float x, float y, int count, int button )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool LongPress( float x, float y )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool Fling( float velocityX, float velocityY, int button )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool Pan( float x, float y, float deltaX, float deltaY )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool PanStop( float x, float y, int pointerId, int button )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool Zoom( float initialDistance, float distance )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual bool Pinch( Vector2 initialPointer1,
                           Vector2 initialPointer2,
                           Vector2 pointer1,
                           Vector2 pointer2 )
        {
            return false;
        }

        /// <inheritdoc/>
        public virtual void PinchStop()
        {
        }
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Tracks pointer movement and calculates velocity from the most recent samples.
    /// </summary>
    [PublicAPI]
    public class VelocityTracker
    {
        /// <summary> X movement between the last two positions. </summary>
        public float DeltaX { get; set; }

        /// <summary> Y movement between the last two positions. </summary>
        public float DeltaY { get; set; }

        /// <summary> Timestamp in nanoseconds of the last start or update. </summary>
        public long LastTime { get; set; }

        // ====================================================================

        private readonly long[]  _meanTime;
        private readonly float[] _meanX;
        private readonly float[] _meanY;
        private readonly int     _sampleSize;
        private          float   _lastX;
        private          float   _lastY;
        private          int     _numSamples;

        // ====================================================================

        /// <summary>
        /// Creates a tracker which averages over up to 10 samples.
        /// </summary>
        public VelocityTracker()
        {
            _sampleSize = 10;

            _meanX    = new float[ _sampleSize ];
            _meanY    = new float[ _sampleSize ];
            _meanTime = new long[ _sampleSize ];
        }

        /// <summary>
        /// Clears all samples and begins tracking from the given position.
        /// </summary>
        /// <param name="x"> The starting X position. </param>
        /// <param name="y"> The starting Y position. </param>
        /// <param name="timeStamp"> The starting time in nanoseconds. </param>
        public void Start( float x, float y, long timeStamp )
        {
            _lastX      = x;
            _lastY      = y;
            DeltaX      = 0;
            DeltaY      = 0;
            _numSamples = 0;

            for ( var i = 0; i < _sampleSize; i++ )
            {
                _meanX[ i ]    = 0;
                _meanY[ i ]    = 0;
                _meanTime[ i ] = 0;
            }

            LastTime = timeStamp;
        }

        /// <summary>
        /// Records a new position sample.
        /// </summary>
        /// <param name="x"> The current X position. </param>
        /// <param name="y"> The current Y position. </param>
        /// <param name="currTime"> The current time in nanoseconds. </param>
        public void Update( float x, float y, long currTime )
        {
            DeltaX = x - _lastX;
            DeltaY = y - _lastY;
            _lastX = x;
            _lastY = y;

            long deltaTime = currTime - LastTime;

            LastTime = currTime;

            int index = _numSamples % _sampleSize;

            _meanX[ index ]    = DeltaX;
            _meanY[ index ]    = DeltaY;
            _meanTime[ index ] = deltaTime;
            _numSamples++;
        }

        /// <summary>
        /// Gets the average X velocity, in units per second.
        /// </summary>
        /// <returns> The velocity, or 0 if the average sample time is zero. </returns>
        public float GetVelocityX()
        {
            float meanX    = GetAverage( _meanX, _numSamples );
            float meanTime = GetAverage( _meanTime, _numSamples ) / 1000000000.0f;

            if ( meanTime == 0 )
            {
                return 0;
            }

            return meanX / meanTime;
        }

        /// <summary>
        /// Gets the average Y velocity, in units per second.
        /// </summary>
        /// <returns> The velocity, or 0 if the average sample time is zero. </returns>
        public float GetVelocityY()
        {
            float meanY    = GetAverage( _meanY, _numSamples );
            float meanTime = GetAverage( _meanTime, _numSamples ) / 1000000000.0f;

            if ( meanTime == 0 )
            {
                return 0;
            }

            return meanY / meanTime;
        }

        /// <summary>
        /// Averages the recorded values.
        /// </summary>
        /// <param name="values"> The sample buffer. </param>
        /// <param name="numSamples"> The number of samples recorded. </param>
        /// <returns> The average, or NaN if there are no samples. </returns>
        private float GetAverage( float[] values, int numSamples )
        {
            numSamples = Math.Min( _sampleSize, numSamples );
            float sum = 0;

            for ( var i = 0; i < numSamples; i++ )
            {
                sum += values[ i ];
            }

            return sum / numSamples;
        }

        /// <summary>
        /// Averages the recorded values using integer division.
        /// </summary>
        /// <param name="values"> The sample buffer. </param>
        /// <param name="numSamples"> The number of samples recorded. </param>
        /// <returns> The average, or 0 if there are no samples. </returns>
        private long GetAverage( long[] values, int numSamples )
        {
            numSamples = Math.Min( _sampleSize, numSamples );
            long sum = 0;

            for ( var i = 0; i < numSamples; i++ )
            {
                sum += values[ i ];
            }

            if ( numSamples == 0 )
            {
                return 0;
            }

            return sum / numSamples;
        }

        /// <summary>
        /// Sums the recorded values.
        /// </summary>
        /// <param name="values"> The sample buffer. </param>
        /// <param name="numSamples"> The number of samples recorded. </param>
        /// <returns> The sum, or 0 if there are no samples. </returns>
        private float GetSum( float[] values, int numSamples )
        {
            numSamples = Math.Min( _sampleSize, numSamples );
            float sum = 0;

            for ( var i = 0; i < numSamples; i++ )
            {
                sum += values[ i ];
            }

            if ( numSamples == 0 )
            {
                return 0;
            }

            return sum;
        }
    }
}

// ============================================================================
// ============================================================================