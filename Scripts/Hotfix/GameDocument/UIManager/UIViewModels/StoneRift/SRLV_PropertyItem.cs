using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class SRLV_PropertyItem : UIControllerBase
    {
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextCur")]
        public GameClass.UI.LocalizationTextEx TextCur;
        [UIFieldInit("TextNext")]
        public GameClass.UI.LocalizationTextEx TextNext;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetPorperty(string name, string cur, string next)
        {
            TextName.text = name;
            TextCur.text = cur;
            TextNext.text = next;
        }
    }
}
