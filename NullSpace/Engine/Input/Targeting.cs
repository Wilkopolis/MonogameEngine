namespace NullSpace;

public partial class NullSpace
{
    public enum TargetingType 
    { 
        Water, 
        ItemMove,
        BuildingMove,
        FlaskTransfer,
        FarmSecateurs,
        FarmHoe,
        FarmSprayBottle,
        PickResearch,
        UpgradeSpark,
        Packing,
    }

    public class TargetingAction 
    {
        //public ScreenTile TargetSource;
        public TargetingType Type;
        //public TileObject TargetObject;
    }

    static TargetingAction CurrentTarget;

    static void HandleTargetingClick()
    {
        //Screens.Game.IgnoreMouseEvent = true;

        bool endTargeting = true;

        //switch (CurrentTarget.Type)
        //{
        //    case TargetingType.Water:

        //        Screens.Game.Water_HandleWaterClick();

        //        break;

        //    case TargetingType.ItemMove:

        //        endTargeting = Screens.Game.Item_HandleItemMoveClick();

        //        break;

        //    case TargetingType.UpgradeSpark:

        //        endTargeting = Screens.Game.Upgrade_HandleUpgradeClick();

        //        break;

        //    case TargetingType.BuildingMove:

        //        Screens.Game.Building_HandleBuildingMoveClick();

        //        break;

        //    case TargetingType.FlaskTransfer:

        //        Screens.Game.Alchemy_HandleFlaskTransfer();

        //        break;

        //    case TargetingType.FarmHoe:

        //        endTargeting = Screens.Game.Farm_HandleHoeClick();

        //        break;

        //    case TargetingType.FarmSecateurs:

        //        endTargeting = Screens.Game.Farm_HandleSecateursClick();

        //        break;

        //    case TargetingType.FarmSprayBottle:

        //        endTargeting = Screens.Game.Farm_HandleSprayBottleClick();

        //        break;

        //    case TargetingType.Packing:

        //        endTargeting = Screens.Game.Packing_PlacePackingPiece();

        //        break;
        //}

        if (endTargeting)
            CurrentTarget = null;
    }
}