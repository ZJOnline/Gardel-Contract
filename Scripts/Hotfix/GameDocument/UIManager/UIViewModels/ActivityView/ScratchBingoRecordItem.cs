using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.GameManager.ScratchFunActivity;
using System.Text;
using System;

namespace ETHotfix
{
    public class ScratchBingoRecordItem : UIControllerBase, ILoopListResizableItem<BingoRecord>
    {
        private static readonly Color SELFCOLOR = Color.yellow;
        private static readonly Color NORMALCOLOR = Color.white;
        [UIFieldInit("text")]
        public Text RecordContent;

        public event Action OnSizeChanged;

        public void SetData(BingoRecord data)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var reward in data.Bonus)
            {
                sb.Append($"{reward.Name}x{reward.Num},".SetColor(reward.Quality.GetQualityColor()));
            }

            var recordStr = string.Format(GameDocument.Instance.StrLib[2486], data.SelfRecord ? data.LuckyManName.SetColor(SELFCOLOR) : data.LuckyManName, sb.ToString().TrimEnd());
            RecordContent.text = recordStr;

            Canvas.ForceUpdateCanvases();
            OnSizeChanged?.Invoke();
        }
    }
}
