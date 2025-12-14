using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MineGradeView_PlusItemUI : UIControllerBase
    {
        [UIFieldInit("Desc")]
        public Text PlusDesc;

        public void SetData(MineGrade.GradePlusInfo gradePlusInfo)
        {
            string plusPerStr = gradePlusInfo.PlusFactor.KiloPerToPercentFormatString();
            int descId = 0;
            switch (gradePlusInfo.PlusType)
            {
                case MineGrade.PlusTypeEnum.Type1: descId = 3954; break;
                case MineGrade.PlusTypeEnum.Type2: descId = 3955; break;
                case MineGrade.PlusTypeEnum.Type3: descId = 3956; break;
                case MineGrade.PlusTypeEnum.Type4: descId = 3957; break;
            }

            PlusDesc.text = string.Format(GameDocument.Instance.StrLib[descId], plusPerStr);
        }
    }
}
