using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class MistGhostBusterRewardController : UIControllerBase, ILoopListItem<IActivityMission>
    {
        [UIFieldInit("Head")]
        public UnityEngine.UI.Text Head_Text;
        [UIFieldInit("Head")]
        public UnityEngine.UI.ContentSizeFitter Head_ContentSizeFitter;
        [UIFieldInit("Needpoint")]
        public UnityEngine.UI.Text Needpoint_Text;
        [UIFieldInit("Needpoint")]
        public UnityEngine.UI.ContentSizeFitter Needpoint_ContentSizeFitter;
        [UIFieldInit("ClaimFlag")]
        public CImage ClaimFlag;
        [UIFieldInit("ClaimBtn")]
        public CImage ClaimBtn_Image;
        [UIFieldInit("ClaimBtn")]
        public ButtonEx ClaimBtn_ButtonEx;
        [UIFieldInit("bgCanvas")]
        public CImage bgCanvas_Image;
        [UIFieldInit("bgCanvas")]
        public UnityEngine.CanvasGroup bgCanvas_CanvasGroup;
        [UIFieldInit("RewardItemList")]
        public List<ETHotfix.PointInstanceRewardView_RewardItem_Item> RewardItemList;

        public IActivityMission info;
        public Action UpdateDataAction;
        public Action<IActivityMission> recvAction;
        protected override void OnAwake()
        {
            ClaimBtn_ButtonEx.onClick.Add(()=> 
            {
                recvAction?.Invoke(info);
            });
        }
        public void SetData(IActivityMission data)
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnMissionDataUpdated;
            }
            if (data != null)
            {
                data.OnMissionDataUpdated += OnMissionDataUpdated;
            }
            info = data;
            UpdateView();
        }
        void UpdateView()
        {
            Head_Text.text = info.MissionDescrib;
            Needpoint_Text.text = info.MaxStep.ToString();
            for (int i = 0; i < RewardItemList.Count; i++)
            {
                RewardItemList[i].gameObject.SetActive(info.RewardList.Count > i);
                if (info.RewardList.Count>i)
                {
                    RewardItemList[i].SetData(info.RewardList[i]);
                }
            }
            ClaimBtn_ButtonEx.gameObject.SetActive(info.State == MissionStatusEnum.MseFinished);
            ClaimFlag.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim);
        }
        private void OnMissionDataUpdated()
        {
            UpdateDataAction?.Invoke();
            UpdateView();
        }

        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnMissionDataUpdated;
            }
        }


    }
}
