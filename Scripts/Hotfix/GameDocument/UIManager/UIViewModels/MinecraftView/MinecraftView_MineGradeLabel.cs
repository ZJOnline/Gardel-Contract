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
    public class MinecraftView_MineGradeLabel : UIControllerBase
    {
        [UIFieldInit("GradeTip")]
        public Text GradeTip;
        [UIFieldInit("Btn_Info")]
        public Button BtnInfo;

        protected override void OnAwake()
        {
            BtnInfo.onClick.Add(OnClickBtnInfo);
        }

        private void OnClickBtnInfo()
        {
            GameDocument.Instance.UIManager.ShowUI<MineGradeView>();
        }

        protected override void OnShow()
        {
            _updateGradeTip();

            EventManager.Regist(HotfixEventId.OnMineGradeChanged, _updateGradeTip);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnMineGradeChanged, _updateGradeTip);
        }

        private void _updateGradeTip()
        {
            GradeTip.text = string.Format(GameDocument.Instance.StrLib[3950],
                GameDocument.Instance.MinecraftManager.MineGrade.Grade);
        }
    }
}
