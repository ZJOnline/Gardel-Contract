using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FestivalBossView_DamageRewardPanel : UIControllerBase
    {
        [UIFieldInit("rewards")]
        public ETHotfix.UIControlPool rewards_UIControlPool;
        [UIFieldInit("rewards")]
        public UnityEngine.UI.GridLayoutGroup rewards_GridLayoutGroup;
        [UIFieldInit("lastDamage")]
        public UnityEngine.UI.Text lastDamage;

        protected override void OnAwake()
        {
            GameDocument.Instance.FestivalBossManager.UpdateViewAction += RefreshView;
        }
        protected override void OnShow()
        {
            rewards_UIControlPool.UpdateList<FestivalBossDamageReward, FestivalBossView_DamageRewardItem>(GameDocument.Instance.FestivalBossManager.Info.DamageRewards);
            RefreshView();
        }
        protected override void OnHide()
        {
            GameDocument.Instance.FestivalBossManager.UpdateViewAction -= RefreshView;
        }
        void RefreshView()
        {
            lastDamage.text = string.Format(GameDocument.Instance.StrLib[5003011], GameDocument.Instance.FestivalBossManager.LastDamage.ToKMString());
        }
    }
}
