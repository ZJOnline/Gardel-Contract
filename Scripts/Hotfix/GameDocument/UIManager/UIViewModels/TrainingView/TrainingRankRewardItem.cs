using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class TrainingRankRewardItem : UIControllerBase, ILoopListItem<TrainingRankRewardInfo>
    {
        [UIFieldInit("TextTiaojian")]
        public UnityEngine.UI.Text TextTiaojian;
        [UIFieldInit("ImageGet")]
        public CImage ImageGet;
        [UIFieldInit("RewardPool")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardPool_HorizontalLayoutGroup;
        [UIFieldInit("RewardPool")]
        public ETHotfix.UIControlPool RewardPool_UIControlPool;
        [UIFieldInit("ImageSelect")]
        public CImage ImageSelect;
        [UIFieldInit("RankRewardItem")]
        public CImage RankRewardItem_Image;
        [UIFieldInit("RankRewardItem")]
        public ButtonEx RankRewardItem_ButtonEx;

        private TrainingRankRewardInfo data;

        protected override void OnAwake()
        {
            RankRewardItem_ButtonEx.onClick.Add(OnGetAward);
        }

        protected override void OnShow()
        {

        }

        public void SetData(TrainingRankRewardInfo _data)
        {
            data = _data;
            TextTiaojian.text = string.Format(GameDocument.Instance.StrLib[16015]/*"积分达到<color=#52cb57>{0}</color>"*/, data.MaxProgress);
            ImageGet.gameObject.SetActive(data.State == MissionStatusEnum.MseFinishedAndClaim);
            ImageSelect.gameObject.SetActive(data.State == MissionStatusEnum.MseFinished);
            RewardPool_UIControlPool.UpdateList<RewardView, TRRI_Item>(data.RewardList, (item) =>
            {
                item.SetIsGet(data.State == MissionStatusEnum.MseFinishedAndClaim);
            });
        }

        private void OnGetAward()
        {
            if (data.State == MissionStatusEnum.MseFinished)
            {
                GameDocument.Instance.TrainingManager.Send_CS_TrainGainTaskReward(data.Config.addtion, data.Config.id);
            }
        }
    }
}
