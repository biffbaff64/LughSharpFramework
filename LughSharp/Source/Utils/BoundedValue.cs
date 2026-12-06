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

namespace LughSharp.Source.Utils;

/// <summary>
/// Represents an integer value constrained within a defined minimum and maximum
/// range. Allows operations such as resetting, refilling, manual modification, and
/// boundary adjustments.
/// Triggers events when the value changes.
/// </summary>
[PublicAPI]
public class BoundedValue
{
    // Event triggered automatically whenever the CurrentTotal changes
    public event Action< int >? OnValueChanged = null;

    /// <summary>
    /// The current value. Assigning a value outside the Minimum/Maximum range
    /// clamps it to the nearest bound.
    /// </summary>
    public int CurrentTotal
    {
        get => _currentTotal;
        set => SetValue( value, OverflowMode.Clamp );
    }

    /// <summary>
    /// The minimum allowed value for this BoundedValue object.
    /// To change both bounds at once, use <see cref="SetMinMax"/>.
    /// </summary>
    /// <exception cref="ArgumentException"> If the value is greater than Maximum. </exception>
    public int Minimum
    {
        get => _minimum;
        set => SetMinMax( value, _maximum );
    }

    /// <summary>
    /// The maximum allowed value for this BoundedValue object.
    /// To change both bounds at once, use <see cref="SetMinMax"/>.
    /// </summary>
    /// <exception cref="ArgumentException"> If the value is less than Minimum. </exception>
    public int Maximum
    {
        get => _maximum;
        set => SetMinMax( _minimum, value );
    }

    /// <summary>
    /// The amount to increase the CurrentTotal by when Refill() is called.
    /// </summary>
    public int RefillAmount { get; set; }

    /// <summary>
    /// The amount to decrease the CurrentTotal to when Reset() is called.
    /// </summary>
    public int ResetAmount { get; set; }

    /// <summary>
    /// The default behaviour used by <see cref="Add"/> and <see cref="Subtract"/>
    /// when no explicit <see cref="OverflowMode"/> is supplied.
    /// </summary>
    public OverflowMode DefaultOverflowMode { get; set; } = OverflowMode.Clamp;

    // ========================================================================

    // Backing fields to allow custom logic during value updates
    private int _currentTotal;
    private int _minimum;
    private int _maximum;

    // Which bound the most recent value change tried to cross:
    // +1 = above Maximum, -1 = below Minimum, 0 = stayed in range.
    private int _lastOverflowDirection;

    // ========================================================================

    /// <summary>
    /// Default constructor. Sets all properties to default values.
    /// </summary>
    public BoundedValue() : this( 0, 100, 0 )
    {
    }

    /// <summary>
    /// Creates a new BoundedValue object, setting properties to the provided values.
    /// </summary>
    /// <param name="minimum"> The allowed Minimum value. </param>
    /// <param name="maximum"> The allowed Maximum value. </param>
    /// <param name="initialValue"> The initial value for CurrentTotal. </param>
    /// <param name="refillAmount"> The Refill amount. </param>
    /// <param name="resetAmount"> The Reset amount. </param>
    /// <exception cref="ArgumentException"></exception>
    public BoundedValue( int minimum, int maximum, int initialValue, int refillAmount = 0, int resetAmount = 0 )
    {
        ValidateBounds( minimum, maximum );

        // Set the backing fields directly to avoid triggering events during initialization
        _minimum     = minimum;
        _maximum     = maximum;
        RefillAmount = refillAmount;
        ResetAmount  = resetAmount;

        // Set the backing field directly to avoid triggering events during initialization
        _currentTotal = Math.Clamp( initialValue, minimum, maximum );
    }

    /// <summary>
    /// Resets the total to the predefined ResetAmount.
    /// </summary>
    public void Reset()
    {
        CurrentTotal = ResetAmount;
    }

    /// <summary>
    /// Increases the total by the predefined RefillAmount.
    /// </summary>
    public void Refill()
    {
        ApplyDelta( RefillAmount, OverflowMode.Clamp );
    }

    /// <summary>
    /// Adds the specified value to the current total.
    /// </summary>
    /// <param name="amount"> The amount to add. </param>
    /// <param name="mode">
    /// Optional override for how out-of-range results are handled.
    /// If null, <see cref="DefaultOverflowMode"/> is used.
    /// </param>
    public void Add( int amount, OverflowMode? mode = null )
    {
        ApplyDelta( amount, mode ?? DefaultOverflowMode );
    }

    /// <summary>
    /// Subtracts the specified value from the current total.
    /// </summary>
    /// <param name="amount"> The amount to subtract. </param>
    /// <param name="mode">
    /// Optional override for how out-of-range results are handled.
    /// If null, <see cref="DefaultOverflowMode"/> is used.
    /// </param>
    public void Subtract( int amount, OverflowMode? mode = null )
    {
        ApplyDelta( -( long )amount, mode ?? DefaultOverflowMode );
    }

    /// <summary>
    /// Sets the Minimum and Maximum values together. If CurrentTotal falls
    /// outside the new range it is clamped to the nearest bound.
    /// </summary>
    /// <param name="minimum"> The new allowed Minimum value. </param>
    /// <param name="maximum"> The new allowed Maximum value. </param>
    /// <exception cref="ArgumentException"> If minimum is greater than maximum. </exception>
    public void SetMinMax( int minimum, int maximum )
    {
        ValidateBounds( minimum, maximum );

        _minimum = minimum;
        _maximum = maximum;

        // Keep CurrentTotal inside the new range. This doesn't count as an
        // overflow, so the overflow flags are left alone.
        Commit( Math.Clamp( _currentTotal, _minimum, _maximum ) );
    }

    /// <summary>
    /// Forces the CurrentTotal to the Maximum allowed value.
    /// </summary>
    public void SetToMaximum()
    {
        CurrentTotal = Maximum;
    }

    /// <summary>
    /// Forces the CurrentTotal to the Minimum allowed value.
    /// </summary>
    public void SetToMinimum()
    {
        CurrentTotal = Minimum;
    }

    /// <summary>
    /// Returns <c>true</c> if the CurrentTotal is greater than, or equal to,
    /// the allowed maximum.
    /// </summary>
    public bool IsFull()
    {
        return CurrentTotal >= Maximum;
    }

    /// <summary>
    /// Returns <c>true</c> if the CurrentTotal is less than, or equal to,
    /// the allowed minimum value.
    /// </summary>
    public bool IsEmpty()
    {
        return CurrentTotal <= Minimum;
    }

    /// <summary>
    /// Returns <c>true</c> if the CurrentTotal is less than the allowed maximum.
    /// </summary>
    public bool HasRoom()
    {
        return GetFreeSpace() > 0;
    }

    /// <summary>
    /// Returns <c>true</c> if the most recent change to CurrentTotal tried to go
    /// above Maximum and was clamped or wrapped.
    /// </summary>
    public bool IsOverflowing()
    {
        return _lastOverflowDirection > 0;
    }

    /// <summary>
    /// Returns <c>true</c> if the most recent change to CurrentTotal tried to go
    /// below Minimum and was clamped or wrapped.
    /// </summary>
    public bool IsUnderflowing()
    {
        return _lastOverflowDirection < 0;
    }

    /// <summary>
    /// Returns the amount of free space currently available in this BoundedValue.
    /// This method assumes that Maximum is greater than or equal to CurrentTotal.
    /// </summary>
    public int GetFreeSpace()
    {
        return Maximum - CurrentTotal;
    }

    /// <summary>
    /// Boosts the allowed Maximum by the specified amount.
    /// </summary>
    /// <param name="boost"> The amount to boost Maximum by. </param>
    /// <exception cref="ArgumentException"> If the result would be less than Minimum. </exception>
    public void BoostMax( int boost )
    {
        if ( Maximum + boost >= int.MaxValue )
        {
            throw new ArgumentException( "Cannot boost Maximum beyond int.MaxValue." );
        }

        Maximum += boost;
    }

    /// <summary>
    /// Boosts the allowed Minimum by the specified amount.
    /// </summary>
    /// <param name="boost"> The amount to boost Minimum by. </param>
    /// <exception cref="ArgumentException"> If the result would be greater than Maximum. </exception>
    public void BoostMin( int boost )
    {
        if ( Minimum + boost >= int.MaxValue )
        {
            throw new ArgumentException( "Cannot boost Minimum beyond int.MaxValue." );
        }

        if ( Minimum + boost > Maximum )
        {
            throw new ArgumentException( "Cannot boost Minimum beyond Maximum." );
        }
        
        Minimum += boost;
    }

    /// <summary>
    /// Applies a delta to the current total, resolving out-of-range
    /// results according to the supplied <see cref="OverflowMode"/>.
    /// </summary>
    private void ApplyDelta( long delta, OverflowMode mode )
    {
        // Use long arithmetic so that int.MaxValue + 1 etc. can't silently overflow.
        SetValue( ( long )_currentTotal + delta, mode );
    }

    /// <summary>
    /// Brings <paramref name="target"/> into range using <paramref name="mode"/>,
    /// records which bound (if any) it tried to cross, and commits the result.
    /// </summary>
    private void SetValue( long target, OverflowMode mode )
    {
        _lastOverflowDirection = target > _maximum ? 1
                               : target < _minimum ? -1
                               : 0;

        Commit( mode switch
        {
            OverflowMode.Wrap  => Wrap( target, _minimum, _maximum ),
            OverflowMode.Clamp => ( int )Math.Clamp( target, _minimum, _maximum ),
            var _              => throw new ArgumentOutOfRangeException( nameof( mode ), mode, null ),
        } );
    }

    /// <summary>
    /// Stores a value that is already in range, notifying listeners if it changed.
    /// </summary>
    private void Commit( int value )
    {
        if ( _currentTotal != value )
        {
            _currentTotal = value;

            // Safely invoke the event to notify listeners (like UI)
            OnValueChanged?.Invoke( _currentTotal );
        }
    }

    /// <summary>
    /// Wraps <paramref name="value"/> into the inclusive range [min, max].
    /// For example, with a range of 0..9: 10 becomes 0, -1 becomes 9, and 23 becomes 3.
    /// </summary>
    private static int Wrap( long value, int min, int max )
    {
        long range  = ( long )max - min + 1;
        long offset = ( value - min ) % range;

        // C#'s % operator can return a negative number, so shift it into [0, range).
        if ( offset < 0 )
        {
            offset += range;
        }

        return ( int )( min + offset );
    }

    /// <summary>
    /// Throws if <paramref name="minimum"/> is greater than <paramref name="maximum"/>.
    /// </summary>
    private static void ValidateBounds( int minimum, int maximum )
    {
        if ( minimum > maximum )
        {
            throw new ArgumentException( $"Minimum ({minimum}) cannot be greater than Maximum ({maximum})." );
        }
    }
}

// ============================================================================
// ============================================================================
