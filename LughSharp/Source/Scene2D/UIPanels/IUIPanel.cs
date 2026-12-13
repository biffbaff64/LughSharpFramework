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

using LughSharp.Source.Graphics.Images;
using LughSharp.Source.Scene2D.UI;

namespace LughSharp.Source.Scene2D.UIPanels;

[PublicAPI]
public interface IUIPanel
{
    bool           IsEnabled     { get; set; }
    string         Name          { get; set; }
    Table?         Table         { get; set; }
    Skin?          Skin          { get; set; }
    ScrollPane?    ScrollPane    { get; set; }
    TextureRegion? TextureRegion { get; set; }
    LughGameState  PanelState    { get; set; }
    Vec2< float >? Position      { get; set; }

    // ========================================================================

    /// <summary>
    /// Opens the panel. The panel must have been previously created and initialized.
    /// </summary>
    void Open();

    /// <summary>
    /// Closes the panel but does not dispose of the panel.
    /// </summary>
    void Close();

    /// <summary>
    /// Initialises panels which use a <see cref="TextureRegion"/>.
    /// </summary>
    /// <param name="region"> The texture region to use for the panel. </param>
    /// <param name="nameID"> The name ID of the panel. </param>
    /// <param name="args"> Additional arguments for initialization. </param>
    /// <exception cref="LughRuntimeException"></exception>
    void Initialise( TextureRegion? region, string nameID, params object[] args );

    /// <summary>
    /// Initialises panels which use a <see cref="string"/> instead of
    /// a <see cref="TextureRegion"/>.
    /// </summary>
    /// <param name="text"> The text to use for the panel. </param>
    /// <param name="x"> The X position of where to draw the text. </param>
    /// <param name="y"> The Y position of where to draw the text. </param>
    /// <param name="nameID"> The name ID of the panel. </param>
    /// <param name="args"> Additional arguments for initialization. </param>
    void Initialise( string text, int x, int y, string nameID, params object[] args );
    
    /// <summary>
    /// Updates any actions that the panel needs to perform.
    /// </summary>
    /// <returns> <c>true</c> if the panel needs to close, <c>false</c> otherwise. </returns>
    bool Update();

    /// <summary>
    /// Draws the panel.
    /// </summary>
    /// <param name="spriteBatch"> The sprite batch to draw with. </param>
    void Draw( SpriteBatch spriteBatch );

    /// <summary>
    /// Checks if the panel has a name that matches the given name.
    /// </summary>
    /// <param name="name"> The name to check. </param>
    /// <returns>
    /// <c>true</c> if the panel has a name that matches the given name, <c>false</c> otherwise.
    /// </returns>
    bool NameExists( string name );

    /// <summary>
    /// Initialise the movement of the panel, if needed. This is for panels that move onto
    /// the screen in some way.
    /// </summary>
    /// <param name="startXY"> The starting position of the panel. </param>
    /// <param name="distance"> The distance to move the panel, in pixels. </param>
    /// <param name="direction"> The direction to move the panel. </param>
    /// <param name="speed"> The speed at which to move the panel, in pixels per second. </param>
    void SetupMove( Vec2< float > startXY, Vec2< float > distance, Direction direction, Vec2< float > speed );

    /// <summary>
    /// Populates the table with required actors.
    /// </summary>
    void PopulateTable();

    /// <summary>
    /// Sets the position of the panel.
    /// </summary>
    /// <param name="x"> The x-coordinate of the new position. </param>
    /// <param name="y"> The y-coordinate of the new position. </param>
    void SetPosition( float x, float y );

    /// <summary>
    /// Returns the position of the panel.
    /// </summary>
    /// <returns> A <see cref="Vec2{float}"/> holding the position of the panel.</returns>
    Vec2< float > GetPosition();

    /// <summary>
    /// Gets the width, in pixels, of the panel.
    /// </summary>
    int GetWidth();

    /// <summary>
    /// Gets the height, in pixels, of the panel.
    /// </summary>
    int GetHeight();
}

// ============================================================================
// ============================================================================
