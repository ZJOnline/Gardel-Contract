using System;

namespace GPCommon
{
    public class ConsoleRemoteDeviceInfo : ConsoleComponent
    {
        private string _info = null;
        public override void OnGUIDrawing()
        {
            if (!DebugConsoleRemote.Enabled) return;

            if (_info == null)
                _info = $"{DebugConsoleRemote.DeviceInfo} / {DebugConsoleRemote.LaunchTime}";

            GUIHelper.PrintShadowedText(_info,
                GUIHelper.RatioRect(0.01f, 0.01f, 0.35f, 0.07f));

            GUIHelper.PrintShadowedText($"{DateTime.Now:HH时mm分ss秒}",
                GUIHelper.RatioRect(0.01f, 0.033f, 0.35f, 0.07f));
        }
    }
}