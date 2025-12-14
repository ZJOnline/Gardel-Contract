using ETHotfix.GameManager;

namespace ETHotfix
{
    public class LuckRichManView_DiceItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("DiceBtn")]
        public CImage DiceBtn_Image;
        [UIFieldInit("DiceBtn")]
        public ButtonEx DiceBtn_ButtonEx;

        int data;
        LuckRichManManager mgr;
        protected override void OnAwake()
        {
            base.OnAwake();
            mgr = GameDocument.Instance.LuckRichManManager;

        }
        protected override void OnShow()
        {
            base.OnShow();
            DiceBtn_ButtonEx.onClick.AddListener(OnClickDice);
        }
        protected override void OnHide()
        {
            base.OnHide();
            DiceBtn_ButtonEx.onClick.RemoveListener(OnClickDice);
        }
        private void OnClickDice()
        {
            mgr.CS_RichManRollDice(2, data);
            var view = GameDocument.Instance.UIManager.GetUIViewModel<LuckRichManView>();
            if (view != null)
            {
                view.SetSelectDicePanel(false);
            }
        }

        public void PoolSetData(int data)
        {
            this.data = data;
            DiceBtn_Image.SetSprite(UISpriteLoader.LuckRichManView._dafuwong_touzi_1.Replace("_1", "_" + data));
        }
    }
}
