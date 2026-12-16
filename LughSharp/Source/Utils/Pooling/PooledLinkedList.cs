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
/// A simple linked list that pools its nodes.
/// </summary>
[PublicAPI]
public class PooledLinkedList< T >
{
    public int Size { get; private set; }

    // ========================================================================

    private readonly Pool< Item< T > > _pool;

    private Item< T >? _current;
    private Item< T >? _head;
    private Item< T >? _iterator;
    private Item< T >? _tail;

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Creates a new PooledLinkedList with an initial capacity of 16 and the
    /// supplied maximum pool size.
    /// </summary>
    /// <param name="maxPoolSize"></param>
    /// <param name="initialCapacity"></param>
    public PooledLinkedList( int maxPoolSize, int initialCapacity = 16 )
    {
        _pool = new Pool< Item< T > >( initialCapacity, maxPoolSize )
        {
            NewObjectFactory = GetNewObject
        };
    }

    /// <summary>
    /// Creates, and returns, a new <see cref="Item{T}" />
    /// </summary>
    public Item< T > GetNewObject()
    {
        return new Item< T >();
    }

    /// <summary>
    /// Adds the specified object to the end of the list regardless of iteration status
    /// </summary>
    public void Add( T obj )
    {
        Item< T > item = _pool.Obtain();

        item.Payload = obj;
        item.Next    = null;
        item.Prev    = _tail;

        if ( _tail == null )
        {
            _head = item;
        }
        else
        {
            // Link the OLD tail to the new item (previously the new item was
            // assigned as the tail first, so it ended up pointing at itself).
            _tail.Next = item;
        }

        _tail = item;

        Size++;
    }

    /// <summary>
    /// Adds the specified object to the head of the list regardless of iteration status
    /// </summary>
    public void AddFirst( T obj )
    {
        Item< T > item = _pool.Obtain();

        item.Payload = obj;
        item.Next    = _head;
        item.Prev    = null;

        if ( _head != null )
        {
            _head.Prev = item;
        }
        else
        {
            _tail = item;
        }

        _head = item;

        Size++;
    }

    /// <summary>
    /// Starts iterating over the list's items from the head of the list
    /// </summary>
    public void Iterate()
    {
        _iterator = _head;
    }

    /// <summary>
    /// Starts iterating over the list's items from the tail of the list
    /// </summary>
    public void IterateReverse()
    {
        _iterator = _tail;
    }

    /// <summary>
    /// Gets the next item in the list
    /// </summary>
    /// <returns> the next item in the list or default if there are no more items</returns>
    public T? Next()
    {
        if ( _iterator == null )
        {
            return default( T? );
        }

        T? payload = _iterator.Payload;

        _current  = _iterator;
        _iterator = _iterator.Next;

        return payload;
    }

    /// <summary>
    /// Gets the previous item in the list
    /// </summary>
    /// <returns>
    /// The previous item in the list or default if there are no more items.
    /// </returns>
    public T? Previous()
    {
        if ( _iterator == null )
        {
            return default( T? );
        }

        T? payload = _iterator.Payload;

        _current  = _iterator;
        _iterator = _iterator.Prev;

        return payload;
    }

    /// <summary>
    /// Removes the current list item based on the iterator position (the item most
    /// recently returned by <see cref="Next"/> or <see cref="Previous"/>).
    /// </summary>
    public void Remove()
    {
        // Previously this bailed out if Prev or Next was null, which made it
        // impossible to remove the head, the tail or a single-element list.
        if ( _current == null )
        {
            return;
        }

        Item< T > c = _current;
        Item< T >? n = c.Next;
        Item< T >? p = c.Prev;

        _current = null;

        if ( p != null ) p.Next = n;
        else _head              = n;

        if ( n != null ) n.Prev = p;
        else _tail              = p;

        Size--;

        // Free last: the pool resets the item (clears Payload/Next/Prev).
        _pool.Free( c );
    }

    /// <summary>
    /// Removes the tail of the list regardless of iteration status
    /// </summary>
    public T? RemoveLast()
    {
        if ( _tail == null )
        {
            return default( T? );
        }

        Item< T > t       = _tail;
        T?        payload = t.Payload;
        Item< T >? p      = t.Prev;

        if ( p != null ) p.Next = null;
        else _head              = null;

        _tail = p;

        if ( _current == t ) _current = null;
        if ( _iterator == t ) _iterator = null;

        Size--;

        _pool.Free( t );

        return payload;
    }

    /// <summary>
    /// Clears this linked list, returning all nodes to the pool.
    /// </summary>
    public void Clear()
    {
        Item< T >? item = _head;

        while ( item != null )
        {
            // Capture Next first: freeing resets the item.
            Item< T >? next = item.Next;

            _pool.Free( item );
            item = next;
        }

        _head     = null;
        _tail     = null;
        _current  = null;
        _iterator = null;
        Size      = 0;
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class Item< TT > : IPoolable
    {
        internal TT?         Payload { get; set; }
        internal Item< TT >? Next    { get; set; }
        internal Item< TT >? Prev    { get; set; }

        /// <summary>
        /// Clears references so pooled nodes don't keep payloads (or neighbours) alive.
        /// </summary>
        public void Reset()
        {
            Payload = default;
            Next    = null;
            Prev    = null;
        }
    }
}

// ============================================================================
// ============================================================================
