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

using System.Collections.Concurrent;

namespace LughSharp.Source.Utils.Pooling;

/// <summary>
/// A class that can be used to handle multiple pools together. Explicit pool
/// registration is needed via <see cref="AddPool{T}(Func{T})"/>
/// or <see cref="AddPool{T}(IPool{T})"/>.
/// </summary>
[PublicAPI]
[UnstableApi( "This class is not yet stable. Use PoolsMap instead." )]
[Experimental( "LUGH_POOLING_001" )]
public class PoolManager
{
    // ConcurrentDictionary handles safe concurrent reads and writes
    private readonly ConcurrentDictionary< Type, IPool > _typePools = new();

    // ========================================================================

    /// <summary>
    /// Registers a pool for the given type to the manager.
    /// </summary>
    /// <param name="poolSupplier"> A supplier function that creates new instances of the pool type. </param>
    /// <typeparam name="T"> The type of the pool to register. </typeparam>
    public void AddPool< T >( Func< T > poolSupplier ) where T : class
    {
        AddPool( new ConcurrentPool< T >( poolSupplier ) );
    }

    /// <summary>
    /// Registers a pool for the given type to the manager.
    /// </summary>
    /// <param name="pool"> The pool to register. </param>
    /// <typeparam name="T"> The type of the pool to register. </typeparam>
    /// <exception cref="InvalidOperationException"> Thrown if a pool with the same type already exists. </exception>
    public void AddPool< T >( IPool< T > pool ) where T : class
    {
        Type type = typeof( T );

        if ( !_typePools.TryAdd( type, pool ) )
        {
            throw new InvalidOperationException
                (
                 $"Attempt to add pool with already "
               + $"existing type: {type.Name}"
                );
        }
    }

    /// <summary>
    /// Retrieves a pool for the given type from the manager.
    /// </summary>
    /// <typeparam name="T"> The type of the pool to retrieve. </typeparam>
    /// <returns> The pool for the given type. </returns>
    /// <exception cref="InvalidOperationException"> Thrown if no pool with the given type exists. </exception>
    public IPool< T > GetPool< T >() where T : class
    {
        Type type = typeof( T );

        if ( !_typePools.TryGetValue( type, out IPool? pool ) )
        {
            throw new InvalidOperationException( $"Attempt to get pool with unknown type: {type.Name}" );
        }

        return ( IPool< T > )pool;
    }

    /// <summary>
    /// Retrieves a pool for the given type from the manager, or null if no pool exists.
    /// </summary>
    /// <typeparam name="T"> The type of the pool to retrieve. </typeparam>
    /// <returns> The pool for the given type, or null if no pool exists. </returns>
    public IPool< T >? GetPoolOrNull< T >() where T : class
    {
        return _typePools.TryGetValue( typeof( T ), out IPool? pool ) ? ( IPool< T > )pool : null;
    }

    /// <summary>
    /// Determines whether a pool exists for the given type.
    /// </summary>
    /// <typeparam name="T"> The type of the pool to check. </typeparam>
    /// <returns> True if a pool exists for the given type, false otherwise. </returns>
    public bool HasPool< T >() where T : class => HasPool( typeof( T ) );

    /// <summary>
    /// Determines whether a pool exists for the given type.
    /// </summary>
    /// <param name="type"> The type of the pool to check. </param>
    /// <returns> True if a pool exists for the given type, false otherwise. </returns>
    public bool HasPool( Type type ) => _typePools.ContainsKey( type );

    /// <summary>
    /// Obtains an object from the pool for the given type.
    /// </summary>
    /// <typeparam name="T"> The type of the pooled object to obtain. </typeparam>
    /// <returns> An object from the pool for the given type. </returns>
    /// <exception cref="InvalidOperationException"> Thrown if no pool exists for the given type. </exception>
    public T Obtain< T >() where T : class
    {
        Type type = typeof( T );

        if ( !_typePools.TryGetValue( type, out IPool? pool ) )
        {
            throw new InvalidOperationException( $"Attempt to get pooled object with unknown type: {type.Name}" );
        }

        return ( ( IPool< T > )pool ).Obtain();
    }

    /// <summary>
    /// Retrieves an object from the pool for the given type, or null if no pool exists.
    /// </summary>
    /// <typeparam name="T"> The type of the pooled object to obtain. </typeparam>
    /// <returns> An object from the pool for the given type, or null if no pool exists. </returns>
    public T? ObtainOrNull< T >() where T : class
    {
        Type type = typeof( T );

        return _typePools.TryGetValue( type, out IPool? pool ) ? ( ( IPool< T > )pool ).Obtain() : null;
    }

    /// <summary>
    /// Frees an object back to the pool for the given type.
    /// </summary>
    /// <param name="obj"> The object to free. </param>
    /// <typeparam name="T"> The type of the pooled object to free. </typeparam>
    /// <exception cref="ArgumentNullException"> Thrown if the object is null. </exception>
    /// <exception cref="InvalidOperationException"> Thrown if no pool exists for the given type. </exception>
    public void Free< T >( T obj ) where T : class
    {
        if ( obj == null ) throw new ArgumentNullException( nameof( obj ) );

        Type type = obj.GetType();

        if ( !_typePools.TryGetValue( type, out IPool? pool ) )
        {
            throw new InvalidOperationException( $"Attempt to free pooled object with unknown type: {type.Name}" );
        }

        ( ( IPool< T > )pool ).Free( obj );
    }

    /// <summary>
    /// Clears all pools managed by this instance.
    /// </summary>
    public void Clear()
    {
        foreach ( IPool pool in _typePools.Values )
        {
            pool.Clear();
        }
    }
}

// ============================================================================
// ============================================================================
