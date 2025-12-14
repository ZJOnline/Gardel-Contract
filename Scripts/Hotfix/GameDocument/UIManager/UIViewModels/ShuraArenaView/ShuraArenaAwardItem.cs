using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class ShuraArenaAwardItem : UIControllerBase
    {
        [UIFieldInit("ButtonAward")]
        public CImage ButtonAward_Image;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("TextAward")]
        public GameClass.UI.LocalizationText TextAward;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(HotfixExcel.Hotfix_ShuraArenaPlayerScoreTen config)
        {
            TextAward.text = "";
            if (config == null)
            {
                CommItem.gameObject.SetActive(false);
            }
            else
            {
                if(config.section.Count >= 2)
                {
                    TextAward.text = (config.section[1] - 1).ToString();
                }
                RewardView rv = new RewardView(config.dailyreward[0]);
                CommItem.SetData(rv);
                CommItem.gameObject.SetActive(true);
            }
        }

        public void SetGray(bool gray)
        {
            if (gray)
            {
                CommItem.SetUIGray();
            }
            else
            {
                CommItem.Recovery();
            }
        }
    }
}
