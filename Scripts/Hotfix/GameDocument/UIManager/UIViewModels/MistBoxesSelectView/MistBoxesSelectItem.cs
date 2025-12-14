using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class MistBoxesSelectItem : UIControllerBase, ILoopListResizableItem<MistBoxesCData>
    {
        [UIFieldInit("Image_BoxIcon")]
        public CImage Image_BoxIcon;
        [UIFieldInit("TextEx_Tili")]
        public TextEx TextEx_Tili;
        [UIFieldInit("PreviewGroup")]
        public UnityEngine.UI.GridLayoutGroup PreviewGroup_GridLayoutGroup;
        [UIFieldInit("PreviewGroup")]
        public UnityEngine.UI.ContentSizeFitter PreviewGroup_ContentSizeFitter;
        [UIFieldInit("SimpleItem")]
        public ETHotfix.SimpleItem SimpleItem;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("UIPoolItem")]
        public ETHotfix.UIPoolItem UIPoolItem;
        [UIFieldInit("Image_Tili")]
        public CImage Image_Tili;

        public event System.Action OnSizeChanged;

        private RectTransform mRect;

        public MistBoxesCData data { get; private set; }

        Action<MistBoxesSelectItem, bool> action_togglechange;

        public bool selected
        {
            get
            {
                return Toggle.isOn;
            }
        }

        protected override void OnAwake()
        {
            mRect = gameObject.GetComponent<RectTransform>();
            SimpleItem.gameObject.SetActive(false);
            UIPoolItem.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            Toggle.onValueChanged.AddListener(OnToggleValueChange);
        }
        public void SetData(MistBoxesCData _data)
        {
            data = _data;
            Toggle.isOn = false;
            //Image_BoxIcon.SetSprite(data.boxinfo.Icon);
            Image_Tili.SetSprite(data.staminainfo.Icon);
            TextEx_Tili.text = "-" + data.staminainfo.Num;

            UIPoolItem.ReleaseChildren(PreviewGroup_GridLayoutGroup.transform, UIPoolItem);
            var item = UIPoolItem.CreateItem<SimpleItem>(SimpleItem, PreviewGroup_GridLayoutGroup.transform);
            item.IsShowNumber = true;
            item.SetInfo(data.boxinfo);
            //for (int i = 0; i < data.rewards.Count; i++)
            //{
            //    var item = UIPoolItem.CreateItem<SimpleItem>(SimpleItem, PreviewGroup_GridLayoutGroup.transform);
            //    item.IsShowNumber = true;
            //    item.SetInfo(data.rewards[i]);
            //}
            int line = 1;// Mathf.CeilToInt(data.rewards.Count / 5f);
            var rect = PreviewGroup_GridLayoutGroup.GetComponent<RectTransform>();
            mRect.sizeDelta = new Vector2(mRect.rect.width, Mathf.Abs(rect.anchoredPosition3D.y) + PreviewGroup_GridLayoutGroup.cellSize.y * line + (line - 1) * PreviewGroup_GridLayoutGroup.spacing.y + 6);
            OnSizeChanged?.Invoke();
        }

        public void ToggleSelectedCall(Action<MistBoxesSelectItem, bool> call)
        {
            action_togglechange = call;
        }

        public void SetSelected(bool select = false)
        {
            if(Toggle.isOn != select)
            {
                Toggle.isOn = select;
            }
        }
        protected override void OnHide()
        {
            UIPoolItem.ReleaseChildren(PreviewGroup_GridLayoutGroup.transform, UIPoolItem);
            Toggle.onValueChanged.RemoveListener(OnToggleValueChange);
            action_togglechange = null;
        }

        private void OnToggleValueChange(bool select)
        {
            action_togglechange?.Invoke(this, select);
        }
    }
}
