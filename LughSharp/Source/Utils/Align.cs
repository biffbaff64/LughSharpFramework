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
/// Provides bit flag constants for alignment and utility methods for handling
/// alignment using bit flags.
/// </summary>
[PublicAPI]
public class Align
{
    public const int None   = 0;
    public const int Center = 1 << 0;
    public const int Top    = 1 << 1;
    public const int Bottom = 1 << 2;
    public const int Left   = 1 << 3;
    public const int Right  = 1 << 4;

    // ------------------------------------------

    public const int TopLeft      = Top | Left;
    public const int TopCenter    = Top | Center;
    public const int TopRight     = Top | Right;
    public const int MiddleLeft   = Center | Left;
    public const int MiddleCenter = Center;
    public const int MiddleRight  = Center | Right;
    public const int BottomLeft   = Bottom | Left;
    public const int BottomCenter = Bottom | Center;
    public const int BottomRight  = Bottom | Right;

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Determines whether the specified position is aligned to the left.
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if aligned to the left; otherwise, <c>false</c>.</returns>
    public static bool IsLeft( int position )
    {
        return ( position & Left ) != 0;
    }

    /// <summary>
    /// Determines whether the specified position is aligned to the right.
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if aligned to the right; otherwise, <c>false</c>.</returns>
    public static bool IsRight( int position )
    {
        return ( position & Right ) != 0;
    }

    /// <summary>
    /// Determines whether the specified position is aligned to the top.
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if aligned to the top; otherwise, <c>false</c>.</returns>
    public static bool IsTop( int position )
    {
        return ( position & Top ) != 0;
    }

    /// <summary>
    /// Determines whether the specified position is aligned to the bottom.
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if aligned to the bottom; otherwise, <c>false</c>.</returns>
    public static bool IsBottom( int position )
    {
        return ( position & Bottom ) != 0;
    }

    /// <summary>
    /// Determines whether the specified position is horizontally centered (not left or right).
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if horizontally centered; otherwise, <c>false</c>.</returns>
    public static bool IsCenterHorizontal( int position )
    {
        return ( position & Left ) == 0 && ( position & Right ) == 0;
    }

    /// <summary>
    /// Determines whether the specified position is vertically centered (not top or bottom).
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns><c>true</c> if vertically centered; otherwise, <c>false</c>.</returns>
    public static bool IsCenterVertical( int position )
    {
        return ( position & Top ) == 0 && ( position & Bottom ) == 0;
    }

    // ========================================================================

    /// <summary>
    /// Returns a string representation of the specified alignment position.
    /// </summary>
    /// <param name="position">The alignment position value.</param>
    /// <returns>A string describing the alignment.</returns>
    public static string ToString( int position )
    {
        var buffer = new StringBuilder( "[" );

        if ( IsTop( position ) )
        {
            buffer.Append( "Top" );
        }
        else if ( IsBottom( position ) )
        {
            buffer.Append( "Bottom" );
        }
        else
        {
            buffer.Append( "Center" );
        }

        buffer.Append( "] [" );

        if ( IsLeft( position ) )
        {
            buffer.Append( "Left" );
        }
        else if ( IsRight( position ) )
        {
            buffer.Append( "Right" );
        }
        else
        {
            buffer.Append( "Center" );
        }

        buffer.Append( ']' );

        return buffer.ToString();
    }
}

// ============================================================================
// ============================================================================
