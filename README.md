
( Heavily Work In Progress )


C# 2D Game Framework project inspired by, but not a direct copy of, the Java LibGDX Game Framework.


COMPLETED:
----------

- Asset Management.
- TexturePacker support.
- OpenGL 2D Graphics.
- TiledMap support.
- BitmapFont support.
- Freetype Font support.
- Json handling to support GUI Skins.
- Ninepatch support
- Sprite2D animations.
- ImagePacker
- Input System.
- TiledMap Animated Tiles.
- Sprite Scrolling.
- Update Logger.Debug and Logger.Error to accept NULL messages and report them as such.
- Box2D Physics support ( via LughPhysics )
- Audio needs testing and/or finishing.
- Freetype Font Support

IN PROGRESS:
------------

- TiledMapPacker support.
- Documentation comments.
- Wiki
- Scene2D UI is not yet complete.
      1. I'm currently testing the UI Actors and their functionality.
      2. I'm working on adding StyleRegistry and StyleFactory classes to enable
         creation and use of GUI UI Actors without the need for Json Skin files,
         although support for Json Skins will still be retained.
      3. Listbox currently has a bug where the indicated item does not match the
         selected item. It is the indicated item that is wrong. 27/12/26

    - Something for consideration:

      All Styles should provide a fully defined default style. This will remove any possibility
      of problems with the default style not being defined..

    - For SelectBox, ListBox and ScrollPane - consider adding a default background.

    - For SelectBox, ListBox and ScrollPane, I'm considering creating a new class that inherits from
      ScrollPane and adds a ListBox to it. This will allow for easier use of these classes and will also
      allow for easier customisation of the ListBox within the ScrollPane.

    - File GLBindings.cs needs splitting up into multiple files, using 'partial', because of
      the size of it. It's far too big to be manageable.
      I've begun arranging the methods into #regions to help with this.

TODO:
-----

- 3D Graphics needs testing and/or finishing.
- 2D Particle System needs testing and/or finishing.
- Distance Field Font generation.
- Full LughJson library.
- Full LughXML library.
- Tidy up the test classes. (Create LughTest project?)
- Adopt MIT-NC Licence?

TESTS NEEDED:
-------------

- Maths
- GUI
- Network
- TiledMap
- Audio
- Asset Management
- Collections
- Input
- GUI UI
- Particle Effects
- Physics
- 

FUTURE UPDATES:
---------------

- Migrate to EventHandler based event system for GUI.
- Use NUnit for testing properly.
- SpriteFont support.
- Add AnimatedTileBuilder to TiledMap support.
- Network / HTTP etc.


