using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("GodOfWarListView", EnumUIType.Page)]
    public partial class GodOfWarListView : UIViewModelBase
    {
        private GodOfWarListManager manager;
        private List<GodOfWarViewConfig> listConfig;//榜单配置

        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.GodOfWarListManager;

            this.listConfig = this.manager.ListConfig;
            this.listConfig.RemoveAt(0);//去掉主界面的数据行（其与排行榜按钮无关）
            this.EntranceScrollView_LoopListView.UpdateList<GodOfWarViewConfig, GodOfWarList_EntranceButton>(this, this.listConfig);
            this.EntranceScrollView_LoopListView.ForEach<GodOfWarList_EntranceButton>(this, (button) => { button.SetTransform(); });
            RectTransform buttonContent = this.EntranceContent.GetComponent<RectTransform>();
            buttonContent.anchorMin = Vector2.zero;
            buttonContent.anchorMax = Vector2.one;
            buttonContent.offsetMin = Vector2.zero;
            buttonContent.offsetMax = Vector2.zero;
            this.BackBtn_ButtonEx.onClick.Add(() => { this.Hide(); });

        }

        public void OnEnterList(GodOfWarViewConfig _config)
        {
            switch (_config.id)
            {
                case (int)GodOfWarListManager.SubView.WinView:
                    GameDocument.Instance.UIManager.ShowUI<GodOfWarListWinView>();
                    break;
                case (int)GodOfWarListManager.SubView.PassView:
                    GameDocument.Instance.UIManager.ShowUI<GodOfWarListPassView>();
                    break;
                case (int)GodOfWarListManager.SubView.PeakView:
                    GameDocument.Instance.UIManager.ShowUI<GodOfWarListPeakView>();
                    break;
            }
        }

    }
}
