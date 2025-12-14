using UnityEngine;

namespace GPCommon
{
    public class MainMenuTrigger : ConsoleComponent
    {
        public ConsoleMainMenu MainMenu;
        public bool ShowMenu;

        public MainMenuTrigger()
        {
            MainMenu = new ConsoleMainMenu();
        }

        public override void OnGUIDrawing()
        {
            var customButton = new GUIStyle("button")
            {
                fontSize = DebugConsole.FontSize
            };

            if (GUI.Button(
                GUIHelper.RatioRect(DebugConsole.RSpacing, 0.1f, DebugConsole.BtnRWidth / 2, DebugConsole.BtnRHeight),
                "Console", customButton))
                ShowMenu = !ShowMenu; // Toggle main menu

            if (ShowMenu)
                MainMenu.OnGUIDrawing();
        }
    }
}