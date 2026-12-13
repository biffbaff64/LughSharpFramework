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

using System.Collections;

namespace LughSharp.Source.Graphics.G2D;

// ============================================================================
// ============================================================================

[PublicAPI]
public class Animation< T > : IEnumerable< T >
{
    /// <summary>
    /// The animation play mode.
    /// </summary>
    public AnimationMode PlayMode { get; set; } = AnimationMode.Normal;

    /// <summary>
    /// the duration of the entire animation, (number of frames x frame duration),
    /// in seconds.
    /// </summary>
    public float AnimationDuration { get; private set; } = 0.0f;

    /// <summary>
    /// The duration of a frame in seconds.
    /// </summary>
    public float FrameDuration
    {
        get;
        set
        {
            field = value;

            if ( KeyFrames.Length > 0 )
            {
                AnimationDuration = KeyFrames.Length * value;
            }
        }
    } = 0.0f;

    /// <summary>
    /// The keyframes[] array where all the frames of the animation are stored.
    /// </summary>
    public required T[] KeyFrames
    {
        get;
        set
        {
            Guard.Against.Null( value );

            field             = value;
            AnimationDuration = value.Length * FrameDuration;
        }
    } = [ ];

    // ========================================================================

    private int   _lastFrameNumber;
    private float _lastStateTime;

    // ========================================================================

    /// <summary>
    /// Default constructor. Can be used to create an empty animation, or used
    /// with an object initializer to set the frame duration and key frames.
    /// </summary>
    public Animation()
    {
    }

    /// <summary>
    /// Constructor, storing the frame duration and animation frames.
    /// </summary>
    /// <param name="frameDuration"> The desired time between frames in seconds. </param>
    /// <param name="keyFrames"> A List holding the animation frames. </param>
    [SetsRequiredMembers]
    public Animation( float frameDuration, List< T > keyFrames )
    {
        Guard.Against.NullOrEmpty( keyFrames );
        Guard.Against.NegativeOrZero( frameDuration );

        KeyFrames     = keyFrames.ToArray();
        FrameDuration = frameDuration;
    }

    /// <summary>
    /// Constructor, storing the frame duration and key frames.
    /// </summary>
    /// <param name="frameDuration"> the time between frames in seconds.</param>
    /// <param name="keyFrames">
    /// The objects representing the frames. If this Array is type-aware,
    /// <see cref="KeyFrames"/> can return the correct type of array.
    /// Otherwise, it returns an object[].
    /// </param>
    /// <param name="playMode"> The required animation playback mode. </param>
    [SetsRequiredMembers]
    public Animation( float frameDuration, List< T > keyFrames, AnimationMode playMode )
        : this( frameDuration, keyFrames )
    {
        PlayMode = playMode;
    }

    /// <summary>
    /// Constructor, storing the frame duration and key frames.
    /// </summary>
    /// <param name="frameDuration"> the time between frames in seconds.</param>
    /// <param name="keyFrames"> the objects representing the frames.</param>
    [SetsRequiredMembers]
    public Animation( float frameDuration, T[] keyFrames )
    {
        Guard.Against.NullOrEmpty( keyFrames );
        Guard.Against.NegativeOrZero( frameDuration );

        KeyFrames     = keyFrames;
        FrameDuration = frameDuration;
    }

    /// <summary>
    /// Returns a frame based on the so called state time. This is the amount of
    /// seconds an object has spent in the state this Animation instance represents,
    /// e.g. running, jumping and so on. The mode specifies whether the animation is
    /// looping or not.
    /// </summary>
    /// <param name="stateTime">the time spent in the state represented by this animation.</param>
    /// <param name="looping"> whether the animation is looping or not.</param>
    /// <returns> the frame of animation for the given state time.</returns>
    public T GetKeyFrame( float stateTime, bool looping )
    {
        // we set the play mode by overriding the previous mode
        // based on looping parameter value
        AnimationMode oldPlayMode = PlayMode;

        if ( looping && ( PlayMode is AnimationMode.Normal or AnimationMode.Reversed ) )
        {
            PlayMode = PlayMode == AnimationMode.Normal
                           ? AnimationMode.Loop
                           : AnimationMode.LoopReversed;
        }
        else if ( !looping && !( PlayMode is AnimationMode.Normal or AnimationMode.Reversed ) )
        {
            PlayMode = PlayMode == AnimationMode.LoopReversed
                           ? AnimationMode.Reversed
                           : AnimationMode.Loop;
        }

        T frame = GetKeyFrame( stateTime );
        PlayMode = oldPlayMode;

        return frame;
    }

    /// <summary>
    /// Returns a frame based on the state time.
    /// This is the amount of seconds an object has spent in the state this
    /// Animation instance represents, e.g. running, jumping and so on using
    /// the mode specified by <see cref="PlayMode"/> property.
    /// </summary>
    /// <param name="stateTime">the time spent in the state represented by this animation.</param>
    /// <returns> the frame of animation for the given state time.</returns>
    public T GetKeyFrame( float stateTime )
    {
        int frameNumber = GetKeyFrameIndex( stateTime );

        return KeyFrames[ frameNumber ];
    }

    /// <summary>
    /// Returns the current frame number.
    /// </summary>
    public int GetKeyFrameIndex( float stateTime )
    {
        if ( KeyFrames.Length == 0 )
        {
            throw new InvalidOperationException( "Animation has no key frames." );
        }

        if ( ( KeyFrames.Length == 1 ) || ( PlayMode == AnimationMode.None ) )
        {
            return 0;
        }

        if ( !( FrameDuration > 0 ) )
        {
            throw new InvalidOperationException( "FrameDuration must be greater than zero." );
        }

        // Floor, rather than truncate, so that negative state times map onto
        // the correct frame instead of being biased towards zero.
        var frameNumber = ( int )MathF.Floor( stateTime / FrameDuration );

        switch ( PlayMode )
        {
            // Runs through the animation from position 0, then stops.
            case AnimationMode.Normal:
            {
                frameNumber = Math.Clamp( frameNumber, 0, KeyFrames.Length - 1 );

                break;
            }

            // Loops through the animation.
            case AnimationMode.Loop:
            {
                frameNumber = PositiveModulo( frameNumber, KeyFrames.Length );

                break;
            }

            // Loops through the animation from position 0 to the end, and then back again.
            case AnimationMode.LoopPingpong:
            {
                frameNumber = PositiveModulo( frameNumber, ( KeyFrames.Length * 2 ) - 2 );

                if ( frameNumber >= KeyFrames.Length )
                {
                    frameNumber = KeyFrames.Length - 2 - ( frameNumber - KeyFrames.Length );
                }

                break;
            }

            // Loops through the animation randomly.
            case AnimationMode.LoopRandom:
            {
                var lastFrameNumber = ( int )( _lastStateTime / FrameDuration );

                frameNumber = lastFrameNumber != frameNumber
                                  ? MathUtils.Random( KeyFrames.Length - 1 )
                                  : _lastFrameNumber;

                break;
            }

            // Runs through the animation in reverse and then stops.
            case AnimationMode.Reversed:
            {
                frameNumber = Math.Clamp( KeyFrames.Length - frameNumber - 1, 0, KeyFrames.Length - 1 );

                break;
            }

            // Loops through the animation in reverse.
            case AnimationMode.LoopReversed:
            {
                frameNumber = PositiveModulo( frameNumber, KeyFrames.Length );
                frameNumber = KeyFrames.Length - frameNumber - 1;

                break;
            }

            // Unknown animation mode.
            default:
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        _lastFrameNumber = frameNumber;
        _lastStateTime   = stateTime;

        return frameNumber;
    }

    /// <summary>
    /// Returns <paramref name="value"/> modulo <paramref name="modulus"/>, always in
    /// the range 0 to modulus - 1, even when <paramref name="value"/> is negative.
    /// (The C# % operator returns a negative remainder for negative operands.)
    /// </summary>
    private static int PositiveModulo( int value, int modulus )
    {
        int result = value % modulus;

        return result < 0 ? result + modulus : result;
    }

    /// <summary>
    /// Whether the animation would be finished if played without looping (PlayMode#NORMAL),
    /// given the state time.
    /// </summary>
    /// <param name="stateTime"> </param>
    /// <returns> whether the animation is finished.</returns>
    public bool IsAnimationFinished( float stateTime )
    {
        var frameNumber = ( int )( stateTime / FrameDuration );

        return ( KeyFrames.Length - 1 ) < frameNumber;
    }

    /// <summary>
    /// an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    public IEnumerator< T > GetEnumerator()
    {
        return ( ( IEnumerable< T > )KeyFrames ).GetEnumerator();
    }

    /// <summary>
    /// Returns an enumerator that iterates through a collection.
    /// </summary>
    /// <returns>
    /// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to
    /// iterate through the collection.
    /// </returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// ============================================================================
// ============================================================================
