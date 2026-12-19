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

using System.Runtime.InteropServices;

namespace LughSharpDesktopGLBackend.Audio;

/// <summary>
/// Shared by the MP3 and OGG decoders: both produce float samples, OpenAL wants 16-bit PCM.
/// </summary>
internal static class PcmConverter
{
    /// <summary>
    /// Converts float samples in [-1, 1] to native-endian 16-bit PCM bytes.
    /// <paramref name="destination"/> must hold at least <c>source.Length * 2</c> bytes.
    /// </summary>
    internal static void FloatToPcm16( ReadOnlySpan< float > source, Span< byte > destination )
    {
        Span< short > pcm = MemoryMarshal.Cast< byte, short >( destination );

        for ( var i = 0; i < source.Length; i++ )
        {
            pcm[ i ] = ( short )Math.Clamp( source[ i ] * 32767f, short.MinValue, short.MaxValue );
        }
    }
}

// ============================================================================
// ============================================================================


