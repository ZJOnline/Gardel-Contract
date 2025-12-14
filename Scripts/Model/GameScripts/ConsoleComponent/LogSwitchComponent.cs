using GPCommon;
using UnityEngine;

public class LogSwitchComponent : ConsoleComponent
{
    public override void OnGUIDrawing()
    {
        GUILayout.BeginArea(GUIHelper.RatioRect(0.2f, 0.1f, 0.7f, 0.8f));
        bool isOpenLog = DebugConsole.NeedToLog;
        bool isOpenLogNow = GUILayout.Toggle(isOpenLog, "开启日志");
        if(isOpenLog != isOpenLogNow)
        {
            DebugConsole.OpenLog(isOpenLogNow);
        }
        GUILayout.EndArea();
    }
}
