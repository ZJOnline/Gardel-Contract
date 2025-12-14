using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class FeatView_RewardItem : UIControllerBase
    {
        [UIFieldInit("claimedFlag")]
        public GameObject ClaimedFlag;
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("canvasGroup")]
        public CanvasGroup group;
        [UIFieldInit("lockedFlag")]
        public GameObject lockedFlag;

        private Transform _claimedFlagTrans;
        private Transform _lockedFlagTrans;

        protected override void OnAwake()
        {
            base.OnAwake();
            _claimedFlagTrans = ClaimedFlag.transform;
            _lockedFlagTrans = lockedFlag.transform;
        }

        public void SetData(FeatBonus.Bonus bonus)
        {
            _claimedFlagTrans.localScale = bonus.IsClaimed ? Vector3.one : Vector3.zero;
            //ClaimedFlag.SetActive(bonus.IsClaimed);
            CommItem.SetData(bonus.Reward);
            CommItem.OpenEffectByActivity();

            group.alpha = (bonus.IsClaimed || bonus.IsLocked) ? 0.5f : 1;
            //lockedFlag.SetActive(bonus.IsLocked);
            _lockedFlagTrans.localScale = bonus.IsLocked ? Vector3.one : Vector3.zero;
        }
    }
}
