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

[PublicAPI]
public static class StringUtils
{
    /// <summary>
    /// Returns a copy of <paramref name="source"/> where every occurrence of
    /// <paramref name="find"/> is replaced with <paramref name="replaceWith"/>.
    /// Matches are non-overlapping and processed left to right.
    /// </summary>
    /// <param name="source"> The string to search. </param>
    /// <param name="find"> The substring to look for. Must not be null or empty. </param>
    /// <param name="replaceWith"> The replacement substring. Null is treated as empty. </param>
    /// <param name="comparison"> How to match (defaults to ordinal, case-sensitive). </param>
    /// <returns> The resulting string. </returns>
    /// <exception cref="ArgumentNullException"> If <paramref name="source"/> or <paramref name="find"/> is null. </exception>
    /// <exception cref="ArgumentException"> If <paramref name="find"/> is empty. </exception>
    public static string ReplaceAll( string source,
                                     string find,
                                     string? replaceWith,
                                     StringComparison comparison = StringComparison.Ordinal )
    {
        ArgumentNullException.ThrowIfNull( source );
        ArgumentException.ThrowIfNullOrEmpty( find );

        return source.Replace( find, replaceWith ?? string.Empty, comparison );
    }
}

// ============================================================================
// ============================================================================


