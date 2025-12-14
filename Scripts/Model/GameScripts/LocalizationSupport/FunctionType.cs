using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETHotfix;
namespace GameClass
{
    [RequireComponent(typeof(Button))]
    public class FunctionType : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [HideInInspector]
        public int enumType;
        public GameObject LockFlag;
        public Image FunctionImage;
        public GameObject UnLockEffect;
        private RectTransform UnLockGo;
        public GameObject ForeignInvasionGo;

        public UnityEngine.UI.Button.ButtonClickedEvent onClick { get; set; }
        private Button button;
        private bool m_isLock;
        private void Awake()
        {
            onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
            button = GetComponent<Button>();
        }

        public void SetLockStatus(bool isLock)
        {
            m_isLock = isLock;
            if (LockFlag!=null)
                LockFlag.SetActive(isLock);
            if (isLock)
            {
                if (UnLockGo == null)
                {
                    var go = new GameObject($"{gameObject.name}UnLock");
                    UnLockGo = go.AddComponent<RectTransform>();
                    go.AddComponent<SimpleRaycast>();
                    var gort = gameObject.transform as RectTransform;
                    UnLockGo.SetParent(gort);
                    UnLockGo.SetSiblingIndex(gort.childCount-2);
                    UnLockGo.localScale = Vector2.one;
                    UnLockGo.localRotation = Quaternion.identity;
                    UnLockGo.localPosition = Vector2.zero;
                    UnLockGo.offsetMax = Vector2.zero;
                    UnLockGo.offsetMin = Vector2.zero;
                    UnLockGo.anchorMax = Vector2.one;
                    UnLockGo.anchorMin = Vector2.zero;
                }
                UnLockGo.gameObject.SetActive(true);
                if (button != null)
                {
                    button.interactable = false;
                }
                if (FunctionImage != null)
                {
                    FunctionImage.SetUIGray();
                }
                if (UnLockEffect != null)
                {
                    UnLockEffect.SetActive(false);
                }

            }
            else
            {
                if (UnLockGo != null)
                {
                    Destroy(UnLockGo.gameObject);
                }
                if (button != null)
                {
                    button.interactable = true;
                }
                if (FunctionImage != null)
                {
                    FunctionImage.Recovery();
                }
                if (UnLockEffect != null)
                {
                    UnLockEffect.SetActive(true);
                }
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData is PointerEventData pData)
            {
                if (m_isLock)
                {
                    onClick?.Invoke();
                }
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
        }

        public void OnPointerUp(PointerEventData eventData)
        {
        }
    }
}
