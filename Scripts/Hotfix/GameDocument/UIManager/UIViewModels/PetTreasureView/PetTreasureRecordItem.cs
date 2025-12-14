using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class PetTreasureRecordItem : UIControllerBase, ILoopListResizableItem<PetTreasureRecord>
    {
        [UIFieldInit("text")]
        public UnityEngine.UI.Text text;

        public event Action OnSizeChanged;


        private static readonly string ColorStr = "#3bff21";

        private static readonly string ColorStr2 = "#FFE139";

        public void SetData(PetTreasureRecord data)
        {
           var Temptext= string.Format(GameDocument.Instance.StrLib[696], $"<color={ColorStr2}>{data.Consume.Num}</color>{data.Consume.Name}");
            text.text = $"{data.LuckyManName.SetColorByForamt(ColorStr)}{Temptext}<color={ColorStr2}>{data.Bonus.Num}</color>{data.Bonus.Name}";
            Canvas.ForceUpdateCanvases();
            OnSizeChanged?.Invoke();
        }

    }
}
