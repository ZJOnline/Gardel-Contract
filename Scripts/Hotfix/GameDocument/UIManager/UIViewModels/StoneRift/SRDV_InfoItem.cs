using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class SRDV_InfoItem : UIControllerBase
    {
        [UIFieldInit("TextTitle")]
        public GameClass.UI.LocalizationTextEx TextTitle;
        [UIFieldInit("TextValue")]
        public GameClass.UI.LocalizationTextEx TextValue;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(string title, string value)
        {
            TextTitle.text = title;
            TextValue.text = value;
        }
    }
}
