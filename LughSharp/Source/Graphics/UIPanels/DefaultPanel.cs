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
using LughSharp.Source.Scene2D.Actions;
using LughSharp.Source.Scene2D.UI;

namespace LughSharp.Source.Graphics.UIPanels;

/// <summary>
/// A default UI panel. This is essentially the base class for all UI panels.
/// </summary>
[PublicAPI]
public class DefaultPanel : IDefaultUIPanel, IDisposable
{
    public bool           IsActive        { get; set; } = false;
    public bool           IsImageDrawable { get; set; } = false;
    public Table?         Table           { get; set; }
    public Skin?          Skin            { get; set; }
    public ScrollPane?    ScrollPane      { get; set; }
    public TextureRegion? TextureRegion   { get; set; }
    public LughGameState  PanelState      { get; set; }
    public string         NameID          { get; set; } = "unnamed";

    private LughGameState  _stateManager = LughGameState.Inactive;
    private Vec2< float >? _position     = new();

    // ========================================================================

    /// <inheritdoc />
    public virtual void Open()
    {
    }

    /// <inheritdoc />
    public virtual void Close()
    {
    }

    /// <inheritdoc />
    public virtual void Initialise( TextureRegion? region, string nameID, params object[] args )
    {
    }

    /// <inheritdoc />
    public virtual bool Update()
    {
        return false;
    }

    /// <inheritdoc />
    public virtual void Draw( SpriteBatch spriteBatch )
    {
    }

    /// <inheritdoc />
    public virtual bool NameExists( string nameID )
    {
        return nameID.Equals( this.NameID );
    }

    /// <inheritdoc />
    public virtual int GetWidth()
    {
        return TextureRegion?.GetRegionWidth() ?? 0;
    }

    /// <inheritdoc />
    public virtual int GetHeight()
    {
        return TextureRegion?.GetRegionHeight() ?? 0;
    }

    /// <inheritdoc />
    public virtual Vec2< float > GetPosition()
    {
        return _position ?? new Vec2< float >();
    }

    /// <inheritdoc />
    public virtual void SetPosition( float x, float y )
    {
        _position?.X = x;
        _position?.Y = y;
    }

    /// <inheritdoc />
    public virtual void SetupMove( Vec2< float > startXY,
                                   Vec2< float > distance,
                                   Direction direction,
                                   Vec2< float > speed )
    {
    }

    /// <inheritdoc />
    public virtual void PopulateTable()
    {
    }

    /// <inheritdoc />
    public virtual void Dispose()
    {
        _position     = null;
        TextureRegion = null;
        Skin          = null;

        if ( Table != null )
        {
            Table.Clear();
            Table.AddAction( SceneActions.RemoveActor() );
            Table = null;
        }

        if ( ScrollPane != null )
        {
            ScrollPane.Clear();
            ScrollPane.AddAction( SceneActions.RemoveActor() );
            ScrollPane = null;
        }
    }
}

// ============================================================================
// ============================================================================
