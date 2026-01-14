namespace NullSpace;

public partial class NullSpace
{
    enum InputContext
    {
        DungeonFloor,
        DungeonPostFloor,
        DungeonLevelSelect,
        Party,
        Squad,
        Menu,
        Setting,
        MainMenu,
        MainNewShift,
        CombatPrep,
        CombatTactics,
        Combat,
        CombatPost,
        Prompt,
        EventAnvil,
        EventForge,
        EventCarousel,
        EventCauldron,
        EventLibrary,
        EventTactics,
        EventVendor,
        EventWarRoom,
        EventPrison,
        EventWorkshop,
    }

    static void Input_ResetInteractive()
    {
        // this is different than incutscene
        // I'm just going to keep incutscene seperate because I don't care and it
        // doesn't mess anything up
        
        // look at all the screen states, and set interactive based on whats visible
        Input_Reset();
    }
    
    static void Input_Reset()
    {
        var type = typeof(Screens);
        foreach (var field in type.GetFields())
        {
            Screen value = (Screen)field.GetValue(null);
            if (value != null)
            {
                value.SetMouseInteractive(false);
                value.SetKeyboardInteractive(false);
            }
        }

        Root.SetMouseInteractive(true);
        Root.SetKeyboardInteractive(true);
    }
}