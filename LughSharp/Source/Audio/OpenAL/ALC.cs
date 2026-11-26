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


namespace LughSharp.Source.Audio.OpenAL;

[PublicAPI]
public class ALC
{
    // ========================================================================

    public static readonly int[] AttrList =
    [
        Frequency,
        Refresh,
        Sync,
        MonoSources,
        StereoSources
    ];

    // ========================================================================

    #region Dll Import Handling

    public const string OpenALDll = "OpenAL";

    #endregion Dll Import Handling

    // ========================================================================

    #region Constants

    public const int False                            = 0;
    public const int True                             = 1;
    public const int Frequency                        = 0x1007;
    public const int Refresh                          = 0x1008;
    public const int Sync                             = 0x1009;
    public const int MonoSources                     = 0x1010;
    public const int StereoSources                   = 0x1011;
    public const int NoError                         = False;
    public const int InvalidDevice                   = 0xA001;
    public const int InvalidContext                  = 0xA002;
    public const int InvalidEnum                     = 0xA003;
    public const int InvalidValue                    = 0xA004;
    public const int OutOfMemory                    = 0xA005;
    public const int DefaultDeviceSpecifier         = 0x1004;
    public const int DeviceSpecifier                 = 0x1005;
    public const int Extensions                       = 0x1006;
    public const int MajorVersion                    = 0x1000;
    public const int MinorVersion                    = 0x1001;
    public const int AttributesSize                  = 0x1002;
    public const int AllAttributes                   = 0x1003;
    public const int DefaultAllDevicesSpecifier    = 0x1012;
    public const int AllDevicesSpecifier            = 0x1013;
    public const int CaptureDeviceSpecifier         = 0x310;
    public const int CaptureDefaultDeviceSpecifier = 0x311;
    public const int EnumCaptureSamples             = 0x312;

    #endregion Constants

    // ========================================================================

    #region Context Management Functions

    public static IntPtr CreateContext( IntPtr device, int[] attrList )
    {
        unsafe
        {
            fixed ( int* arrayPtr = attrList )
            {
                return _createContext( device, new IntPtr( arrayPtr ) );
            }
        }
    }

    [DllImport( OpenALDll, EntryPoint = "alcCreateContext", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _createContext( IntPtr device, IntPtr attrlist );

    // ========================================================================

    public static bool MakeContextCurrent( IntPtr context )
    {
        return _makeContextCurrent( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcMakeContextCurrent", CallingConvention = CallingConvention.Cdecl )]
    private static extern bool _makeContextCurrent( IntPtr context );

    // ========================================================================

    public static void ProcessContext( IntPtr context )
    {
        _processContext( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcProcessContext", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _processContext( IntPtr context );

    // ========================================================================

    public static void SuspendContext( IntPtr context )
    {
        _suspendContext( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcSuspendContext", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _suspendContext( IntPtr context );

    // ========================================================================

    public static void DestroyContext( IntPtr context )
    {
        _destroyContext( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcDestroyContext", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _destroyContext( IntPtr context );

    // ========================================================================

    public static IntPtr GetCurrentContext()
    {
        return _getCurrentContext();
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetCurrentContext", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _getCurrentContext();

    // ========================================================================

    public static IntPtr GetContextsDevice( IntPtr context )
    {
        return _getContextsDevice( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetContextsDevice", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _getContextsDevice( IntPtr context );

    // ========================================================================

    public static IntPtr OpenDevice( string deviceName )
    {
        return _openDevice( deviceName );
    }

    [DllImport( OpenALDll, EntryPoint = "alcOpenDevice", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _openDevice( string deviceName );

    // ========================================================================

    public static void CloseDevice( IntPtr context )
    {
        _closeDevice( context );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCloseDevice", CallingConvention = CallingConvention.Cdecl )]
    private static extern bool _closeDevice( IntPtr device );

    // ========================================================================

    public int GetError( IntPtr device )
    {
        return _getError( device );
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetError", CallingConvention = CallingConvention.Cdecl )]
    private static extern int _getError( IntPtr device );

    // ========================================================================

    public static bool IsExtensionPresent( IntPtr context, string extension )
    {
        return _isExtensionPresent( context, extension );
    }

    [DllImport( OpenALDll, EntryPoint = "alcIsExtensionPresent", CallingConvention = CallingConvention.Cdecl )]
    private static extern bool _isExtensionPresent( IntPtr device, string extname );

    // ========================================================================

    public static IntPtr GetProcAddress( IntPtr context, string procname )
    {
        return _getProcAddress( context, procname );
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetProcAddress", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _getProcAddress( IntPtr device, string funcname );

    // ========================================================================

    public static int GetEnumValue( IntPtr device, string enumname )
    {
        return _getEnumValue( device, enumname );
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetEnumValue", CallingConvention = CallingConvention.Cdecl )]
    private static extern int _getEnumValue( IntPtr device, string enumname );

    #endregion Context Management Functions

    // ========================================================================

    #region Query Functions

    public static string GetString( IntPtr device, int param )
    {
        return Marshal.PtrToStringAnsi( _getString( device, param ) )!;
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetString", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _getString( IntPtr device, int param );

    // ========================================================================

    public void GetIntegerv( IntPtr device, int param, int size, IntPtr data )
    {
        _getIntegerv( device, param, size, data );
    }

    [DllImport( OpenALDll, EntryPoint = "alcGetIntegerv", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _getIntegerv( IntPtr device, int param, int size, IntPtr data );

    #endregion Query Functions

    // ========================================================================

    #region Capture Functions

    public static IntPtr CaptureOpenDevice( string deviceName, uint frequency, int format, int buffersize )
    {
        return _captureOpenDevice( deviceName, frequency, format, buffersize );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCaptureOpenDevice", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _captureOpenDevice( string devicename, uint frequency, int format, int buffersize );

    // ========================================================================

    public static bool CaptureCloseDevice( IntPtr device )
    {
        return _captureCloseDevice( device );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCaptureCloseDevice", CallingConvention = CallingConvention.Cdecl )]
    private static extern bool _captureCloseDevice( IntPtr device );

    // ========================================================================

    public static void CaptureStart( IntPtr device )
    {
        _captureStart( device );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCaptureStart", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _captureStart( IntPtr device );

    // ========================================================================

    public static void CaptureStop( IntPtr device )
    {
        _captureStop( device );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCaptureStop", CallingConvention = CallingConvention.Cdecl )]
    private static extern void _captureStop( IntPtr device );

    // ========================================================================

    public static unsafe void CaptureSamples( IntPtr device, void* buffer, int samples )
    {
        _captureSamples( device, buffer, samples );
    }

    [DllImport( OpenALDll, EntryPoint = "alcCaptureSamples", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _captureSamples( IntPtr device, void* buffer, int samples );

    #endregion Capture Functions

    // ========================================================================
}

// ============================================================================
// ============================================================================