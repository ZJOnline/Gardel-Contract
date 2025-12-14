using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using GameClass;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("ThePatrolView", EnumUIType.Window)]
    public partial class ThePatrolView : UIViewModelBase
    {
        private BagManager bagManager;
        PatrolManager manager;
        protected override void OnAwake()
        {
            bagManager = GameDocument.Instance.BagManager;
            manager = GameDocument.Instance.PatrolManager;

            exit_ButtonEx.onClick.Add(Hide);
            start_ButtonEx.onClick.Add((System.Action)(() =>
            {
                //if (ResUtil.TryUseResNotShowTip((int)RewardTypeEnum.RteItem, (int)ItemIDEnum.MiJingJuan, 1, () =>
                //{
                //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[928]);
                //    AudioManager.PlaySound(7);
                //}))
                //{
                //    manager.PatrolInit();
                //}

                if (manager.TodayCreateCount == 0 || ResUtil.TryUseResNotShowTip((int)RewardTypeEnum.RteItem, (int)ItemIDEnum.MiJingJuan, 1))
                {
                    manager.PatrolInit();
                }
            }));
            consumeBar_ConsumeBar.SetCfgInfo(manager.PatrolConfig.patrolconsume, true, true);
            Btn_Close.onClick.Add(Hide);
        }
        private void OnInitPatrolMap()
        {
            Hide();
            var view = GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>();
            view.SetData(BattleSubTypeEnum.BstePatrol);
            view.SetBestTeam();
            view.HideActin = () =>
            {
                GameDocument.Instance.UIManager.ShowUI<ThePatrolMapView>();
            };
        }

        protected override void OnShow()
        {
            exit_ButtonEx.transform.parent.gameObject.SetActive(false);
            GameDocument.Instance.PatrolManager.PatrolMapHandles += OnInitPatrolMap;
            freeTip_LocalizationText.gameObject.SetActive(manager.TodayCreateCount == 0);
            consumeBar_ConsumeBar.gameObject.SetActive(manager.TodayCreateCount > 0);
            ruleDescItem_LocalizationText.text =  string.Format(GameDocument.Instance.StrLib[927], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10);
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PatrolManager.PatrolMapHandles -= OnInitPatrolMap;
        }
    }
}