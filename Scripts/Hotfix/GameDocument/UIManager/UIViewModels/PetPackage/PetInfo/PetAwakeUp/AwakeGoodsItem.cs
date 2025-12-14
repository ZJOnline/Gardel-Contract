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
    public partial class AwakeGoodsItem : UIControllerBase, IUIPool<AwakeGoodsData>
    {
        [UIFieldInit("Selected")]
        public UnityEngine.UI.Image Selected;
        [UIFieldInit("clickContent")]
        public SimpleRaycast clickContent_SimpleRaycast;
        [UIFieldInit("clickContent")]
        public FloatTipInvoker clickContent_FloatTipInvoker;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        AwakeGoodsData goodsData;
        public System.Action<AwakeGoodsData> ClickAction;
        protected override void OnAwake()
        {
            clickContent_FloatTipInvoker.OnClick += ClickContent_FloatTipInvoker_OnClick;
        }

        private void ClickContent_FloatTipInvoker_OnClick()
        {
            ClickAction?.Invoke(goodsData);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(AwakeGoodsData data)
        {
            goodsData = data;
            RefreshView();
        }
        public void RefreshView()
        {
            QualityItem.SetInfo(goodsData.item.icon, goodsData.item.quality, goodsData.item.isusecorner);
            Num_LocalizationText.text = goodsData.count.ToKMString();
            clickContent_FloatTipInvoker.ContentStrID = goodsData.item.tips;
            clickContent_FloatTipInvoker.TitleStrID = goodsData.item.name;
            Selected.gameObject.SetActive(goodsData.item.id == goodsData.selectedId);
        }
        public void SetSelected(int id)
        {
            goodsData.selectedId = id;
            Selected.gameObject.SetActive(goodsData.item.id == goodsData.selectedId);
        }
    }
    public class AwakeGoodsData
    {
        public ItemPetAwakeExpConfig config;
        public long count;
        public Item item;
        public int selectedId;
    }
}