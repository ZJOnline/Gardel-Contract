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
    public class GrowthTrackController : UIControllerBase
    {
        [UIFieldInit("grid")]
        public UnityEngine.UI.VerticalLayoutGroup grid_VerticalLayoutGroup;
        [UIFieldInit("grid")]
        public ETHotfix.UIControlPool grid_UIControlPool;


        [UISerializable]
        public bool isLogin = false;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate += GrowthTrackManager_OnGrowthTrackUpdate;
            GrowthTrackManager_OnGrowthTrackUpdate();
        }

        private void GrowthTrackManager_OnGrowthTrackUpdate()
        {
            var list =new List<GrowthTrackMissInfo>();
            if (isLogin)
            {
                list= GameDocument.Instance.GrowthTrackManager.ShowMissInfos.Where(s => (TargetTypeEnum)s.Mission.missiontype == TargetTypeEnum.TteCumuLogin).ToList();
            }
            else
            {
                list = GameDocument.Instance.GrowthTrackManager.ShowMissInfos.Where(s => (TargetTypeEnum)s.Mission.missiontype != TargetTypeEnum.TteCumuLogin).ToList();
            }
            grid_UIControlPool.UpdateList<GrowthTrackMissInfo, GrowthTrackBtnController>(list);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate -= GrowthTrackManager_OnGrowthTrackUpdate;
        }
    }
}
