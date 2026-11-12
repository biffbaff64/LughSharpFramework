// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Richard Ikin
// 
//  Permission is hereby granted, free of charge, to any person obtaining a copy
//  of this software and associated documentation files (the "Software"), to deal
//  in the Software without restriction, including without limitation the rights
//  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//  copies of the Software, and to permit persons to whom the Software is
//  furnished to do so, subject to the following conditions:
// 
//  The above copyright notice and this permission notice shall be included in all
//  copies or substantial portions of the Software.
// 
//  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//  SOFTWARE.
// /////////////////////////////////////////////////////////////////////////////

namespace LughSharp.Source.Utils.Pooling;

/// <summary>
/// Default Pool implementation that creates a new instances of a type based on a supplier.
/// </summary>
[PublicAPI]
public class DefaultPool< T > : Pool< T > where T : class
{
    /// <summary>
    /// Creates a new Default Pool implementation that creates a new instances
    /// of a type based on a supplier.
    /// </summary>
    /// <param name="supplier"> The supplier of the type. </param>
    /// <param name="initialCapacity"> The initial capacity of the pool. </param>
    public DefaultPool( IPoolSupplier< T > supplier, int initialCapacity )
        : this( supplier, initialCapacity, int.MaxValue )
    {
    }

    /// <summary>
    /// Creates a new Default Pool implementation that creates a new instance
    /// of a type based on a supplier. The Initial capacity of the pool will be set
    /// to the specified value, which has a default value of <c>16</c>. The maximum capacity
    /// will be set to the specified value, which has a default value of <c>int.MaxValue</c>.
    /// </summary>
    /// <param name="supplier"> The supplier of the type. </param>
    /// <param name="initialCapacity"> The initial capacity of the pool. </param>
    /// <param name="max"> The maximum capacity of the pool. </param>
    public DefaultPool( IPoolSupplier< T > supplier, int initialCapacity = 16, int max = int.MaxValue )
        : base( initialCapacity, max )
    {
    }
}

// ============================================================================
// ============================================================================
