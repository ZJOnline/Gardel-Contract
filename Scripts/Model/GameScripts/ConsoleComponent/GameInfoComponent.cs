using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCom
{
    public class GameInfoComponent : ConsoleComponent
    {
        bool skipVersionFlow
        {
            get
            {
#if SkipVersionFlow
                return true;
#else
                return false;
#endif
            }
        }

        public override void OnGUIDrawing()
        {
            string content = $"p:{VersionManager.IsPendingRelease}  " +
                $"bVer:{VersionManager.BuildConfig.BundleVersion}  " +
                $"pVer:{VersionManager.PatchVersion}  " +
                $"skip:{skipVersionFlow} " +
                $"[{Game.Config.ConfigName}]" +
                $"[{(ConsoleSetup.GetServerTime == null ? string.Empty : ConsoleSetup.GetServerTime.Invoke().ToString())}]";

            if (MistBattleEnvironment.Instance != null)
            {
                var localPlayer = MistBattleEnvironment.Instance.LocalPlayer;
                if (localPlayer != null)
                {
                    var pos = localPlayer.Position;
                    content += $"坐标:{(int)pos.x},{(int)pos.y}";
                }
                //content += $"{ MistBattleEnvironment.Instance.GameDurationTime.ToString():.0000}";
            }
            GUIHelper.PrintShadowedText(content, GUIHelper.RatioRect(0.005f, 0.95f, 1f, 0.07f), 18);
        }
    }
}
