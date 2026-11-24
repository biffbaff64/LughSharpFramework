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

namespace LughSharp.Tests;

public class I18NBundleTests
{
    private DirectoryInfo _dir = null!;

    public void SetUp()
    {
        _dir = Directory.CreateTempSubdirectory( "I18NBundleTests" );
    }

    public void TearDown()
    {
        _dir.Delete( true );
        I18NBundle.ExceptionOnMissingKey = true;
    }

    private FileInfo WriteFile( string name, string contents )
    {
        string path = Path.Combine( _dir.FullName, name );

        File.WriteAllText( path, contents, Encoding.UTF8 );

        return new FileInfo( path );
    }

    private static I18NBundle Parse( string text )
    {
        return I18NBundle.CreateBundle( new StringReader( text ), CultureInfo.InvariantCulture );
    }

    // ========================================================================

    public void Parse_HandlesSeparatorsCommentsAndWhitespace()
    {
        I18NBundle bundle = Parse( """
                                   # comment
                                   ! also a comment

                                   a=1
                                   b : 2
                                   c 3
                                      d   =   4 with spaces
                                   empty=
                                   """ );

//        Assert.Multiple( () =>
//        {
//            Assert.That( bundle.Get( "a" ), Is.EqualTo( "1" ) );
//            Assert.That( bundle.Get( "b" ), Is.EqualTo( "2" ) );
//            Assert.That( bundle.Get( "c" ), Is.EqualTo( "3" ) );
//            Assert.That( bundle.Get( "d" ), Is.EqualTo( "4 with spaces" ) );
//            Assert.That( bundle.Get( "empty" ), Is.EqualTo( "" ) );
//            Assert.That( bundle.Keys.Count(), Is.EqualTo( 5 ) );
//        } );
    }

    public void Parse_HandlesEscapesAndContinuations()
    {
        I18NBundle bundle = Parse( "key\\=with\\:seps=value\n" +
                                   "tabs=a\\tb\\nc\n" +
                                   "unicode=caf\\u00e9\n" +
                                   "backslash=c:\\\\temp\n" +
                                   "multi=one \\\n" +
                                   "      two \\\n" +
                                   "      three\n" );

//        Assert.Multiple( () =>
//        {
//            Assert.That( bundle.Get( "key=with:seps" ), Is.EqualTo( "value" ) );
//            Assert.That( bundle.Get( "tabs" ), Is.EqualTo( "a\tb\nc" ) );
//            Assert.That( bundle.Get( "unicode" ), Is.EqualTo( "café" ) );
//            Assert.That( bundle.Get( "backslash" ), Is.EqualTo( "c:\\temp" ) );
//            Assert.That( bundle.Get( "multi" ), Is.EqualTo( "one two three" ) );
//        } );
    }

    public void Parse_LastDuplicateKeyWins()
    {
//        Assert.That( Parse( "a=1\na=2" ).Get( "a" ), Is.EqualTo( "2" ) );
    }

    public void Get_MissingKey_ThrowsOrReturnsMarker()
    {
        I18NBundle bundle = Parse( "a=1" );

//        Assert.Throws< KeyNotFoundException >( () => bundle.Get( "missing" ) );

        I18NBundle.ExceptionOnMissingKey = false;

//        Assert.Multiple( () =>
//        {
//            Assert.That( bundle.Get( "missing" ), Is.EqualTo( "???missing???" ) );
//            Assert.That( bundle.Format( "missing", 1 ), Is.EqualTo( "???missing???" ) );
//        } );
    }

    public void CreateBundle_FallsBackThroughCultureChain()
    {
        FileInfo root = WriteFile( "strings.properties", "hello=Hello\nbye=Goodbye\ncolour=Colour" );
        WriteFile( "strings_fr.properties", "hello=Bonjour\nbye=Au revoir" );
        WriteFile( "strings_fr_CA.properties", "hello=Allô" );

        var bundle = I18NBundle.CreateBundle( root, new CultureInfo( "fr-CA" ) );

//        Assert.Multiple( () =>
//        {
//            Assert.That( bundle.Culture.Name, Is.EqualTo( "fr-CA" ) );
//            Assert.That( bundle.Parent!.Culture.Name, Is.EqualTo( "fr" ) );
//            Assert.That( bundle.Parent!.Parent!.Culture, Is.EqualTo( CultureInfo.InvariantCulture ) );
//            Assert.That( bundle.Parent!.Parent!.Parent, Is.Null );
//
//            Assert.That( bundle.Get( "hello" ), Is.EqualTo( "Allô" ) );
//            Assert.That( bundle.Get( "bye" ), Is.EqualTo( "Au revoir" ) );
//            Assert.That( bundle.Get( "colour" ), Is.EqualTo( "Colour" ) );
//        } );
    }

    public void CreateBundle_SkipsMissingIntermediateFiles()
    {
        FileInfo root = WriteFile( "strings.properties", "hello=Hello" );
        WriteFile( "strings_fr_CA.properties", "hello=Allô" );

        var bundle = I18NBundle.CreateBundle( root, new CultureInfo( "fr-CA" ) );

//        Assert.Multiple( () =>
//        {
//            Assert.That( bundle.Get( "hello" ), Is.EqualTo( "Allô" ) );
//            Assert.That( bundle.Parent!.Culture, Is.EqualTo( CultureInfo.InvariantCulture ) );
//        } );
    }

    public void CreateBundle_NoFilesFound_Throws()
    {
        var root = new FileInfo( Path.Combine( _dir.FullName, "missing.properties" ) );

//        Assert.Throws< FileNotFoundException >( () => I18NBundle.CreateBundle( root, new CultureInfo( "fr" ) ) );
    }

    public void Format_UsesRequestedCulture()
    {
        FileInfo root = WriteFile( "strings.properties", "score=Score: {0:N2}" );

        var en = I18NBundle.CreateBundle( root, new CultureInfo( "en-GB" ) );
        var de = I18NBundle.CreateBundle( root, new CultureInfo( "de-DE" ) );

//        Assert.Multiple( () =>
//        {
//            Assert.That( en.Format( "score", 1234.5 ), Is.EqualTo( "Score: 1,234.50" ) );
//            Assert.That( de.Format( "score", 1234.5 ), Is.EqualTo( "Score: 1.234,50" ) );
//        } );
    }
}

// ============================================================================
// ============================================================================
