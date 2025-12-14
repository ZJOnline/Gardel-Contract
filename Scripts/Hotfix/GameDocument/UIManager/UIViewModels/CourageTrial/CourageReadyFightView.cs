using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("CourageReadyFightView", EnumUIType.Window)]
    public partial class CourageReadyFightView : UIViewModelBase
    {
        private string iBattleIdx;
        private string[] values;
        CourageTrialManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CourageTrialManager;
            //挑战
            Challenge_ButtonEx.onClick.Add(() =>
            {
                PrepareWar prepareWar = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                if (prepareWar != null)
                {
                    prepareWar.SetEnterType(BattleSubTypeEnum.BsteBreaveChallenge, TeamTypeEnum.TteCourageTrial, () =>
                     {
                         values = new string[] { (manager.ChallengeProgress.Progress + 1).ToString() };
                         if (prepareWar != null)
                             prepareWar.Hide();
                         GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteBreaveChallenge, false, values);
                     }, GameDocument.Instance.StrLib[929]);
                }
                Hide();
            });


        }

        protected override void OnShow()
        {
            Init();
        }

        private void Init()
        {

        }

        public void SetData(int FightMakeId)
        {
            var fight = GameDocument.Instance.FightConfigManager;
            if (fight != null)
            {
                var reward = fight.GetWinRewards(FightMakeId);
                RewardLoopList_LoopListView.UpdateList<RewardView, CourageAwardItem>(this, reward);
                var enemys = fight.GetFightMakeEnemyForUI(FightMakeId);

                List<CouargeItemInfo> couargeItems = new List<CouargeItemInfo>();
                foreach (var it in enemys)
                {
                    bool isFind = false;
                    foreach (var boss in manager.ChallengeProgress.Boss)
                    {
                        if (boss.PetId == it.petIndex)
                        {
                            isFind = true;
                            couargeItems.Add(new CouargeItemInfo() { blood = boss.RemainHpRate, data = it });
                            break;
                        }
                    }
                    if (!isFind)
                    {
                        couargeItems.Add(new CouargeItemInfo() { blood = 1000, data = it });
                    }
                }
                EnemyLoopList_LoopListView.UpdateList<CouargeItemInfo, CourageEnemyItem>(this, couargeItems);
                TitleText_LocalizationText.text = GameDocument.Instance.FightConfigManager.GetFightMakeName(FightMakeId);
                float sumFightValue = FightPowerUtils.GetFightMakeSumFight(FightMakeId);//总战力
                Number.text = sumFightValue.ToString();
            }
        }

    }

}