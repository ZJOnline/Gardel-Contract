using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MineGradeView_PlusNode : UIControllerBase
    {
        [UIFieldInit("PlusItemList")]
        public List<MineGradeView_PlusItemUI> PlusItemList;
        [UIFieldInit("LevelTitle")]
        public Text LevelTitle;

        [UISerializable]
        public bool showNext;

        protected override void OnShow()
        {
            int grade = GameDocument.Instance.MinecraftManager.MineGrade.Grade;
            if (showNext) grade = Mathf.Clamp(grade + 1, grade, GameDocument.Instance.MinecraftManager.MineGrade.MaxGrade);

            SetData(grade);
        }

        public void SetData(int grade)
        {
            var plusItemData = GameDocument.Instance.MinecraftManager.MineGrade.GetPlusInfoByGrade(grade);
            for (int i = 0; i < PlusItemList.Count; i++)
            {
                PlusItemList[i].SetData(plusItemData[i]);
            }

            LevelTitle.text = string.Format(GameDocument.Instance.StrLib[3953], grade);
        }
    }
}
