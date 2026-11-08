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

using System.Numerics;

namespace LughSharp.Source.Maths;

/// <summary>
/// Provides conversion helpers for numeric values represented by a generic numeric type.
/// </summary>
/// <typeparam name="T">
/// The numeric type to convert to and from. The type must implement <see cref="INumber{T}"/>.
/// </typeparam>
/// <remarks>
/// Supports checked conversions that throw when the source value is outside the target type's range,
/// and saturating conversions that clamp out-of-range values to the nearest representable value.
/// </remarks>
[PublicAPI]
public class NumericConverter< T > where T : INumber< T >
{
    /// <summary>
    /// Converts T to a standard int32.
    /// Throws an OverflowException if the value exceeds int.MinValue/MaxValue.
    /// </summary>
    /// <param name="value"> The value to convert </param>
    /// <returns> The converted value </returns>
    public int ConvertToIntSafe( T value )
    {
        return int.CreateChecked( value );
    }

    /// <summary>
    /// Converts T to a standard int32.
    /// Clamps out-of-range values to int.MinValue or int.MaxValue instead of throwing.
    /// </summary>
    /// <param name="value"> The value to convert </param>
    /// <returns> The converted value </returns>
    public int ConvertToIntSaturating( T value )
    {
        return int.CreateSaturating( value );
    }

    /// <summary>
    /// Converts T to a standard double precision float
    /// </summary>
    /// <param name="value"> The value to convert </param>
    /// <returns> The converted value </returns>
    public double ConvertToDouble( T value )
    {
        return double.CreateChecked( value );
    }

    /// <summary>
    /// Convert standard int to T, throwing if out of range for T.
    /// </summary>
    /// <param name="value"> The value to convert </param>
    /// <returns> The converted value </returns>
    public T CreateFromInt( int value )
    {
        return T.CreateChecked( value );
    }

    /// <summary>
    /// Convert standard double to T with saturation (clamping).
    /// </summary>
    /// <param name="value"> The value to convert </param>
    /// <returns> The converted value </returns>
    public T CreateFromDouble( double value )
    {
        return T.CreateSaturating( value );
    }
}

// ============================================================================
// ============================================================================

