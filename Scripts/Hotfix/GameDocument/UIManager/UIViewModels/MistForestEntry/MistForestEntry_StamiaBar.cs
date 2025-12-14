using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistForestEntry_StamiaBar : UIControllerBase
    {
        [UIFieldInit("Value")]
        public TextEx Value;
        [UIFieldInit("btn_add")]
        public SimpleRaycast btn_add_SimpleRaycast;
        [UIFieldInit("btn_add")]
        public ButtonEx btn_add_ButtonEx;
        [UIFieldInit("btn_add")]
        public UnityEngine.UI.LayoutElement btn_add_LayoutElement;
        [UIFieldInit("CurrentcyIcon")]
        public CImage CurrentcyIcon_Image;
        [UIFieldInit("CurrentcyIcon")]
        public FloatTipInvoker CurrentcyIcon_FloatTipInvoker;

        protected override void OnAwake()
        {
            btn_add_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.BuyMistStamia);
            });
            var s = RewardView.GetDetailData(RewardTypeEnum.RteMistStamina, 0);
            CurrentcyIcon_Image.SetSprite(s.Icon);
            CurrentcyIcon_FloatTipInvoker.TitleStrID = s.TipTitleId;
            CurrentcyIcon_FloatTipInvoker.ContentStrID = s.TipId;
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistLocalPlayerStaminaChanged, UpdateUI);
            UpdateUI();
        }

        private void UpdateUI()
        {
            var manager = GameDocument.Instance.MistBattleManager;
            if (manager != null && manager.RuleLoader.CommonRule != null)
            {
                int playeStamina = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerStamina;
                int maxStamina = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerMaxStamina;
                Value.text = $"{playeStamina.ColorByLack(playeStamina >= maxStamina)}/{maxStamina}";
            }
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLocalPlayerStaminaChanged, UpdateUI);
        }
    }
}
