using ETHotfix.Proto;
using ETModel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_LineTaskUI : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("Content")]
        public UnityEngine.GameObject Content;
        [UIFieldInit("TaskIcon")]
        public CImage TaskIcon;
        [UIFieldInit("TxtProgress")]
        public UnityEngine.UI.Text TxtProgress;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.UpdateMistSweepTask, Refresh);
            Refresh();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.UpdateMistSweepTask, Refresh);
        }

        public void Refresh()
        {
            var sweepTaskData = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SweepTaskData;
            if (sweepTaskData == null || sweepTaskData.CurSweepMission == null || sweepTaskData.RewardMissionState == MissionStatusEnum.MseFinished)
            {
                Content.SetActive(false);
            }
            else
            {
                Content.SetActive(true);
                var sweepMission = sweepTaskData.CurSweepMission;
                var missionCfg = GameDocument.Instance.MissionManager.GetMissionByID(sweepMission.CfgId);
                TaskIcon.SetSprite(missionCfg.missionicon);
                TxtProgress.text = GameDocument.Instance.MissionManager.GetMissionDesc(sweepMission.CfgId, sweepMission.Progress);
                RewardGrid_UIControlPool.UpdateList<List<int>, CommItem>(missionCfg.finishreward);
            }
        }
    }

}