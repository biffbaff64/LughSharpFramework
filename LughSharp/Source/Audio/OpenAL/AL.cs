// /////////////////////////////////////////////////////////////////////////////
//  MIT License
// 
//  Copyright (c) 2024 Circa64 Software Projects / Richard Ikin.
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

namespace LughSharp.Source.Audio.OpenAL;

[PublicAPI]
public static class AL
{
    // ========================================================================

    #region Dll Import Handling

    public const string OpenALDll = "OpenAL";

    #endregion Dll Import Handling

    // ========================================================================

    #region Constants

    public const int None                    = 0;
    public const int False                   = 0;
    public const int True                    = 1;
    public const int SourceRelative          = 0x202;
    public const int ConeInnerAngle          = 0x1001;
    public const int ConeOuterAngle          = 0x1002;
    public const int Pitch                   = 0x1003;
    public const int Position                = 0x1004;
    public const int Direction               = 0x1005;
    public const int Velocity                = 0x1006;
    public const int Looping                 = 0x1007;
    public const int Buffer                  = 0x1009;
    public const int Gain                    = 0x100A;
    public const int MinGain                 = 0x100D;
    public const int MaxGain                 = 0x100E;
    public const int Orientation             = 0x100F;
    public const int SourceState             = 0x1010;
    public const int Initial                 = 0x1011;
    public const int Playing                 = 0x1012;
    public const int Paused                  = 0x1013;
    public const int Stopped                 = 0x1014;
    public const int BuffersQueued           = 0x1015;
    public const int BuffersProcessed        = 0x1016;
    public const int SecOffset               = 0x1024;
    public const int SampleOffset            = 0x1025;
    public const int ByteOffset              = 0x1026;
    public const int SourceType              = 0x1027;
    public const int Static                  = 0x1028;
    public const int Streaming               = 0x1029;
    public const int Undetermined            = 0x1030;
    public const int DirectChannelsSoft      = 0x1033;
    public const int FormatMono8             = 0x1100;
    public const int FormatMono16            = 0x1101;
    public const int FormatStereo8           = 0x1102;
    public const int FormatStereo16          = 0x1103;
    public const int ReferenceDistance       = 0x1020;
    public const int RolloffFactor           = 0x1021;
    public const int ConeOuterGain           = 0x1022;
    public const int MaxDistance             = 0x1023;
    public const int Frequency               = 0x2001;
    public const int Bits                    = 0x2002;
    public const int Channels                = 0x2003;
    public const int Size                    = 0x2004;
    public const int Unused                  = 0x2010;
    public const int Pending                 = 0x2011;
    public const int Processed               = 0x2012;
    public const int NoError                 = False;
    public const int InvalidName             = 0xA001;
    public const int InvalidEnum             = 0xA002;
    public const int InvalidValue            = 0xA003;
    public const int InvalidOperation        = 0xA004;
    public const int OutOfMemory             = 0xA005;
    public const int Vendor                  = 0xB001;
    public const int Version                 = 0xB002;
    public const int Renderer                = 0xB003;
    public const int Extensions              = 0xB004;
    public const int EnumDopplerFactor       = 0xC000;
    public const int EnumDopplerVelocity     = 0xC001;
    public const int EnumSpeedOfSound        = 0xC003;
    public const int EnumDistanceModel       = 0xD000;
    public const int InverseDistance         = 0xD001;
    public const int InverseDistanceClamped  = 0xD002;
    public const int LinearDistance          = 0xD003;
    public const int LinearDistanceClamped   = 0xD004;
    public const int ExponentDistance        = 0xD005;
    public const int ExponentDistanceClamped = 0xD006;

    #endregion Constants

    // ========================================================================

    #region Functions

    public static string GetString( int param )
    {
        return Marshal.PtrToStringAnsi( _GetString( param ) )!;
    }

    public static void GetListenerfv( int param, out float[] values )
    {
        unsafe
        {
            int len;

            switch ( param )
            {
                case Gain:
                    len = 1;

                    break;

                case Position:
                case Velocity:
                    len = 3;

                    break;

                case Orientation:
                    len = 6;

                    break;

                default:
                    len = 0;

                    break;
            }

            values = new float[ len ];

            fixed ( float* arrayPtr = values )
            {
                _GetListenerfv( param, arrayPtr );
            }
        }
    }

    public static void GenSources( int n, out uint[] sources )
    {
        unsafe
        {
            sources = new uint[ n ];

            fixed ( uint* arrayPtr = sources )
            {
                _GenSources( n, arrayPtr );
            }
        }
    }

    public static void GenSource( out uint source )
    {
        GenSources( 1, out uint[] sources );
        source = sources[ 0 ];
    }

    public static void DeleteSource( uint source )
    {
        DeleteSources( 1, [ source ] );
    }

    public static void GetSourcefv( uint sid, int param, out float[] values )
    {
        unsafe
        {
            int len;

            switch ( param )
            {
                case Pitch:
                case Gain:
                case MaxDistance:
                case RolloffFactor:
                case ReferenceDistance:
                case MinGain:
                case MaxGain:
                case ConeOuterGain:
                case ConeInnerAngle:
                case ConeOuterAngle:
                case SecOffset:
                case SampleOffset:
                case ByteOffset:
                    len = 1;

                    break;

                case Position:
                case Velocity:
                case Direction:
                    len = 3;

                    break;

                default:
                    len = 0;

                    break;
            }

            values = new float[ len ];

            fixed ( float* arrayPtr = values )
            {
                _GetSourcefv( sid, param, arrayPtr );
            }
        }
    }

    public static void GetSourceiv( uint sid, int param, out int[] values )
    {
        unsafe
        {
            int len;

            switch ( param )
            {
                case MaxDistance:
                case RolloffFactor:
                case ReferenceDistance:
                case ConeInnerAngle:
                case ConeOuterAngle:
                case SourceRelative:
                case SourceType:
                case Looping:
                case Buffer:
                case SourceState:
                case BuffersQueued:
                case BuffersProcessed:
                case SecOffset:
                case SampleOffset:
                case ByteOffset:
                    len = 1;

                    break;

                case Direction:
                    len = 3;

                    break;

                default:
                    len = 0;

                    break;
            }

            values = new int[ len ];

            fixed ( int* arrayPtr = values )
            {
                _GetSourceiv( sid, param, arrayPtr );
            }
        }
    }

    public static void GenBuffers( int n, out uint[] buffers )
    {
        unsafe
        {
            buffers = new uint[ n ];

            fixed ( uint* arrayPtr = buffers )
            {
                _GenBuffers( n, arrayPtr );
            }
        }
    }

    public static void GenBuffer( out uint buffer )
    {
        GenBuffers( 1, out uint[] buffers );
        buffer = buffers[ 0 ];
    }

    public static void DeleteBuffer( uint buffer )
    {
        DeleteBuffers( 1, [ buffer ] );
    }

    // ========================================================================
    // ========================================================================

    [DllImport( OpenALDll, EntryPoint = "alEnable", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Enable( int capability );

    [DllImport( OpenALDll, EntryPoint = "alDisable", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Disable( int capability );

    [DllImport( OpenALDll, EntryPoint = "alIsEnabled", CallingConvention = CallingConvention.Cdecl )]
    public static extern bool IsEnabled( int capability );

    [DllImport( OpenALDll, EntryPoint = "alGetString", CallingConvention = CallingConvention.Cdecl )]
    private static extern IntPtr _GetString( int param );

    [DllImport( OpenALDll, EntryPoint = "alGetBooleanv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetBooleanv( int param, out bool data );

    [DllImport( OpenALDll, EntryPoint = "alGetIntegerv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetIntegerv( int param, out int data );

    [DllImport( OpenALDll, EntryPoint = "alGetFloatv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetFloatv( int param, out float data );

    [DllImport( OpenALDll, EntryPoint = "alGetDoublev", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetDoublev( int param, out double data );

    [DllImport( OpenALDll, EntryPoint = "alGetBoolean", CallingConvention = CallingConvention.Cdecl )]
    public static extern bool GetBoolean( int param );

    [DllImport( OpenALDll, EntryPoint = "alGetInteger", CallingConvention = CallingConvention.Cdecl )]
    public static extern int GetInteger( int param );

    [DllImport( OpenALDll, EntryPoint = "alGetFloat", CallingConvention = CallingConvention.Cdecl )]
    public static extern float GetFloat( int param );

    [DllImport( OpenALDll, EntryPoint = "alGetDouble", CallingConvention = CallingConvention.Cdecl )]
    public static extern double GetDouble( int param );

    [DllImport( OpenALDll, EntryPoint = "alGetError", CallingConvention = CallingConvention.Cdecl )]
    public static extern int GetError();

    [DllImport( OpenALDll, EntryPoint = "alIsExtensionPresent", CallingConvention = CallingConvention.Cdecl )]
    public static extern bool IsExtensionPresent( string extname );

    [DllImport( OpenALDll, EntryPoint = "alGetProcAddress", CallingConvention = CallingConvention.Cdecl )]
    public static extern unsafe void* GetProcAddress( string fname );

    [DllImport( OpenALDll, EntryPoint = "alGetEnumValue", CallingConvention = CallingConvention.Cdecl )]
    public static extern int GetEnumValue( string ename );

    [DllImport( OpenALDll, EntryPoint = "alListenerf", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Listenerf( int param, float value );

    [DllImport( OpenALDll, EntryPoint = "alListener3f", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Listener3F( int param, float value1, float value2, float value3 );

    [DllImport( OpenALDll, EntryPoint = "alListenerfv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Listenerfv( int param, float[] values );

    [DllImport( OpenALDll, EntryPoint = "alGetListenerf", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetListenerf( int param, out float value );

    [DllImport( OpenALDll, EntryPoint = "alGetListener3f", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetListener3F( int param, out float value1, out float value2, out float value3 );

    [DllImport( OpenALDll, EntryPoint = "alGetListenerfv", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _GetListenerfv( int param, float* values );

    [DllImport( OpenALDll, EntryPoint = "alGenSources", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _GenSources( int n, uint* sources );

    [DllImport( OpenALDll, EntryPoint = "alDeleteSources", CallingConvention = CallingConvention.Cdecl )]
    public static extern void DeleteSources( int n, uint[] sources );

    [DllImport( OpenALDll, EntryPoint = "alIsSource", CallingConvention = CallingConvention.Cdecl )]
    public static extern bool IsSource( uint sid );

    [DllImport( OpenALDll, EntryPoint = "alSourcef", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Sourcef( uint sid, int param, float value );

    [DllImport( OpenALDll, EntryPoint = "alSource3f", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Source3F( uint sid, int param, float value1, float value2, float value3 );

    [DllImport( OpenALDll, EntryPoint = "alSourcefv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Sourcefv( uint sid, int param, float[] values );

    [DllImport( OpenALDll, EntryPoint = "alSourcei", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Sourcei( uint sid, int param, int value );

    [DllImport( OpenALDll, EntryPoint = "alSource3i", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Source3I( uint sid, int param, int value1, int value2, int value3 );

    [DllImport( OpenALDll, EntryPoint = "alSourceiv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Sourceiv( uint sid, int param, int[] values );

    [DllImport( OpenALDll, EntryPoint = "alGetSourcef", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetSourcef( uint sid, int param, out float value );

    [DllImport( OpenALDll, EntryPoint = "alGetSource3f", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetSource3F( uint sid, int param, out float value1, out float value2, out float value3 );

    [DllImport( OpenALDll, EntryPoint = "alGetSourcefv", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _GetSourcefv( uint sid, int param, float* values );
    
    [DllImport( OpenALDll, EntryPoint = "alGetSourcei", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetSourcei( uint sid, int param, out int value );

    [DllImport( OpenALDll, EntryPoint = "alGetSource3i", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetSource3I( uint sid, int param, out int value1, out int value2, out int value3 );

    [DllImport( OpenALDll, EntryPoint = "alGetSourceiv", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _GetSourceiv( uint sid, int param, int* values );

    [DllImport( OpenALDll, EntryPoint = "alSourcePlayv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourcePlayv( int ns, uint[] sids );

    [DllImport( OpenALDll, EntryPoint = "alSourceStopv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceStopv( int ns, uint[] sids );

    [DllImport( OpenALDll, EntryPoint = "alSourceRewindv", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceRewindv( int ns, uint[] sids );

    [DllImport( OpenALDll, EntryPoint = "alSourcePausev", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourcePausev( int ns, uint[] sids );

    [DllImport( OpenALDll, EntryPoint = "alSourcePlay", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourcePlay( uint sid );

    [DllImport( OpenALDll, EntryPoint = "alSourceStop", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceStop( uint sid );

    [DllImport( OpenALDll, EntryPoint = "alSourceRewind", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceRewind( uint sid );

    [DllImport( OpenALDll, EntryPoint = "alSourcePause", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourcePause( uint sid );

    [DllImport( OpenALDll, EntryPoint = "alSourceQueueBuffers", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceQueueBuffers( uint sid, int numEntries, uint[] bids );

    [DllImport( OpenALDll, EntryPoint = "alSourceUnqueueBuffers", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SourceUnqueueBuffers( uint sid, int numEntries, uint[] bids );

    [DllImport( OpenALDll, EntryPoint = "alGenBuffers", CallingConvention = CallingConvention.Cdecl )]
    private static extern unsafe void _GenBuffers( int n, uint* buffers );

    [DllImport( OpenALDll, EntryPoint = "alDeleteBuffers", CallingConvention = CallingConvention.Cdecl )]
    public static extern void DeleteBuffers( int n, uint[] buffers );

    [DllImport( OpenALDll, EntryPoint = "alIsBuffer", CallingConvention = CallingConvention.Cdecl )]
    public static extern bool IsBuffer( uint bid );

    [DllImport( OpenALDll, EntryPoint = "alBufferData", CallingConvention = CallingConvention.Cdecl )]
    public static extern unsafe void BufferData( uint bid, int format, void* data, int size, int freq );

    [DllImport( OpenALDll, EntryPoint = "alBufferi", CallingConvention = CallingConvention.Cdecl )]
    public static extern void Bufferi( uint bid, int param, int value );

    [DllImport( OpenALDll, EntryPoint = "alGetBufferi", CallingConvention = CallingConvention.Cdecl )]
    public static extern void GetBufferi( uint bid, int param, out int value );

    [DllImport( OpenALDll, EntryPoint = "alDopplerFactor", CallingConvention = CallingConvention.Cdecl )]
    public static extern void DopplerFactor( float value );

    [DllImport( OpenALDll, EntryPoint = "alDopplerVelocity", CallingConvention = CallingConvention.Cdecl )]
    public static extern void DopplerVelocity( float value );

    [DllImport( OpenALDll, EntryPoint = "alSpeedOfSound", CallingConvention = CallingConvention.Cdecl )]
    public static extern void SpeedOfSound( float value );

    [DllImport( OpenALDll, EntryPoint = "alDistanceModel", CallingConvention = CallingConvention.Cdecl )]
    public static extern void DistanceModel( int distanceModel );

    #endregion

    // ========================================================================
}

// ============================================================================
// ============================================================================
