using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class GrowthTrackUpLevelReward : UIControllerBase, IUIPool<GrowthTrackMissInfo>, IUIPoolIndex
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
        public UnityEngine.CanvasGroup Node_CanvasGroup;
        [UIFieldInit("Node")]
        public UnityEngine.Animation Node_Animation;


        public System.Action<GrowthTrackMissInfo> ShowAwardAction;

        private GrowthTrackMissInfo mData;

        private float[] animTimes = new float[] { 0.3f, 0.35f, 0.4f, 0.45f };

        private int mIndex;
        public bool isShowAinm;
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
            Reward_Animation.StopAnimationInFirst();
            Btn_ButtonEx.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinished);
            SelectImg.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinished);
            //if (data.Status == MissionStatusEnum.MseFinished)
            //{
            //    Reward_Animation.Play();
            //}
            Point.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinishedAndClaim ||
                data.Status == MissionStatusEnum.MseFinished);
            ReceivedNode.gameObject.SetActive(data.Status == MissionStatusEnum.MseFinishedAndClaim);
            LocalText.text = $"{string.Format(GameDocument.Instance.StrLib[1839], data.Mission.targetcount)}" ;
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
