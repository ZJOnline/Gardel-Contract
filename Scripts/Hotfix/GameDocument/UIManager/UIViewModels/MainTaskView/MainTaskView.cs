using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using Excel;
using System.Linq;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("MainTask", EnumUIType.Window)]
    public partial class MainTaskView : UIViewModelBase
    {
        private MainLineDescRewardInfo CurChapterDescRewardInfo;
        private MainLineMission _selectedMission;
        private MainTaskChapterTitleItem _preSelectMissionItemView;
        private MainLineMission SelectedMission
        {
            set
            {
                _selectedMission = value;
                SelectMission(_selectedMission);
            }
            get { return _selectedMission; }
        }
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });
            RewardBtnSmallEffect_ButtonEx.onClick.Add(() =>
            {
                if (CurChapterDescRewardInfo != null)
                {
                    GameDocument.Instance.MainLineManager.ClaimMissDesc(CurChapterDescRewardInfo.DescConfig.id);
                }
            });
        }
        private MainLineMission CurMissionConfig;
        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.OnClaimMainlineDescRewardUpdate += MainLineManager_OnClaimMainlineDescRewardUpdate;

            CurMissionConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(GameDocument.Instance.MainLineManager.CurChapterId);
            var allChapter = GameDocument.Instance.MainLineManager.GetAllChapterMission();
            if (CurMissionConfig != null && CurMissionConfig.maptype == 1)
            {
                foreach (var item in allChapter)
                {
                    if (item.id == GameDocument.Instance.MainLineManager.CurChapterId)
                    {
                        SelectedMission = item;
                    }
                }
            }
            else
            {
                SelectedMission = allChapter.LastOrDefault();
            }

            LeftScrollView_LoopListView.UpdateList<MainLineMission, MainTaskChapterTitleItem>(this, allChapter, (item) =>
            {
                item.Clickaction = ItemOnClick;
                item.Select(SelectedMission);
            });
            LeftScrollView_LoopListView.MovePanelToItemIndex(allChapter.IndexOf(SelectedMission),0);
            MainLineManager_OnClaimMainlineDescRewardUpdate();
        }

        private void MainLineManager_OnClaimMainlineDescRewardUpdate()
        {
            CurChapterDescRewardInfo = GameDocument.Instance.MainLineManager.GetCurChapterDescReward();
            if (CurChapterDescRewardInfo != null)
            {
                var config = GameDocument.Instance.FightConfigManager.GetRewardConfig(CurChapterDescRewardInfo.DescConfig.finishedreward);
                if (config != null)
                {
                    var rewards = CommonTools.GetRewardView(config.showreward);
                    if (RewardCommItem != null && rewards.Count > 0)
                    {
                        RewardCommItem.SetRewardView(rewards[0]);
                    }
                }
                RewardBtnSmallEffect_ButtonEx.gameObject.SetActive(CurChapterDescRewardInfo.Receive);
                Rewardcondition.gameObject.SetActive(CurChapterDescRewardInfo.Receive == false);
                Rewardcondition.text = CurChapterDescRewardInfo.NeedStr;
            }
            else
            {
                RewardCommItem.gameObject.SetActive(false);
                RewardBtnSmallEffect_ButtonEx.gameObject.SetActive(false);
                Rewardcondition.gameObject.SetActive(false);

            }
        }

        private void ItemOnClick(MainTaskChapterTitleItem item)
        {
            if (SelectedMission == null)
            {
                SelectedMission = item.CurData;
                item.Select(SelectedMission);
            }
            if (SelectedMission != item.CurData)
            {
                SelectedMission = item.CurData;
                if (_preSelectMissionItemView != null)
                {
                    _preSelectMissionItemView.Select(SelectedMission);
                }
                item.Select(SelectedMission);
            }
            _preSelectMissionItemView = item;

        }
        public void SelectMission(MainLineMission mainLineMission)
        {
            var mainlineManger = GameDocument.Instance.MainLineManager;
            chapterTitle.text = GameDocument.Instance.StrLib[mainLineMission.title];
            var ListDesc = GameDocument.Instance.MainLineManager.GetChapterDesc(mainLineMission);
            ListDesc = ListDesc.Where(s => s.content.Length > 0).ToList();
            RightScrollView_LoopListView.UpdateList<ChapterDesc, MainTaskChapterDescItem>(this, ListDesc);
            RightScrollView_LoopListView.MovePanelToItemIndex(ListDesc.Count, 0);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnClaimMainlineDescRewardUpdate -= MainLineManager_OnClaimMainlineDescRewardUpdate;
        }
    }

    public class ChapterDesc
    {
        public bool isTitle;
        public string content;
        public bool isEnd;
    }


}

