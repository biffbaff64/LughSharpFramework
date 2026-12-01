// ///////////////////////////////////////////////////////////////////////////////
// MIT License
// 
// Copyright (c) 2024, 2025, 2026 Circa64 Software Projects / Richard Ikin.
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

namespace LughSharp.Source.IO;

[PublicAPI]
[UnstableApi( "Class in development, not all methods are safe to use." )]
public class StreamUtils
{
    /// <summary>
    /// Attempts to close a resource, ignoring any exceptions that may occur.
    /// The resource must implement <see cref="IDisposable"/> to be closed.
    /// </summary>
    public static void CloseQuietly( object? resource )
    {
        if ( resource is IDisposable disposable )
        {
            try
            {
                disposable.Dispose();
            }
            catch ( Exception )
            {
                // Ignore exceptions.
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="input"></param>
    /// <param name="i"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static byte[] CopyStreamToByteArray( FileStream input, int i )
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="input"></param>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    public static void CopyStream( FileStream input, byte[] data )
    {
        throw new NotImplementedException();
    }
}

// ============================================================================
// ============================================================================