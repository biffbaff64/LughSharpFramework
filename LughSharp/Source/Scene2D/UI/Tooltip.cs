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

using LughSharp.Source.Scene2D.Listeners;

namespace LughSharp.Source.Scene2D.UI;

/// <summary>
/// A listener that shows a tooltip actor when the mouse is over another actor.
/// </summary>
[PublicAPI]
public class Tooltip< T > : InputListener where T : Actor
{
    public Container< T >      Container   { get; set; }
    public TooltipManager< T > Manager     { get; set; }
    public Actor?              TargetActor { get; set; }
    public bool                Instant     { get; set; }
    public bool                Always      { get; set; }

    // ========================================================================

    private readonly Vector2 _tmp = new();

    // ========================================================================

    public Tooltip( T? contents ) : this( contents, new TooltipManager< T >() )
    {
    }

    public Tooltip( T? contents, TooltipManager< T > manager )
    {
        Manager             = manager;
        Container           = new TooltipContainer( this, contents );
        Container.Touchable = Touchable.Disabled;
    }

    public Actor? Actor
    {
        get => Container.GetContainerActor();
        set => Container.SetContainerActor( value as T );
    }

    public override bool OnTouchDown( InputEvent? ev, float x, float y, int pointer, int button )
    {
        if ( Instant )
        {
            Container.BringToFront();

            return false;
        }

        Manager.TouchDown( this );

        return false;
    }

    public override bool OnMouseMoved( InputEvent? ev, float x, float y )
    {
        if ( ( ev?.ListenerActor == null ) || Container.HasParent() )
        {
            return false;
        }

        SetContainerPosition( ev.ListenerActor, x, y );

        return true;
    }

    private void SetContainerPosition( Actor actor, float x, float y )
    {
        if ( actor.GetStage() == null )
        {
            return;
        }

        TargetActor = actor;

        Container.Pack();

        float offsetX = Manager.OffsetX;
        float offsetY = Manager.OffsetY;
        float dist    = Manager.EdgeDistance;

        Vector2 point = actor.LocalToStageCoordinates( _tmp.Set( x + offsetX, y - offsetY - Container.GetHeight() ) );

        if ( point.Y < dist )
        {
            point = actor.LocalToStageCoordinates( _tmp.Set( x + offsetX, y + offsetY ) );
        }

        if ( point.X < dist )
        {
            point.X = dist;
        }

        var actorStage = actor.GetStage();

        if ( actorStage == null )
        {
            TraceLog.Error( "Tooltip actor stage is null" );
        }
        else
        {
            if ( ( point.X + Container.GetWidth() ) > ( actorStage.Width - dist ) )
            {
                point.X = actorStage.Width - dist - Container.GetWidth();
            }

            if ( ( point.Y + Container.GetHeight() ) > ( actorStage.Height - dist ) )
            {
                point.Y = actorStage.Height - dist - Container.GetHeight();
            }
        }

        Container.SetPosition( point.X, point.Y );

        point = actor.LocalToStageCoordinates( _tmp.Set( actor.GetWidth() / 2, actor.GetHeight() / 2 ) );
        point.Sub( Container.GetX(), Container.GetY() );

        Container.SetOrigin( point.X, point.Y );
    }

    public override void EnterActor( InputEvent? ev, float x, float y, int pointer, Actor? fromActor )
    {
        if ( ( pointer != -1 ) || Engine.Input.IsTouched() )
        {
            return;
        }

        Actor? actor = ev?.ListenerActor;

        if ( ( actor == null ) || ( fromActor != null ) && fromActor.IsDescendantOf( actor ) )
        {
            return;
        }

        SetContainerPosition( actor, x, y );

        Manager.Enter( this );
    }

    public override void ExitActor( InputEvent? ev, float x, float y, int pointer, Actor? toActor )
    {
        if ( ( toActor != null ) && toActor.IsDescendantOf( ev?.ListenerActor ) )
        {
            return;
        }

        Hide();
    }

    public void Hide()
    {
        Manager.Hide( this );
    }

    // ========================================================================
    // ========================================================================

    [PublicAPI]
    public class TooltipContainer : Container< T >
    {
        private readonly Tooltip< T > _parent;

        public TooltipContainer( Tooltip< T > parent, T? contents )
            : base( contents )
        {
            _parent = parent;
        }

        public override void Act( float delta )
        {
            base.Act( delta );

            if ( _parent.TargetActor != null && _parent.TargetActor.GetStage() == null )
            {
                RemoveFromParent();
            }
        }
    }
}
