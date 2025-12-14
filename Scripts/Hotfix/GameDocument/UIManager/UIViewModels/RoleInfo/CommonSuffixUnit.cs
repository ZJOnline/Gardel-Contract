using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public enum CommonSuffixEnum
    {
        //次数
        Number = 1,
        //层
        level = 2,
        //%
        Percentage = 3,
        //名次
        Rank = 4,
        Point = 5
    }
    public class CommonSuffixUnit : UIControllerBase
    {
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;

        [UISerializable]
        public CommonSuffixEnum suffix = CommonSuffixEnum.Number;
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            LocalText_LocalizationText.text = suffix.toText();
        }
    }
}
