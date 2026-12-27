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

using System.Collections;

namespace LughSharp.Source.Utils.XML;

/// <summary>
/// Lightweight XML parser. Supports a subset of XML features: elements, attributes,
/// text, predefined entities, CDATA, mixed content. Namespaces are parsed as part of
/// the element or attribute name. Prologs and doctypes are ignored. Only 8-bit character
/// encodings are supported. Input is assumed to be well formed.
/// <para>
/// The default behavior is to parse the XML into a DOM. Extends this class and override
/// methods to perform event driven parsing. When this is done, the parse methods will
/// return null.
/// </para>
/// </summary>
[PublicAPI]
public class XmlReader
{
    private readonly List< Element > _elements   = new( 8 );
    private readonly StringBuilder   _textBuffer = new( 64 );
    private          Element?        _root;
    private          Element?        _current;

    // ========================================================================

    /// <summary>
    /// Parses the specified XML string and returns the root element of the parsed document.
    /// </summary>
    /// <param name="xml">A string containing the XML to parse. Cannot be null.</param>
    /// <returns>
    /// The root <see cref="Element"/> of the parsed XML document, or <c>null</c>
    /// if the input is empty or invalid.
    /// </returns>
    public Element? Parse( string xml )
    {
        char[] data = xml.ToCharArray();

        return Parse( data, 0, data.Length );
    }

    /// <summary>
    /// Parses an element from the specified text reader.
    /// <para>
    /// The method disposes the provided <paramref name="reader"/> after parsing
    /// is complete. The caller should not use the reader after calling this method.
    /// </para>
    /// </summary>
    /// <param name="reader">
    /// The text reader that provides the input data to parse. Cannot be null and must
    /// be positioned at the start of the element to parse.
    /// </param>
    /// <returns>
    /// An <see cref="Element"/> representing the parsed data, or <c>null</c> if no
    /// element could be parsed.
    /// </returns>
    /// <exception cref="SerializationException">
    /// Thrown when an I/O error occurs while reading from the text reader.
    /// </exception>
    public Element? Parse( TextReader reader )
    {
        try
        {
            char[] data   = new char[ 1024 ];
            int    offset = 0;

            while ( true )
            {
                int length = reader.Read( data, offset, data.Length - offset );

                if ( length == 0 )
                {
                    // Check if we reached end of stream
                    if ( reader.Peek() == -1 )
                    {
                        break;
                    }

                    char[] newData = new char[ data.Length * 2 ];

                    Array.Copy( data, 0, newData, 0, data.Length );
                    data = newData;
                }
                else
                {
                    offset += length;
                }
            }

            return Parse( data, 0, offset );
        }
        catch ( IOException ex )
        {
            throw new SerializationException( ex );
        }
        finally
        {
            reader.Dispose();
        }
    }

    /// <summary>
    /// Parses the specified file and returns the corresponding element, or null
    /// if the file is null.
    /// </summary>
    /// <param name="file">The file to parse. If null, the method returns null.</param>
    /// <returns>
    /// An <see cref="Element"/> representing the parsed contents of the file, or
    /// null if <paramref name="file"/> is null.
    /// </returns>
    public Element? Parse( FileInfo? file )
    {
        if ( file == null )
        {
            return null;
        }

        StreamReader reader = file.OpenText();

        return Parse( reader );
    }

    /// <summary>
    /// Parses the input stream and returns the corresponding element, or null
    /// if parsing fails.
    /// </summary>
    /// <param name="input">
    /// The input stream containing the data to parse. The stream must be readable
    /// and positioned at the start of the data to be parsed.
    /// </param>
    /// <returns>
    /// An <see cref="Element"/> representing the parsed data, or <c>null</c> if
    /// the input does not contain a valid element.
    /// </returns>
    /// <exception cref="SerializationException">
    /// Thrown when an I/O error occurs while reading from the input stream.
    /// </exception>
    public Element? Parse( Stream input )
    {
        try
        {
            using ( var reader = new StreamReader( input, Encoding.UTF8 ) )
            {
                return Parse( reader );
            }
        }
        catch ( IOException ex )
        {
            throw new SerializationException( ex );
        }
    }

    /// <summary>
    /// Parses a segment of a character array as XML and returns the root element of
    /// the parsed structure.
    /// </summary>
    /// <param name="data">The character array containing the XML data to parse.</param>
    /// <param name="offset">The zero-based index in the array at which to begin parsing.</param>
    /// <param name="length">
    /// The number of characters to parse from the array, starting at the specified offset.
    /// </param>
    /// <returns>
    /// The root <see cref="Element"/> of the parsed XML structure, or <c>null</c> if the
    /// input does not contain a valid root element.
    /// </returns>
    /// <exception cref="SerializationException">
    /// Thrown if the XML data is malformed, contains unclosed elements, or cannot be parsed
    /// successfully.
    /// </exception>
    public Element? Parse( char[] data, int offset, int length )
    {
        // Discard anything left over from a previous parse which threw.
        _elements.Clear();
        _current = null;
        _root    = null;

        int  pos       = offset;
        int  end       = offset + length;
        bool inContent = false; // True once the first tag or declaration has been read.

        SkipWhitespace( data, ref pos, end );

        while ( pos < end )
        {
            if ( inContent && data[ pos ] != '<' )
            {
                ParseText( data, ref pos, end );
            }
            else
            {
                Expect( data, ref pos, end, '<' );
                ParseMarkup( data, ref pos, end, inContent );
                inContent = true;
            }

            SkipWhitespace( data, ref pos, end );
        }

        if ( _elements.Count != 0 )
        {
            throw new SerializationException( "Error parsing XML, unclosed element: " + _elements[ ^1 ].Name );
        }

        Element? finalRoot = _root;
        _root = null;

        return finalRoot;
    }

    // ========================================================================
    // Parsing helpers. Each one starts at 'pos' and leaves 'pos' just past what
    // it consumed. Running out of input is not an error here: Parse reports any
    // elements which were left open.

    /// <summary>
    /// Parses whatever follows a '&lt;': an end tag, a start tag, or a comment,
    /// CDATA section, prolog or doctype.
    /// </summary>
    private void ParseMarkup( char[] data, ref int pos, int end, bool inContent )
    {
        SkipWhitespace( data, ref pos, end );

        // An end tag is only allowed after some other tag or declaration.
        if ( inContent && pos < end && data[ pos ] == '/' )
        {
            ParseEndTag( data, ref pos, end );

            return;
        }

        int nameStart = pos;

        while ( pos < end && !IsWhitespace( data[ pos ] ) && data[ pos ] is not ('/' or '>') )
        {
            pos++;
        }

        if ( pos == end )
        {
            return; // Input ended part way through a name.
        }

        if ( pos == nameStart )
        {
            throw Error( data, pos, end );
        }

        if ( data[ nameStart ] is '?' or '!' )
        {
            SkipDeclaration( data, nameStart, ref pos, end );

            return;
        }

        Open( new string( data, nameStart, pos - nameStart ) );
        ParseAttributes( data, ref pos, end );
    }

    /// <summary>
    /// Parses the attributes of a start tag, up to and including its '&gt;' or '/&gt;'.
    /// </summary>
    private void ParseAttributes( char[] data, ref int pos, int end )
    {
        while ( pos < end )
        {
            bool separated = SkipWhitespace( data, ref pos, end );

            if ( pos == end )
            {
                return;
            }

            switch ( data[ pos ] )
            {
                case '>':
                    pos++;

                    return;

                case '/':
                    pos++;
                    SkipWhitespace( data, ref pos, end );

                    if ( pos < end )
                    {
                        Expect( data, ref pos, end, '>' );
                        Close();
                    }

                    return;
            }

            // Attributes must be separated by whitespace.
            if ( !separated || data[ pos ] == '=' )
            {
                throw Error( data, pos, end );
            }

            ParseAttribute( data, ref pos, end );
        }
    }

    /// <summary>
    /// Parses a single <c>name="value"</c> or <c>name='value'</c> pair.
    /// </summary>
    private void ParseAttribute( char[] data, ref int pos, int end )
    {
        int nameStart = pos;

        while ( pos < end && !IsWhitespace( data[ pos ] ) && data[ pos ] is not ('/' or '>' or '=') )
        {
            pos++;
        }

        int nameEnd = pos;

        SkipWhitespace( data, ref pos, end );

        if ( pos == end )
        {
            return;
        }

        Expect( data, ref pos, end, '=' );
        SkipWhitespace( data, ref pos, end );

        if ( pos == end )
        {
            return;
        }

        char quote = data[ pos ];

        if ( quote is not ('"' or '\'') )
        {
            throw Error( data, pos, end );
        }

        int valueStart = ++pos;

        while ( pos < end && data[ pos ] != quote )
        {
            pos++;
        }

        if ( pos == end )
        {
            return;
        }

        string name = new( data, nameStart, nameEnd - nameStart );

        Attribute( name, DecodeText( data, valueStart, pos ) );
        pos++; // Closing quote.
    }

    /// <summary>
    /// Parses an end tag, starting at its '/'. The name is not checked against
    /// the element being closed.
    /// </summary>
    private void ParseEndTag( char[] data, ref int pos, int end )
    {
        int nameStart = ++pos;

        while ( pos < end && data[ pos ] != '>' )
        {
            pos++;
        }

        if ( pos == end )
        {
            return;
        }

        // Reject "</>", and end tags with no element left to close.
        if ( pos == nameStart || _elements.Count == 0 )
        {
            throw Error( data, pos, end );
        }

        pos++;
        Close();
    }

    /// <summary>
    /// Handles tags starting with '!' or '?'. CDATA content is added as text,
    /// everything else is ignored.
    /// </summary>
    private void SkipDeclaration( char[] data, int start, ref int pos, int end )
    {
        ReadOnlySpan< char > tag = data.AsSpan( start, end - start );

        if ( tag.StartsWith( "![CDATA[" ) )
        {
            int contentStart = start + "![CDATA[".Length;

            pos = contentStart;
            int contentEnd = SkipPast( data, ref pos, end, "]]>" );

            Text( new string( data, contentStart, contentEnd - contentStart ) );
        }
        else if ( tag.StartsWith( "!--" ) )
        {
            pos = start + "!--".Length;
            SkipPast( data, ref pos, end, "-->" );
        }
        else
        {
            SkipPast( data, ref pos, end, ">" );
        }
    }

    /// <summary>
    /// Reads text content up to the next '&lt;'. Text which is not followed by
    /// another tag is discarded.
    /// </summary>
    private void ParseText( char[] data, ref int pos, int end )
    {
        int start = pos;

        while ( pos < end && data[ pos ] != '<' )
        {
            pos++;
        }

        if ( pos < end )
        {
            Text( DecodeText( data, start, pos ) );
        }
    }

    /// <summary>
    /// Returns the text in the range [start, end), with trailing whitespace removed
    /// and entities replaced. Unrecognised entities are replaced by their name.
    /// </summary>
    private string DecodeText( char[] data, int start, int end )
    {
        while ( end > start && data[ end - 1 ] is ' ' or '\t' or '\n' or '\r' )
        {
            end--;
        }

        _textBuffer.Clear();

        int copied = start; // Everything before this is already in the buffer.
        int pos    = start;

        while ( pos < end )
        {
            if ( data[ pos++ ] != '&' )
            {
                continue;
            }

            int semicolon = Array.IndexOf( data, ';', pos, end - pos );

            if ( semicolon < 0 )
            {
                break;
            }

            string name = new( data, pos, semicolon - pos );

            _textBuffer.Append( data, copied, pos - 1 - copied ).Append( Entity( name ) ?? name );
            copied = pos = semicolon + 1;
        }

        return _textBuffer.Append( data, copied, end - copied ).ToString();
    }

    /// <summary>
    /// Moves past the next occurrence of <paramref name="terminator"/> and returns
    /// the index at which it starts.
    /// </summary>
    private static int SkipPast( char[] data, ref int pos, int end, string terminator )
    {
        int found = pos <= end ? data.AsSpan( pos, end - pos ).IndexOf( terminator ) : -1;

        if ( found < 0 )
        {
            throw new SerializationException( "Error parsing XML, missing: " + terminator );
        }

        int index = pos + found;
        pos = index + terminator.Length;

        return index;
    }

    private static bool IsWhitespace( char c ) => c is ' ' or >= '\t' and <= '\r';

    /// <summary>
    /// Skips any whitespace, returning true if there was some.
    /// </summary>
    private static bool SkipWhitespace( char[] data, ref int pos, int end )
    {
        int start = pos;

        while ( pos < end && IsWhitespace( data[ pos ] ) )
        {
            pos++;
        }

        return pos > start;
    }

    private static void Expect( char[] data, ref int pos, int end, char expected )
    {
        if ( data[ pos ] != expected )
        {
            throw Error( data, pos, end );
        }

        pos++;
    }

    private static SerializationException Error( char[] data, int pos, int end )
    {
        int line = data.AsSpan( 0, pos ).Count( '\n' ) + 1;

        return new SerializationException( "Error parsing XML on line " + line + " near: " +
                                           new string( data, pos, Math.Min( 32, end - pos ) ) );
    }

    // ========================================================================

    /// <summary>
    /// Opens a new element with the specified name and adds it as a child of the current element.
    /// </summary>
    /// <param name="name">The name of the element to open. Cannot be null or empty.</param>
    protected virtual void Open( string name )
    {
        var child = new Element( name, _current );

        _current?.AddChild( child );

        _elements.Add( child );
        _current = child;
    }

    /// <summary>
    /// Sets an attribute with the specified name and value on the current element.
    /// </summary>
    /// <param name="name">The name of the attribute to set. Cannot be null.</param>
    /// <param name="value">The value to assign to the attribute. Cannot be null.</param>
    /// <exception cref="LughRuntimeException">Thrown if either the attribute name or value is null.</exception>
    protected virtual void Attribute( string? name, string? value )
    {
        if ( name == null || value == null )
        {
            throw new LughRuntimeException( $"Invalid attribute name or value: {name}, {value}" );
        }

        _current?.SetAttribute( name, value );
    }

    /// <summary>
    /// Resolves a named or numeric XML entity to its corresponding character representation.
    /// <para>
    /// Supports standard XML entities as well as hexadecimal numeric character references.
    /// Returns null for unrecognized entity names.
    /// </para>
    /// </summary>
    /// <param name="name">
    /// The name of the XML entity to resolve. This can be a standard entity name such as
    /// "lt", "gt", "amp", "apos", or "quot", or a numeric character reference in the form
    /// "#xNNNN" (hexadecimal).
    /// </param>
    /// <returns>
    /// A string containing the character represented by the specified entity name, or null
    /// if the entity name is not recognized.
    /// </returns>
    protected virtual string? Entity( string name )
    {
        if ( name == "lt" )
        {
            return "<";
        }

        if ( name == "gt" )
        {
            return ">";
        }

        if ( name == "amp" )
        {
            return "&";
        }

        if ( name == "apos" )
        {
            return "'";
        }

        if ( name == "quot" )
        {
            return "\"";
        }

        return name.StartsWith( "#x" )
                   ? ( ( char )Convert.ToInt32( name.Substring( 2 ), 16 ) ).ToString()
                   : null;
    }

    /// <summary>
    /// Appends the specified text to the current element's text content.
    /// </summary>
    /// <param name="text">
    /// The text to append to the current element. Can be null, in which case no text
    /// is added.
    /// </param>
    protected virtual void Text( string? text )
    {
        string? existing = _current?.Text;
        _current?.Text = existing != null ? existing + text : text;
    }

    /// <summary>
    /// Closes the current element and updates the internal state to reflect the
    /// parent element.
    /// <para>
    /// This method is intended to be overridden in derived classes to provide custom
    /// behavior when closing an element. After calling this method, the current element
    /// is set to the previous element in the stack, or null if no elements remain.
    /// </para>
    /// </summary>
    protected virtual void Close()
    {
        _root = _elements[ _elements.Count - 1 ];
        _elements.RemoveAt( _elements.Count - 1 );
        _current = _elements.Count > 0 ? _elements[ _elements.Count - 1 ] : null;
    }

    // ========================================================================
    // ========================================================================

    /// <summary>
    /// Represents a hierarchical element with a name, optional text content, attributes,
    /// and child elements.
    /// <para>
    /// The Element class provides methods for managing attributes and child elements,
    /// supporting hierarchical data structures similar to XML or HTML. Elements can be
    /// nested, queried by name, and traversed recursively.
    /// <para>
    /// <b>
    /// This class is not thread-safe; concurrent access should be synchronized externally
    /// if needed.
    /// </b>
    /// </para>
    /// </para>
    /// </summary>
    [PublicAPI]
    public class Element : IEnumerable
    {
        public string  Name { get; }
        public string? Text { get; set; }

        // ====================================================================

        private Dictionary< string, string? >? _attributes;
        private List< Element? >?              _children;
        private Element?                       _parent;

        // ====================================================================

        /// <summary>
        /// Initializes a new instance of the Element class with the specified name and
        /// optional parent element.
        /// </summary>
        /// <param name="name">The name of the element. <b>Cannot be null.</b></param>
        /// <param name="parent">
        /// The parent element of this element, or null if the element has no parent.
        /// </param>
        public Element( string name, Element? parent )
        {
            Name    = name;
            _parent = parent;
        }

        /// <summary>
        /// Returns the attribute with the given name, or null if it doesn't exist.
        /// An exception is thrown if the attribute doesn't exist.
        /// </summary>
        /// <param name="name"> The name of the requested attribute. </param>
        /// <exception cref="Exception"> If the attribute doesn't exist. </exception>
        public string? GetAttribute( string name )
        {
            if ( _attributes == null || !_attributes.TryGetValue( name, out string? value ) )
            {
                throw new Exception( $"Element {Name} doesn't have attribute: {name}" );
            }

            return value;
        }

        /// <summary>
        /// Returns the attribute with the given name, or the given default value if
        /// it doesn't exist.'
        /// </summary>
        /// <param name="name"> The name of the requested attribute. </param>
        /// <param name="defaultValue">
        /// The default value to return if the attribute doesn't exist.
        /// </param>
        /// <returns>
        /// A string representation of the attribute, or the provided default value.
        /// </returns>
        public string? GetAttribute( string name, string? defaultValue )
        {
            if ( _attributes == null )
            {
                return defaultValue;
            }

            string? value = defaultValue;

            if ( _attributes.TryGetValue( name, out string? attribute ) )
            {
                value = attribute;
            }

            return value;
        }

        /// <summary>
        /// Sets the attribute with the given name to the given value.
        /// </summary>
        /// <param name="name"> The attribute name to set. </param>
        /// <param name="value"> The attribute value to set. </param>
        public void SetAttribute( string name, string value )
        {
            _attributes ??= new Dictionary< string, string? >();

            _attributes[ name ] = value;
        }

        /// <summary>
        /// Retrieves the child element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the child element to retrieve.</param>
        /// <returns>
        /// The child element at the specified index, or null if the element at that
        /// index is null.
        /// </returns>
        /// <exception cref="Exception">Thrown if this element has no children.</exception>
        public Element? GetChild( int index )
        {
            return _children == null
                       ? throw new Exception( "This element has no children" )
                       : _children[ index ];
        }

        /// <summary>
        /// Retrieves the first child element with the specified name.
        /// </summary>
        /// <param name="name">
        /// The name of the child element to locate. The comparison is case-sensitive.
        /// </param>
        /// <returns>
        /// The first child element whose name matches the specified value, or null if
        /// no such child exists.
        /// </returns>
        public Element? GetChildByName( string name )
        {
            if ( _children == null )
            {
                return null;
            }

            foreach ( Element? e in _children )
            {
                if ( e?.Name == name )
                {
                    return e;
                }
            }

            return null;
        }

        /// <summary>
        /// Searches for a child element with the specified name, recursively traversing
        /// all descendant elements.
        /// <para>
        /// The search includes all direct and indirect children of the current element. If
        /// multiple elements share the same name, the first one encountered in a depth-first
        /// traversal is returned.
        /// </para>
        /// </summary>
        /// <param name="name">
        /// The name of the child element to search for. The comparison is case-sensitive.
        /// </param>
        /// <returns>
        /// The first child element with the specified name, or null if no such element is found.
        /// </returns>
        public Element? GetChildByNameRecursive( string name )
        {
            if ( _children == null )
            {
                return null;
            }

            foreach ( Element? element in _children )
            {
                if ( element == null )
                {
                    continue;
                }

                if ( element.Name.Equals( name ) )
                {
                    return element;
                }

                Element? found = element.GetChildByNameRecursive( name );

                if ( found != null )
                {
                    return found;
                }
            }

            return null;
        }

        /// <summary>
        /// Determines whether a child element with the specified name exists.
        /// </summary>
        /// <param name="name">
        /// The name of the child element to locate. <b>Cannot be null.</b>
        /// </param>
        /// <returns>
        /// <c>true</c> if a child element with the specified name exists; otherwise <c>false.</c>
        /// </returns>
        public bool HasChild( string name )
        {
            if ( _children == null )
            {
                return false;
            }

            return GetChildByName( name ) != null;
        }

        /// <summary>
        /// Determines whether a child with the specified name exists in the current node or
        /// any of its descendants.
        /// </summary>
        /// <param name="name">
        /// The name of the child to search for. The comparison may be case-sensitive depending
        /// on implementation.
        /// </param>
        /// <returns>
        /// true if a child with the specified name exists in the current node or any descendant;
        /// otherwise, false.
        /// </returns>
        public bool HasChildRecursive( string name )
        {
            if ( _children == null )
            {
                return false;
            }

            return GetChildByNameRecursive( name ) != null;
        }

        /// <summary>
        /// Retrieves a list of child elements whose names match the specified value.
        /// </summary>
        /// <param name="name">
        /// The name to match against the child elements' names. The comparison is case-sensitive.
        /// </param>
        /// <returns>
        /// A list of child elements with names equal to the specified value. The list is empty
        /// if no matching children are found.
        /// </returns>
        public List< Element? > GetChildrenByName( string name )
        {
            var result = new List< Element? >();

            if ( _children == null )
            {
                return result;
            }

            foreach ( Element? child in _children )
            {
                if ( child?.Name != null )
                {
                    if ( child.Name.Equals( name ) )
                    {
                        result.Add( child );
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Retrieves all descendant elements with the specified name, searching recursively
        /// through the element hierarchy.
        /// </summary>
        /// <param name="name">
        /// The name of the elements to search for. The comparison may be case-sensitive
        /// depending on implementation.
        /// </param>
        /// <returns>
        /// A list of elements that match the specified name. The list is empty if no matching
        /// elements are found.
        /// </returns>
        public List< Element? > GetChildrenByNameRecursive( string name )
        {
            var result = new List< Element? >();

            GetChildrenByNameRecursive( name, result );

            return result;
        }

        /// <summary>
        /// Recursively searches for all child elements with the specified name and adds
        /// them to the provided result list.
        /// <para>
        /// This method traverses the entire hierarchy of child elements, adding each element
        /// whose name matches the specified value to the result list. The search includes all
        /// descendants, not just immediate children.
        /// </para>
        /// </summary>
        /// <param name="name">
        /// The name of the child elements to search for. Comparison is case-sensitive.
        /// </param>
        /// <param name="result">
        /// A list to which matching child elements will be added. <b>Must not be null.</b>
        /// </param>
        private void GetChildrenByNameRecursive( string name, List< Element? > result )
        {
            if ( _children == null )
            {
                return;
            }

            foreach ( Element? child in _children )
            {
                if ( child?.Name != null )
                {
                    if ( child.Name.Equals( name ) )
                    {
                        result.Add( child );
                    }
                }

                child?.GetChildrenByNameRecursive( name, result );
            }
        }

        /// <summary>
        /// Adds the specified child element to the current element's collection of children.
        /// </summary>
        /// <param name="element">
        /// The child <see cref="Element"/> to add. <b>Cannot be null.</b>
        /// </param>
        public void AddChild( Element element )
        {
            _children ??= new List< Element? >( 8 );

            _children.Add( element );
        }

        /// <summary>
        /// Retrieves the value of the specified attribute as a floating-point number.
        /// </summary>
        /// <param name="name">
        /// The name of the attribute to retrieve. <b>Cannot be null.</b>
        /// </param>
        /// <param name="defaultValue">
        /// The value to return if the attribute is not found or cannot be parsed as a float.
        /// </param>
        /// <returns>
        /// The floating-point value of the specified attribute, or the specified default
        /// value if the attribute is missing or not a valid float.
        /// </returns>
        public float GetFloatAttribute( string name, float defaultValue = 0 )
        {
            return float.TryParse( GetAttribute( name, string.Empty ), out float res )
                       ? res
                       : defaultValue;
        }

        /// <summary>
        /// Gets the value of the specified attribute as an integer, or returns a default
        /// value if the attribute is missing or cannot be parsed.
        /// </summary>
        /// <param name="name">The name of the attribute to retrieve.</param>
        /// <param name="defaultValue">
        /// The value to return if the attribute is not found or cannot be converted to an
        /// integer. The default is 0.
        /// </param>
        /// <returns>
        /// The integer value of the specified attribute, or the specified default value if
        /// the attribute is missing or not a valid integer.
        /// </returns>
        public int GetIntAttribute( string name, int defaultValue = 0 )
        {
            return int.TryParse( GetAttribute( name, string.Empty ), out int res )
                       ? res
                       : defaultValue;
        }

        /// <summary>
        /// Retrieves the value of the specified attribute as an unsigned integer.
        /// </summary>
        /// <param name="name">
        /// The name of the attribute to retrieve. <b>Cannot be null or empty.</b>
        /// </param>
        /// <param name="defaultValue">
        /// The value to return if the attribute is not found or cannot be parsed as an
        /// unsigned integer. The default is 0.
        /// </param>
        /// <returns>
        /// The value of the attribute converted to an unsigned integer, or the specified
        /// default value if the attribute is missing or not a valid unsigned integer.
        /// </returns>
        public uint GetUIntAttribute( string name, uint defaultValue = 0 )
        {
            return uint.TryParse( GetAttribute( name, string.Empty ), out uint res )
                       ? res
                       : defaultValue;
        }

        /// <summary>
        /// Retrieves the value of the specified attribute or child element by name, returning
        /// a default value if not found.
        /// <para>
        /// If an attribute with the specified name exists, its value is returned. If not, the
        /// method searches for a child element with the given name and returns its text content.
        /// If neither is found, the specified default value is returned. Attribute values take
        /// precedence over child element values.
        /// </para>
        /// </summary>
        /// <param name="name">
        /// The name of the attribute or child element to retrieve the value for.
        /// <b>Cannot be null.</b>
        /// </param>
        /// <param name="defaultValue">
        /// The value to return if the specified attribute or child element is not found.
        /// <b>Can be null.</b>
        /// </param>
        /// <returns>
        /// The value of the specified attribute or child element if found; otherwise, the value
        /// of <paramref name="defaultValue"/>.
        /// </returns>
        public string? Get( string name, string? defaultValue = "" )
        {
            string? value;

            if ( _attributes != null )
            {
                value = _attributes[ name ];

                if ( value != null )
                {
                    return value;
                }
            }

            Element? child = GetChildByName( name );

            if ( child == null )
            {
                return defaultValue;
            }

            value = child.Text;

            return value ?? defaultValue;
        }

        /// <summary>
        /// Returns true if the element has an attribute with the given name.
        /// </summary>
        public bool HasAttribute( string name )
        {
            return _attributes?.ContainsKey( name ) ?? false;
        }

        /// <summary>
        /// Removes the child element at the specified index from the collection of children.
        /// </summary>
        /// <param name="index">
        /// The zero-based index of the child element to remove. Must be within the valid
        /// range of the collection.
        /// </param>
        public void RemoveChild( int index )
        {
            _children?.RemoveAt( index );
        }

        /// <summary>
        /// Removes the specified child element from the collection of children.
        /// </summary>
        /// <param name="element">
        /// The child element to remove. If the element is not present in the collection,
        /// no action is taken. Can be null.
        /// </param>
        public void RemoveChild( Element? element )
        {
            _children?.Remove( element );
        }

        /// <summary>
        /// Removes this element from its parent collection or container.
        /// </summary>
        /// <para>If the element does not have a parent, this method has no effect.</para>
        public void Remove()
        {
            _parent?.RemoveChild( this );
        }

        /// <summary>
        /// Gets the number of child elements contained in this instance.
        /// </summary>
        /// <returns>The number of child elements. Returns 0 if there are no children.</returns>
        public int GetChildCount()
        {
            return _children?.Count ?? 0;
        }

        // ====================================================================

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator" /> object that can be
        /// used to iterate through the collection.
        /// </returns>
        public IEnumerator GetEnumerator()
        {
            return _children?.GetEnumerator() ?? Enumerable.Empty< Element? >().GetEnumerator();
        }

        // ====================================================================

        /// <summary>
        /// Returns a string that represents the current object.
        /// </summary>
        /// <returns>A string that represents the current object.</returns>
        public override string ToString()
        {
            return ToString( string.Empty );
        }

        /// <summary>
        /// Returns a string that represents the current element and its children in XML format,
        /// using the specified indentation for formatting.
        /// <para>
        /// The output includes all attributes and child elements recursively, with each level
        /// indented according to the provided string. If the element has no children or text
        /// 0content, a self-closing tag is used.
        /// </para>
        /// </summary>
        /// <param name="indent">
        /// The string to use for indenting each level of the XML output. Typically consists
        /// of whitespace characters such as spaces or tabs.
        /// </param>
        /// <returns>
        /// A string containing the XML representation of the element, including its attributes,
        /// text content, and child elements, formatted with the specified indentation.
        /// </returns>
        public string ToString( string indent )
        {
            var sb = new StringBuilder();
            sb.Append( indent ).Append( '<' ).Append( Name );

            if ( _attributes != null )
            {
                foreach ( KeyValuePair< string, string? > entry in _attributes )
                {
                    sb.Append( ' ' ).Append( entry.Key ).Append( "=\"" ).Append( entry.Value ).Append( '\"' );
                }
            }

            if ( _children == null && string.IsNullOrEmpty( Text ) )
            {
                sb.Append( "/>" );
            }
            else
            {
                sb.Append( ">\n" );
                string childIndent = indent + "\t";

                if ( !string.IsNullOrEmpty( Text ) )
                {
                    sb.Append( childIndent ).Append( Text ).Append( '\n' );
                }

                if ( _children != null )
                {
                    foreach ( Element? child in _children )
                    {
                        sb.Append( child?.ToString( childIndent ) ).Append( '\n' );
                    }
                }

                sb.Append( indent ).Append( "</" ).Append( Name ).Append( '>' );
            }

            return sb.ToString();
        }
    }
}

// ============================================================================
// ============================================================================
