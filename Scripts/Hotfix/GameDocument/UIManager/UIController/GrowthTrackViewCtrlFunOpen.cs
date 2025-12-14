using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class GrowthTrackViewCtrlFunOpen : UIControllerBase
    {
        [UIFieldInit("PointAndProgressPanel")]
        public ETHotfix.PointAndProgressPanel PointAndProgressPanel;
        [UIFieldInit("CurTipText")]
        public GameClass.UI.LocalizationText CurTipText;


        private GrowthTrackMissInfo m_CurInfo;
        protected override void OnAwake()
        {

        }

        private List<GrowthTrackMissInfo> GroupInfos;
        public void SetData(GrowthTrackMissInfo info, bool isAnim)
        {
            if (GameDocument.Instance.GrowthTrackManager.GrowthTrackMissInfoDic.TryGetValue(info.GrowthTrackConfigId, out List<GrowthTrackMissInfo> list))
            {
                m_CurInfo = info;
                GroupInfos= list.Where(s => s.GroupIndex == info.GroupIndex).ToList();
                var config = GameDocument.Instance.GrowthTrackManager.FindGrowthTrackConfigById(info.GrowthTrackConfigId);
                if (config != null && GroupInfos.Count < config.groupnum)
                {
                    var index = list.IndexOf(info);
                    var sub = config.groupnum - GroupInfos.Count;
                    for (int i = 0; i < sub; i++)
                    {
                        GroupInfos.Insert(0, list[--index]);
                    }
                }
            }
            else
            {
                GroupInfos = new List<GrowthTrackMissInfo>();
            }
            if (info.Mission.missiontype == (int)TargetTypeEnum.TeeFunctionUnlock)
            {
                PointAndProgressPanel.InitAwards<GrowthTrackMissInfo, GrowthTrackFunOpenReward>(GameDocument.Instance.MainLineManager.MainLineProgress.AlreadyPassed, GroupInfos, (it) => 
                {
                    it.ShowAwardAction = ClickReward;
                    it.Show(isAnim);
                });
                var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineProgress.AlreadyPassed);
                if (nodeConfig != null)
                {
                    CurTipText.text = $"{GameDocument.Instance.StrLib[4011]}{ GameDocument.Instance.StrLib[nodeConfig.showname]}";
                }
            }
        }

        private void ClickReward(GrowthTrackMissInfo info)
        {
            GameDocument.Instance.GrowthTrackManager.ClaimGrowTrackReward(info.MissionId);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate += GrowthTrackManager_OnGrowthTrackUpdate;
        }

        private void GrowthTrackManager_OnGrowthTrackUpdate()
        {
            var count = GroupInfos.Where(s => s.Status != MissionStatusEnum.MseFinished && s.Status != MissionStatusEnum.MseUnFinished).Count();
            if (count == 0)
            {

            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate -= GrowthTrackManager_OnGrowthTrackUpdate;
        }
    }
}
