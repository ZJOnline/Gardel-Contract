using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ScratchOddsIntroView_OddItem : UIControllerBase
    {
        [UIFieldInit("OddTxt")]
        public Text OddTxt;
        [UIFieldInit("QualityName")]
        public Text QualityName;
        [UIFieldInit("Icon")]
        public Image QualityIcon;

        public void SetData(int quality, int oddValue)
        {
            OddTxt.text = oddValue.KiloPerToPercentFormatString();
            QualityName.text = $"{CommonTools.GetPetQualitName(quality)} {GameDocument.Instance.StrLib[3]}";
            QualityIcon.SetSprite(quality.GetQualityDiamonIcon());
        }
    }
}
