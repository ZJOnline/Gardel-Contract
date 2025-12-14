using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.UIControllerBase;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("GrowthTrackView", EnumUIType.Window)]
    public partial class GrowthTrackView : UIViewModelBase
    {
        private GrowthTrackViewCtrlPassMainline growthTrackViewCtrlPassMainline;
        private GrowthTrackViewCtrlFunOpen growthTrackViewCtrlFunOpen;
        private GrowthTrackViewCtrlUpLevel growthTrackViewCtrlUpLevel;
        private GrowthTrackViewCtrlLogin growthTrackViewCtrlLogin;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });
        }

        private GrowthTrackMissInfo mCurData;
        public void SetData(GrowthTrackMissInfo growthTrackMissInfo,bool isAnim=true)
        {
            if (growthTrackMissInfo != null)
            {
                mCurData = growthTrackMissInfo;
                if (mCurData != null)
                {
                    switch (growthTrackMissInfo.GrowthTrackConfigType)
                    {
                        case 1:
                            {
                                if (growthTrackViewCtrlPassMainline == null)
                                {
                                    growthTrackViewCtrlPassMainline = CreateChildController<GrowthTrackViewCtrlPassMainline>(AssetList.GrowthTrackViewCtrlPassMainline, ControllerNode.transform);

                                }
                                growthTrackViewCtrlPassMainline.gameObject.SetActive(true);
                                growthTrackViewCtrlPassMainline.SetData(mCurData, isAnim);
                            }
                            break;
                        case 2:
                            {
                                if (growthTrackViewCtrlLogin == null)
                                {
                                    growthTrackViewCtrlLogin = CreateChildController<GrowthTrackViewCtrlLogin>(AssetList.GrowthTrackViewCtrlLogin, ControllerNode.transform);

                                }
                                growthTrackViewCtrlLogin.gameObject.SetActive(true);
                                growthTrackViewCtrlLogin.SetData(mCurData);
                            }
                            break;
                        case 3:
                            {
                                if (growthTrackViewCtrlFunOpen == null)
                                {
                                    growthTrackViewCtrlFunOpen = CreateChildController<GrowthTrackViewCtrlFunOpen>(AssetList.GrowthTrackViewCtrlFunOpen, ControllerNode.transform);

                                }
                                growthTrackViewCtrlFunOpen.gameObject.SetActive(true);
                                growthTrackViewCtrlFunOpen.SetData(mCurData, isAnim);
                            }
                            break;
                        case 4:
                            {
                                if (growthTrackViewCtrlUpLevel == null)
                                {
                                    growthTrackViewCtrlUpLevel = CreateChildController<GrowthTrackViewCtrlUpLevel>(AssetList.GrowthTrackViewCtrlUpLevel, ControllerNode.transform);

                                }
                                growthTrackViewCtrlUpLevel.gameObject.SetActive(true);
                                growthTrackViewCtrlUpLevel.SetData(mCurData, isAnim);
                            }
                            break;
                    }
                }
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate += GrowthTrackManager_OnGrowthTrackUpdate;
        }

        private void GrowthTrackManager_OnGrowthTrackUpdate()
        {
            if (mCurData != null)
            {
                if (GameDocument.Instance.GrowthTrackManager.GrowthTrackMissInfoDic.TryGetValue(mCurData.GrowthTrackConfigId, out List<GrowthTrackMissInfo> list))
                {
                    var findit = list.FirstOrDefault(s => s.Status == MissionStatusEnum.MseUnFinished || s.Status == MissionStatusEnum.MseFinished);
                    //这类型的任务都已完成并且已领取完了
                    if (findit == null)
                    {
                        findit = list[list.Count - 1];
                    }
                    SetData(findit,false);
                }
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.GrowthTrackManager.OnGrowthTrackUpdate -= GrowthTrackManager_OnGrowthTrackUpdate;
            if (growthTrackViewCtrlPassMainline != null) growthTrackViewCtrlPassMainline.gameObject.SetActive(false);
            if (growthTrackViewCtrlFunOpen != null) growthTrackViewCtrlFunOpen.gameObject.SetActive(false);
            if (growthTrackViewCtrlUpLevel != null) growthTrackViewCtrlUpLevel.gameObject.SetActive(false);
            if (growthTrackViewCtrlLogin != null) growthTrackViewCtrlLogin.gameObject.SetActive(false);
        }
    }
}
