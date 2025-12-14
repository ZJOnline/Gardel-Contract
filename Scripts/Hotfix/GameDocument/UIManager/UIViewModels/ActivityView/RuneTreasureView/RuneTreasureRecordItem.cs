using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class RuneTreasureRecordItem : UIControllerBase, ILoopListResizableItem<string>
    {
        [UIFieldInit("Bg")]
        public UnityEngine.UI.Image Bg_Image;
        [UIFieldInit("Bg")]
        public UnityEngine.UI.LayoutElement Bg_LayoutElement;
        [UIFieldInit("WhiteBg")]
        public UnityEngine.UI.Image WhiteBg_Image;
        [UIFieldInit("WhiteBg")]
        public UnityEngine.UI.LayoutElement WhiteBg_LayoutElement;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("RuneTreasureRecordItem")]
        public UnityEngine.UI.VerticalLayoutGroup RuneTreasureRecordItem_VerticalLayoutGroup;
        [UIFieldInit("RuneTreasureRecordItem")]
        public UnityEngine.UI.ContentSizeFitter RuneTreasureRecordItem_ContentSizeFitter;
        [UIFieldInit("RuneTreasureRecordItem")]
        public UnityEngine.UI.LayoutElement RuneTreasureRecordItem_LayoutElement;
        [UIFieldInit("RuneTreasureRecordItem")]
        public SimpleUIBehaviour RuneTreasureRecordItem_SimpleUIBehaviour;


        public event Action OnSizeChanged;

        protected override void OnAwake()
        {
            RuneTreasureRecordItem_SimpleUIBehaviour.SizeChangeAction += OnChangeSize;
        }

        private void OnChangeSize()
        {
            OnSizeChanged?.Invoke();
        }

        public void SetIndex(int index)
        {
            Bg_Image.gameObject.SetActive(index % 2 == 0);
            WhiteBg_Image.gameObject.SetActive(index % 2 == 1);
        }

        public void SetData(string data)
        {
            Text.text = data;
        }
    }
}