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
    public partial class ChooesTreasureItem : UIControllerBase, IUIPool<RewardView>
    {
        [UIFieldInit("CommItemWithName")]
        public ETHotfix.CommItemWithName CommItemWithName;
        [UIFieldInit("selected")]
        public UnityEngine.UI.Image selected;
        [UIFieldInit("ChooesTreasureItem")]
        public ButtonEx ChooesTreasureItem_ButtonEx;
        [UIFieldInit("ChooesTreasureItem")]
        public SimpleRaycast ChooesTreasureItem_SimpleRaycast;

        public System.Action<ChooesTreasureItem> selectedAction;
        protected override void OnAwake()
        {
            ChooesTreasureItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            selectedAction?.Invoke(this);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public RewardView rewardView;
        public void PoolSetData(RewardView data)
        {
            rewardView = data;
            CommItemWithName.SetData(data);
            selected.gameObject.SetActive(false);
        }
        public void SetSeleted(bool isSelected)
        {
            selected.gameObject.SetActive(isSelected);
        }
    }
}