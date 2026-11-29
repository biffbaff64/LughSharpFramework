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
/// Represents a pool of objects that can be obtained and freed.
/// </summary>
[PublicAPI]
public interface IPool
{
    /// <summary>
    /// Clears all objects from the pool.
    /// </summary>
    void Clear();
}

/// <summary>
/// Represents a pool of objects that can be obtained and freed.
/// </summary>
/// <typeparam name="T"></typeparam>
[PublicAPI]
public interface IPool< T > : IPool where T : class
{
    /// <summary>
    /// Obtains an object from the pool.
    /// </summary>
    /// <returns> </returns>
    T Obtain();
    
    /// <summary>
    /// Frees an object back to the pool.
    /// </summary>
    /// <param name="obj"> The object to free. </param>
    void Free( T obj );
}

// ============================================================================
// ============================================================================
