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

using LughSharp.Source.Collections;
using LughSharp.Source.Graphics.Utils;
using LughSharp.Source.Scene2D.Utils;

namespace LughSharp.Source.Scene2D.UI;

/// <summary>
/// A group that lays out its children side by side horizontally, with optional
/// wrapping. This can be easier than using <see cref="Table"/> when actors need
/// to be inserted into or removed from the middle of the group.
/// <para>
/// <see cref="Group.Children"/> can be sorted to change the order of the actors
/// <see cref="Actor.SetZIndex(int)"/>. <see cref="InvalidateLayout"/> must be called
/// after changing the children order.
/// </para>
/// <para>
/// The preferred width is the sum of the children's preferred widths plus spacing.
/// The preferred height is the largest preferred height of any child. The preferred
/// size is slightly different when <see cref="Wrap"/> is enabled. The min size
/// is the preferred size and the max size is 0.
/// </para>
/// <para>
/// Widgets are sized using their <see cref="ILayout.GetPrefWidth()"/>, so widgets
/// which return 0 as their preferred width will be given a width of 0 (eg, a label
/// with <see cref="Label.Wrap"/> word wrap} enabled).
/// </para>
/// </summary>
[PublicAPI]
public class HorizontalGroup : WidgetGroup
{
    public bool  Wrap      { get; set; }
    public float Fill      { get; set; }
    public bool  Expand    { get; set; }
    public int   Alignment { get; set; } = Align.Left;
    public float PadTop    { get; set; }
    public float PadLeft   { get; set; }
    public float PadBottom { get; set; }
    public float PadRight  { get; set; }

    /// <summary>
    /// If true, the children will be displayed last to first.
    /// </summary>
    public bool Reverse { get; set; }

    /// <summary>
    /// If true, rows will wrap above the previous rows.
    /// </summary>
    public bool WrapReverse { get; set; }

    /// <summary>
    /// The horizontal space between children.
    /// </summary>
    public float Space { get; set; }

    /// <summary>
    /// The vertical space between rows when wrap is enabled.
    /// </summary>
    public float WrapSpace { get; set; }

    /// <summary>
    /// If true (the default), positions and sizes are rounded to integers.
    /// </summary>
    public bool Round { get; set; } = true;

    // ========================================================================

    private float          _lastPrefHeight;
    private float          _prefHeight;
    private float          _prefWidth;
    private int            _rowAlign;
    private List< float >? _rowSizes; // row width, row height, ...
    private bool           _sizeInvalid = true;

    // ========================================================================

    /// <summary>
    /// Creates a new HorizontalGroup, with Touchable set to ChildrenOnly.
    /// </summary>
    public HorizontalGroup()
    {
        Touchable = Touchable.ChildrenOnly;
    }

    /// <summary>
    /// Invalidates this actor's layout, causing <see cref="ILayout.Layout"/> to happen the
    /// next time <see cref="ILayout.Validate"/> is called. This method should be called when
    /// state changes in the actor that requires a layout but does not change the minimum,
    /// preferred, maximum, or actual size of the actor (meaning it does not affect the
    /// parent actor's layout).
    /// </summary>
    public override void InvalidateLayout()
    {
        base.InvalidateLayout();
        _sizeInvalid = true;
    }

    /// <summary>
    /// Calculates and updates the preferred size of the HorizontalGroup based on its children
    /// and layout constraints such as spacing, padding, wrapping, and rounding. This method
    /// is internally invoked to ensure the size is accurate whenever required.
    /// </summary>
    private void ComputeSize()
    {
        _sizeInvalid = false;
        var children = new SnapshotArrayList< Actor >( Children );

        int n = children.Size;

        _prefHeight = 0;

        if ( Wrap )
        {
            _prefWidth = 0;

            if ( _rowSizes == null )
            {
                _rowSizes = new List< float >();
            }
            else
            {
                _rowSizes.Clear();
            }

            List< float >? rowSizes = _rowSizes;

            float space      = Space;
            float wrapSpace  = WrapSpace;
            float pad        = PadLeft + PadRight;
            float groupWidth = GetWidth() - pad;
            var   x          = 0f;
            var   y          = 0f;
            var   rowHeight  = 0f;
            var   i          = 0;
            var   incr       = 1;

            if ( Reverse )
            {
                i    = n - 1;
                n    = -1;
                incr = -1;
            }

            for ( ; i != n; i += incr )
            {
                Actor child = children.GetAt( i );

                float width;
                float height;

                if ( child is ILayout layout )
                {
                    width = layout.GetPrefWidth();

                    if ( width > groupWidth )
                    {
                        width = Math.Max( groupWidth, layout.GetMinWidth() );
                    }

                    height = layout.GetPrefHeight();
                }
                else
                {
                    width  = child.GetWidth();
                    height = child.GetHeight();
                }

                float incrX = width + ( x > 0 ? space : 0 );

                if ( ( ( x + incrX ) > groupWidth ) && ( x > 0 ) )
                {
                    rowSizes.Add( x );
                    rowSizes.Add( rowHeight );

                    _prefWidth = Math.Max( _prefWidth, x + pad );

                    if ( y > 0 )
                    {
                        y += wrapSpace;
                    }

                    y         += rowHeight;
                    rowHeight =  0;
                    x         =  0;
                    incrX     =  width;
                }

                x         += incrX;
                rowHeight =  Math.Max( rowHeight, height );
            }

            rowSizes.Add( x );
            rowSizes.Add( rowHeight );

            _prefWidth = Math.Max( _prefWidth, x + pad );

            if ( y > 0 )
            {
                y += wrapSpace;
            }

            _prefHeight = Math.Max( _prefHeight, y + rowHeight );
        }
        else
        {
            _prefWidth = PadLeft + PadRight + ( Space * ( n - 1 ) );

            for ( var i = 0; i < n; i++ )
            {
                Actor child = children.GetAt( i );

                if ( child is ILayout layout )
                {
                    _prefWidth  += layout.GetPrefWidth();
                    _prefHeight =  Math.Max( _prefHeight, layout.GetPrefHeight() );
                }
                else
                {
                    _prefWidth  += child.GetWidth();
                    _prefHeight =  Math.Max( _prefHeight, child.GetHeight() );
                }
            }
        }

        _prefHeight += PadTop + PadBottom;

        if ( Round )
        {
            _prefWidth  = MathF.Round( _prefWidth );
            _prefHeight = MathF.Round( _prefHeight );
        }
    }

    /// <summary>
    /// Positions and sizes children of the table using the cell associated with each child.
    /// The values given are the position within the parent and size of the table.
    /// </summary>
    public override void Layout()
    {
        if ( _sizeInvalid )
        {
            ComputeSize();
        }

        if ( Wrap )
        {
            LayoutWrapped();

            return;
        }

        bool  round     = Round;
        int   align     = Alignment;
        float space     = Space;
        float padBottom = PadBottom;
        float fill      = Fill;
        float rowHeight = ( Expand ? GetHeight() : _prefHeight ) - PadTop - padBottom;
        float x         = PadLeft;

        if ( ( align & Align.Right ) != 0 )
        {
            x += GetWidth() - _prefWidth;
        }
        else if ( ( align & Align.Left ) == 0 ) // center
        {
            x += ( GetWidth() - _prefWidth ) / 2;
        }

        float startY;

        if ( ( align & Align.Bottom ) != 0 )
        {
            startY = padBottom;
        }
        else if ( ( align & Align.Top ) != 0 )
        {
            startY = GetHeight() - PadTop - rowHeight;
        }
        else
        {
            startY = padBottom + ( ( GetHeight() - padBottom - PadTop - rowHeight ) / 2 );
        }

        align = _rowAlign;

        var children = new SnapshotArrayList< Actor >( Children );

        var i    = 0;
        int n    = children.Size;
        var incr = 1;

        if ( Reverse )
        {
            i    = n - 1;
            n    = -1;
            incr = -1;
        }

        for ( ; i != n; i += incr )
        {
            Actor child = children.GetAt( i );

            float    width;
            float    height;
            ILayout? layout = null;

            // ReSharper disable once MergeCastWithTypeCheck
            if ( child is ILayout )
            {
                layout = ( ILayout )child;
                width  = layout.GetPrefWidth();
                height = layout.GetPrefHeight();
            }
            else
            {
                width  = child.GetWidth();
                height = child.GetHeight();
            }

            if ( fill > 0 )
            {
                height = rowHeight * fill;
            }

            if ( layout != null )
            {
                height = Math.Max( height, layout.GetMinHeight() );

                float maxHeight = layout.GetMaxHeight();

                if ( ( maxHeight > 0 ) && ( height > maxHeight ) )
                {
                    height = maxHeight;
                }
            }

            float y = startY;

            if ( ( align & Align.Top ) != 0 )
            {
                y += rowHeight - height;
            }
            else if ( ( align & Align.Bottom ) == 0 ) // center
            {
                y += ( rowHeight - height ) / 2;
            }

            if ( round )
            {
                child.SetBounds( MathF.Round( x ),
                                 MathF.Round( y ),
                                 MathF.Round( width ),
                                 MathF.Round( height ) );
            }
            else
            {
                child.SetBounds( x, y, width, height );
            }

            x += width + space;

            if ( layout != null )
            {
                layout.Validate();
            }
        }
    }

    /// <summary>
    /// Adjusts the positioning and layout of child widgets within the horizontal group,
    /// taking into account alignment, padding, spacing, wrapping, row sizes, and other
    /// configuration settings such as reverse and wrapping behavior. The method ensures
    /// that widgets are laid out correctly within the available space, and that the group's
    /// hierarchy is invalidated if necessary.
    /// </summary>
    /// <exception cref="LughRuntimeException">Thrown if internal row size data is null.</exception>
    private void LayoutWrapped()
    {
        float prefHeight = PrefHeight;

        if ( !prefHeight.Equals( _lastPrefHeight ) )
        {
            _lastPrefHeight = prefHeight;
            InvalidateHierarchy();
        }

        int   align      = Alignment;
        bool  round      = Round;
        float space      = Space;
        float fill       = Fill;
        float wrapSpace  = WrapSpace;
        float maxWidth   = _prefWidth - PadLeft - PadRight;
        float rowY       = prefHeight - PadTop;
        float groupWidth = GetWidth();
        float xStart     = PadLeft;
        float x          = 0;
        float rowHeight  = 0;
        float rowDir     = -1;

        if ( _rowSizes is null )
        {
            throw new LughRuntimeException( "_rowSizes cannot be null!" );
        }

        if ( ( align & Align.Top ) != 0 )
        {
            rowY += GetHeight() - prefHeight;
        }
        else if ( ( align & Align.Bottom ) == 0 ) // center
        {
            rowY += ( GetHeight() - prefHeight ) / 2;
        }

        if ( WrapReverse )
        {
            rowY   -= prefHeight + _rowSizes[ 1 ];
            rowDir =  1;
        }

        if ( ( align & Align.Right ) != 0 )
        {
            xStart += groupWidth - _prefWidth;
        }
        else if ( ( align & Align.Left ) == 0 ) // center
        {
            xStart += ( groupWidth - _prefWidth ) / 2;
        }

        groupWidth -= PadRight;
        align      =  _rowAlign;

        List< float >? rowSizes = _rowSizes;
        var            children = new SnapshotArrayList< Actor >( Children );
        var            i        = 0;
        int            n        = children.Size;
        var            incr     = 1;

        if ( Reverse )
        {
            i    = n - 1;
            n    = -1;
            incr = -1;
        }

        for ( var r = 0; i != n; i += incr )
        {
            Actor    child  = children.GetAt( i );
            ILayout? layout = null;

            float width;
            float height;

            // ReSharper disable once MergeCastWithTypeCheck
            if ( child is ILayout )
            {
                layout = ( ILayout )child;
                width  = layout.GetPrefWidth();

                if ( width > groupWidth )
                {
                    width = Math.Max( groupWidth, layout.GetMinWidth() );
                }

                height = layout.GetPrefHeight();
            }
            else
            {
                width  = child.GetWidth();
                height = child.GetHeight();
            }

            if ( ( ( x + width ) > groupWidth ) || ( r == 0 ) )
            {
                r = Math.Min( r,
                              rowSizes.Count - 2 ); // In case an actor changed size without invalidating this layout.
                x = xStart;

                if ( ( align & Align.Right ) != 0 )
                {
                    x += maxWidth - rowSizes[ r ];
                }
                else if ( ( align & Align.Left ) == 0 ) // center
                {
                    x += ( maxWidth - rowSizes[ r ] ) / 2;
                }

                rowHeight = rowSizes[ r + 1 ];

                if ( r > 0 )
                {
                    rowY += wrapSpace * rowDir;
                }

                rowY += rowHeight * rowDir;
                r    += 2;
            }

            if ( fill > 0 )
            {
                height = rowHeight * fill;
            }

            if ( layout != null )
            {
                height = Math.Max( height, layout.GetMinHeight() );

                float maxHeight = layout.GetMaxHeight();

                if ( ( maxHeight > 0 ) && ( height > maxHeight ) )
                {
                    height = maxHeight;
                }
            }

            float y = rowY;

            if ( ( align & Align.Top ) != 0 )
            {
                y += rowHeight - height;
            }
            else if ( ( align & Align.Bottom ) == 0 ) // center
            {
                y += ( rowHeight - height ) / 2;
            }

            if ( round )
            {
                child.SetBounds( MathF.Round( x ),
                                 MathF.Round( y ),
                                 MathF.Round( width ),
                                 MathF.Round( height ) );
            }
            else
            {
                child.SetBounds( x, y, width, height );
            }

            x += width + space;

            if ( layout != null )
            {
                layout.Validate();
            }
        }
    }

    /// <summary>
    /// Calculates and returns the preferred width of the horizontal group.
    /// If wrapping is enabled, the method returns 0. Otherwise, it computes
    /// the size if it is marked as invalid and returns the cached preferred width value.
    /// </summary>
    /// <returns>The preferred width of the horizontal group in units.</returns>
    public override float GetPrefWidth()
    {
        if ( Wrap )
        {
            return 0;
        }

        if ( _sizeInvalid )
        {
            ComputeSize();
        }

        return PrefWidth;
    }

    /// <summary>
    /// Returns the preferred height of the HorizontalGroup.
    /// If the size is invalid, it recalculates the size before returning the result.
    /// </summary>
    /// <returns>The preferred height of the HorizontalGroup.</returns>
    public override float GetPrefHeight()
    {
        if ( _sizeInvalid )
        {
            ComputeSize();
        }

        return PrefHeight;
    }

    /// <summary>
    /// Represents the preferred width of the horizontal group. The value may be
    /// automatically calculated based on the current layout unless explicitly set.
    /// If wrapping is enabled, it returns 0.
    /// </summary>
    public float PrefWidth
    {
        get
        {
            if ( Wrap )
            {
                return 0;
            }

            if ( _sizeInvalid )
            {
                ComputeSize();
            }

            return _prefWidth;
        }
        set => _prefWidth = value;
    }

    /// <summary>
    /// Represents the preferred height of the horizontal group layout.
    /// This value determines the height the layout will aim to take,
    /// accounting for the size of its children and other layout constraints.
    /// </summary>
    public float PrefHeight
    {
        get
        {
            if ( _sizeInvalid )
            {
                ComputeSize();
            }

            return _prefHeight;
        }
        set => _prefHeight = value;
    }

    /// <summary>
    /// If false, the widgets are arranged in a single row and the preferred
    /// width is the widget widths plus spacing.
    /// <para>
    /// If true, the widgets will wrap using the width of the horizontal group.
    /// The preferred width of the group will be 0 as it is expected that something
    /// external will set the width of the group. Widgets are sized to their
    /// preferred width unless it is larger than the group's width, in which case
    /// they are sized to the group's width but not less than their minimum width.
    /// </para>
    /// <para>
    /// Default is false.
    /// </para>
    /// <para>
    /// When wrap is enabled, the group's preferred height depends on the width of
    /// the group. In some cases the parent of the group will need to layout twice:
    /// once to set the width of the group and a second time to adjust to the group's
    /// new preferred height.
    /// </para>
    /// </summary>
    public HorizontalGroup SetWrap( bool wrap = true )
    {
        Wrap = wrap;

        return this;
    }

    /// <summary>
    /// Sets the fill ratio for the children of the HorizontalGroup.
    /// </summary>
    /// <param name="fill">
    /// The fill ratio for the children. A value of 0f will use the preferred width, while
    /// positive values will scale the children proportionally to the available space.
    /// Default is 1.0f.
    /// </param>
    /// <returns>The current HorizontalGroup instance for method chaining.</returns>
    public HorizontalGroup SetFill( float fill = 1f )
    {
        Fill = fill;

        return this;
    }

    /// <summary>
    /// When true and wrap is false, the rows will take up the
    /// entire horizontal group height.
    /// </summary>
    public HorizontalGroup SetExpand( bool expand = true )
    {
        Expand = expand;

        return this;
    }

    /// <summary>
    /// Configures the HorizontalGroup to expand its child widgets and allocate space proportionally based
    /// on the group's total available space, with full utilization of the allocated area.
    /// </summary>
    /// <returns>The current HorizontalGroup instance, allowing for method chaining.</returns>
    public HorizontalGroup Grow()
    {
        Expand = true;
        Fill   = 1;

        return this;
    }

    protected override void DrawDebugBounds( ShapeRenderer shapes )
    {
        base.DrawDebugBounds( shapes );

        if ( !DebugActive )
        {
            return;
        }

        shapes.Set( ShapeRenderer.ShapeRenderType.Lines );

        var stage = GetStage();

        if ( stage != null )
        {
            shapes.Color = stage.DebugColor;
        }

        shapes.Rectangle( GetX() + PadLeft,
                          GetY() + PadBottom,
                          OriginX,
                          OriginY,
                          GetWidth() - PadLeft - PadRight,
                          GetHeight() - PadBottom - PadTop,
                          ScaleX,
                          ScaleY,
                          Rotation );
    }

    // ========================================================================

    #region padding

    /// <summary>
    /// Sets the padTop, padLeft, padBottom, and padRight to the specified value.
    /// </summary>
    /// <param name="pad">The padding value.</param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadding( float pad )
    {
        PadTop    = pad;
        PadLeft   = pad;
        PadBottom = pad;
        PadRight  = pad;

        return this;
    }

    /// <summary>
    /// Sets the padTop, padLeft, padBottom, and padRight to the specified value.
    /// </summary>
    /// <param name="top"> The padding value for the top edge. </param>
    /// <param name="left"> The padding value for the left edge. </param>
    /// <param name="bottom"> The padding value for the bottom edge. </param>
    /// <param name="right"> The padding value for the right edge. </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadding( float top, float left, float bottom, float right )
    {
        PadTop    = top;
        PadLeft   = left;
        PadBottom = bottom;
        PadRight  = right;

        return this;
    }

    /// <summary>
    /// Sets the padding for the top edge.
    /// </summary>
    /// <param name="padTop"> The padding value for the top edge. </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadTop( float padTop )
    {
        PadTop = padTop;

        return this;
    }

    /// <summary>
    /// Sets the padding for the left edge.
    /// </summary>
    /// <param name="padLeft"> The padding value for the left edge. </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadLeft( float padLeft )
    {
        PadLeft = padLeft;

        return this;
    }

    /// <summary>
    /// Sets the padding for the bottom edge.
    /// </summary>
    /// <param name="padBottom"> The padding value for the bottom edge. </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadBottom( float padBottom )
    {
        PadBottom = padBottom;

        return this;
    }

    /// <summary>
    /// Sets the padding for the right edge.
    /// </summary>
    /// <param name="padRight"> The padding value for the right edge. </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetPadRight( float padRight )
    {
        PadRight = padRight;

        return this;
    }

    #endregion padding

    // ========================================================================

    #region alignment

    /// <summary>
    /// Sets the alignment of all widgets within the horizontal group.
    /// <para>
    /// Set to <see cref="Align.Center"/>, <see cref="Align.Left"/>,
    /// <see cref="Align.Right"/>, <see cref="Align.Top"/>,
    /// <see cref="Align.Bottom"/>, or any combination of those.
    /// </para>
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup SetAlign( int align )
    {
        Alignment = align;

        return this;
    }

    /// <summary>
    /// Sets the alignment of all widgets within the horizontal group to
    /// <see cref="Align.Center"/>. This clears any other alignment.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup AlignCenter()
    {
        Alignment = Align.Center;

        return this;
    }

    /// <summary>
    /// Sets <see cref="Align.Top"/> and clears <see cref="Align.Bottom"/> for
    /// the alignment of all widgets within the horizontal group.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup AlignTop()
    {
        Alignment |= Align.Top;
        Alignment &= ~Align.Bottom;

        return this;
    }

    /// <summary>
    /// Sets <see cref="Align.Bottom"/> and clears <see cref="Align.Top"/> for
    /// the alignment of all widgets within the horizontal group.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup AlignBottom()
    {
        Alignment |= Align.Bottom;
        Alignment &= ~Align.Top;

        return this;
    }

    /// <summary>
    /// Sets <see cref="Align.Left"/> and clears <see cref="Align.Right"/> for
    /// the alignment of all widgets within the horizontal group.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup AlignLeft()
    {
        Alignment |= Align.Left;
        Alignment &= ~Align.Right;

        return this;
    }

    /// <summary>
    /// Adds <see cref="Align.Right"/> and clears <see cref="Align.Left"/> for
    /// the alignment of all widgets within the horizontal group.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup AlignRight()
    {
        Alignment |= Align.Right;
        Alignment &= ~Align.Left;

        return this;
    }

    /// <summary>
    /// Sets the horizontal alignment of each row of widgets when <see cref="Wrap"/>
    /// is enabled and sets the vertical alignment of widgets within each row.
    /// </summary>
    /// <param name="rowAlign">
    /// Set to <see cref="Align.Center"/>, <see cref="Align.Left"/>,
    /// <see cref="Align.Right"/>,
    /// <see cref="Align.Top"/>, <see cref="Align.Bottom"/> or any combination of those.
    /// </param>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowAlign( int rowAlign )
    {
        _rowAlign = rowAlign;

        return this;
    }

    /// <summary>
    /// Sets the alignment of widgets within each row to <see cref="Align.Center"/>.
    /// This clears any other alignment.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowCenter()
    {
        _rowAlign = Align.Center;

        return this;
    }

    /// <summary>
    /// Sets <see cref="Align.Top"/> and clears <see cref="Align.Bottom"/> for
    /// the alignment of widgets within each row.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowTop()
    {
        _rowAlign |= Align.Top;
        _rowAlign &= ~Align.Bottom;

        return this;
    }

    /// <summary>
    /// Adds <see cref="Align.Left"/> and clears <see cref="Align.Right"/> for
    /// the alignment of each row of widgets when <see cref="Wrap"/> is enabled.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowLeft()
    {
        _rowAlign |= Align.Left;
        _rowAlign &= ~Align.Right;

        return this;
    }

    /// <summary>
    /// Sets <see cref="Align.Bottom"/> and clears <see cref="Align.Top"/> for
    /// the alignment of widgets within each row.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowBottom()
    {
        _rowAlign |= Align.Bottom;
        _rowAlign &= ~Align.Top;

        return this;
    }

    /// <summary>
    /// Adds <see cref="Align.Right"/> and clears <see cref="Align.Left"/> for
    /// the alignment of each row of widgets when <see cref="Wrap"/> is enabled.
    /// </summary>
    /// <returns>This group for chaining.</returns>
    public HorizontalGroup RowRight()
    {
        _rowAlign |= Align.Right;
        _rowAlign &= ~Align.Left;

        return this;
    }

    #endregion alignment
}

// ============================================================================
// ============================================================================
