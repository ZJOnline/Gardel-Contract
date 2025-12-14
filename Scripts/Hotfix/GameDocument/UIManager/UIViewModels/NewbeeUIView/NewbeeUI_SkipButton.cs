using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;
using System;

namespace ETHotfix
{
    public partial class NewbeeUI_SkipButton : UIControllerBase
    {
        [UIFieldInit("BtnSkip")]
        public Button BtnSkip;

        public async void SetAction(float delayShowTime, Action skipAction)
        {
            BtnSkip.gameObject.SetActive(false);

            BtnSkip.onClick.RemoveAllListeners();
            BtnSkip.onClick.Add(skipAction);

            await delayShowTime;

            if (BtnSkip != null && BtnSkip.gameObject != null) BtnSkip.gameObject.SetActive(true);
        }
    }
}
