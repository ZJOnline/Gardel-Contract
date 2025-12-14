using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace ETHotfix
{
    [UIViewModel("TrainingReportOpenView", EnumUIType.Window)]
    public partial class TrainingReportOpenView : UIViewModelBase
    {
        EventTrigger mTrigger;

        EventTrigger.Entry ete_drag;

        private Vector2 minV = Vector2.zero;
        private Vector2 maxV = new Vector2(438, 0);

        bool isFinish = false;

        Tweener tweener;

        protected override void OnAwake()
        {
            mTrigger = ImageArea.gameObject.GetComponent<EventTrigger>();
            if (mTrigger == null)
            {
                mTrigger = ImageArea.gameObject.AddComponent<EventTrigger>();
            }
            ete_drag = mTrigger.AddListener(EventTriggerType.Drag, OnDrag);
        }

        protected override void OnShow()
        {
            Reset();
        }

        protected override void OnClickMask()
        {
            //点击mask不关闭界面
        }

        private void Reset()
        {
            isFinish = false;
            ImageXZ.rectTransform.anchoredPosition = minV;
            m_rootCanvas.alpha = 1;
        }

        protected override void OnHide()
        {
            if (tweener != null)
            {
                tweener.Kill();
                tweener = null;
            }
        }

        protected override void OnDispose()
        {
            mTrigger.RemoveListener(ete_drag);
        }

        private void OnDrag(BaseEventData eventdata)
        {
            if (!isFinish)
            {
                PointerEventData pointer = eventdata as PointerEventData;
                float x = Mathf.Clamp(ImageXZ.rectTransform.anchoredPosition.x + pointer.delta.x, minV.x, maxV.x);
                ImageXZ.rectTransform.anchoredPosition = new Vector2(x, minV.y);
                isFinish = x >= maxV.x;
                if (isFinish)
                {
                    OnFinish();
                }
            }
        }

        private void OnFinish()
        {
            tweener = DOTween.To(() => 1f, (a) => { m_rootCanvas.alpha = a; }, 0f, 1).OnComplete(()=>
            {
                Hide();
                GameDocument.Instance.TrainingManager.SureOpentReportView();
            });
        }
    }
}
