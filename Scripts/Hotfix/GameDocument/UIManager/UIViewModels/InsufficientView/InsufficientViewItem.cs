using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;

namespace ETHotfix
{
    public class InsufficientViewItem : UIControllerBase, ILoopListItem<InsufficientInfo>
    {
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("GoBtn")]
        public UnityEngine.UI.Image GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;
        [UIFieldInit("LockText")]
        public Text LockText;

        private InsufficientInfo info;
        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.Add(() =>
            {
                if (info != null)
                {
                    var str = TargetManager.GetLockTip(info.targetView);
                    if (string.IsNullOrEmpty(str))
                    {
                        
                        if (info.targetView == TargetView.MainLine &&
                        GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>()!=null&&
                        GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>().UIState == EnumViewState.Shown)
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

        public void SetData(InsufficientInfo data)
        {
            if (data != null)
            {
                info = data;
                Desc.text = GameDocument.Instance.StrLib[data.tipid];
                var config = GameDocument.Instance.TargetManager.FindTargetResConfigById(data.targetView);
                if (config != null)
                {
                    Icon.SetSprite(config.res, true);
                }
                var tips = TargetManager.GetLockTip(info.targetView);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.gameObject.SetActive(string.Empty.Equals(tips));
                GoBtn_ButtonEx.interactable = string.Empty.Equals(tips);
            }
        }
    }


}
