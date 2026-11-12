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

namespace LughSharp.Source.Graphics.Images.TextureData;

/// <summary>
/// Represents a texture data source loaded from a file. It implements the
/// <see cref="ITextureData"/> interface, allowing it to be used as a source
/// for texture data in OpenGL-based graphics applications.
/// </summary>
[PublicAPI]
public class FileTextureData : TextureDataBase
{
    /// <summary>
    /// Represents the file from which the texture data is loaded.
    /// </summary>
    public FileInfo File { get; set; }

    // ========================================================================

    private int     _pixelFormat;
    private Pixmap? _pixmap;

    // ========================================================================

    /// <summary>
    /// Initializes a new instance of the <see cref="FileTextureData"/> class.
    /// </summary>
    /// <param name="file"> The file from which the texture data is loaded. </param>
    /// <param name="preloadedPixmap"> The preloaded pixmap to use for the texture data. </param>
    /// <param name="format"> The pixel format to use for the texture data. </param>
    /// <param name="useMipMaps"> Whether to use mipmaps for the texture data. </param>
    public FileTextureData( FileInfo file, Pixmap preloadedPixmap, int format, bool useMipMaps )
    {
        Guard.Against.Null( preloadedPixmap );

        File         = file;
        _pixmap      = preloadedPixmap;
        _pixelFormat = format;

        int bytesPerPixel = 0;

        if ( _pixmap != null )
        {
            // If _pixelFormat is not set, use the pixmap's format.
            if ( _pixelFormat <= 0 )
            {
                _pixelFormat = _pixmap.GetColorFormat();
            }

            bytesPerPixel = PixFormat.BytesPerPixel( _pixmap.GetColorFormat() );
        }

        Setup( preloadedPixmap, bytesPerPixel, false, useMipMaps );
    }

    /// <summary>
    /// Sets up the internal state of the texture data.
    /// </summary>
    /// <param name="pixmap">The pixmap to use.</param>
    /// <param name="bytesPerPixel">The number of bytes per pixel.</param>
    /// <param name="isOwned">Whether the pixmap is owned by this texture data.</param>
    /// <param name="useMipMaps">Whether to use mipmaps.</param>
    private void Setup( Pixmap pixmap, int bytesPerPixel, bool isOwned, bool useMipMaps )
    {
        UseMipMaps    = useMipMaps;
        Width         = pixmap.Width;
        Height        = pixmap.Height;
        BytesPerPixel = bytesPerPixel;
        IsOwned       = isOwned;
    }

    /// <inheritdoc/>
    public override bool IsManaged => true;

    /// <inheritdoc/>
    public override ITextureData.TextureType TextureDataType => ITextureData.TextureType.Pixmap;

    /// <summary>
    /// Prepares the TextureData for a call to <see cref="ITextureData.ConsumePixmap"/> or
    /// <see cref="ITextureData.ConsumeCustomData"/>. This method can be called from a non
    /// OpenGL thread and should thus not interact with OpenGL.
    /// </summary>
    public override void Prepare()
    {
        if ( IsPrepared )
        {
            throw new InvalidOperationException( "Texture is already prepared." );
        }

        if ( _pixmap == null )
        {
            string ext   = File.Extension;
            bool   isCim = ext.Equals( "cim", StringComparison.OrdinalIgnoreCase );

            _pixmap = isCim ? PixmapIO.ReadCIM( File ) : new Pixmap( File );
            IsOwned = true;
        }

        // Resolve basic metadata from the pixmap
        Width  = _pixmap.Width;
        Height = _pixmap.Height;

        if ( ( Width <= 0 ) || ( Height <= 0 ) )
        {
            throw new InvalidOperationException( "Pixmap has invalid dimensions." );
        }

        _pixelFormat = _pixmap.GetColorFormat();

        IsPrepared = true;
    }

    /// <summary>
    /// Returns the <c>Pixmap.Format.XXX</c> of the pixel data.
    /// </summary>
    public override int GetPixelFormat()
    {
        return _pixmap?.GetColorFormat() ?? LughFormat.RGBA8888;
    }

    /// <summary>
    /// Returns the <see cref="Pixmap"/> for upload by Texture.
    /// <para>
    /// A call to <see cref="ITextureData.Prepare"/> must precede a call to this method.
    /// Any internal data structures created in <see cref="ITextureData.Prepare"/>
    /// should be disposed of here.
    /// </para>
    /// </summary>
    /// <returns> the pixmap.</returns>
    public override Pixmap ConsumePixmap()
    {
        if ( !IsPrepared )
        {
            throw new LughRuntimeException( "Call prepare() before calling FetchPixmap()" );
        }

        Pixmap? pixmap = _pixmap;

        if ( pixmap == null )
        {
            throw new LughRuntimeException( "FetchPixmap() resulted in a null Pixmap!" );
        }

        // Transfer ownership to caller and clear internal reference
        _pixmap    = null;
        IsPrepared = false;

        return pixmap;
    }

    /// <returns>
    /// whether the caller of <see cref="ITextureData.ConsumePixmap"/> should dispose the
    /// Pixmap returned by <see cref="ITextureData.ConsumePixmap"/>
    /// </returns>
    public override bool ShouldDisposePixmap()
    {
        return IsOwned;
    }

    /// <summary>
    /// Uploads the pixel data to the OpenGL ES texture. The caller must bind an
    /// OpenGL ES texture. A call to <see cref="ITextureData.Prepare"/> must preceed a call
    /// to this method.
    /// <para>
    /// Any internal data struct.ures created in <see cref="ITextureData.Prepare"/> should be
    /// disposed of here.
    /// </para>
    /// </summary>
    public override void ConsumeCustomData( int target )
    {
        throw new LughRuntimeException( "This TextureData implementation does not upload data itself" );
    }

    /// <summary>
    /// Dumps the internal state of the TextureData to the log.
    /// </summary>
    public override void DebugPrint()
    {
        TraceLog.Debug( $"FileTextureData: {File.Name}" );
        TraceLog.Debug( $"Size           : {Width} x {Height}" );
        TraceLog.Debug( $"IsPrepared     : {IsPrepared}" );
        TraceLog.Debug( $"IsOwned        : {IsOwned}" );
        TraceLog.Debug( $"UseMipMaps     : {UseMipMaps}" );
        TraceLog.Debug( $"PixelFormat    : {_pixelFormat}" );
    }
}

// ============================================================================
// ============================================================================
