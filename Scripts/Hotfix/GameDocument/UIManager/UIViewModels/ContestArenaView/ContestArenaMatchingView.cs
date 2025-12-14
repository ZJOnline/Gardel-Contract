using ETHotfix.GameManager;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ContestArenaMatchingView", EnumUIType.Window)]
    public partial class ContestArenaMatchingView : UIViewModelBase , IUILateUpdator
    {
        public override bool Topmonst => true;
        
        private ContestArenaManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            
            Mask.Visible = false;
            MatchingCloseBtn_ButtonEx.onClick.AddListener(OnClickMatchingClose);
        }

        protected override void OnShow()
        {
            mgr.OnCrossArenaMatching += OnCrossArenaMatching;
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaMatching -= OnCrossArenaMatching;
        }

        public void SetData()
        {
            RefreshMatchingTime();
        }

        private void OnCrossArenaMatching()
        {
            if (!mgr.IsQueuing())
            {
                Hide();
                return;
            }
            RefreshMatchingTime();
        }
        
        private void OnClickMatchingClose()
        {
            if (!mgr.IsInUI)
            {
                mgr.ReqCrossArenaClose();
                OnMatchingExitSuccess();
                return;
            }
            mgr.ReqCrossArenaAttack(-1,OnMatchingExitSuccess);
        }
        
        private void OnMatchingExitSuccess()
        {
            TipsView.ShowTipsView(82014);
            // RefreshMatchingTime();
            Hide();
        }
        
        private void RefreshMatchingTime()
        {
            // MatchingTime.gameObject.SetActiveEx(mgr.IsQueuing());
            var time = mgr.GetMatchingTime();
            MatchingTimeText.text = GameDocument.Instance.StrLib[1800037] +
                                    GameDocument.Instance.StrLib[3491].Format(time);
            // if (mgr.IsQueuing())
            // {
            // }
        }

        public void OnLateUpdate()
        {
            UIObject view = GameDocument.Instance.UIManager.GetUIViewShowing<ContestArenaReadyView>();

            if (view == null)
            {
                view = GameDocument.Instance.UIManager.GetUIViewShowing<PetFightView>();
            }
            
            MatchingTime.gameObject.SetActiveEx(view == null);
        }
    }
}