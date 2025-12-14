using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Timer = GPCommon.Timer;
using GPCommon;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ThePatrolEnterView", EnumUIType.Window)]
    public partial class ThePatrolEnterView : UIViewModelBase
    {
        PatrolManager manager => GameDocument.Instance.PatrolManager;
        Timer timer = null;
        SC_PatrolIfFinish request = null;

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);
            BtnEnter_ButtonEx.onClick.Add(OnEnter);
            BtnSweep_ButtonEx.onClick.Add(OnSweep);
            queryBtn_ButtonEx.onClick.Add(OnRule);
        }

        protected override void OnShow()
        {
            manager.PatrolMapHandles += OnInitPatrolMap;
            manager.action_ResetPatrol += OnResetPatrol;
            OnResetPatrol();
        }

        protected override void OnHide()
        {
            timer.TryKill();
            manager.PatrolMapHandles -= OnInitPatrolMap;
            manager.action_ResetPatrol -= OnResetPatrol;
        }

        private void OnInitPatrolMap()
        {
            Hide();
            //var view = GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>();
            //view.SetData(BattleSubTypeEnum.BstePatrol);
            //view.SetBestTeam();
            //view.HideActin = () =>
            //{
            //    GameDocument.Instance.UIManager.ShowUI<ThePatrolMapView>();
            //};
            //因策划需求第一次打开虚空秘境，不需要打开编队界面
            GameDocument.Instance.UIManager.ShowUI<ThePatrolMapView>();
        }

        private async void OnResetPatrol()
        {
            request = await manager.PatrolIfFinishRequest();
            //能否进入提示判断
            if (request.Finish != 1 || manager.TodayCreateCount == 0)
            {
                Time_LocalizationText.gameObject.SetActive(false);
                consumeBar_ConsumeBar.Hide();
            }
            else
            {
                Time_LocalizationText.gameObject.SetActive(true);
                consumeBar_ConsumeBar.Show();
                consumeBar_ConsumeBar.SetCfgInfo(GameDocument.Instance.GameConfig.patrolsweepconsume, true, true);

                var span = CommonTools.NextRefreshTime - CommonTools.ServerTime;
                Time_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3995] + ":{0}", span.ToString(@"hh\:mm\:ss").SetColor(Color.green));
                timer = Timer.Repeat((float)span.TotalSeconds, 1f, ShowTime);
            }
            //奖励预览
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterDifficulty>()["id"][Mathf.Max(1, GameDocument.Instance.MainLineManager.LastOperationt)];
            List<RewardView> rvlist = new List<RewardView>();
            for (int i = 0; i < config.patrolsweepreward.Count; i++)
            {
                rvlist.Add(new RewardView(config.patrolsweepreward[i]));
            }
            int featId = GameDocument.Instance.GameConfig.featidlist[2];
            int count = GameDocument.Instance.GameConfig.patrol_sweep;
            rvlist.Add(new RewardView(RewardTypeEnum.RteItem, featId, count));//添加功勋奖励
            Content_UIControlPool.UpdateList<RewardView, CommItem>(rvlist);
            manager.AlreadyReset();
            ScrollView_ScrollRect.horizontalNormalizedPosition = 0;

        }

        private void ShowTime()
        {
            var span = CommonTools.NextRefreshTime - CommonTools.ServerTime;
            if (span.TotalSeconds > 0)
            {
                Time_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3995] + ":{0}", span.ToString(@"hh\:mm\:ss").SetColor(Color.green));
            }
            else
            {
                timer.TryKill();
            }
        }

        private async void OnEnter()
        {
            if (request.Finish != 1)
            {
                await SceneSwitcher.BeginSwitchUIOnly<ThePatrolMapView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
                {
                    setProgress(0.1f);
                    await Awaiters.NextFrame;
                    setProgress(0.5f);
                    await Awaiters.NextFrame;
                    setProgress(1f);
                    await Awaiters.NextFrame;
                });
            }
            else if (manager.TodayCreateCount == 0)
            {
                manager.PatrolInit();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9802]);
            }
        }

        private void OnSweep()
        {
            if (request.Finish != 1 || manager.TodayCreateCount == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9803]);
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<ThePatroSweepView>();
            }
        }

        private void OnRule()
        {
            GameDocument.Instance.UIManager.ShowUI<ThePatrolView>();
        }
    }
}
