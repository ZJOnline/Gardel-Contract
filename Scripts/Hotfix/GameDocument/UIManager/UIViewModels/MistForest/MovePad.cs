using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using UnityEditor;

namespace ETHotfix
{
    public class MovePad : UIControllerBase
    {
        [UIFieldInit("DragArea")]
        public SimpleRaycast MovePadArea;
        [UIFieldInit("PadVisual")]
        public CanvasGroup PadRoot;
        [UIFieldInit("Thumb")]
        public Image Thumb;
        [UIFieldInit("Bg")]
        public Image Bg;
        [UIFieldInit("Direction")]
        public CImage Direction;


        private Transform _padRootTrans;
        private RectTransform _thumbTrans;
        public event Action OnDirectChanged;
        private Vector3 _originalPos;

        private Vector2 m_direct;
        public Vector2 Direct
        {
            get { return m_direct; }
            set
            {
                if (m_direct == value) return;
                m_direct = value;
                OnDirectChanged?.Invoke();
            }
        }
        float m_maxDistance;

        private bool draging = false;

        public void SetPadVisible()
        {
            PadRoot.alpha = 1;
        }

        protected override void OnAwake()
        {
            m_maxDistance = Bg.rectTransform.rect.width / 2f- Thumb.rectTransform.rect.width/2f;
            _padRootTrans = PadRoot.transform;
            _thumbTrans = Thumb.rectTransform;
            _originalPos = _padRootTrans.position;
            //PadRoot.alpha = 0;

            var canvas = GameDocument.Instance.UIManager.UIRootCanvas;
            var uiRoot = canvas.transform as RectTransform;
            var uiCamera = canvas.worldCamera;

            MovePadArea.AddListener(EventTriggerType.PointerDown,
                (eventdata) =>
                {
                    BeginDrag(eventdata, canvas, uiCamera);
                }
                );
            MovePadArea.AddListener(EventTriggerType.PointerUp,
                (eventData) =>
                {
                    EndDrag();
                });

            MovePadArea.AddListener(EventTriggerType.BeginDrag,
                (eventdata) =>
                {
                    draging = true;
                    BeginDrag(eventdata, canvas, uiCamera);
                }
                );

            MovePadArea.AddListener(EventTriggerType.Drag,
                (eventData) =>
                {
                    if (!draging) return;
                    if (eventData is PointerEventData data)
                    {
                        var zeroPos = (Vector2)uiRoot.InverseTransformPoint(PadRoot.transform.position);

                        Vector2 thumbPos = zeroPos;

                        RectTransformUtility.ScreenPointToLocalPointInRectangle(uiRoot, data.position, uiCamera, out Vector2 dragPosition);
                        var direct = dragPosition - zeroPos;
                        if (direct.magnitude > m_maxDistance)
                        {
                            thumbPos = zeroPos + direct.normalized * m_maxDistance;
                        }
                        else
                        {
                            thumbPos = zeroPos + direct;
                        }

                        _thumbTrans.anchoredPosition = thumbPos - zeroPos;

                        Direct = direct.normalized;
                        //Direction.transform.localRotation = _thumbTrans.transform.localRotation;

                        //处理朝向显示
                        var temp = Direction.transform.eulerAngles;
                        temp.z = Vector2.SignedAngle(Vector2.up, Direct)+40.6f;
                        Direction.transform.eulerAngles = temp;
                        var pos = Bg.rectTransform.rect.width / 2f * Direct;
                        Direction.transform.localPosition = new Vector3(pos.x, pos.y, 0); 
                    }
                });

            MovePadArea.AddListener(EventTriggerType.EndDrag,
                (eventData) =>
                {
                    EndDrag();
                });
        }

        private void BeginDrag(BaseEventData eventdata, Canvas canvas, Camera uiCamera)
        {
            if (eventdata is PointerEventData data)
            {
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    canvas.transform as RectTransform,
                    data.position,
                    uiCamera,
                    out Vector3 worldPos);

                _padRootTrans.position = worldPos;
            }
        }

        public void EndDrag()
        {
            draging = false;
            Thumb.transform.localPosition = Vector2.zero;
            Direct = Vector2.zero;
            _padRootTrans.position = _originalPos;
        }



        protected override void OnHide()
        {
            EndDrag();
        }

        protected override void OnDispose()
        {
            MovePadArea.RemoveAllListener();
        }
    }
}

