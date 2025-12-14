using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MainLinePlotOverviewItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("PlotOverviewItem")]
        public CImage PlotOverviewItem_Image;
        [UIFieldInit("PlotOverviewItem")]
        public ButtonEx PlotOverviewItem_ButtonEx;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;

        private int ChapterId;

        public Action<int> action;

        public void PoolSetData(int data)
        {
            ChapterId = data;
            var config = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(ChapterId);
            Text.text = config != null ? GameDocument.Instance.StrLib[config.title] : string.Empty;
            PlotOverviewItem_ButtonEx.interactable = ChapterId <= GameDocument.Instance.MainLineManager.CurChapterId;

        }

        protected override void OnAwake()
        {
            PlotOverviewItem_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(ChapterId);

            });
        }

        protected override void OnShow()
        {

        }
    }
}
