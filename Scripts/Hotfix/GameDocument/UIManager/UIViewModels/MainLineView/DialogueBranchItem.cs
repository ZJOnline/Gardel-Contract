using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class DialogueBranchItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("branchItem")]
        public CImage branchItem_Image;
        [UIFieldInit("branchItem")]
        public ButtonEx branchItem_ButtonEx;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;

        public Action<int> clickAction;

        private int plotId;
        public void PoolSetData(int data)
        {
            plotId = data;
            var config = GameDocument.Instance.MainLineManager.GetConfigByPlotId(plotId);
            if (config != null)
            {
                Text.text = GameDocument.Instance.StrLib[config.plotres];
            }
            else
            {
                Text.text = string.Empty;
            }

        }

        protected override void OnAwake()
        {
            branchItem_ButtonEx.onClick.Add(() =>
            {
                clickAction?.Invoke(plotId);
            });

        }

    }
}
