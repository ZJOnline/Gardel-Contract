using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class RankTargetItem : UIControllerBase, ILoopListItem<RankTargetReward>
    {
        [UIFieldInit("Receive")]
        public CImage Receive;
        [UIFieldInit("ClaimBtn")]
        public CImage ClaimBtn_Image;
        [UIFieldInit("ClaimBtn")]
        public ButtonEx ClaimBtn_ButtonEx;
        [UIFieldInit("NotArriveBtn")]
        public CImage NotArriveBtn_Image;
        [UIFieldInit("NotArriveBtn")]
        public ButtonEx NotArriveBtn_ButtonEx;
        [UIFieldInit("RewardNode")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardNode_HorizontalLayoutGroup;
        [UIFieldInit("RewardNode")]
        public ETHotfix.UIControlPool RewardNode_UIControlPool;
        [UIFieldInit("PlayerName")]
        public Text PlayerName;
        [UIFieldInit("TargetGetPlayer")]
        public AvatarController AC;
        [UIFieldInit("TargetDescrib")]
        public Text TargetDescrib;

        public RankTargetReward DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClaimBtn_ButtonEx.onClick.Add(OnClickClaim);
        }

        private async void OnClickClaim()
        {
            await DataContext.ClaimReward();
            UpdateBtnUI();
        }

        public void SetData(RankTargetReward data)
        {
            DataContext = data;
            RewardNode_UIControlPool.UpdateList<RewardView, CommItem>(data.RewardList);
            PlayerName.text = data.State == BonusStateEnum.BseCanNotSign ? GameDocument.Instance.StrLib[1942] : data.TargetPlayerName;
            if (data.State == BonusStateEnum.BseCanNotSign)
                AC.SetData(null, UISpriteLoader.UIBase._wenhao);
            else
                AC.SetData(data.TargetPlayerBorder, data.TargetPlayerAvatar, data.TargetPlayerRankIndex);
            TargetDescrib.text = string.Format(data.TargetDescirb, data.TargetValue.ToKMString());
            UpdateBtnUI();
        }

        private void UpdateBtnUI()
        {
            NotArriveBtn_ButtonEx.gameObject.SetActiveEx(DataContext.State == BonusStateEnum.BseCanNotSign);
            ClaimBtn_ButtonEx.gameObject.SetActiveEx(DataContext.State == BonusStateEnum.BseWaitSignOn);
            Receive.gameObject.SetActiveEx(DataContext.State == BonusStateEnum.BseAlreadySignOn);
        }
    }
}
