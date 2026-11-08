// // /////////////////////////////////////////////////////////////////////////////
// //  MIT License
// //
// //  Copyright (c) 2024 Richard Ikin
// //
// //  Permission is hereby granted, free of charge, to any person obtaining a copy
// //  of this software and associated documentation files (the "Software"), to deal
// //  in the Software without restriction, including without limitation the rights
// //  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// //  copies of the Software, and to permit persons to whom the Software is
// //  furnished to do so, subject to the following conditions:
// //
// //  The above copyright notice and this permission notice shall be included in all
// //  copies or substantial portions of the Software.
// //
// //  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// //  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// //  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// //  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// //  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// //  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// //  SOFTWARE.
// // /////////////////////////////////////////////////////////////////////////////

namespace LughSharp.Source.Utils;

/// <summary>
/// Utility class for managing game items with minimum, maximum, and total values.
/// This class provides methods to get and set the minimum, maximum, and total
/// values of the game item.
/// <para>
/// Example game items could be <c>score</c>, <c>lives</c>, or <c>coins collected</c>.
/// </para>
/// <para>
/// The default empty constructor sets the minimum value to 0, the maximum value to
/// 100, and the total value to 0. It also sets the refill amount to 0 and the reset
/// amount to 0.
/// </para>
/// <para>
/// This class also provides methods to refill and reset the total value of the game item.
/// </para>
/// </summary>
/// <param name="minimum"> The minimum allowed value of the game item. </param>
/// <param name="maximum"> The maximum allowed value of the game item. </param>
/// <param name="total"> The initial total value of the game item. </param>
[PublicAPI]
public class GameItem( int minimum, int maximum, int total )
{
    public int Maximum      { get; set; } = maximum;
    public int Minimum      { get; set; } = minimum;
    public int Total        { get; set; } = total;
    public int RefillAmount { get; set; } = 0;
    public int ResetAmount  { get; set; } = 0;

    // ========================================================================
    
    /// <summary>
    /// Default constructor. Sets the minimum, maximum, and total values to 0,
    /// 100, and zero respectively.
    /// </summary>
    public GameItem()
        : this( 0, 100, 0 )
    {
    }

    /// <summary>
    /// Creates a new GameItem with the specified minimum and maximum values. The
    /// current total value is set to the minimum value.
    /// </summary>
    /// <param name="minimum"> The minimum allowed value of the game item. </param>
    /// <param name="maximum"> The maximum allowed value of the game item. </param>
    public GameItem( int minimum, int maximum )
        : this( minimum, maximum, minimum )
    {
    }

    /// <summary>
    /// Creates a new GameItem with the specified maximum value. The game item minimum
    /// will be set to zero, as will the current total.
    /// </summary>
    /// <param name="maximum"> The maximum allowed value of the game item. </param>
    public GameItem( int maximum )
        : this( 0, maximum, 0 )
    {
    }

    /// <summary>
    /// Returns the current total value of the game item, after first validating that
    /// the value is within the allowed range.
    /// </summary>
    /// <returns> The current total value of the game item. </returns>
    public int GetTotal()
    {
        this.Validate();

        return this.Total;
    }

    /// <summary>
    /// Resets the current total value of the game item to the value held in
    /// <see cref="ResetAmount"/>.
    /// </summary>
    public void Reset()
    {
        this.Total = this.ResetAmount;
    }

    /// <summary>
    /// Adds the specified amount to the current total value of the game item.
    /// </summary>
    /// <param name="amount"> The amount to add. </param>
    public void Add( int amount )
    {
        if ( ( this.Total += amount ) < 0 )
        {
            this.Total = 0;
        }
        else
        {
            if ( this.Total > this.Maximum )
            {
                this.Total = this.Maximum;
            }
        }
    }

    /// <summary>
    /// Adds the specified amount to the current <see cref="Total"/> of the game item.
    /// </summary>
    /// <param name="amount"> The amount to add. </param>
    /// <param name="wrap"> If adding the amount to the current total exceeds this amount,
    /// the total will be reset to the <see cref="Minimum"/>.
    /// </param>
    public void Add( int amount, int wrap )
    {
        if ( ( this.Total += amount ) > wrap )
        {
            this.Total = this.Minimum;
        }
    }

    /// <summary>
    /// Subtracts the specified amount from the current <see cref="Total"/> of the game item.
    /// </summary>
    /// <param name="amount"> The amount to subtract. </param>
    public void Subtract( int amount )
    {
        this.Total = Math.Max( ( this.Total - amount ), this.Minimum );
    }

    /// <summary>
    /// Sets the minimum and maximum allowed values of the game item.
    /// </summary>
    /// <param name="minimum"> The minimum value. </param>
    /// <param name="maximum"> The maximum value. </param>
    public void SetMinMax( int minimum, int maximum )
    {
        this.Minimum = minimum;
        this.Maximum = maximum;
    }

    /// <summary>
    /// Sets the current value of the game item to the maximum allowed value.
    /// </summary>
    public void SetToMaximum()
    {
        this.Total = this.Maximum;
    }

    /// <summary>
    /// Sets the current value of the game item to the minimum allowed value.
    /// </summary>
    public void SetToMinimum()
    {
        this.Total = this.Minimum;
    }

    /// <summary>
    /// Returns whether the current value of the game item is greater than or equal
    /// to the maximum allowed value.
    /// </summary>
    public bool IsFull()
    {
        return this.Total >= this.Maximum;
    }

    /// <summary>
    /// Returns whether the current value of the game item is less than or equal
    /// to the minimum allowed value.
    /// </summary>
    public bool IsEmpty()
    {
        return this.Total <= this.Minimum;
    }

    /// <summary>
    /// Returns whether the current value of the game item is greater than the
    /// maximum allowed value.
    /// </summary>
    /// <returns> True if the current value is greater than the maximum allowed value. </returns>
    public bool IsOverflowing()
    {
        return this.Total > this.Maximum;
    }

    /// <summary>
    /// Returns whether the current value of the game item is less than the
    /// minimum allowed value.
    /// </summary>
    /// <returns> True if the current value is less than the minimum allowed value. </returns>
    public bool IsUnderflowing()
    {
        return this.Total < this.Minimum;
    }

    /// <summary>
    /// Refills the game item to its <see cref="RefillAmount"/> value.
    /// </summary>
    public void Refill()
    {
        this.Total = this.RefillAmount;
    }

    /// <summary>
    /// Refills the game item to the specified amount. The <see cref="RefillAmount"/>
    /// property is unchanged unless <paramref name="affectRefillAmount"/> is true.
    /// </summary>
    /// <param name="refillAmount"> The amount to refill the game item to. </param>
    /// <param name="affectRefillAmount"> Whether to affect the <see cref="RefillAmount"/> property. </param>
    public void Refill( int refillAmount, bool affectRefillAmount = false )
    {
        this.Total = refillAmount;
    }

    /// <summary>
    /// Returns the amount of free space in the game item.
    /// </summary>
    /// <returns> The amount of free space in the game item. </returns>
    public int GetFreeSpace()
    {
        return this.Maximum - this.Total;
    }

    /// <summary>
    /// Boosts the maximum amount of the game item by the specified amount.
    /// </summary>
    /// <param name="boost"> The amount to boost the maximum amount by. </param>
    public void BoostMax( int boost )
    {
        this.Maximum += boost;
    }

    /// <summary>
    /// Validates the game item's values by ensuring that the total amount is
    /// within the minimum and maximum bounds.
    /// </summary>
    private void Validate()
    {
        if ( this.Total < this.Minimum )
        {
            this.Total = this.Minimum;
        }

        if ( this.Total > this.Maximum )
        {
            this.Total = this.Maximum;
        }
    }
}

// ============================================================================
// ============================================================================
