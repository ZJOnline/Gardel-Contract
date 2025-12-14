using System;
using System.Collections;
using System.Collections.Generic;
using ETModel.Proto;
using UnityEngine.UI;
using UnityEngine;
using ETModel;
using UnityEngine.EventSystems;
using Excel;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_ItemSlotItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("itemIcon")]
        public Image ItemIcon;
        [UIFieldInit("itemVisual")]
        public GameObject ItemVisual;
        [UIFieldInit("item")]
        public Image ItemClickRegion;
        [UIFieldInit("itemName")]
        public Text ItemName;

        public event Action<int> OnItemClicked;

        private int itemIndex;
        private MistRuleUI_ItemPop popUI;
        private int itemId;
        float popTimer;

        protected override void OnAwake()
        {
            ItemClickRegion.AddListener(EventTriggerType.PointerDown, OnPressDown);
            ItemClickRegion.AddListener(EventTriggerType.PointerUp, OnPressUp);
        }

        protected override void OnDispose()
        {
            ItemClickRegion.RemoveAllListener();
        }

        public void OnUpdate()
        {
            if (popTimer > 0)
            {
                popTimer -= Time.deltaTime;
                if (popTimer <= 0)
                {
                    popUI.SetItemData(itemId, gameObject.transform.position);
                }
            }
        }

        private void OnPressUp(BaseEventData eventData)
        {
            popUI.gameObject.SetActive(false);
            if (itemId == 0) return;

            if (popTimer > 0)
            {
                popTimer = -1;
                OnItemClicked?.Invoke(itemIndex);
            }
        }

        private void OnPressDown(BaseEventData eventData)
        {
            popTimer = 1;
        }

        public void SetItem(int itemIndex, int mistItemTypeEnum, MistRuleUI_ItemPop popUI)
        {
            this.itemIndex = itemIndex;
            this.popUI = popUI;
            this.itemId = mistItemTypeEnum;
            if (mistItemTypeEnum == 0)
                ItemVisual.gameObject.SetActive(false);
            else
            {
                var itemConfig =
                    GameDocument.Instance.ExcelLoader.GetExcelData<MistItem>()["itemid"][(int)mistItemTypeEnum];

                ItemVisual.gameObject.SetActive(true);

                if (itemConfig != null)
                {
                    ItemIcon.SetSprite(itemConfig.iconres);
                    ItemName.text = GameDocument.Instance.StrLib[itemConfig.itemname];
                    ItemName.color = CommonTools.GetQualityColor(itemConfig.quality);

                    if (MistBattleEnvironment.Instance != null && MistBattleEnvironment.Instance.LocalPlayer != null)
                    {
                        if (!MistBattleEnvironment.Instance.LocalPlayer.EnableUseItem)
                            ItemIcon.SetUIGray();
                        else
                            ItemIcon.Recovery();
                    }
                }
            }
        }


    }
}
