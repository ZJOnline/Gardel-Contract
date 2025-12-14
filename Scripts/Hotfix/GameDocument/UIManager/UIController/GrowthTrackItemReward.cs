using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass.UI;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace ETHotfix
{
    public class GrowthTrackItemReward : UIControllerBase, IUIPool<GrowthTrackMissInfo>, IUIPoolIndex, IHeedCallUI
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;

        [UIFieldInit("ReceivedNode")]
        public UnityEngine.GameObject ReceivedNode;
        [UIFieldInit("Reward")]
        public UnityEngine.Animation Reward_Animation;
        [UIFieldInit("Reward")]
        public UnityEngine.UI.Image Reward_Image;
        [UIFieldInit("Point")]
        public UnityEngine.UI.Image Point;
        [UIFieldInit("SelectImg")]
        public UnityEngine.UI.Image SelectImg;
        [UIFieldInit("Node")]
        public UnityEngine.Animation Node_Animation;
        [UIFieldInit("Node")]
        public UnityEngine.CanvasGroup Node_CanvasGroup;


        public System.Action<GrowthTrackMissInfo> ShowAwardAction;

        public bool isShowAinm;

        private GrowthTrackMissInfo mData;

        private float[] animTimes = new float[] { 0.3f, 0.35f, 0.4f, 0.45f };

        private int mIndex;
        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.GrowthTrackPassMainLine_RewardBtn };

        public IPointerClickHandler InterableUI => Btn_ButtonEx;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.GrowthTrackPassMainLine_RewardBtn)
            {
                return mData.Status == MissionStatusEnum.MseFinished;
            }
            return false;
        }

        public void PoolSetData(GrowthTrackMissInfo data)
        {
            gameObject.SetActive(false);
            mData = data;
            var rewards = CommonTools.GetRewardView(mData.Mission.finishreward);
            CommItem_CommItem.gameObject.SetActive(rewards.Count > 0);
            if (rewards.Count > 0)
            {
                CommItem_CommItem.SetData(rewards[0]);
            }

            Btn_ButtonEx.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinished);
            SelectImg.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinished);
            Reward_Animation.StopAnimationInFirst();
            Point.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinishedAndClaim ||
                data.Status == MissionStatusEnum.MseFinished);
            ReceivedNode.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinishedAndClaim);
            LocalText.text = $"{data.Mission.targetcount}{GameDocument.Instance.StrLib[8618]}";

        }

        public void SetIndex(int index)
        {
            mIndex = index;
        }

        public async void Show(bool isAnim)
        {
            if (isAnim)
            {
                float time = mIndex < animTimes.Length ? time = animTimes[mIndex] : animTimes[0];
                await Awaiters.Seconds(time);
                gameObject.SetActive(true);
                Node_Animation.Play();
            }
            else
            {
                Node_Animation.playAutomatically = false;
                gameObject.SetActive(true);
                Node_Animation.playAutomatically = false;
            }
            await Awaiters.Seconds(0.33f);
            if (mData.Status == MissionStatusEnum.MseFinished)
            {
                Reward_Animation.enabled = false;
                Reward_Animation.enabled = true;
                Reward_Animation.playAutomatically = false;
                Reward_Animation.Play();
                CommItem_CommItem.OpenEffect(1);
            }
            else
            {
                Reward_Animation.StopAnimationInFirst();
                CommItem_CommItem.CloesEffect();
            }
        }

        protected override void OnAwake()
        {
            isShowAinm = true;
            Btn_ButtonEx.onClick.Add(() =>
            {
                if (mData != null && mData.Status == MissionStatusEnum.MseFinished)
                {
                    ShowAwardAction?.Invoke(mData);
                }
            });
        }

        protected override void OnShow()
        {
        }
    }
}
