using ETModel;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_MoveEffectBtn : UIControllerBase
    {
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public CImage Btn_Image;

        public void Refresh()
        {
        }

        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(OnOpenView);
        }

        private void OnOpenView()
        {
            GameDocument.Instance.UIManager.ShowUI<MistMoveEffectView>();
        }
    }
}
