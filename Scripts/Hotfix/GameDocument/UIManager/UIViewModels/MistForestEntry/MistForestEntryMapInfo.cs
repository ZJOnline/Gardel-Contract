using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using HotfixExcel;

namespace ETHotfix
{
    public class MistForestEntryMapInfo : UIControllerBase
    {
        [UIFieldInit("Res")]
        public CImage Res;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Text TitleText_Text;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Outline TitleText_Outline;
        [UIFieldInit("SweepTask")]
        public UnityEngine.GameObject SweepTask;
        [UIFieldInit("SliderSweepTaskProgress")]
        public UnityEngine.UI.Slider SliderSweepTaskProgress;
        [UIFieldInit("TxtSweepTaskProgress")]
        public UnityEngine.UI.Text TxtSweepTaskProgress_Text;
        [UIFieldInit("TxtSweepTaskProgress")]
        public UnityEngine.UI.Outline TxtSweepTaskProgress_Outline;
        [UIFieldInit("SweepTaskIcon")]
        public CImage SweepTaskIcon;
        [UIFieldInit("TxtSweepTaskDesc")]
        public UnityEngine.UI.Text TxtSweepTaskDesc;
        [UIFieldInit("SweepTaskRewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup SweepTaskRewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("SweepTaskRewardGrid")]
        public ETHotfix.UIControlPool SweepTaskRewardGrid_UIControlPool;
        [UIFieldInit("SweepTaskDetailNode")]
        public UnityEngine.GameObject SweepTaskDetailNode;
        [UIFieldInit("LootPackCarryNode")]
        public ETHotfix.MistForestEntry_CarryBar LootPackCarryNode_MistForestEntry_CarryBar;
        [UIFieldInit("LootPackCarryNode")]
        public UnityEngine.UI.HorizontalLayoutGroup LootPackCarryNode_HorizontalLayoutGroup;
        [UIFieldInit("LootPackCarryNode")]
        public UnityEngine.UI.ContentSizeFitter LootPackCarryNode_ContentSizeFitter;


        private int _mapId;
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.UpdateMistSweepTask, UpdateSweepTask);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.UpdateMistSweepTask, UpdateSweepTask);
        }

        public void SetMapId(int mapId)
        {
            _mapId = mapId;
            UpdateView();
        }

        private void UpdateView()
        {
            var _mapInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistWordMapInfoManager.GetMapInfo(_mapId);
            var mapName = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_MistWordMapInfoConfig>()["mapid"][_mapId].name;
            TitleText_Text.text = GameDocument.Instance.StrLib[mapName];
            RewardGrid_UIControlPool.UpdateList<List<int>, MistForestRewarItem>(_mapInfo.ShowReward);
            Res.SetSprite(_mapInfo.Res, true);

            UpdateSweepTask();
            UpdateLootPack();
        }

        private void UpdateSweepTask()
        {
            bool isCurMap = _mapId == GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            var sweepTaskData = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SweepTaskData;
            bool hasSweepTask = sweepTaskData != null && sweepTaskData.CurSweepMission != null;
            bool isShowSweepTask = isCurMap && hasSweepTask;
            SweepTask.SetActive(isShowSweepTask);
            if (isShowSweepTask)
            {
                var sweepMission = sweepTaskData.CurSweepMission;
                bool isFinished = sweepTaskData.RewardMissionState == MissionStatusEnum.MseFinished;
                var progress = isFinished ? 1 : sweepTaskData.CurIndex / (float)sweepTaskData.TotalSize;
                SliderSweepTaskProgress.value = progress;
                TxtSweepTaskProgress_Text.text = string.Format(GameDocument.Instance.StrLib[5771001], Mathf.FloorToInt(progress * 100));
                SweepTaskDetailNode.SetActive(!isFinished);
                if (!isFinished)
                {
                    var missionCfg = GameDocument.Instance.MissionManager.GetMissionByID(sweepMission.CfgId);
                    SweepTaskIcon.SetSprite(missionCfg.missionicon);
                    TxtSweepTaskDesc.text = GameDocument.Instance.MissionManager.GetMissionDesc(sweepMission.CfgId, sweepMission.Progress);
                    SweepTaskRewardGrid_UIControlPool.UpdateList<List<int>, CommItem>(missionCfg.finishreward);
                }
            }
        }

        private void UpdateLootPack()
        {
            bool isCurMap = _mapId == GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            if (isCurMap)
            {
                LootPackCarryNode_MistForestEntry_CarryBar.Show();
            }
            else
            {
                LootPackCarryNode_MistForestEntry_CarryBar.Hide();
            }
        }
    }
}
