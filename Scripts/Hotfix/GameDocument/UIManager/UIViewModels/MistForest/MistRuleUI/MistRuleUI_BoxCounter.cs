using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BoxCounter : UIControllerBase
    {
        [UIFieldInit("root")]
        public GameObject Root;
        [UIFieldInit("boxNum")]
        public Text boxNumTxt;
        [UIFieldInit("icon")]
        public Image boxIcon;

        private int m_boxQuality;

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.OnBoxNumberChanged, UpdateUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnBoxNumberChanged, UpdateUI);
        }

        private void UpdateUI()
        {
            int boxNum = GameDocument.Instance.MistBattleManager.MistEnv.GetBoxNumberById(m_boxQuality);
            Root.gameObject.SetActiveEx(true);
            boxNumTxt.text = boxNum.ToString();
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBoxQualityIconConfig>()["quality"][m_boxQuality];
            if (conf == null) Root.SetActiveEx(false);
            else
            {
                boxIcon.SetSprite(conf.boxicon);
            }
        }

        public void SetBoxId(int boxQuality)
        {
            m_boxQuality = boxQuality;
            UpdateUI();
        }
    }
}
