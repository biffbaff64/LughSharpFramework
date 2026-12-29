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

namespace LughSharp.Source.Utils;

/// <summary>
/// Provides a base class for factory implementations that require initialization logic.
/// </summary>
[PublicAPI]
public abstract class ClassFactory
{
    /// <summary>
    /// When implemented in a derived class, performs custom initialization logic.
    /// </summary>
    protected abstract void InitializeInternal();

    /// <summary>
    /// Creates an instance of the specified derived class, calls its initialization logic,
    /// and returns the initialized instance.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the derived class to instantiate. Must inherit from <see cref="ClassFactory"/>
    /// and have a parameterless constructor.
    /// </typeparam>
    /// <returns>
    /// An initialized instance of the specified derived class.
    /// </returns>
    public static T Create< T >() where T : ClassFactory, new()
    {
        var instance = new T();
        instance.InitializeInternal();

        return instance;
    }

    /// <summary>
    /// Creates an instance of a class specified in the provided string.
    /// <code>
    /// var manager = CreateInstance&lt;object&gt;( "LughSharp.Source.Input.ControllerManager" );
    /// </code>
    /// </summary>
    /// <param name="typeName"> A string holding the requested class. </param>
    /// <typeparam name="T">
    /// The type of class requested. Usually 'object', but replace object with a base class
    /// or interface if you have one, so you can use the result without casting.
    /// </typeparam>
    /// <returns> The newly created instance. </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if T is not assignable from typename's Type.
    /// </exception>
    public static T CreateInstance< T >( string typeName ) where T : class
    {
        // Type.GetType only searches the calling assembly and the core library
        // (unless the name is assembly-qualified), so check the loaded assemblies too.
        Type type = Type.GetType( typeName )
                 ?? AppDomain.CurrentDomain.GetAssemblies()
                             .Select( a => a.GetType( typeName ) )
                             .FirstOrDefault( t => t != null )
                 ?? throw new ArgumentException( $"Type not found: {typeName}" );

        if ( !typeof( T ).IsAssignableFrom( type ) )
        {
            throw new ArgumentException( $"{typeName} is not a {typeof( T ).Name}" );
        }

        return ( T )Activator.CreateInstance( type )!;
    }
}

// ========================================================================
// ========================================================================