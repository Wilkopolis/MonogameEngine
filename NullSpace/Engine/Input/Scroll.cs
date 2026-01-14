namespace NullSpace;

public partial class NullSpace
{
    void OnScrollUp()
    {
        Vector2 MousePos = CurrentMouseState.ToVector();
        Root.OnScrollUp(MousePos);

        //
        // if (GlobalFlags["INSQUAD"] == 1)
        // {
        //     Screens.Dungeon_Squad.OnScrollUp();
        // }
        //
        // // if in settings
        // if (Elements.ContainsKey("Settings_entry_scroll_bar"))
        // {
        //     float maxScroll = -420;
        //
        //     ScrollOffsets["settings_input"].Y += -60;
        //     ScrollOffsets["settings_input"].Y = Math.Clamp(ScrollOffsets["settings_input"].Y, maxScroll, 0);
        //
        //     float percentComplete = ScrollOffsets["settings_input"].Y / maxScroll;
        //     Element scrollBar = Elements["Settings_entry_scroll_bar"];
        //     scrollBar.Position.Y = 359 + percentComplete * 280;
        // }
        //
        // if (GlobalFlags["INLOAD"] == 1 && ScrollOffsets["scrollMax"].Y != 0)
        // {
        //     float maxScroll = ScrollOffsets["scrollMax"].Y;
        //
        //     ScrollOffsets["load_screen"].Y -= 60;
        //     ScrollOffsets["load_screen"].Y = Math.Clamp(ScrollOffsets["load_screen"].Y, maxScroll, 0);
        //
        //     float percentComplete = ScrollOffsets["load_screen"].Y / maxScroll;
        //     Element scrollBar = Elements["load_scroll_bar"];
        //     scrollBar.Position.Y = 230 + percentComplete * 630;
        // }

        // if (Elements3.ContainsKey("help_scroll_bar") && ScrollOffsets["scrollMax"].Y != 0)
        // {
        //     if (HelpScrollIndex < ((CompoundElement)Elements3["help_results_storage_filtered"]).GetElements().Count - 13)
        //     {
        //         float maxScroll = ScrollOffsets["scrollMax"].Y;
        //
        //         ScrollOffsets["help_scroll"].Y -= 60;
        //         ScrollOffsets["help_scroll"].Y = Math.Clamp(ScrollOffsets["help_scroll"].Y, maxScroll, 0);
        //
        //         float percentComplete = ScrollOffsets["help_scroll"].Y / maxScroll;
        //         Element scrollBar = Elements3["help_scroll_bar"];
        //         scrollBar.Position.Y = 250 + percentComplete * (791 - Elements3["help_scroll_bar"].Height);
        //
        //         HelpScrollIndex++;
        //
        //         Help_OnScroll();
        //     }
        // }
    }
    
    void OnScrollDown()
    {
        Vector2 MousePos = CurrentMouseState.ToVector();
        Root.OnScrollDown(MousePos);

        // if (GlobalFlags["INPARTY"] == 1 && ScrollOffsets["scrollMax"].Y != 0)
        // {
        // }
        //
        // if (GlobalFlags["INSQUAD"] == 1)
        // {
        //     Screens.Dungeon_Squad.OnScrollDown();
        // }
        //
        // // if in settings
        // if (Elements.ContainsKey("Settings_entry_scroll_bar"))
        // {
        //     float maxScroll = -420;
        //
        //     ScrollOffsets["settings_input"].Y += 60;
        //     ScrollOffsets["settings_input"].Y = Math.Clamp(ScrollOffsets["settings_input"].Y, maxScroll, 0);
        //
        //     float percentComplete = ScrollOffsets["settings_input"].Y / maxScroll;
        //     Element scrollBar = Elements["Settings_entry_scroll_bar"];
        //     scrollBar.Position.Y = 359 + percentComplete * 280;
        // }
        //
        // if (GlobalFlags["INLOAD"] == 1 && ScrollOffsets["scrollMax"].Y != 0)
        // {
        //     float maxScroll = ScrollOffsets["scrollMax"].Y;
        //
        //     ScrollOffsets["load_screen"].Y += 60;
        //     ScrollOffsets["load_screen"].Y = Math.Clamp(ScrollOffsets["load_screen"].Y, maxScroll, 0);
        //
        //     float percentComplete = ScrollOffsets["load_screen"].Y / maxScroll;
        //     Element scrollBar = Elements["load_scroll_bar"];
        //     scrollBar.Position.Y = 230 + percentComplete * 630;
        // }

        // if (Elements3.ContainsKey("help_scroll_bar") && ScrollOffsets["scrollMax"].Y != 0)
        // {
        //     float maxScroll = ScrollOffsets["scrollMax"].Y;
        //
        //     ScrollOffsets["help_scroll"].Y += 60;
        //     ScrollOffsets["help_scroll"].Y = Math.Clamp(ScrollOffsets["help_scroll"].Y, maxScroll, 0);
        //
        //     float percentComplete = ScrollOffsets["help_scroll"].Y / maxScroll;
        //     Element scrollBar = Elements3["help_scroll_bar"];
        //     scrollBar.Position.Y = 250 + percentComplete * (791 - Elements3["help_scroll_bar"].Height);
        //
        //     HelpScrollIndex--;
        //
        //     Help_OnScroll();
        // }
    }
}