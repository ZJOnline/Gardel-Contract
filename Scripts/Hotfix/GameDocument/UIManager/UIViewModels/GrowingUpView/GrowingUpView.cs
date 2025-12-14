using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using System;
using Mono.Cecil.Cil;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("GrowingUpView", EnumUIType.Window)]
    public partial class GrowingUpView : UIViewModelBase
    {

        List<GrowthItemData> lvlData;
        List<GrowthItemData> funcData;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            LevelToggle_Toggle.onValueChanged.Add((isOn) => { if (isOn) onValueChanged(LevelToggle_Toggle); });

            FunctionToggle_Toggle.onValueChanged.Add((isOn) => { if (isOn) onValueChanged(FunctionToggle_Toggle); });

        }

        protected override void OnHide()
        {
            GameDocument.Instance.MissionManager.OnGrowthMissionUpdate -= OnMissionUpdate;
            GameDocument.Instance.MissionManager.OnMissionRewardGet -= OnMissionRewardGet;
        }


        void onValueChanged(Toggle toggle)
        {
            LevelScrollView_LoopListView.gameObject.SetActive(toggle == LevelToggle_Toggle);
            functionScrollView_LoopListView.gameObject.SetActive(toggle == FunctionToggle_Toggle);
            UpdateList();
        }

        protected override void OnShow()
        {
            lvlData = GameDocument.Instance.MissionManager.lvlData;
            funcData = GameDocument.Instance.MissionManager.funcData;
            GameDocument.Instance.MissionManager.OnGrowthMissionUpdate += OnMissionUpdate;
            GameDocument.Instance.MissionManager.OnMissionRewardGet += OnMissionRewardGet;
            var count = funcData.Where(s => s.missionSt!=null&&s.missionSt.Status == MissionStatusEnum.MseFinishedAndClaim).Count();
            if (count == funcData.Count)
            {
                FunctionToggle_Toggle.gameObject.SetActive(false);
                LevelToggle_Toggle.isOn = true;
            }
            UpdateList();
        }

        private void UpdateList()
        {
            var missionMgr = GameDocument.Instance.MissionManager;
            if (LevelToggle_Toggle.isOn)
            {
                //lvlData.Sort(MissionComp);
                lvlData = lvlData.OrderBy(m => { return OrderByComp(m); }).ToList();
                LevelScrollView_LoopListView.UpdateList<GrowthItemData, GrowingUpLevelItem>(this, lvlData);
                int i = 0;
                for (; i < lvlData.Count; i++)
                {
                    if (lvlData[i].missionSt != null && lvlData[i].missionSt.Status == MissionStatusEnum.MseFinishedAndClaim)
                        continue;
                    break;
                }
                LevelScrollView_LoopListView.MovePanelToItemIndex(i, 0);

                InfoShadow.gameObject.SetActive(false);
                SetShadow.gameObject.SetActive(true);
            }
            else
            {
                funcData = funcData.OrderBy(m => { return OrderByComp(m); }).ToList();
                functionScrollView_LoopListView.UpdateList<GrowthItemData, GrowingUpFunctionItem>(this, funcData);
                int i = 0;
                for (; i < funcData.Count; i++)
                {
                    if (funcData[i].missionSt != null && funcData[i].missionSt.Status == MissionStatusEnum.MseFinishedAndClaim)
                        continue;
                    break;
                }
                functionScrollView_LoopListView.MovePanelToItemIndex(i, 0);

                InfoShadow.gameObject.SetActive(true);
                SetShadow.gameObject.SetActive(false);
            }
        }

        private void OnMissionUpdate()
        {
            if (lvlData != null)
            {
                foreach (var data in lvlData)
                {
                    if (GameDocument.Instance.MissionManager.growthMissionInfos.ContainsKey(data.missionID))
                        data.missionSt = GameDocument.Instance.MissionManager.growthMissionInfos[data.missionID];
                }
            }

            if (funcData != null)
            {
                foreach (var data in funcData)
                {
                    if (GameDocument.Instance.MissionManager.growthMissionInfos.ContainsKey(data.missionID))
                        data.missionSt = GameDocument.Instance.MissionManager.growthMissionInfos[data.missionID];
                }
            }

            UpdateList();
        }

        private void OnMissionRewardGet()
        {
            UpdateList();
        }

        private int OrderByComp(GrowthItemData m)
        {
            if (m.missionSt == null || m.missionSt.Status == MissionStatusEnum.MseUnFinished)
            {
                return 10000 * m.missionID;
            }
            else if (m.missionSt.Status == MissionStatusEnum.MseFinished)
                return 100 * m.missionID;
            else
                return m.missionID;

        }

        //private int MissionComp(GrowthItemData m1, GrowthItemData m2)
        //{
        //    if (m1.missionSt != null && m2.missionSt != null)
        //    {
        //        if (m1.missionSt.Status < m2.missionSt.Status)
        //            return 1;
        //        else if (m1.missionSt.Status > m2.missionSt.Status)
        //            return -1;
        //        else if(m1.missionID < m2.missionID)
        //            return -1;
        //        else if (m1.missionID > m2.missionID)
        //            return 1;
        //        else
        //            return 0;
        //    }
        //    else
        //    {
        //        if (m1.missionID < m2.missionID)
        //            return -1;
        //        else if (m1.missionID > m2.missionID)
        //            return 1;
        //        else
        //            return 0;
        //    }
        //    return 0;
        //}
    }

    public class GrowthItemData
    {
        public int missionID;
        public Mission missionCfg;
        public TargetMission missionSt;
    }
}
