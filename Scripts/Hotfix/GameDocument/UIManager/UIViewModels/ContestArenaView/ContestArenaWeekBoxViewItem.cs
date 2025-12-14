using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;

namespace ETHotfix
{
    public class ContestArenaWeekBoxViewItem : UIControllerBase, IUIPool<CrossArenaTaskWeekBox>
    {
        [UIFieldInit("TaskFinishStatus")]
        public CImage TaskFinishStatus;
        [UIFieldInit("TaskProgressStatus")]
        public UnityEngine.GameObject TaskProgressStatus;
        [UIFieldInit("TaskFinishText")]
        public UnityEngine.UI.Text TaskFinishText_Text;
        [UIFieldInit("TaskFinishText")]
        public Coffee.UIExtensions.UIShadow TaskFinishText_UIShadow;
        [UIFieldInit("TaskProgressText")]
        public UnityEngine.UI.Text TaskProgressText_Text;
        [UIFieldInit("TaskProgressText")]
        public Coffee.UIExtensions.UIShadow TaskProgressText_UIShadow;
        [UIFieldInit("TaskTitleText")]
        public UnityEngine.UI.Text TaskTitleText;
        [UIFieldInit("RewardPanel")]
        public UnityEngine.GameObject RewardPanel;
        [UIFieldInit("RewardCommItemWithName")]
        public ETHotfix.CommItemWithName RewardCommItemWithName;
        [UIFieldInit("RewardTitleText")]
        public UnityEngine.UI.Text RewardTitleText;
        [UIFieldInit("Click")]
        public SimpleRaycast Click_SimpleRaycast;
        [UIFieldInit("Click")]
        public ButtonEx Click_ButtonEx;
        [UIFieldInit("TaskPanel")]
        public UnityEngine.GameObject TaskPanel;
        [UIFieldInit("WeekBoxItem")]
        public UnityEngine.Animation WeekBoxItem_Animation;
        [UIFieldInit("BoxImage")]
        public CImage BoxImage;
        [UIFieldInit("RewardGot")]
        public CImage RewardGot;


        private CrossArenaTaskWeekBox data;
        private CrossArenaLvTask taskCfg;

        protected override void OnAwake()
        {
            Click_ButtonEx.onClick.AddListener(OnClickItem);
        }

        private void OnClickItem()
        {
            if (data.Task.State == 0)
            {
                TipsView.ShowTipsView(1800016);
                return;
            }
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaWeekBoxReward(data.Task.Id);
        }

        private void SetTaskPanel()
        {
            TaskPanel.gameObject.SetActiveEx(true);
            RewardPanel.gameObject.SetActiveEx(false);
            
            var progressTxt = $"({data.Task.Cur}/{data.Task.Max})";
            TaskTitleText.text = $"{GameDocument.Instance.StrLib[taskCfg.desc].Format(data.Task.Max)}";
            TaskFinishText_Text.text = progressTxt;
            TaskProgressText_Text.text = progressTxt;
            
            TaskProgressStatus.gameObject.SetActiveEx(data.Task.State == 0);
            TaskFinishStatus.gameObject.SetActiveEx(data.Task.State != 0);//完成
        }

        private void SetRewardPanel()
        {
            TaskPanel.gameObject.SetActiveEx(false);
            RewardPanel.gameObject.SetActiveEx(true);
            
            RewardTitleText.text = $"{GameDocument.Instance.StrLib[taskCfg.desc].Format(data.Task.Max)}";
            RewardCommItemWithName.SetData(new RewardView(data.Reward[0]));
            
            RewardGot.gameObject.SetActiveEx(data.Task.State == 2);
        }
        public void PoolSetData(CrossArenaTaskWeekBox data)
        {
            this.data = data;
            var gradeCfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[GameDocument.Instance.ContestArenaManager.LvGrade];
            if (gradeCfg == null)
            {
                return;
            }
            
            BoxImage.SetSprite(gradeCfg.week_box_icon);
            
            taskCfg = LogicConfigManager.Instance.CrossArenaLvTask_id[data.Task.Id];
            if (taskCfg == null)
            {
                return;
            }
            
            WeekBoxItem_Animation.enabled = false;
            if (data.Reward.Count > 0 && data.Task.State != 0)
            {
                if (GameDocument.Instance.ContestArenaManager.IsInitWeekBoxAnim)
                {
                    WeekBoxItem_Animation.enabled = true;
                }
                SetRewardPanel();
                return;
            }
            
            SetTaskPanel();
        }
        
    }
}