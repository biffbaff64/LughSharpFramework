// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Richard Ikin / Circa64 Software Projects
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

using LughSharp.Source.Graphics.Viewports;

namespace LughSharp.Source.Graphics.Cameras;

/// <summary>
/// Represents an orthographic game camera designed for 2D game applications.
/// This class provides a range of features for managing the game camera's position, zoom level,
/// viewport configurations, and animations such as camera lerp and shake effects. The camera
/// operates within an orthographic projection suitable for 2D rendering.
/// </summary>
/// <remarks>
/// This class ensures flexibility in camera management by supporting multiple viewport types,
/// configurable PPM (Pixels Per Meter) for scaling, and utility methods for smooth transitions
/// and animations. It leverages the <see cref="IGameCamera"/> interface for standard camera functionality
/// and implements <see cref="IDisposable"/> for clean resource management.
/// </remarks>
/// <example>
/// <code>
///     var camera = new OrthographicGameCamera( 480, 270 )
///     {
///         IsInUse  = true,
///         Position = new Vector3( 0, 0, CameraData.DefaultZ )
///     };
///     camera.Update();
/// </code>
/// </example>
/// <seealso cref="IGameCamera"/>
/// <seealso cref="IDisposable"/>
[PublicAPI]
public class OrthographicGameCamera : IGameCamera, IDisposable
{
    /// <summary>
    /// Pixels-per-meter (PPM) value used for scaling the camera's view.
    /// </summary>
    public required float PPM { get; set; }

    /// <summary>
    /// The type of viewport to use for rendering. This determines the size and aspect
    /// ratio of the camera's view.
    /// <para>
    /// Default is <see cref="Viewports.ViewportType.Stretch"/>. Other valid options include:
    /// <see cref="Viewports.ViewportType.Fit"/>, <see cref="Viewports.ViewportType.Extended"/>,
    /// <see cref="Viewports.ViewportType.Fill"/>, <see cref="Viewports.ViewportType.Screen"/>,
    /// and <see cref="Viewports.ViewportType.Scaling"/>.
    /// </para>
    /// </summary>
    public required ViewportType ViewportType { get; set; } = ViewportType.Stretch;

    /// <summary>
    /// The current viewport associated with the GameCamera.
    /// </summary>
    public Viewport? Viewport { get; set; }

    /// <summary>
    /// The underlying <see cref="OrthographicCamera"/> instance used by the GameCamera.
    /// </summary>
    public OrthographicCamera Camera { get; set; }

    /// <summary>
    /// A vector used to define the target position for linear interpolation (lerp) of
    /// the camera's position and zoom.
    /// </summary>
    public Vector3 LerpVector { get; set; }

    public bool    IsInUse          { get; set; }
    public bool    IsLerpingEnabled { get; set; }
    public Vector3 Position         { get; set; }
    public float   DefaultZoom      { get; set; }

    // ========================================================================

    private bool _disposed;

    // ========================================================================

    /// <summary>
    /// Represents a 2D orthographic game camera responsible for managing camera properties
    /// such as position, zoom, and viewport. Provides utilities for animations including
    /// lerp and shake effects, as well as methods for viewport resizing and configuration.
    /// This class implements <see cref="IGameCamera"/> for standardized camera functionality
    /// and <see cref="IDisposable"/> for proper resource management.
    /// <para>
    /// This constructor creates a new instance of <see cref="OrthographicGameCamera"/> with
    /// default values for scene width (<see cref="CameraData.DefaultSceneWidth"/>) and height
    /// (<see cref="CameraData.DefaultSceneHeight"/>), and a PPM value of <see cref="CameraData.DefaultPPM"/>.
    /// </para>
    /// </summary>
    public OrthographicGameCamera()
        : this( CameraData.DefaultSceneWidth, CameraData.DefaultSceneHeight )
    {
    }

    /// <summary>
    /// Represents an orthographic camera used for 2D games, maintaining properties
    /// such as position, zoom, and viewport configurations, alongside utilities for
    /// camera movement, resizing, and animations.
    /// <para>
    /// Note: The scene width and height provided to this constructor will be divided
    /// by the PPM value to determine the camera's viewport dimensions. This allows
    /// the camera to scale to the desired resolution, while maintaining a consistent
    /// aspect ratio. To use pixel-perfect rendering, set the PPM value to 1.0f.
    /// </para>
    /// <para>
    /// Implements <see cref="IGameCamera"/> to provide standard camera functionalities
    /// and supports disposal.
    /// </para>
    /// </summary>
    /// <param name="sceneWidth"> The width of the scene, in pixels. Will be divided by ppm. </param>
    /// <param name="sceneHeight"> The height of the scene, in pixels. Will be divided by ppm. </param>
    /// <param name="viewportType"> The type of viewport to use. </param>
    /// <param name="ppm"> The pixels-per-meter value to use for scaling. </param>
    /// <param name="name"> The name of the camera. </param>
    public OrthographicGameCamera( float sceneWidth,
                                   float sceneHeight,
                                   ViewportType viewportType = ViewportType.Stretch,
                                   float ppm = CameraData.DefaultPPM,
                                   string name = "" )
    {
        IsInUse          = true;
        IsLerpingEnabled = false;
        Position         = Vector3.Zero;
        LerpVector       = Vector3.Zero;
        PPM              = ppm;

        // Create the camera instance.
        Camera = new OrthographicCamera( sceneWidth / ppm, sceneHeight / ppm );
        Camera.SetToOrtho( sceneWidth / ppm, sceneHeight / ppm, false );
        Camera.Name = name;
        Camera.Update();

        // Add the viewport
        switch ( viewportType )
        {
            case ViewportType.Fit:
                SetFitViewport();

                break;

            case ViewportType.Stretch:
                SetStretchViewport();

                break;

            case ViewportType.Extended:
                SetExtendedViewport();

                break;

            case ViewportType.Fill:
                SetFillViewport();

                break;

            case ViewportType.Screen:
                SetScreenViewport();

                break;

            case ViewportType.Scaling:
                SetScalingViewport( Scaling.None );

                break;

            default:
                throw new LughRuntimeException( $"Unknown Viewport Type: {viewportType}" );
        }
    }

    // ========================================================================

    /// <summary>
    /// Sets the position of the camera in the scene by updating the camera's 3D coordinates.
    /// </summary>
    /// <param name="position">
    /// The new position to set for the camera, represented as a <see cref="Vector3"/>.
    /// </param>
    public void SetPosition( Vector3 position )
    {
        SetPosition( position, 0.0f, false );
    }

    /// <summary>
    /// Sets the position of the camera in the scene and adjusts the zoom level.
    /// Updates the camera's position in 3D space while optionally modifying the
    /// zoom factor.
    /// </summary>
    /// <param name="position">
    /// The new position of the camera in 3D space, represented as a <see cref="Vector3"/>.
    /// </param>
    /// <param name="zoom">
    /// The zoom adjustment to apply to the camera. Positive values increase zoom, and
    /// negative values decrease zoom.
    /// </param>
    public void SetPosition( Vector3 position, float zoom )
    {
        SetPosition( position, zoom, false );
    }

    /// <summary>
    /// Sets the position and configuration of the camera in the scene. Updates the
    /// camera's position and zoom settings. Optionally applies a shake effect to
    /// simulate camera movement or vibration, if specified. This does not call
    /// <see cref="Camera.Update"/>, which should be called after setting the position
    /// to ensure the camera is updated.
    /// </summary>
    /// <param name="position">The new position of the camera in 3D space.</param>
    /// <param name="zoom">
    /// The zoom level to apply to the camera. A positive value increases zoom. A
    /// negative value decreases zoom. A zero value leaves the zoom unchanged.
    /// </param>
    /// <param name="shake"> Indicates whether to apply a shake effect to the camera. </param>
    public void SetPosition( Vector3 position, float zoom, bool shake )
    {
        SetPosition( position.X, position.Y, position.Z, zoom, shake );
    }

    /// <summary>
    /// Sets the position and configuration of the camera in the scene. Updates the
    /// camera's position and zoom settings. Optionally applies a shake effect to
    /// simulate camera movement or vibration, if specified. This does not call
    /// <see cref="Camera.Update"/>, which should be called after setting the position
    /// to ensure the camera is updated.
    /// </summary>
    /// <param name="x">The new X position of the camera in 3D space.</param>
    /// <param name="y">The new Y position of the camera in 3D space.</param>
    /// <param name="z">The new Z position of the camera in 3D space.</param>
    /// <param name="zoom">
    /// The zoom level to apply to the camera. A positive value increases zoom. A
    /// negative value decreases zoom. A zero value leaves the zoom unchanged.
    /// Defaults to 0.0f.
    /// </param>
    /// <param name="shake">
    /// Indicates whether to apply a shake effect to the camera. Defaults to false.
    /// </param>
    public void SetPosition( float x, float y, float z, float zoom = 0.0f, bool shake = false )
    {
        if ( IsInUse )
        {
            Camera.Position.X =  x;
            Camera.Position.Y =  y;
            Camera.Position.Z =  z;
            Camera.Zoom       += zoom;

            if ( shake )
            {
                Shake.Update( Engine.DeltaTime );
            }

            Camera.Update();
        }
    }

    /// <summary>
    /// Updates the state of the orthographic game camera. If the camera is currently in use
    /// and a valid <see cref="OrthographicCamera"/> instance is associated, this method
    /// triggers the camera's update logic to refresh its internal state.
    /// </summary>
    public void Update()
    {
        if ( IsInUse )
        {
            Camera.Update();
        }
    }

    /// <summary>
    /// Updates the position of the camera based on the current state.
    /// This method is typically used for internal updates to reposition the camera
    /// when it is active and marked as in use.
    /// </summary>
    public virtual void UpdatePosition( float x = 0, float y = 0 )
    {
        if ( IsInUse )
        {
            Vector3 temp = Camera.Position;

            // a = current camera position
            // b = target
            // a = (b - a) * lerp

            temp.X = Camera.Position.X + ( ( x - Camera.Position.X ) * 0.1f );
            temp.Y = Camera.Position.Y + ( ( y - Camera.Position.Y ) * 0.1f );
            temp.Z = Camera.Position.Z;

            Camera.Position.Set( temp );
            Camera.Update();
        }
    }

    /// <summary>
    /// Updates the camera's zoom level towards a target zoom level at a specified speed.
    /// </summary>
    /// <param name="targetZoom"> The target zoom level to approach. </param>
    /// <param name="speed"> The speed at which the zoom level should approach the target. </param>
    public void UpdateZoom( float targetZoom, float speed )
    {
        if ( Camera.Zoom < targetZoom )
        {
            if ( ( Camera.Zoom += speed ) > targetZoom )
            {
                Camera.Zoom = targetZoom;
            }
        }
        else if ( Camera.Zoom > targetZoom )
        {
            if ( ( Camera.Zoom -= speed ) < targetZoom )
            {
                Camera.Zoom = targetZoom;
            }
        }
    }

    /// <summary>
    /// Smoothly transitions the camera's position towards a target position at a
    /// specified speed.
    /// This method is commonly used for implementing camera movement while maintaining
    /// a smooth interpolation effect.
    /// The interpolation is performed only if the camera is active, lerping is enabled,
    /// and valid vector and camera components exist.
    /// </summary>
    /// <param name="position">The target position to which the camera should move.
    /// </param>
    /// <param name="speed">
    /// The speed of the interpolation, controlling how quickly the camera transitions
    /// towards the target position.
    /// </param>
    public void LerpTo( Vector3 position, float speed )
    {
        if ( IsInUse && IsLerpingEnabled )
        {
            LerpVector.Set( position.X, position.Y, position.Z );

            Camera.Position.Lerp( LerpVector, speed );
            Camera.Update();
        }
    }

    /// <summary>
    /// Smoothly interpolates the camera position, zoom, and applies optional shake
    /// effects. This method is used to transition the camera state to a target
    /// position over a period of time, providing a natural and fluid movement effect.
    /// </summary>
    /// <param name="position">
    /// The target position to interpolate the camera position towards.
    /// </param>
    /// <param name="speed">
    /// The speed of the interpolation. Higher values result in faster transitions.
    /// </param>
    /// <param name="zoom">
    /// The incremental zoom value to apply during the interpolation.
    /// </param>
    /// <param name="shake">
    /// Indicates whether shake effects should be applied during the transition.
    /// </param>
    public void LerpTo( Vector3 position, float speed, float zoom, bool shake )
    {
        if ( IsInUse && IsLerpingEnabled )
        {
            LerpVector.Set( position.X, position.Y, position.Z );

            Camera.Position.Lerp( LerpVector, speed );
            Camera.Zoom += zoom;

            if ( shake )
            {
                Shake.Update( Engine.DeltaTime );
            }

            Camera.Update();
        }
    }

    /// <summary>
    /// Resizes the viewport to the specified width and height.
    /// Optionally centers the camera within the viewport during resizing.
    /// </summary>
    /// <param name="width">The new width of the viewport.</param>
    /// <param name="height">The new height of the viewport.</param>
    /// <param name="centerCamera">
    /// A bool value indicating whether the camera should be centered within
    /// the viewport after resizing.
    /// </param>
    public void ResizeViewport( int width, int height, bool centerCamera = false )
    {
        if ( Viewport == null )
        {
            return;
        }

        Viewport.Update( width, height, centerCamera );
        Camera.Update();
    }

    /// <summary>
    /// Configures the camera to use a stretch viewport, setting the viewport dimensions
    /// and applying the changes. The stretch viewport dynamically scales the camera's
    /// view to fit the available screen space.
    /// <para>
    /// This method creates a new instance of <see cref="StretchViewport"/>, using the camera's
    /// current width, height, and pixels-per-meter (PPM) setting. The viewport is then applied
    /// to synchronize its state.
    /// </para>
    /// </summary>
    public void SetStretchViewport()
    {
        Viewport = new StretchViewport( Camera.ViewportWidth * PPM,
                                        Camera.ViewportHeight * PPM,
                                        Camera );

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    /// <summary>
    /// Configures the camera to use a FitViewport, matching the world dimensions
    /// with the aspect ratio preserved. This viewport ensures that the entire
    /// world is visible within the bounds of the viewport, applying letterboxing
    /// or pillarboxing as needed.
    /// <para>
    /// This method requires the associated OrthographicCamera to be properly
    /// configured, including its viewport dimensions. Without a valid camera,
    /// the operation will not be performed.
    /// </para>
    /// </summary>
    public void SetFitViewport()
    {
        Viewport = new FitViewport( Camera.ViewportWidth * PPM,
                                    Camera.ViewportHeight * PPM,
                                    Camera );

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    /// <summary>
    /// Configures the camera to use an extended viewport, ensuring that the entire virtual
    /// area is visible while maintaining aspect ratio. This viewport type dynamically adjusts
    /// the rendered content to fit the screen dimensions, potentially adding black bars if
    /// needed to preserve the aspect ratio. The extended viewport is created using the
    /// camera's dimensions and pixels-per-meter (PPM) value to define the virtual canvas size.
    /// Modifies the screen bounds and applies the configuration changes to the viewport.
    /// </summary>
    public void SetExtendedViewport()
    {
        Viewport = new ExtendViewport( Camera.ViewportWidth * PPM,
                                       Camera.ViewportHeight * PPM,
                                       Camera );

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    /// <summary>
    /// Configures the camera to use a fill viewport, which scales the game world to completely
    /// fill the available screen space. This may distort the aspect ratio of the game world
    /// if the screen dimensions differ from the game world's aspect ratio.
    /// <para>
    /// Creates an instance of <see cref="FillViewport"/> for the camera and sets its screen
    /// bounds to match the camera's viewport dimensions, scaled by the pixels-per-meter (PPM) value.
    /// Applies the viewport to update the camera's display configuration.
    /// </para>
    /// </summary>
    public void SetFillViewport()
    {
        Viewport = new FillViewport( Camera.ViewportWidth * PPM,
                                     Camera.ViewportHeight * PPM,
                                     Camera );

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    /// <summary>
    /// Configures the current camera instance to use a screen-based viewport, ensuring the viewport
    /// dimensions match the screen resolution. This method initializes a new <see cref="ScreenViewport"/>
    /// and assigns it to the <see cref="Viewport"/> property of the camera. The screen bounds are set
    /// based on the pixel-per-meter (PPM) scaling factor and the camera's viewport dimensions. The
    /// viewport settings are then applied using the configured bounds.
    /// </summary>
    public void SetScreenViewport()
    {
        Viewport = new ScreenViewport();

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    /// <summary>
    /// Configures and applies a scaling viewport for the camera, which adjusts the display
    /// based on a specified scaling strategy. This method updates the viewport dimensions
    /// and applies the changes to synchronize the viewport with the camera and screen bounds.
    /// </summary>
    /// <param name="scaling">
    /// The scaling strategy to be used for the viewport. Determines how the content is scaled
    /// and sized relative to the display area.
    /// </param>
    public void SetScalingViewport( Scaling scaling )
    {
        Viewport = new ScalingViewport( scaling,
                                        Camera.ViewportWidth * PPM,
                                        Camera.ViewportHeight * PPM,
                                        Camera );

        Viewport.SetScreenBounds( 0,
                                  0,
                                  ( int )( Camera.ViewportWidth * PPM ),
                                  ( int )( Camera.ViewportHeight * PPM ) );

        Viewport.Apply();
    }

    // ========================================================================

    /// <summary>
    /// Resets the camera's position and zoom to their default values, ensuring the
    /// camera is centered and updated to reflect these changes. This operation sets
    /// the zoom level to default and clears the position to its zero vector.
    /// </summary>
    public void Reset()
    {
        Camera.Zoom = CameraData.DefaultZoom;
        Camera.Position.SetZero();
        Camera.Update();
    }

    // ========================================================================

    /// <summary>
    /// Gets the zoom level of the orthographic camera.
    /// </summary>
    public float GetCameraZoom()
    {
        return Camera.Zoom;
    }

    /// <summary>
    /// Sets the zoom level of the orthographic camera.
    /// The zoom level directly affects the scale of the view, where higher values
    /// zoom in closer and lower values zoom out. Updating this property recalculates
    /// the camera's view.
    /// </summary>
    public void SetCameraZoom( float zoom )
    {
        Camera.Zoom = zoom;
    }

    /// <summary>
    /// Sets the default zoom level for the camera and updates its current zoom value.
    /// </summary>
    /// <param name="zoom">The zoom level to set as default and apply to the camera.</param>
    public void SetZoomDefault( float zoom )
    {
        Camera.Zoom = zoom;
        DefaultZoom = zoom;
    }

    /// <summary>
    /// Gets the name of the orthographic camera.
    /// </summary>
    public string Name => Camera.Name;

    /// <summary>
    /// Prints debug information about the orthographic camera.
    /// </summary>
    public void DebugPrint()
    {
        TraceLog.Debug( $"Name        : {Name}" );
        TraceLog.Debug( $"PPM         : {PPM}" );
        TraceLog.Debug( $"ViewportType: {ViewportType}" );
        TraceLog.Debug( $"IsInUse     : {IsInUse}" );
        TraceLog.Debug( $"Position    : {Position.ToString()}" );
        TraceLog.Debug( $"Camera.Zoom : {Camera.Zoom}" );
        TraceLog.Debug( $"DefaultZoom : {DefaultZoom}" );
        
        Viewport?.Debug();
    }

    // ========================================================================

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose( true );
        GC.SuppressFinalize( this );
    }

    protected virtual void Dispose( bool disposing )
    {
        if ( !_disposed )
        {
            if ( disposing )
            {
                //TODO:
                Camera     = null!;
                Viewport   = null;
                LerpVector = null!;
            }

            _disposed = true;
        }
    }
}

// ========================================================================
// ========================================================================
