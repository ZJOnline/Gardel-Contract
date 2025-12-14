using ETHotfix.GameManager;

namespace ETHotfix
{
    public enum RichManBuffType
    {
        NULL,
        /// <summary>
        /// 折扣充值
        /// </summary>
        DiscountCharge,
        /// <summary>
        /// 双倍奖励
        /// </summary>
        DoubleReward,
        /// <summary>
        /// 折扣商店
        /// </summary>
        DiscountStore,
    }
    public class RichManBuffData
    {
        public RichManBuffType BuffType;
        public int ChargeRebate;
        public RichManBuffData(RichManBuffType buffType,int chargeRebate=0)
        {
            BuffType = buffType;
            ChargeRebate = chargeRebate;
        }
    }
    public class LuckRichManView_BuffItem : UIControllerBase, IUIPool<RichManBuffData>
    {
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("Icon")]
        public CImage Icon;


        RichManBuffData data;
        LuckRichManManager mgr;
        protected override void OnAwake()
        {
            base.OnAwake();
            mgr = GameDocument.Instance.LuckRichManManager;

        }
        protected override void OnShow()
        {
            base.OnShow();
            BgImage_ButtonEx.onClick.AddListener(OnClickBg);
        }
        protected override void OnHide()
        {
            base.OnHide();
            BgImage_ButtonEx.onClick.RemoveListener(OnClickBg);
        }
        private void OnClickBg()
        {
            switch (data.BuffType)
            {
                case RichManBuffType.NULL:
                    break;
                case RichManBuffType.DiscountCharge:
                    GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.Recharge);
                    break;
                case RichManBuffType.DoubleReward:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8723]);
                    break;
                case RichManBuffType.DiscountStore:
                    GameDocument.Instance.UIManager.ShowUI<LuckRichManDiscountStore>().SetData(mgr.RichManInfo.CurPoint);
                    break;
                default:
                    break;
            }
        }
        private void SetSprite()
        {
            string name = string.Empty;
            switch (data.BuffType)
            {
                case RichManBuffType.DiscountCharge:
                    name = UISpriteLoader.LuckRichManView._dafuwong_icon_chongzhi;
                    break;
                case RichManBuffType.DoubleReward:
                    name = UISpriteLoader.LuckRichManView._dafuwong_icon_shaungbei;
                    break;
                case RichManBuffType.DiscountStore:
                    name = UISpriteLoader.LuckRichManView._dafuwong_icon_shangdian;
                    break;
            }
            Icon.SetSprite(name);
        }
        public void PoolSetData(RichManBuffData data)
        {
            this.data = data;
            SetSprite();
        }
    }
}
