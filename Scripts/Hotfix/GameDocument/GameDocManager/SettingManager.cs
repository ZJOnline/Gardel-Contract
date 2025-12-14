using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    public class SettingManager : GameDocManagerBase
    {
        protected override void OnInit()
        {
            SetScreenMatchMode();
        }
        public override void Reset()
        {

        }

        public void SetScreenMatchMode()
        {
            float cutoffWidth = 0;

            var getMode = PlayerPrefsTool.ScreenMatch.GetValue();
            if (getMode == 0)
            {
                if (GameDocument.Instance.UIManager.IsBangsDevice())
                {
                    cutoffWidth = 50;
                }
                else
                {
                    var scaler = GameDocument.Instance.UIManager.UIRootCanvas.GetComponent<CanvasScaler>();
                    float height = scaler.referenceResolution.y;
                    float screenAp = (float)Screen.width / Screen.height;
                    float screenWidth = height * screenAp;
                    float screenAp_safe = Screen.safeArea.width / Screen.safeArea.height;
                    float screenWidth_safe = height * screenAp_safe;

                    cutoffWidth = screenWidth - screenWidth_safe;
                }

            }
            else if (getMode == 1)
            {
                cutoffWidth = 50;
            }
            else if (getMode == 2)
            {
                cutoffWidth = 0;
            }

            GameDocument.Instance.UIManager.CutoffRange = cutoffWidth;
        }
    }
}

