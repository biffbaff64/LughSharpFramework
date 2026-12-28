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


namespace LughSharp.Source.Scene2D.UIPanels;

/// <summary>
/// Helper methods for handling UI Panels.
/// </summary>
[PublicAPI]
public abstract class AbstractUIPanelManager
{
    /// <summary>
    /// A container for all currently active panels. Add newly created panels
    /// and they can be updated by <see cref="Update()"/>.
    /// </summary>
    public List< IUIPanel > UIPanels { get; set; } = new();
    
    // ========================================================================

    /// <summary>
    /// Updates all enabled UI panels.
    /// </summary>
    public void Update()
    {
        for ( int i = 0; i < UIPanels.Count; i++ )
        {
            if ( UIPanels[ i ].IsEnabled )
            {
                // Returns TRUE if finished...
                if ( UIPanels[ i ].Update() )
                {
                    UIPanels.RemoveAt( i );
                }
            }
        }
    }

    /// <summary>
    /// Checks if a panel with the given name exists in the <see cref="UIPanels"/> list.
    /// </summary>
    /// <param name="panelName"> The name of the required panel. </param>
    /// <returns> True if the panel exists, false otherwise. </returns>
    public bool PanelExists( string panelName )
    {
        return UIPanels.Any( panel => panel.Name == panelName );
    }
}

// ============================================================================
// ============================================================================

