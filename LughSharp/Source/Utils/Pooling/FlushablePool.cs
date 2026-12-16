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

namespace LughSharp.Source.Utils.Pooling;

/// <summary>
/// A <c>Pool</c> which keeps track of the obtained items (see <see cref="Obtain"/>),
/// which can be freed all at once using the <see cref="Flush()"/> method.
/// </summary>
[PublicAPI]
public class FlushablePool< T > : Pool< T > where T : class
{
    protected List< T > Obtained = new();

    // ========================================================================
    
    /// <summary>
    /// Creates a new FlushablePool with the default initial capacity.
    /// </summary>
    public FlushablePool()
    {
    }
    
    /// <summary>
    /// Creates a new pool with the specified maximum pool size and initial capacity.
    /// </summary>
    /// <param name="initialCapacity"></param>
    public FlushablePool( int initialCapacity )
        : base( initialCapacity )
    {
    }

    /// <summary>
    /// Creates a new pool with the specified maximum pool size, initial capacity and maximum size.
    /// </summary>
    /// <param name="initialCapacity"></param>
    /// <param name="max"></param>
    public FlushablePool( int initialCapacity, int max )
        : base( initialCapacity, max )
    {
    }

    /// <summary>
    /// Obtains an instance from the pool.
    /// </summary>
    /// <returns> The instance, or null if it was not possible to obtain one. </returns>
    public override T Obtain()
    {
        T result = base.Obtain();

        Obtained.Add( result );

        return result;
    }

    /// <summary>
    /// Frees all obtained instances. */
    /// </summary>
    public void Flush()
    {
        base.FreeAll( Obtained );

        Obtained.Clear();
    }

    /// <summary>
    /// Frees the specified object obtained from the pool. Removes the freed
    /// object from the list of currently obtained items.
    /// </summary>
    /// <param name="obj"></param>
    public override void Free( T? obj )
    {
        if ( obj == null ) return;

        // Search from the end (most recently obtained are most likely to be freed
        // first) and compare by reference.
        for ( int i = Obtained.Count - 1; i >= 0; i-- )
        {
            if ( ReferenceEquals( Obtained[ i ], obj ) )
            {
                Obtained.RemoveAt( i );

                break;
            }
        }

        base.Free( obj );
    }

    /// <summary>
    /// Frees all the specified objects obtained from the pool. Null objects
    /// and objects not obtained from this pool are ignored. Removes the freed
    /// objects from the list of currently obtained items.
    /// </summary>
    /// <param name="objects">The list of objects to be freed.</param>
    public override void FreeAll( List< T > objects )
    {
        // NOTE: Matching on Count alone is wrong (two different lists can have the
        // same length), so always remove by reference.
        if ( ReferenceEquals( objects, Obtained ) )
        {
            // Flush() path: base.FreeAll() reads the list, Flush() clears it afterwards.
            base.FreeAll( objects );

            return;
        }

        IEqualityComparer< object? > refComparer = ReferenceEqualityComparer.Instance;
        var                         set          = new HashSet< T >( refComparer );

        foreach ( T? o in objects )
        {
            if ( o != null ) set.Add( o );
        }

        Obtained.RemoveAll( set.Contains );

        base.FreeAll( objects );
    }
}

// ============================================================================
// ============================================================================