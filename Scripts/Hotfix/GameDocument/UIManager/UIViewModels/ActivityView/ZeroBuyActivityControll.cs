using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ZeroBuyActivityControll : UIControllerBase
    {
        [UIFieldInit("TipsText")]
        public GameClass.UI.LinkImageText TipsText;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            TipsText.text = GameDocument.Instance.StrLib[4049];
        }
    }
}
