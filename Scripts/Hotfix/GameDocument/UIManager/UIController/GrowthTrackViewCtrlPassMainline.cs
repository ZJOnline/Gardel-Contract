using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public class GrowthTrackViewCtrlPassMainline : UIControllerBase
    {
        [UIFieldInit("PointAndProgressPanel")]
        public ETHotfix.PointAndProgressPanel PointAndProgressPanel;

        protected override void OnAwake()
        {
        }

        private List<GrowthTrackMissInfo> GroupInfos;
        public void SetData(GrowthTrackMissInfo info, bool isAnim)
        {
            if (GameDocument.Instance.GrowthTrackManager.GrowthTrackMissInfoDic.TryGetValue(info.GrowthTrackConfigId, out List<GrowthTrackMissInfo> list))
            {
                GroupInfos = list.Where(s => s.GroupIndex == info.GroupIndex).ToList();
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

            if (info.Mission.missiontype == (int)TargetTypeEnum.TtePassMianLineChapter)
            {

                PointAndProgressPanel.InitAwards<GrowthTrackMissInfo, GrowthTrackItemReward>(GameDocument.Instance.MainLineManager.MainLineHookCheckNode, GroupInfos, (it) =>
                {
                    it.ShowAwardAction = ClickReward;
                    it.Show(isAnim);
                });
            }
        }

        private void ClickReward(GrowthTrackMissInfo info)
        {
            GameDocument.Instance.GrowthTrackManager.ClaimGrowTrackReward(info.MissionId);
        }

        protected override void OnShow()
        {

        }


        protected override void OnHide()
        {

        }
    }

}

