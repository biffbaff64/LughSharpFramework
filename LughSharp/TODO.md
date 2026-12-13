LUGHSHARP 2D GAME FRAMEWORK
---------------------------

ALL CLASSES WILL BE UP FOR MODIFICATION FOLLOWING TESTING.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- Complete all conversions so that the code will build.
- Refactor, where possible and necessary, to take advantage of C# language features.
    - Change Get / Set method declarations to Properties only where appropriate.
    - switch expressions instead of switch statements where appropriate.
    - switch expressions instead of if...if/else...else where appropriate.
    - Check methods to see if they can be virtual.
    - Check and/or correct visibility of classes/methods/properties etc.
    - Use sealed classes only where strictly necessary.
    - Use of virtual for base classes/methods and classes that are likely to be extended is essential.
    - Constantly look for opportunities to improve this code.
- Resolve ALL remaining TODOs.
- Ensure code is fully documented.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

ISSUES:
-------

- AssetManager needs an update to support Json files

- The framework is currently using NewtonSoft.Json AND System.Text.Json. Until LughSharp.Json
  is ready, pick ONE of the others and remove the other.

- Scene2D/UI/SelectBox - Has problems involving initial startup state, item selection. I'm
- currently debugging but having difficulty finding the problem.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- STYLEGUIDE.md needs updating. Some of the information is incorrect.
- CONTRIBUTING.md needs updating.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- Make all thrown exceptions clearly explain what went wrong and what the user should do
  to fix the problem, where possible.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- Try to include sample code in the documentation comments where possible and appropriate.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- Sort out the mess that is GraphicsCapabilities and GraphicsDevice. Maybe merge
  them into one class? Maybe rename GraphicsDevice to something like GLContext or GLInfo?

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- NO MAGIC NUMBERS!!!
- SORT OUT VERSIONING!!!
- PRIORITY is 2D classes first

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- There seems to be different namings for width/height etc. properties and methods.
  Make it more uniform

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

ref (method parameters)
-----------------------

- pass by reference. Variable passed must be initialised first. (check other uses of ref).
- the method MAY modify parameter.

out (method parameters)
-----------------------

- Like ref but variable does not need to be initialised.
- the method MUST modify parameter.

in (method parameters)
----------------------

- pass by reference but disable modification.
- the method CANNOT modify parameter.

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- IP = Conversion In Progress.
- DONE = Class finished but may not be fully 'CSHARP-ified'

- CODE  :- Mark done if all required code is present.
- DOCU  :- Mark done if all methods are documented correctly.
- FOOTER:- Mark done if the end of the file is marked with two lines of '=' 80 chars long.

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      -
    -      -      -      -

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE
----------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ApplicationAdapter
    - DONE - DONE - DONE - Engine
    - DONE - DONE - DONE - IApplication
    - DONE - DONE - DONE - IApplicationListener
    - DONE - DONE - DONE - ILifecycleListener
    - DONE - DONE - DONE - IScreen
    - DONE - DONE - DONE - LughGame
    - DONE - DONE - DONE - ScreenAdapter

LUGHSHARP/SOURCE/ASSETS
-----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AssetDescriptor
    - DONE - DONE - DONE - AssetLoaderParameters
    - DONE - DONE - DONE - AssetLoadingTask
    - DONE - DONE - DONE - AssetManager
    - DONE - DONE - DONE - AssetUtils
    - DONE - DONE - DONE - IAssetErrorListener
    - DONE - DONE - DONE - IAssetTask
    - DONE - DONE - DONE - RefCountedContainer

LUGHSHARP/SOURCE/ASSETS/LOADERS
-------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AssetLoader
    - DONE - DONE - DONE - AsynchronousAssetLoader
    - DONE - DONE - DONE - BitmapFontLoader
    - DONE - DONE - DONE - CubemapLoader
    - DONE - DONE - DONE - I18NBundleLoader
    - DONE - DONE - DONE - ModelLoader
    - DONE - DONE - DONE - MusicLoader
    - DONE - DONE - DONE - ParticleEffectLoader
    - DONE - DONE - DONE - PixmapLoader
    - DONE - DONE - DONE - ShaderProgramLoader
    - DONE - DONE - DONE - SkinLoader
    - DONE - DONE - DONE - SoundLoader
    - DONE - DONE - DONE - SynchronousAssetLoader
    - DONE - DONE - DONE - TextureAtlasLoader
    - DONE - DONE - DONE - TextureLoader

LUGHSHARP/SOURCE/ASSETS/LOADERS/RESOLVERS
-----------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AbsoluteFileHandleResolver
    - DONE - DONE - DONE - ClasspathFileHandleResolver
    - DONE - DONE - DONE - ExternalFileHandleResolver
    - DONE - DONE - DONE - IFileHandleResolver
    - DONE - DONE - DONE - InternalFileHandleResolver
    - DONE - DONE - DONE - LocalFileHandleResolver
    - DONE - DONE - DONE - PrefixFileHandleResolver
    - DONE - DONE - DONE - ResolutionFileResolver

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

- **I'm currently considering ditching Lugh.Audio in favour of NAudio or another library.**
- **Decision to be made asap.**

LUGHSHARP/SOURCE/AUDIO
----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - IAudio
    - DONE - DONE - DONE - IAudioDevice
    - DONE - DONE - DONE - IAudioRecorder
    - DONE - DONE - DONE - IMusic
    - DONE - DONE - DONE - ISound

LUGHSHARP/SOURCE/AUDIO/MAPONUS
------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Buffer16BitSterso
    - DONE - DONE - DONE - MP3SharpException
    - DONE - DONE - DONE - MP3Stream
    - DONE - DONE - DONE - SoundFormat

LUGHSHARP/SOURCE/AUDIO/MAPONUS/DECODING
---------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AudioBase
    - DONE - DONE - DONE - BitReserve
    - DONE - DONE - DONE - Bitstream
    - DONE - DONE - DONE - BitstreamErrors
    - DONE - DONE - DONE - BitstreamException
    - DONE - DONE - DONE - Crc16
    - DONE - DONE - DONE - Decoder
    - DONE - DONE - DONE - DecoderErrors
    - DONE - DONE - DONE - DecoderException
    - DONE - DONE - DONE - Equalizer
    - DONE - DONE - DONE - Header
    - DONE - IP   - DONE - Huffman
    - DONE - DONE - DONE - OutputChannels
    - DONE - DONE - DONE - PushbackStream
    - DONE - DONE - DONE - SampleBuffer
    - DONE - IP   - DONE - SynthesisFilter

LUGHSHARP/SOURCE/AUDIO/MAPONUS/DECODING/DECODERS
------------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - IP   - DONE - ASubband
    - DONE - DONE - DONE - IFrameDecoder
    - DONE - DONE - DONE - LayerIDecoder
    - DONE - DONE - DONE - LayerIIDecoder
    - IP   - IP   - DONE - LayerIIIDecoder

LUGHSHARP/SOURCE/AUDIO/MAPONUS/DECODING/DECODERS/LAYERI
-------------------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - IP   - DONE - SubbandLayer1
    - DONE - IP   - DONE - SubbandLayer1IntensityStereo
    - DONE - IP   - DONE - SubbandLayer1Stereo

LUGHSHARP/SOURCE/AUDIO/MAPONUS/DECODING/DECODERS/LAYERII
--------------------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - SubbandLayer2
    - DONE - IP   - DONE - SubbandLayer2IntensityStereo
    - DONE - IP   - DONE - SubbandLayer2Stereo

LUGHSHARP/SOURCE/AUDIO/MAPONUS/DECODING/DECODERS/LAYERIII
---------------------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE -      - DONE - ChannelData
    - DONE -      - DONE - GranuleInfo
    - DONE -      - DONE - Layer3SideInfo
    - DONE -      - DONE - SBI
    - DONE -      - DONE - ScaleFactorData
    - DONE -      - DONE - ScaleFactorTable

LUGHSHARP/SOURCE/AUDIO/MAPONUS/IO
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      - RandomAccessFileStream
    -      -      -      - RiffFile
    -      -      -      - WaveFile
    -      -      -      - WaveFileBuffer

LUGHSHARP/SOURCE/AUDIO/MAPONUS/SUPPORT
--------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      - SupportClass

LUGHSHARP/SOURCE/AUDIO/MOCKAUDIO
--------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - MockAudio
    - DONE - DONE - DONE - MockAudioDevice
    - DONE - DONE - DONE - MockAudioRecorder
    - DONE - DONE - DONE - MockMusic
    - DONE - DONE - DONE - MockSound

LUGHSHARP/SOURCE/AUDIO/OPENAL
-----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      - DONE - AL
    -      -      - DONE - ALC

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/COLLECTIONS
----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ByteArray
    - DONE - DONE - DONE - CircularByteBuffer
    - DONE - DONE - DONE - Collections
    - DONE - DONE - DONE - DelayedRemovalList
    - DONE - DONE - DONE - DictionaryExtensions
    - DONE - DONE - DONE - DirectoryInfoComparer
    - DONE - DONE - DONE - IntArray
    - DONE - DONE - DONE - IPredicate
    - DONE - DONE - DONE - LinkedHashMap
    - DONE - DONE - DONE - ListExtensions
    - DONE - DONE - DONE - ObjectMap
    - DONE - DONE - DONE - OrderedMap
    - DONE - DONE - DONE - ResettableStack
    - DONE - DONE - DONE - SnapshotArrayList

    ------------------------------------
    ( Possible future additions )
    -      -      -      - FloatArray
    -      -      -      - ShortArray

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/CONFIG
-----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ApplicationConfiguration
    - DONE - DONE - DONE - ApplicationType
    - DONE - DONE - DONE - LibraryVersion
    - DONE - DONE - DONE - LughPlatform
    - DONE - DONE - DONE - PlatformFamily

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/ENTITIES
-------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - EntityID
    - DONE - DONE - DONE - EntityIDs

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/GRAPHICS
-------------------------

    Rework Color.cs/Colors.cs/LughFormat.cs/PixFormat.cs. These classes are untidy and
    need to be reworked to be less confusing.

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Color                    REWORK
    - DONE - DONE - DONE - Colors                   REWORK
    - DONE - DONE - DONE - Cubemap
    - DONE - DONE - DONE - GraphicsDevice
    - DONE - DONE - DONE - GStructs
    - DONE - DONE - DONE - ICubemapData
    - DONE - DONE - DONE - ICursor
    - DONE - DONE - DONE - IGraphicsDevice
    - DONE - DONE - DONE - ITextureArrayData
    - DONE - DONE - DONE - LughFormat               REWORK
    - DONE - DONE - DONE - Mesh
    - DONE - DONE - DONE - PixFormat                REWORK
    - DONE - DONE - DONE - VertexAttribute
    - DONE - DONE - DONE - VertexAttributes
    - DONE - DONE - DONE - VertexDataType

LUGHSHARP/SOURCE/GRAPHICS/ATLASES
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AtlasLoader
    - DONE - DONE - DONE - AtlasRegion
    - DONE - DONE - DONE - AtlasSprite
    - DONE - DONE - DONE - TextureAtlas
    - DONE - DONE - DONE - TextureAtlasData

LUGHSHARP/SOURCE/GRAPHICS/CAMERAS
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Camera
    - DONE - DONE - DONE - CameraData
    - DONE - DONE - DONE - CameraUtils
    - DONE - DONE - DONE - IGameCamera
    - DONE - DONE - DONE - OrthographicCamera
    - DONE - DONE - DONE - OrthographicGameCamera
    - DONE - DONE - DONE - PerspectiveCamera
    - DONE - DONE - DONE - Shake
    - DONE - DONE - DONE - Zoom

LUGHSHARP/SOURCE/GRAPHICS/FONTS
-------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - BitmapFont
    - DONE - DONE - DONE - BitmapFontCache          Dispose() needs completing
    - DONE - DONE - DONE - BitmapFontData
    - DONE - DONE - DONE - DistanceFieldFont
    - DONE - DONE - DONE - DistanceFieldFontCache
    - DONE - DONE - DONE - FontUtils
    - DONE - DONE - DONE - Glyph
    - DONE - DONE - DONE - GlyphLayout

LUGHSHARP/SOURCE/GRAPHICS/FONTS/FREETYPE
----------------------------------------

    These classes do not need to be completed as yet.
    Possibly advocate using SharpFont instead of these classes,
    as the work has already been done?

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - FreeType
    - DONE - DONE - DONE - FreeTypeFontGenerator
    - DONE - DONE - DONE - FreeTypeFontGeneratorLoader
    - DONE - DONE - DONE - FreeTypeFontLoader


LUGHSHARP/SOURCE/GRAPHICS/FRAMEBUFFERS
--------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - FloatFrameBuffer
    - DONE - DONE - DONE - FloatFrameBufferBuilder
    - DONE - DONE - DONE - FrameBuffer
    - DONE - DONE - DONE - FrameBufferBuilder
    - DONE - DONE - DONE - FrameBufferConfig
    - DONE - DONE - DONE - FrameBufferCubemap
    - DONE - DONE - DONE - FrameBufferCubemapBuilder
    - DONE - DONE - DONE - FrameBufferRenderBufferAttachmentSpec
    - DONE - DONE - DONE - FrameBufferTextureAttachmentSpec
    - DONE - DONE - DONE - GLFrameBuffer
    - DONE - DONE - DONE - GLFrameBufferBuilder

LUGHSHARP/SOURCE/GRAPHICS/G2D
-----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Animation
    - DONE - DONE - DONE - AnimationMode
    - DONE - DONE - DONE - Animator
    - DONE - DONE - DONE - CpuSpriteBatch
    - DONE - DONE - DONE - IBatch
    - DONE - DONE - DONE - IPolygonBatch
    - DONE - DONE - DONE - ParticleEffect
    -      -      -      - ParticleEffectPool
    -      -      -      - ParticleEmitter
    -      -      -      - PolygonRegion
    -      -      -      - PolygonRegionLoader
    - DONE - DONE - DONE - PolygonSprite
    - DONE - DONE - DONE - PolygonSpriteBatch
    - DONE - DONE - DONE - RepeatablePolygonSprite
    - DONE - DONE - DONE - Sprite2D
    - DONE - DONE - DONE - SpriteBatch
    - DONE - DONE - DONE - SpriteCache

LUGHSHARP/SOURCE/GRAPHICS/G3D
-----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - TBC  - TBC  - TBC  - 
    - TBC  - TBC  - TBC  - 
    - TBC  - TBC  - TBC  - 
    - TBC  - TBC  - TBC  - 

LUGHSHARP/SOURCE/GRAPHICS/IMAGES
--------------------------------

    Default image coordinates are 0,0 at the top left, y-down, x-right

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - IP   - DONE - Gdx2DPixmap              RENAME
    - DONE - DONE - DONE - GLTexture
    - DONE - DONE - DONE - GLTextureArray
    - DONE - IP   - DONE - NinePatch
    - DONE - IP   - DONE - Pixmap
    -      -      -      - PixmapData
    -      -      -      - PixmapDownloader
    -      -      -      - PixmapIO
    -      -      -      - PixmapPacker
    -      -      -      - PixmapPackerIO
    - DONE - DONE - DONE - Texture2D
    - DONE - IP   - DONE - TextureRegion

LUGHSHARP/SOURCE/GRAPHICS/IMAGES/DECODERS
-----------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - BMPFormatStructs
    - IP   - IP   - DONE - BMPUtils
    - DONE - DONE - DONE - CIM
    - DONE - IP   - DONE - PNG
    - DONE - DONE - DONE - PNGDecoder
    - DONE - DONE - DONE - PNGFormatStructs

    ------------------------------------
    ( Possible future additions )
    -      -      -      - IImageDecoder
    -      -      -      - ImageDecoder
    -      -      -      - ImageFormat
    -      -      -      - ImageIO
    -      -      -      - ImageUtils

LUGHSHARP/SOURCE/GRAPHICS/IMAGES/TEXTUREDATA
--------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - FacedCubemapData
    - DONE - DONE - DONE - FileTextureArrayData
    - DONE - DONE - DONE - FileTextureData
    - DONE - DONE - DONE - FloatTextureData
    -      -      - DONE - GLOnlyTextureData
    - DONE - DONE - DONE - ITextureData
    - DONE - IP   - DONE - KTXTTextureData          Update for KTX2
    -      -      - DONE - MipMapTextureData
    -      -      - DONE - PixmapTextureData
    - DONE - DONE - DONE - TextureDataBase          Rename

LUGHSHARP/SOURCE/GRAPHICS/LOADERS
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      - FileLoader
    -      -      -      - KtxLoader

LUGHSHARP/SOURCE/GRAPHICS/OPENGL
--------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - GLDebugControl
    - DONE - DONE - DONE - GLImage
    - DONE - IP   - DONE - IGL
    - DONE - IP   - DONE - IGL.GL20
    - DONE - IP   - DONE - IGL.GL30
    - DONE - IP   - DONE - IGL.GL31
    - DONE - IP   - DONE - IGL.GL32
    - DONE - DONE - DONE - LughGL

LUGHSHARP/SOURCE/GRAPHICS/OPENGL/BINDINGS
-----------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - GLBindings           - Splitting in progress
    - IP   - IP   - DONE - GLBindingsHelpers
    - IP   - IP   - DONE - GLBindingsStructs
    - IP   - IP   - DONE - GLFunctionDelegates
    - IP   - IP   - DONE - GLFunctionsLoader
    - IP   - IP   - DONE - IGLBindings
    - IP   - IP   - DONE - IGLBindingsExtra

LUGHSHARP/SOURCE/GRAPHICS/OPENGL/ENUMS
--------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE -      - DONE - BlendMode
    - DONE -      - DONE - BufferAccess
    - DONE -      - DONE - BufferBinding
    - DONE -      - DONE - BufferTarget
    - DONE -      - DONE - BufferUsageHint
    - DONE -      - DONE - ClearBufferMask
    - DONE - DONE - DONE - ClientApi
    - DONE -      - DONE - CompareFunction
    - DONE - DONE - DONE - ContextApi
    - DONE -      - DONE - CullFaceMode
    - DONE -      - DONE - DataType
    - DONE -      - DONE - DebugSeverityControl
    - DONE -      - DONE - DebugSourceControl
    - DONE -      - DONE - DebugTypeControl
    - DONE -      - DONE - DrawElementsType
    - DONE -      - DONE - DrawMode
    - DONE -      - DONE - EnableCap
    - DONE -      - DONE - ErrorCode
    - DONE -      - DONE - FramebufferAttachment
    - DONE -      - DONE - FramebufferAttachmentPoint
    - DONE -      - DONE - FramebufferStatus
    - DONE -      - DONE - FramebufferTarget
    - DONE -      - DONE - FrontFaceDirection
    - DONE -      - DONE - GLParameter
    - DONE -      - DONE - GLPixFormat
    - DONE -      - DONE - ImageClass
    - DONE -      - DONE - IndexType
    - DONE -      - DONE - InternalFormat
    - DONE -      - DONE - InternalPixFormat
    - DONE - DONE - DONE - JoystickHats
    - DONE -      - DONE - LogicOp
    - DONE -      - DONE - MapBufferAccess
    - DONE -      - DONE - MatrixMode
    - DONE -      - DONE - MatrixSize
    - DONE -      - DONE - PixelStoreParameter
    - DONE -      - DONE - PixelType
    - DONE -      - DONE - PolygonMode
    - DONE -      - DONE - PrimitiveType
    - DONE -      - DONE - ProgramParameter
    - DONE -      - DONE - QueryParameter
    - DONE -      - DONE - QueryTarget
    - DONE -      - DONE - ShaderParameterName
    - DONE -      - DONE - ShaderType
    - DONE -      - DONE - StencilFunction
    - DONE -      - DONE - StencilOp
    - DONE -      - DONE - StringName
    - DONE - DONE - DONE - TextureFilterMode
    - DONE -      - DONE - TextureFormat
    - DONE -      - DONE - TextureLimit
    - DONE -      - DONE - TextureParameter
    - DONE -      - DONE - TextureTarget
    - DONE -      - DONE - TextureUnit
    - DONE -      - DONE - TextureUsage
    - DONE - DONE - DONE - TextureWrapMode
    - DONE -      - DONE - VertexAttribParameter
    - DONE -      - DONE - VertexAttribType
    - DONE -      - DONE - ViewClass

LUGHSHARP/SOURCE/GRAPHICS/PACKING/IMAGEPACKER
---------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ImagePacker

LUGHSHARP/SOURCE/GRAPHICS/PACKING/TEXTUREPACKER
-----------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      - ColorBleedEffect
    -      -      -      - FileProcessor
    -      -      -      - FreeRectChoiceHeuristic
    -      -      -      - GridPacker
    -      -      -      - IFileProcessor
    -      -      -      - ImageProcessor
    -      -      -      - IPacker
    -      -      -      - MaxRectsPacker
    -      -      -      - ResamplingExtensions
    -      -      -      - TexturePacker
    -      -      -      - TexturePackerAlias
    -      -      -      - TexturePackerFileProcessor
    -      -      -      - TexturePackerInputImage
    -      -      -      - TexturePackerPage
    -      -      -      - TexturePackerProgressListener
    -      -      -      - TexturePackerRect
    -      -      -      - TexturePackerSettings
    -      -      -      - TexturePackerWriter
    -      -      -      - TextureUnpacker


LUGHSHARP/SOURCE/GRAPHICS/PACKING/TILEDMAPPACKER
------------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - TiledMapPacker
    - DONE - DONE - DONE - TileSetLayout


LUGHSHARP/SOURCE/GRAPHICS/SHADERS
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ShaderConstants
    - DONE - DONE - DONE - ShaderLoader
    - DONE - DONE - DONE - ShaderProgram
    - DONE - DONE - DONE - ShaderStrings

LUGHSHARP/SOURCE/GRAPHICS/UTILS
-------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - CharacterUtils
    - DONE - DONE - DONE - HdpiUtils
    -      -      - DONE - IImmediateModeRenderer
    - DONE - DONE - DONE - IIndexData
    - DONE - DONE - DONE - IInstanceData
    - DONE - IP   - DONE - ImageUtils
    -      -      - DONE - ImmediateModeRenderer20
    -      -      - DONE - IndexArray
    -      -      - DONE - IndexBufferObject
    -      -      - DONE - IndexBufferObjectSubData
    -      -      - DONE - InstanceBufferObject
    -      -      - DONE - InstanceBufferObjectSubData
    -      -      - DONE - IVertexData
    -      -      - DONE - MipMapGenerator
    -      -      - DONE - RegexUtils
    -      -      - DONE - ShapeRenderer
    -      -      - DONE - Subset
    -      -      - DONE - TextureUtils
    -      -      - DONE - UnicodeBlock
    -      -      - DONE - Vertex
    -      -      - DONE - VertexArray
    -      -      - DONE - VertexBufferObject
    -      -      - DONE - VertexBufferObjectSubData
    -      -      - DONE - VertexBufferObjectWithVAO
    -      -      - DONE - VertexConstants

LUGHSHARP/SOURCE/GRAPHICS/VIEWPORTS
-----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ExtendedViewport
    - DONE - DONE - DONE - FillViewport
    - DONE - DONE - DONE - FitViewport
    - DONE - DONE - DONE - ScalingViewport
    - DONE - DONE - DONE - ScreenViewport
    - DONE - DONE - DONE - StretchViewport
    - DONE - DONE - DONE - Viewport

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/INPUT
----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AbstractInput
    - DONE - DONE - DONE - IInput
    - DONE - DONE - DONE - IInputProcessor
    - DONE - DONE - DONE - ILughButton
    - DONE - DONE - DONE - InputAdapter
    - DONE - DONE - DONE - InputEventBuffer
    - DONE - DONE - DONE - InputMultiplexer
    - DONE - DONE - DONE - InputUtils
    - DONE - DONE - DONE - ITextInputWrapper
    - DONE - DONE - DONE - LughSwitch
    - DONE - DONE - DONE - NativeInputConfiguration
    - DONE - DONE - DONE - VirtualController

LUGHSHARP/SOURCE/INPUT/CONTROLLERS
----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ControllerAdapter
    - DONE - DONE - DONE - ControllerManagerAdapter
    - IP   - IP   - DONE - Controllers
    - DONE - DONE - DONE - ControlType
    - DONE - DONE - DONE - IController
    - DONE - DONE - DONE - IControllerListener
    - DONE - DONE - DONE - IControllerManager
    - DONE - DONE - DONE - PovDirection

LUGHSHARP/SOURCE/INPUT/CONTROLLERS/MAPPINGS
-------------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      -      - 
    -      -      -      - 
    -      -      -      - 

LUGHSHARP/SOURCE/INPUT/MOBILE
-----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - GestureDetector          - Mobile devices, do i keep this?
    -      -      - DONE - RemoteInput
    -      -      - DONE - RemoteSender

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/IO
-------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - FileHandle
    - DONE - DONE - DONE - Files
    - DONE - DONE - DONE - FileService
    - DONE - DONE - DONE - IFilenameFilter
    - DONE - DONE - DONE - IFiles
    - DONE - DONE - DONE - IFileService
    - DONE - DONE - DONE - PathType
    - DONE - DONE - DONE - StreamUtils

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/MAPS
---------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - IImageResolver
    - DONE - DONE - DONE - IMapRenderer
    - DONE - DONE - DONE - Map
    - DONE - DONE - DONE - MapGroupLayer
    - DONE - DONE - DONE - MapLayer
    - DONE - DONE - DONE - MapLayers
    - DONE - DONE - DONE - MapObject
    - DONE - DONE - DONE - MapObjects
    - DONE - DONE - DONE - MapProperties

LUGHSHARP/SOURCE/MAPS/OBJECTS
-----------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - CircleMapObject
    - DONE - DONE - DONE - EllipseMapObject
    - DONE - DONE - DONE - PolygonMapObject
    - DONE - DONE - DONE - PolylineMapObject
    - DONE - DONE - DONE - RectangleMapObject
    - DONE - DONE - DONE - TextureMapObject

LUGHSHARP/SOURCE/MAPS/TILED
---------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ITiledMapTile
    - DONE - DONE - DONE - TiledMap
    - DONE - DONE - DONE - TiledMapImageLayer
    - DONE - DONE - DONE - TiledMapTileLayer
    - DONE - DONE - DONE - TiledMapTileSet
    - DONE - DONE - DONE - TiledMapTileSets

LUGHSHARP/SOURCE/MAPS/TILED/LOADERS
-----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AtlasTmxMapLoader
    - DONE - DONE - DONE - BaseTmxMapLoader
    - DONE - DONE - DONE - TmxMapLoader

LUGHSHARP/SOURCE/MAPS/TILED/OBJECTS
-----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ImageDetails
    - DONE - DONE - DONE - TileContext
    - DONE - DONE - DONE - TiledMapTileMapObject
    - DONE - DONE - DONE - TileMetrics

LUGHSHARP/SOURCE/MAPS/TILED/RENDERERS
-------------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - IP   - DONE - BatchTiledMapRenderer
    - DONE - IP   - DONE - HexagonalTiledMapRenderer
    - DONE - IP   - DONE - IsometricStaggeredTiledMapRenderer
    - DONE - IP   - DONE - IsometricTiledMapRenderer
    - DONE - IP   - DONE - ITiledMapRenderer
    - DONE - IP   - DONE - OrthoCachedTiledMapRenderer
    - DONE - IP   - DONE - OrthogonalTiledMapRenderer

LUGHSHARP/SOURCE/MAPS/TILED/TILES
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      - DONE - AnimatedTileBuilder
    - DONE - DONE - DONE - AnimatedTileMapTile
    - DONE - IP   - DONE - StaticTileBuilder
    - DONE - DONE - DONE - StaticTiledMapTile

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/MATHS
----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Affine2
    - DONE - DONE - DONE - Bezier
    -      -      - DONE - Bresenham2
    -      -      - DONE - BSpline
    -      -      - DONE - CatmullRomSpline
    - DONE - DONE - DONE - Circle
    -      -      - DONE - ConvexHull
    -      -      - DONE - CumulativeDistribution
    -      -      - DONE - DelaunayTriangulator        Unsure about method ComputeTriangles()
    -      -      - DONE - EarClippingTriangulator     Needs some testing
    - DONE - DONE - DONE - Ellipse
    -      -      - DONE - FloatCounter
    -      -      - DONE - FloatMatrixStructs
    -      -      - DONE - Frustrum
    -      -      - DONE - GeometryUtils
    -      -      - DONE - GridPoint2
    -      -      - DONE - GridPoint3
    -      -      - DONE - Interpolation
    -      -      - DONE - Interpolator
    -      -      - DONE - Intersector
    - DONE - IP   - DONE - IPath
    -      -      - DONE - IShape2D             Add more methods / properties?
    - DONE - DONE - DONE - IVector
    -      -      - DONE - MathUtils
    -      -      - DONE - Matrix3
    -      -      - DONE - Matrix4
    -      -      - DONE - NumberUtils
    - DONE - DONE - DONE - NumericConverter
    - DONE - IP   - DONE - Orientation          Is this in the right namespace?
    - DONE - DONE - DONE - Plane
    - DONE - DONE - DONE - Point2D
    -      -      - DONE - Polygon
    - DONE - DONE - DONE - Polyline
    -      -      - DONE - Quaternion
    -      -      - DONE - RandomXS128
    - DONE - DONE - DONE - Rectangle
    -      -      - DONE - SimpleVectors
    -      -      - DONE - Vector2
    -      -      - DONE - Vector3
    - IP   - IP   - DONE - Vector4              Needs completing ( see Vector2, Vector3 )
    -      -      - DONE - WindowedMean

LUGHSHARP/SOURCE/MATH/COLLISION
-------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - IP   - DONE - BoundingBox
    - DONE - DONE - DONE - Box
    - DONE - DONE - DONE - Ray
    -      -      - DONE - Segment
    -      -      - DONE - Sphere

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHPHYSICS
-----------

    CODE    DOCU    FOOTER
    ----    ----    ------
    - DONE - DONE - DONE - Body
    - DONE - DONE - DONE - BodyDef
    - DONE - DONE - DONE - Box2D
    - DONE - IP   - DONE - Box2DDebugRenderer
    - DONE - IP   - DONE - Contact
    -      -      -      - ContactImpulse
    - DONE - DONE - DONE - Filter
    - DONE - IP   - DONE - Fixture
    - DONE - DONE - DONE - FixtureDef
    -      -      -      - IContactFilter
    -      -      -      - IContactListener
    -      -      -      - IDestructionListener
    -      -      -      - IQueryCallback
    - DONE - IP   - DONE - IRayCastCallback
    - DONE - IP   - DONE - LockPolyfill
    - DONE - IP   - DONE - Manifold
    - DONE - IP   - DONE - ManifoldPoint
    - DONE - DONE - DONE - MassData
    - DONE - DONE - DONE - NativeScratch
    - DONE - DONE - DONE - PhysicsContants
    - DONE - DONE - DONE - Transform
    - DONE - IP   - DONE - World
    - DONE - DONE - DONE - WorldManifold

LUGHPHYSICS/GRAPHICS
--------------------

    CODE    DOCU    FOOTER
    ----    ----    ------
    - DONE - IP   - DONE - ParticleEmitterBox2D

LUGHPHYSICS/JOINTS
------------------

    CODE    DOCU    FOOTER
    ----    ----    ------
    -      -      -      - DistanceJoint
    -      -      -      - DistanceJointDef
    -      -      -      - FrictionJoint
    -      -      -      - FrictionJointDef
    -      -      -      - GearJoint
    -      -      -      - GearJointDef
    -      -      -      - Joint
    -      -      -      - JointDef
    -      -      -      - JointEdge
    -      -      -      - MotorJoint
    -      -      -      - MotorJointDef
    -      -      -      - MouseJoint
    -      -      -      - MouseJointDef
    -      -      -      - PrismaticJoint
    -      -      -      - PrismaticJointDef
    -      -      -      - PulleyJoint
    -      -      -      - PulleyJointDef
    -      -      -      - RevoluteJoint
    -      -      -      - RevoluteJointDef
    -      -      -      - RopeJoint
    -      -      -      - RopeJointDef
    -      -      -      - WeldJoint
    -      -      -      - WeldJointDef
    -      -      -      - WheelJoint
    -      -      -      - WheelJointDef

LUGHPHYSICS/SHAPES
------------------

    CODE    DOCU    FOOTER
    ----    ----    ------
    -      -      -      - ChainShape
    -      -      -      - CircleShape
    -      -      -      - EdgeShape
    -      -      -      - PolygonShape
    - DONE - IP   - DONE - Shape

LUGHPHYSICS/UTILS
-----------------

    CODE    DOCU    FOOTER
    ----    ----    ------
    - DONE - IP   - DONE - B2BodyDescriptor
    - DONE - DONE - DONE - BodyBuilder
    - DONE - DONE - DONE - Box2DContactListener
    - DONE - DONE - DONE - CollisionFilter          Needs more descriptive comments
    - DONE - DONE - DONE - PhysicsBody
    - DONE - IP   - DONE - PhysicsBodyType

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/NETWORK - TEMPORARILY SHELVED
------------------------

    These classes do not need to be completed as yet. I am leaving them here for
    me to work on at my leisure, to learn more about Http and Sockets.
    Users of this framework can use them as a reference for their own implementations
    or, better still, use libraries such as RestSharp etc.


      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - HttpParameterUtils
    - IP   - IP   - DONE - HttpRequestBuilder
    - IP   - IP   - DONE - HttpStatus
    - IP   - IP   - DONE - IHttpRequestHeader
    - IP   - IP   - DONE - IHttpResponseHeader
    - IP   - IP   - DONE - INet
    - IP   - IP   - DONE - IServerSocket
    - IP   - IP   - DONE - ISocket
    - IP   - IP   - DONE - NetHandler
    - IP   - IP   - DONE - NetImpl
    - IP   - IP   - DONE - NetServerSocketImpl
    - IP   - IP   - DONE - NetSocketImpl
    - IP   - IP   - DONE - ServerSocketHints
    - IP   - IP   - DONE - SocketHints

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/SCENE2D
------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Actor
    - DONE - DONE - DONE - Event
    - DONE - DONE - DONE - Group
    - DONE - DONE - DONE - IAction
    - DONE - DONE - DONE - InputEvent
    - DONE - DONE - DONE - SceneAction
    - DONE - DONE - DONE - Stage
    - DONE - DONE - DONE - Touchable
    - DONE - DONE - DONE - TouchFocus

LUGHSHARP/SOURCE/SCENE2D/ACTIONS
--------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AddAction
    - DONE - DONE - DONE - AddListenerAction
    - DONE - DONE - DONE - AfterAction
    - DONE - DONE - DONE - AlphaAction
    - DONE - DONE - DONE - ColorAction
    - DONE - DONE - DONE - CountdownEventAction
    - DONE - DONE - DONE - DelayAction
    - DONE - DONE - DONE - DelegateAction
    - IP   - IP   - DONE - EventAction
    - IP   - IP   - DONE - FloatAction
    - IP   - IP   - DONE - IntegerAction
    - IP   - IP   - DONE - LayoutAction
    - IP   - IP   - DONE - MoveByAction
    - IP   - IP   - DONE - MoveToAction
    - IP   - IP   - DONE - ParallelAction
    - IP   - IP   - DONE - RelativeTemporalAction
    - IP   - IP   - DONE - RemoveAction
    - IP   - IP   - DONE - RemoveActorAction
    - IP   - IP   - DONE - RemoveListenerAction
    - IP   - IP   - DONE - RepeatAction
    - IP   - IP   - DONE - RotateByAction
    - IP   - IP   - DONE - RotateToAction
    - IP   - IP   - DONE - RunnableAction
    - IP   - IP   - DONE - ScaleByAction
    - IP   - IP   - DONE - ScaleToAction
    - IP   - IP   - DONE - SceneActions
    - IP   - IP   - DONE - SequenceAction
    - DONE - DONE - DONE - SizeByAction
    - DONE - DONE - DONE - SizeToAction
    - DONE - DONE - DONE - TemporalAction
    - DONE - DONE - DONE - TimeScaleAction
    - DONE - DONE - DONE - TouchableAction
    - DONE - DONE - DONE - VisibleAction

LUGHSHARP/SOURCE/SCENE2D/LISTENERS
----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - ActorGestureListener
    - DONE - IP   - DONE - ChangeListener
    - IP   - IP   - DONE - ClickListener
    - IP   - IP   - DONE - DialogChangeListener
    - IP   - IP   - DONE - DialogFocusListener
    - IP   - IP   - DONE - DialogInputListener
    - IP   - IP   - DONE - DragListener
    - IP   - IP   - DONE - DragScrollListener
    - DONE - DONE - DONE - FocusListener
    - DONE - DONE - DONE - IEventListener
    - DONE - DONE - DONE - InputListener
    - DONE - DONE - DONE - ScrollPaneCaptureListener
    - DONE - DONE - DONE - ScrollPaneGestureListener
    - DONE - DONE - DONE - ScrollPaneScrollListener

LUGHSHARP/SOURCE/SCENE2D/UI
---------------------------

    'xxxx' means Not Applicable.

      CODE   DOCU   FOOTER IStyleable
      ----   ----   ------ ----------
    - DONE - DONE - DONE - DONE - ---- - Button               - 
    - DONE - DONE - DONE - xxxx - ---- - ButtonGroup          - 
    - DONE - DONE - DONE - xxxx - ---- - Cell                 - 
    - DONE - DONE - DONE - DONE - ---- - CheckBox             - 
    - DONE - DONE - DONE - xxxx - ---- - Container            - 
    - DONE - DONE - DONE - DONE - ---- - Dialog               - 
    - DONE - DONE - DONE - xxxx - ---- - HorizontalGroup      - 
    - DONE - DONE - DONE - DONE - ---- - ImageButton          - 
    - DONE - DONE - DONE - DONE - ---- - ImageTextButton      - 
    - DONE - DONE - DONE - xxxx - ---- - IOnScreenKeyboard    - 
    - DONE - DONE - DONE - xxxx - ---- - IStyleable           - 
    - DONE - DONE - DONE - DONE - ---- - Label                - 
    - DONE - DONE - DONE - DONE - ---- - ListBox              - 
    - DONE - DONE - DONE - xxxx - ---- - ParticleEffectActor  - 
    - DONE - DONE - DONE - DONE - ---- - ProgressBar          - 
    - DONE - DONE - DONE - xxxx - ---- - Scene2DImage         - 
    - DONE - DONE - DONE - DONE - ---- - ScrollPane           - 
    - DONE - DONE - DONE - DONE - ---- - SelectBox            - 
    - DONE - DONE - DONE - xxxx - ---- - Skin                 - 
    - DONE - DONE - DONE - DONE - ---- - Slider               - 
    - DONE - DONE - DONE - DONE - ---- - SplitPane            - 
    - DONE - DONE - DONE - xxxx - ---- - Stack                - 
    - DONE - DONE - DONE - xxxx - ---- - StyleFactory         -            
    - DONE - DONE - DONE - xxxx - ---- - StyleRegistry        -
    - DONE - DONE - DONE - xxxx - ---- - Table                - 
    - DONE - DONE - DONE - DONE - ---- - TextArea             - 
    - DONE - DONE - DONE - DONE - ---- - TextButton           - 
    - DONE - DONE - DONE - DONE - ---- - TextField            - 
    - DONE - DONE - DONE - xxxx - ---- - TextTooltip          - 
    - DONE - DONE - DONE - xxxx - ---- - TooltipManager       - 
    - DONE - DONE - DONE - DONE - ---- - Touchpad             - 
    - DONE - DONE - DONE - xxxx - ---- - Tree                 - 
    - DONE - DONE - DONE - xxxx - ---- - Value                - 
    - DONE - DONE - DONE - xxxx - ---- - VerticalGroup        - 
    - DONE - DONE - DONE - xxxx - ---- - Widget               - 
    - DONE - DONE - DONE - xxxx - ---- - WidgetGroup          - 
    - DONE - DONE - DONE - DONE - ---- - Window               - 

LUGHSHARP/SOURCE/SCENE2D/UI/STYLES
----------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ButtonStyle
    - DONE - DONE - DONE - CheckBoxStyle
    - DONE - DONE - DONE - WindowStyle
    - DONE - DONE - DONE - ImageButtonStyle
    - DONE - DONE - DONE - ImageTextButtonStyle
    - DONE - DONE - DONE - ISceneStyle
    - DONE - DONE - DONE - LabelStyle
    - DONE - DONE - DONE - ListBoxStyle
    - DONE - DONE - DONE - ProgressBarStyle
    - DONE - DONE - DONE - ScrollPaneStyle
    - DONE - DONE - DONE - SelectBoxStyle
    - DONE - DONE - DONE - SliderStyle
    - DONE - DONE - DONE - SplitPaneStyle
    - DONE - DONE - DONE - TextButtonStyle
    - DONE - DONE - DONE - TextFieldStyle
    - DONE - DONE - DONE - TextTooltipStyle
    - DONE - DONE - DONE - TouchpadStyle
    - DONE - DONE - DONE - TreeStyle
    - DONE - DONE - DONE - WindowStyle

LUGHSHARP/SOURCE/SCENE2D/UTPANELS
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - IP   - IP   - DONE - AbstractUIPanelManager
    - DONE - DONE - DONE - DefaultUIPanel
    - DONE - DONE - DONE - IUIPanel

LUGHSHARP/SOURCE/SCENE2D/UTILS
------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ArraySelection
    - DONE - DONE - DONE - BaseDrawable
    - DONE - DONE - DONE - DragAndDrop
    - DONE - DONE - DONE - DrawableUtils
    - DONE - DONE - DONE - ICullable
    - DONE - DONE - DONE - IDisableable
    - DONE - DONE - DONE - ILayout
    - DONE - DONE - DONE - ISceneDrawable
    - DONE - DONE - DONE - ITransformDrawable
    - DONE - DONE - DONE - NinePatchDrawable
    - DONE - DONE - DONE - Scene2DUtils
    - DONE - DONE - DONE - ScenePoolAdapter
    - DONE - DONE - DONE - ScissorStack
    - DONE - DONE - DONE - Selection
    - DONE - DONE - DONE - SpriteDrawable
    - DONE - DONE - DONE - TextureRegionDrawable
    - DONE - DONE - DONE - TiledDrawable
    - DONE - DONE - DONE - UIElementBuilder

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/UTILS
----------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - Align
    - DONE - DONE - DONE - AlignUtils
    - DONE - DONE - DONE - AsyncExecutor
    - DONE - DONE - DONE - AsyncResult
    - DONE - DONE - DONE - BaseClassFactory
    - DONE - DONE - DONE - BinaryHeap
    - DONE - DONE - DONE - Bits
    - DONE - DONE - DONE - BoundedValue
    - DONE - DONE - DONE - Buffer<T>
    - DONE - DONE - DONE - BufferUtils
    - DONE - DONE - DONE - ByteOrder
    - DONE - DONE - DONE - ComparableTimSort
    - DONE - DONE - DONE - DataOutput
    - DONE - DONE - DONE - DataUtils
    - DONE - DONE - DONE - Dir
    - DONE - DONE - DONE - Direction
    - DONE - DONE - DONE - GameItem
    // ------------------------------------------
    - IP   - IP   - DONE - GameTime                     May be abandoned
    // ------------------------------------------
    - DONE - DONE - DONE - HashHelpers
    - DONE - DONE - DONE - I18NBundle
    - DONE - DONE - DONE - IClipboard
    - DONE - DONE - DONE - IDrawable
    - DONE - DONE - DONE - IManaged
    - DONE - DONE - DONE - IReadable
    - DONE - DONE - DONE - IResetable
    - DONE - DONE - DONE - MinimalCrc32
    - DONE - DONE - DONE - Movement
    - DONE - DONE - DONE - Multiplexer
    - DONE - DONE - DONE - NumberParsing
    - DONE - DONE - DONE - QuadTreeFloat
    - DONE - DONE - DONE - QuickSelect
    - DONE - DONE - DONE - Scaling
    - DONE - DONE - DONE - ScreenUtils
    - DONE - DONE - DONE - Selector
    - DONE - DONE - DONE - SortUtils
    - DONE - DONE - DONE - SystemArrayUtils
    - DONE - DONE - DONE - TimeUtils
    - DONE - DONE - DONE - TimSort

LUGHSHARP/SOURCE/UTILS/EFFECTS
------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - StarField
    - DONE - DONE - DONE - StarFieldMode
    - DONE - DONE - DONE - StarObject

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/SOURCE/UTILS/EXCEPTIONS
---------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - AssetNotLoadedException
    - DONE - DONE - DONE - Guard
    - DONE - DONE - DONE - InvalidUIStyleException
    - DONE - DONE - DONE - ListenerFailureException
    - DONE - DONE - DONE - RuntimeException
    - DONE - DONE - DONE - SerializationException

LUGHSHARP/SOURCE/UTILS/JSON - POSSIBLY BEING SHELVED
---------------------------

    ///////////////////////////////////////////////
    ALL JSON CLASSES NEED FULLY TESTING!!!
    ///////////////////////////////////////////////

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - EnumArrayConverterFactory
    - DONE - IP   - DONE - Json
    - DONE - DONE - DONE - JsonFieldAttribute
    - IP   - IP   - DONE - JsonMatcher          May not be needed / To Be Removed
    - DONE - IP   - DONE - JsonNameAttribute
    - DONE - IP   - DONE - JsonOutput
    - DONE - DONE - DONE - JsonOutputType
    - IP   - IP   - DONE - JsonReader
    - IP   - IP   - DONE - JsonSkimmer          May not be needed / To Be Removed
    - DONE - IP   - DONE - JsonString
    - DONE - IP   - DONE - JsonValue
    - DONE - IP   - DONE - JsonWriter

LUGHSHARP/SOURCE/UTILS/LOGGING
------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ActorDefinitionAttribute
    - DONE - DONE - DONE - FPSLogger
    - DONE - DONE - DONE - IPreferences
    - DONE - DONE - DONE - LughGameState
    - DONE - DONE - DONE - PerformanceCounter
    - DONE - DONE - DONE - PerformanceCounters
    - DONE - DONE - DONE - Preferences
    - DONE - DONE - DONE - PropertiesUtils
    - DONE - DONE - DONE - Stats
    - DONE - DONE - DONE - SystemMeters
    - DONE - DONE - DONE - TraceLog
    - DONE - DONE - DONE - UnstableApiAttribute

LUGHSHARP/SOURCE/UTILS/POOLING
------------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - ConcurrentPool
    - DONE - DONE - DONE - DefaultPool
    - DONE - DONE - DONE - FlushablePool
    - DONE - DONE - DONE - IClearablePool
    - DONE - DONE - DONE - IPool / IPool<T>
    - DONE - DONE - DONE - IPoolable
    - DONE - DONE - DONE - IPoolSupplier
    - DONE - DONE - DONE - Pool
    - DONE - DONE - DONE - PooledLinkedList
    - DONE - DONE - DONE - PoolManager
    - DONE - DONE - DONE - PoolsMap

LUGHSHARP/SOURCE/UTILS/XML
--------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE - DONE - DONE - XmlReader
    - DONE - DONE - DONE - XmlWriter

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -


LUGHSHARP/EXTENSIONS/SOURCE - TEMPORARILY SHELVED
---------------------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    -      -      - DONE - GameSprite
    -      -      - DONE - GraphicID
    -      -      - DONE - IGameSprite
    -      -      - DONE - SpriteDescriptor
    -      -      - DONE - TileID

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

LUGHSHARP/TESTS
---------------

      CODE   DOCU   FOOTER
      ----   ----   ------
    - DONE -      - DONE - AssetManagerTest
    - DONE -      - DONE - ClickListenerTests
    -      -      -      - ColorTest
    -      -      -      - FilepathTest
    -      -      -      - ILughTest
    -      -      -      - ImagePackerTest
    -      -      -      - InputTest
    -      -      -      - LughGLTest
    -      -      -      - Matrix4Test
    -      -      -      - NumericConverterTest
    -      -      -      - PixmapPackerTest
    -      -      -      - PreferencesTest
    -      -      -      - SkinLoadingTest
    -      -      -      - SpriteBatchTest
    -      -      -      - TableTest
    -      -      -      - TextureAtlasTest
    -      -      -      - TexturePackerTest
    -      -      -      - TexturePackerUpscaleTest
    -      -      -      - TiledMapPackerTest
    -      -      -      - TiledMapPackerTestRenderer
    -      -      -      - UIElementBuilderTest

- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

