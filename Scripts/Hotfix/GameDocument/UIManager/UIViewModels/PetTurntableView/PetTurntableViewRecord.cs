using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Text;
using System;

namespace ETHotfix
{
    public class PetTurntableViewRecord : UIControllerBase, ILoopListResizableItem<PetTurntableRecord>
    {
        [UIFieldInit("text")]
        public UnityEngine.UI.Text text;

        private static readonly string ColorStr = "#3bff21";

        public event Action OnSizeChanged;
        public void SetData(PetTurntableRecord data)
        {
            string recordStrTemp = string.Empty;
            for (int i = 0; i < data.Bonus.Count; i++)
            {
                var reward = data.Bonus[i];
                if (i < data.Bonus.Count - 1)
                {
                    recordStrTemp += ($"{reward.Name}x{reward.Num},".SetColor(reward.Quality.GetQualityColor()));
                }
                else
                {
                    recordStrTemp += ($"{reward.Name}x{reward.Num}".SetColor(reward.Quality.GetQualityColor()));
                }
            }
            var recordStr = $"{data.LuckyManName.SetColorByForamt(ColorStr)}{GameDocument.Instance.StrLib[494]}{recordStrTemp}";
            text.text = recordStr;

            Canvas.ForceUpdateCanvases();
            OnSizeChanged?.Invoke();
        }

    }
}
