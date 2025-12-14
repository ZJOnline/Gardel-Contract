using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace GPCommon
{
    public class CommandButtonPanel : ConsoleComponent
    {
        public override string ComponentName()
        {
            return "Command";
        }

        private readonly List<Tuple<string, string>> _commandStrList;

        public CommandButtonPanel()
        {
            _commandStrList = new List<Tuple<string, string>>();
        }

        public void AddPresetCommandStr(string commandStr, string displayStr)
        {
            _commandStrList.Add(new Tuple<string, string>(commandStr, displayStr));
        }

        public override void OnGUIDrawing()
        {
            var customButton = new GUIStyle("button")
            {
                fontSize = DebugConsole.FontSize
            };

            for (var i = 0; i < _commandStrList.Count; i++)
            {
                // Get layout rect
                var buttonRect = GUIHelper.LayoutIndexRect(i, 5, DebugConsole.BtnRWidth, DebugConsole.BtnRHeight,
                    0.1837112f, 0.06644553f);

                if (GUI.Button(buttonRect, _commandStrList[i].Item2, customButton))
                {
                    DebugConsole.ExecuteCommand(_commandStrList[i].Item1);
                }
            }
        }
    }
}