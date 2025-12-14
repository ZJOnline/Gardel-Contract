using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class InsufficientLevelItem : UIControllerBase, IUIPool<InsufficientInfo>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Btn_YellowSmall")]
        public CImage Btn_YellowSmall_Image;
        [UIFieldInit("Btn_YellowSmall")]
        public ButtonEx Btn_YellowSmall_ButtonEx;

        private InsufficientInfo info;
        public void PoolSetData(InsufficientInfo data)
        {
            info = data;
            if (data != null)
            {
                info = data;
                var config = GameDocument.Instance.TargetManager.FindTargetResConfigById(data.targetView);
                if (config != null)
                {
                    if (data.targetView == TargetView.MainLineHook)
                    { Icon.SetSprite(UISpriteLoader.InsufficientLevelView._icon_guaji1, true); }
                    if (data.targetView == TargetView.MainLineQuickHook)
                    { Icon.SetSprite(UISpriteLoader.InsufficientLevelView._icon_guaji2, true); }
                    Name.text = GameDocument.Instance.StrLib[config.functionname];
                }
                //var tips = TargetManager.GetLockTip(info.targetView);
            }
        }

        protected override void OnAwake()
        {
            Btn_YellowSmall_ButtonEx.onClick.Add(() =>
            {
                if (info != null)
                {
                    var str = TargetManager.GetLockTip(info.targetView);
                    if (string.IsNullOrEmpty(str))
                    {
                        if (info.targetView == TargetView.MainLine && GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>().UIState == EnumViewState.Shown)
                        {
                            var view = GameDocument.Instance.UIManager.GetUIViewModel<InsufficientView>();
                            if (view != null && view.UIState == EnumViewState.Shown)
                            {
                                view.Hide();
                            }
                        }
                        else
                        {
                            TargetManager.GoToView(info.targetView);
                        }
                    }
                    else
                    {
                        TipsView.ShowTipsView(str);
                    }
                }
            });
        }
    }
}
