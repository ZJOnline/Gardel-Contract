using ETModel;
using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    [UIViewModel("MistEventFloatTipView", EnumUIType.Window)]
    public partial class MistEventFloatTipView : UIViewModelBase
    {
        private RectTransform _contentRect;
        public override bool Topmonst => false;

        public static void Pop(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int scheduleId)
        {
            GameDocument.Instance.UIManager.ShowUI<MistEventFloatTipView>().SetTip(screenPos, aligment, offset, scheduleId);
        }


        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            _contentRect = Content_Image.GetComponent<RectTransform>();
        }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int scheduleId)
        {
            SetData(scheduleId);

            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            _contentRect.pivot = pivot;
            _contentRect.position = pos;
            _contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, _contentRect);
        }

        private void SetData(int scheduleId)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MistScheduleConfig>()["id"][scheduleId];
            TxtName.text = GameDocument.Instance.StrLib[config.name];
            TxtDesc.text = GameDocument.Instance.StrLib[config.desc];
            RewardGrid_UIControlPool.UpdateList<List<int>, CommItem>(config.rewards);
        }
    }
}