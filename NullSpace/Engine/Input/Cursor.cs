using Microsoft.Xna.Framework.Input;

namespace NullSpace
{
    public partial class NullSpace
    {
        public enum CursorType
        {
            Arrow, 
            ArrowClick, 
            Glass, 
            Hidden,
            Glove_Grab, 
            Glove_Hold, 
            Glove_Pointer, 
            Glove_PointerClick,
            Axe,
            AxeClick,
            Plant,
            PlantClick,
            Build,
            BuildClick,
            Bucket_Fill,
            Bucket_Spill,
            Beer_Spill,
            Sickle,
            SickleClick,
            Fish,
            SprayBottle,
            Hoe,
            Secateurs,
            Invalid,

            // Ones we work with
            Pointer, 
            PointerClick, 
            Grab, 
            Hold
        }

        Dictionary<CursorType, MouseCursor> Cursors = new Dictionary<CursorType, MouseCursor>();
        public static CursorType TargetCursor = CursorType.Arrow;

        public void InitCursors()
        {
            Cursors[CursorType.Arrow] = MouseCursor.FromTexture2D(Textures["ui/cursors/arrow"].Texture, 2, 2);
            Cursors[CursorType.ArrowClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/arrow"].Texture, 2, 0);
            Cursors[CursorType.Glass] = MouseCursor.FromTexture2D(Textures["ui/cursors/glass"].Texture, 24, 21);
            Cursors[CursorType.Glove_Pointer] = MouseCursor.FromTexture2D(Textures["ui/cursors/hand_point"].Texture, 2, 8);
            Cursors[CursorType.Glove_PointerClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/hand_point_click"].Texture, 2, 8);
            Cursors[CursorType.Glove_Grab] = MouseCursor.FromTexture2D(Textures["ui/cursors/hand_grab"].Texture, 12, 12);
            Cursors[CursorType.Glove_Hold] = MouseCursor.FromTexture2D(Textures["ui/cursors/hand_hold"].Texture, 12, 12);
            Cursors[CursorType.Hidden] = MouseCursor.FromTexture2D(Textures["empty"].Texture, 0, 0);
            Cursors[CursorType.Build] = MouseCursor.FromTexture2D(Textures["ui/cursors/build"].Texture, 14, 20);
            Cursors[CursorType.BuildClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/build_click"].Texture, 14, 20);
            Cursors[CursorType.Plant] = MouseCursor.FromTexture2D(Textures["ui/cursors/plant"].Texture, 16, 36);
            Cursors[CursorType.PlantClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/plant_click"].Texture, 16, 36);
            Cursors[CursorType.Axe] = MouseCursor.FromTexture2D(Textures["ui/cursors/chop"].Texture, 2, 12);
            Cursors[CursorType.AxeClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/chop_click"].Texture, 2, 12);
            Cursors[CursorType.Bucket_Fill] = MouseCursor.FromTexture2D(Textures["ui/cursors/bucket_fill"].Texture, 2, 12);
            Cursors[CursorType.Bucket_Spill] = MouseCursor.FromTexture2D(Textures["ui/cursors/bucket_spill"].Texture, 2, 18);
            Cursors[CursorType.Beer_Spill] = MouseCursor.FromTexture2D(Textures["ui/cursors/beer"].Texture, 2, 18);
            Cursors[CursorType.Sickle] = MouseCursor.FromTexture2D(Textures["ui/cursors/harvest"].Texture, 2, 12);
            Cursors[CursorType.SickleClick] = MouseCursor.FromTexture2D(Textures["ui/cursors/harvest_click"].Texture, 2, 18);
            Cursors[CursorType.Fish] = MouseCursor.FromTexture2D(Textures["ui/cursors/fish"].Texture, 2, 12);
            Cursors[CursorType.SprayBottle] = MouseCursor.FromTexture2D(Textures["zones/farm/spray_bottle"].Texture, 2, 12);
            Cursors[CursorType.Hoe] = MouseCursor.FromTexture2D(Textures["zones/farm/hoe"].Texture, 2, 12);
            Cursors[CursorType.Secateurs] = MouseCursor.FromTexture2D(Textures["zones/farm/secateurs"].Texture, 2, 12);
            Cursors[CursorType.Invalid] = MouseCursor.FromTexture2D(Textures["ui/misc/red_x"].Texture, 12, 12);

            CycleCursors();
        }

        int cursorIndex;
        public void CycleCursors()
        {
            Cursors[CursorType.Pointer] = Cursors[CursorType.Glove_Pointer];
            Cursors[CursorType.PointerClick] = Cursors[CursorType.Glove_PointerClick];
            Cursors[CursorType.Grab] = Cursors[CursorType.Glove_Grab];
            Cursors[CursorType.Hold] = Cursors[CursorType.Glove_Hold];

            cursorIndex = (cursorIndex + 1) % 2;
        }
    }
}
