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

namespace LughSharp.Source.Audio.MockAudio;

/// <summary>
/// Audio stubs for use when Audio is disabled, or when Audio failed to initialise.
/// Returned by <see cref="OpenALAudio.NewAudioDevice"/> when there is no audio device.
/// Accepts and discards everything, so game code never needs a NoDevice check.
/// </summary>
[PublicAPI]
public class MockAudioDevice( bool isMono = false ) : IAudioDevice
{
    /// <inheritdoc/>
    public bool IsMono { get; } = isMono;

    /// <inheritdoc/>
    public void WriteSamples( int[] samples, int offset, int numSamples )
    {
    }

    /// <inheritdoc/>
    public void WriteSamples( float[] samples, int offset, int numSamples )
    {
    }

    /// <inheritdoc/>
    public int GetLatency()
    {
        return 0;
    }

    /// <inheritdoc/>
    public void SetVolume( float volume )
    {
    }

    /// <inheritdoc/>
    public void Dispose()
    {
    }
}

// ============================================================================
// ============================================================================