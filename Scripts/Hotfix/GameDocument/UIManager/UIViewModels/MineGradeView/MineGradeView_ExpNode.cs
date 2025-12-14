using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class MineGradeView_ExpNode : UIControllerBase
    {
        [UIFieldInit("ExpBarGroup")]
        public GameObject ExpBarGroup;
        [UIFieldInit("MaxGradeTip")]
        public GameObject MaxGradeTip;
        [UIFieldInit("expBar")]
        public Slider expBar;
        [UIFieldInit("expValue")]
        public Text expValue;

        protected override void OnShow()
        {
            var mineGrade = GameDocument.Instance.MinecraftManager.MineGrade;
            bool isMaxGrade = mineGrade.Grade == mineGrade.MaxGrade;
            ExpBarGroup.SetActiveEx(!isMaxGrade);
            MaxGradeTip.SetActiveEx(isMaxGrade);

            if (!isMaxGrade)
            {
                expBar.maxValue = mineGrade.MaxExpOneGrade;
                expBar.value = mineGrade.ExpOneGrade;
                expValue.text = $"{expBar.value}/{expBar.maxValue}";
            }
        }
    }
}
