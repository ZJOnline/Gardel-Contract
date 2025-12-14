using ETHotfix.GameManager;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaTenWinningRewardViewItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Text TitleText;
        [UIFieldInit("ScoreText")]
        public UnityEngine.UI.Text ScoreText;
        [UIFieldInit("Image")]
        public CImage Image;
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("GotReward")]
        public UnityEngine.GameObject GotReward;
        [UIFieldInit("MaskImage")]
        public CImage MaskImage;
        [UIFieldInit("Everyday")]
        public UnityEngine.GameObject Everyday;
        [UIFieldInit("Everyweek")]
        public UnityEngine.GameObject Everyweek;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;

        
        private ContestArenaManager mgr;
        private int winning;
        private ContestArenaTenRewardType currType;
        private int currWinTaskId;
        private CrossArenaWinTask winTaskCfg;
        protected override void OnAwake()
        {
            BgImage_ButtonEx.onClick.AddListener(OnClickBg);

            mgr = GameDocument.Instance.ContestArenaManager;
        }

        private void OnClickBg()
        {
            if (currType == ContestArenaTenRewardType.Everyweek)
            {
                return;
            }
            if (/**winning > mgr.CrossArenaInfo.DayWinNum || **/mgr.CrossArenaInfo.DayWinNum == 0)
            {
                TipsView.ShowTipsView(1800019);
                return;
            }

            if (mgr.GetTenWinningGotCount() == 0)
            {
                MessageBox.Invoke(null, GameDocument.Instance.StrLib[6613],
                    MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                    flag =>
                    {
                        if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            mgr.ReqCrossArenaWinTask(winning);
                        }
                    });
                return;
            }

            mgr.ReqCrossArenaWinTask(winning);
        }

        private int CurrScore()
        {
            return Mathf.FloorToInt(winTaskCfg.RewardScore() * (mgr.CrossArenaInfo.WinTaskRewardRate / 1000.0f));
        }
        
        private void SetEveryday()
        {
            Everyday.gameObject.SetActiveEx(true);
            var data = winning;
            var imgCfg = LogicConfigManager.Instance.WinningStreakConfig_wincount[data];
            Image.SetSprite(imgCfg.icon);
            TitleText.text = data.ToString();// + GameDocument.Instance.StrLib[7710];
            ScoreText.text = GameDocument.Instance.StrLib[1861002] + ":" + CurrScore();

            if (mgr.IsTenWinningGotReward(currWinTaskId))
            {
                GotReward.SetActiveEx(true);
                MaskImage.gameObject.SetActiveEx(false);
            }else if (mgr.IsTenWinningGotReward())
            {
                GotReward.SetActiveEx(false);
                MaskImage.gameObject.SetActiveEx(true);                
            }
            else
            {
                GotReward.SetActiveEx(false);
                MaskImage.gameObject.SetActiveEx(data > mgr.CrossArenaInfo.DayWinNum);
            }            
        }

        private void SetEveryweek()
        {
            Everyweek.gameObject.SetActiveEx(true);
            var rewardConfig = LogicConfigManager.Instance.RewardConfig_rewardid[winTaskCfg.reward];
            
            CommItem.PoolSetData(rewardConfig.showreward[0]);
        }
        /// <summary>
        /// 设置类型（1每天，2每周）
        /// </summary>
        public void SetType(ContestArenaTenRewardType t)
        {
            currType = t;
            currWinTaskId = mgr.GetWinTaskId(currType, winning);
            winTaskCfg = LogicConfigManager.Instance.CrossArenaWinTask_id[currWinTaskId];
            if (winTaskCfg == null)
            {
                Debug.LogError("CrossArenaWinTask not found id:" + currWinTaskId);
                return;
            }
            
            if (currType == ContestArenaTenRewardType.Everyday)
            {
                SetEveryday();
            }else if (currType == ContestArenaTenRewardType.Everyweek)
            {
                SetEveryweek();
            }
        }
        public void PoolSetData(int data)
        {
            winning = data;
            Everyday.gameObject.SetActiveEx(false);
            Everyweek.gameObject.SetActiveEx(false);
        }
    }
}