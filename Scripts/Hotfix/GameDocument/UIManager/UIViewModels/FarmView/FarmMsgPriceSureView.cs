using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("FarmMsgPriceSureview", EnumUIType.Window)]
    public partial class FarmMsgPriceSureView : UIViewModelBase
    {
        Action call;
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(() => { call?.Invoke(); Hide(); });
        }

        protected override void OnShow()
        {

        }

        public void Init(string title, int itemid, int itemnum, string minename, Action surecall)
        {
            call = surecall;
            Title_LocalizationText.text = title;
            consumeBar_ConsumeBar.SetItemInfo(itemid, itemnum);
            Text_Notic_LocalizationTextEx.text = string.Format(GameDocument.Instance.StrLib[8913], $"\"{minename}\"");
        }
    }
}
