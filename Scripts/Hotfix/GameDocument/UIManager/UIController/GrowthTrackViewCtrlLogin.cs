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
    public class GrowthTrackViewCtrlLogin : UIControllerBase
    {
        [UIFieldInit("RewardName")]
        public GameClass.UI.LocalizationText RewardName;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("SelectImg")]
        public UnityEngine.UI.Image SelectImg;
        [UIFieldInit("ReceivedNode")]
        public UnityEngine.GameObject ReceivedNode;
        [UIFieldInit("Tips")]
        public GameClass.UI.LocalizationText Tips_LocalizationText;
        [UIFieldInit("Tips")]
        public Coffee.UIExtensions.UIGradient Tips_UIGradient;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("Reward")]
        public UnityEngine.Animation Reward;
        [UIFieldInit("LocalImage")]
        public GameClass.UI.LocalizationImage LocalImage_LocalizationImage;
        [UIFieldInit("LocalImage")]
        public Coffee.UIExtensions.UIShiny LocalImage_UIShiny;


        private List<GrowthTrackMissInfo> GroupInfos;

        private GrowthTrackMissInfo mData;
        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(() =>
            {
                var info = GroupInfos.FirstOrDefault(s => s.Status == MissionStatusEnum.MseFinished);
                if (info != null)
                {
                    GameDocument.Instance.GrowthTrackManager.ClaimGrowTrackReward(info.MissionId);
                }
            });
        }

        protected override void OnShow()
        {
        }
        public void SetData(GrowthTrackMissInfo info)
        {
            if (GameDocument.Instance.GrowthTrackManager.GrowthTrackMissInfoDic.TryGetValue(info.GrowthTrackConfigId, out List<GrowthTrackMissInfo> list))
            {
                GroupInfos = list.Where(s => s.GroupIndex == info.GroupIndex).ToList();
            }
            else
            {
                GroupInfos = new List<GrowthTrackMissInfo>();
            }
            if (GroupInfos.Count>0)
            {
                mData = GroupInfos[0];
               var rewards = CommonTools.GetRewardView(mData.Mission.finishreward);
                CommItem_CommItem.gameObject.SetActive(rewards.Count > 0);
                if (rewards.Count > 0)
                {
                    CommItem_CommItem.SetData(rewards[0]);
                    RewardName.text = $"{rewards[0].Name}X{rewards[0].Num}".SetNameByQuality(rewards[0].Quality);
                }
                Btn_ButtonEx.gameObject.SetActive(mData.Status == MissionStatusEnum.MseFinished);
                SelectImg.gameObject.SetActive(mData.Status == MissionStatusEnum.MseFinished);
                Reward.StopAnimationInFirst();
                if (mData.Status == MissionStatusEnum.MseFinished)
                {
                    Reward.Play();
                    CommItem_CommItem.OpenEffect(1);
                }
                else
                {
                    CommItem_CommItem.CloesEffect();
                }
             
                if (mData.Status == MissionStatusEnum.MseUnFinished)
                {
                    LocalImage_LocalizationImage.SetSprite(UISpriteLoader.TomorrowLogin._czgj_mingridenglu);
                }
                else
                {
                    LocalImage_LocalizationImage.SetSprite(UISpriteLoader.TomorrowLogin._czgj_denglu);
                }

                ReceivedNode.gameObject.SetActive(mData.Status == MissionStatusEnum.MseFinishedAndClaim);
                Tips_LocalizationText.gameObject.SetActive(mData.Status == MissionStatusEnum.MseUnFinished);
            }

        }
    }
}
