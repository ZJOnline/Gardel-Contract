using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FunctionLockTextCtrl : UIControllerBase
    {
        [UISerializable]
        public EnumFunction Function;

        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Outline Text_Outline;
        [UIFieldInit("Text")]
        public UnityEngine.UI.ContentSizeFitter Text_ContentSizeFitter;

        private string UnLockTip;
        protected override void OnAwake()
        {
            UnLockTip = CommonTools.GetUnlockTip(Function);
        }

        protected override void OnShow()
        {
            Text_Text.text= UnLockTip;
        }
    }
}
