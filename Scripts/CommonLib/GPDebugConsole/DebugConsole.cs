using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using IngameDebugConsole;
using Object = UnityEngine.Object;

namespace GPCommon
{
    public abstract class ConsoleComponent
    {
        public virtual string ComponentName()
        {
            var name = GetType().Name;
            return name.Split('.').ToList().Last();
        }

        public abstract void OnGUIDrawing();

        public virtual void OnUpdate()
        {
        }
    }

    public class DebugConsole : MonoBehaviour
    {
        public static string ResFolder = "DebugConsole";

        public static float BtnRWidth = 0.15f;
        public static float BtnRHeight = 0.07f;
        public static float RSpacing = 0.01f;

        public static int FontSize => Screen.height / 36;

        public static bool NeedToLog
        {
            get
            {
                return DebugConsole.HasSetup && CustomLogHandler.IsLogOpen;
            }
        }

        public static void OpenLog(bool isOpen)
        {
            CustomLogHandler.OpenLog(isOpen);
        }

        #region Singleton

        private static DebugConsole _instance;

        public static DebugConsole GetInstance()
        {
            if (_instance == null)
            {
                throw new Exception("Please call init before use");
            }

            return _instance;
        }

        public static void ExecuteCommand(string command)
        {
            // Handle list string parameters
            var cmdParts = command.Split(' ').ToList();
            if (cmdParts.Count > 1)
            {
                var cmdName = cmdParts[0];
                if (_instance._listStrCmds.Contains(cmdName))
                {
                    var otherPartStr = string.Join(" ", cmdParts.GetRange(1, cmdParts.Count - 1));
                    DebugLogConsole.ExecuteCommand($"{cmdName} \"{otherPartStr}\"");
                    return;
                }
            }

            DebugLogConsole.ExecuteCommand(command);
        }

        #endregion

        #region Setup Interfaces

        public static bool HasSetup;

        private static Action<DebugConsole> _onSetupSuccess;
        private static Action<DebugConsole> _onUninstall;

        private List<ConsoleComponent> _componentsList;
        private GameObject _ingameDebugConsole;

        public static void Init(Action<DebugConsole> onSetupSuccess, Action<DebugConsole> onUninstall = null)
        {
            _onSetupSuccess = onSetupSuccess;
            _onUninstall = onUninstall;

            // Create instance
            var go = new GameObject("[DebugConsole]");
            go.SetActive(false); // Default close
            DontDestroyOnLoad(go);

            _instance = go.AddComponent<DebugConsole>();
        }

        public void SetupConsole()
        {
            if (HasSetup)
                return;

            CustomLogHandler.Init();

            // Add build-in components
            _componentsList = new List<ConsoleComponent>();

            AddConsoleComponent(new FpsDetector());
            AddConsoleComponent(new MainMenuTrigger());
            AddComponentToMainMenu(new CommandButtonPanel());
            AddComponentToMainMenu(new TimerScaler());
            GetMainMenu().SetCurrentComponent<CommandButtonPanel>();

            _ingameDebugConsole =
                Instantiate(Resources.Load<GameObject>($"{ResFolder}/IngameDebugConsole"), _instance.transform);

            _instance.gameObject.SetActive(true);
            HasSetup = true;

            // Log success info
            Debug.Log("DebugConsole **Setup**");
            _onSetupSuccess?.Invoke(this);
        }

        public void UninstallConsole()
        {
            if (!HasSetup)
                return;

            if (_ingameDebugConsole != null)
                Destroy(_ingameDebugConsole);

            _instance.gameObject.SetActive(false);

            HasSetup = false;

            Debug.Log("DebugConsole **Uninstall**");

            _onUninstall?.Invoke(this);
        }

        public void AddConsoleComponent(ConsoleComponent component)
        {
            _componentsList.Add(component);
        }

        public void AddComponentToMainMenu(ConsoleComponent component)
        {
            var mainMenu = GetMainMenu();

            mainMenu?.AddConsoleComponent(component);
        }

        private List<string> _listStrCmds = new List<string>();

        public void RegisterCommands(Type t)
        {
            // Find all method which defined the attribute
            t.GetMethods().Where(
                x => Attribute.IsDefined(x, typeof(DebugConsoleItemAttribute))).ToList().ForEach(x =>
            {
                var a = x.GetCustomAttribute<DebugConsoleItemAttribute>();

                DebugLogConsole.AddCommandStatic(x.Name, a.Info, x.Name, t);

                // Add preset button if need
                if (a.IsPreset)
                    AddPresetCommandStr(x.Name, a.Info);

                if (a.IsListString)
                    _listStrCmds.Add(x.Name);
            });
        }

        public void AddPresetCommandStr(string commandStr, string displayStr = null)
        {
            GetMainMenu().GetConsoleComponent<CommandButtonPanel>()
                .AddPresetCommandStr(commandStr, displayStr ?? commandStr);
        }

        public T GetConsoleComponent<T>() where T : ConsoleComponent
        {
            return _componentsList.OfType<T>().Select(c => c).FirstOrDefault();
        }

        public void CloseMainMenu()
        {
            GetConsoleComponent<MainMenuTrigger>().ShowMenu = false;
        }

        private ConsoleMainMenu GetMainMenu()
        {
            var mainMenu = GetConsoleComponent<MainMenuTrigger>();
            return mainMenu?.MainMenu;
        }

        #endregion

        void OnGUI()
        {
            foreach (var t in _componentsList)
                t.OnGUIDrawing();
        }

        void Update()
        {
            foreach (var t in _componentsList)
                t.OnUpdate();
        }
    }
}