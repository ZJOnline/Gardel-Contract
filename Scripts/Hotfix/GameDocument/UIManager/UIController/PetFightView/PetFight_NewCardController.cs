using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using System.Linq;
using System;

namespace ETHotfix
{
    public class PetFight_NewCardController : UIControllerBase, IUIUpdator, IPetFight_CardController
    {
        [UIFieldInit("CardContent")]
        RectTransform UI_CardList;
        [UIFieldInit("CardScoll")]
        LockCenterScrollRect CardScoll;
        [UIFieldInit("CardScoll")]
        RectTransform CardScoll_Rect;
        [UIFieldInit("Btn_Left")]
        GameObject UI_BtnLeft;
        [UIFieldInit("Btn_Right")]
        GameObject UI_BtnRight;
        [UIFieldInit("CardCountRemain")]
        Text UI_CardRemain;
        [UIFieldInit("CardItemTemplate")]
        GameObject CardItemTemplate;
        [UIFieldInit("ClickRegion")]
        RectTransform ClickRegion;
        [UIFieldInit("progressBar")]
        CImage progressBar;


        Dictionary<string, PetFight_NewCardItem> CardItems = new Dictionary<string, PetFight_NewCardItem>();
        GameObjectPool cardItemPool;
        Vector3 moushDownPos;

        Bounds clickBounds;
        protected override void OnAwake()
        {
            cardItemPool = GameObjectPool.CreateSetActivePool("ItemPool", gameObject.transform);
            EventManager.Regist(EventId.DropSelfPetCDBegin, OnEnterGlobalCooldown);
            EventManager.Regist(EventId.DropSelfPetCDEnd, OnEndGlobalCooldown);
        }
        protected override void OnShow()
        {
            var screenPos = GameDocument.Instance.UIManager.WorldPosToScreen(ClickRegion.position);
            clickBounds = new Bounds(screenPos, ClickRegion.sizeDelta);
        }
        protected override void OnDispose()
        {
            EventManager.UnRegist(EventId.DropSelfPetCDBegin, OnEnterGlobalCooldown);
            EventManager.UnRegist(EventId.DropSelfPetCDEnd, OnEndGlobalCooldown);
        }
        private void OnClickRegion()
        {
            if (sortOrderList.Count > CardScoll.CurrentIndex)
            {
                GameDocument.Instance.FightManager.Dispatch(EventId.FightClickCard, sortOrderList[CardScoll.CurrentIndex].DataContext.Id);               
            }
        }

        public async void InitCardPool(List<PetFight_CardItem.ICardItemData> cardItemDataList)
        {
            foreach (var item in CardItems.Values)
            {
                cardItemPool.Release(item.gameObject);
            }
            CardItems.Clear();
            sortOrderList.Clear();
            CardScoll.IsLockCenter = false;
            CardScoll.content.transform.localPosition = new Vector3(-352, -31, 0);
            for (int i = cardItemDataList.Count - 1; i >= 0; i--)
            {
                var cardItemData = cardItemDataList[i];
                if (cardItemData.State == CardStateEnum.StandBy)
                {
                    var go = cardItemPool.Get(CardItemTemplate, UI_CardList);
                    var itemUI = AddMissingController<PetFight_NewCardItem>(go);
                    itemUI.SetData(cardItemData);
                    CardItems.Add(cardItemData.Id, itemUI);
                    sortOrderList.Add(itemUI);
                }
            }
            UpdateCardCountAndSortItem();
            await 2f;
            CardScoll.IsLockCenter = true;
            CardScoll.SetChildDirty();

        }

        public Transform GetCardUITransByIndex(int index)
        {
            int i = 0;
            foreach (var card in sortOrderList)
            {
                if (i == index)
                    return card.gameObject.transform;
                i++;
            }
            return null;
        }

        public void AddCard(params PetFight_CardItem.ICardItemData[] addDatas)
        {
            foreach (var item in addDatas)
            {
                if (!CardItems.ContainsKey(item.Id))
                    CardItems.Add(item.Id, null);

                var go = cardItemPool.Get(CardItemTemplate, UI_CardList);
                var itemUI = AddMissingController<PetFight_NewCardItem>(go);
                itemUI.SetData(item);

                CardItems[item.Id] = itemUI;
            }

            UpdateCardCountAndSortItem();
        }

        public void ChangeCardState(string petIndex, CardStateEnum state)
        {
            if (CardItems.TryGetValue(petIndex, out PetFight_NewCardItem value))
            {
                if (state != CardStateEnum.StandBy)//以上阵移除
                {
                    value.gameObject.transform.SetParent(null);
                    cardItemPool.Release(value.gameObject);
                    sortOrderList.Remove(value);
                    CardScoll.SetChildDirty();
                }
                //value.ChangeState(state);
            }

            UpdateCardCountAndSortItem();
        }

        private List<PetFight_NewCardItem> sortOrderList = new List<PetFight_NewCardItem>();
        public void UpdateCardCountAndSortItem()
        {
            //sortOrderList.Clear();
            //sortOrderList.AddRange(CardItems.Values.OrderBy(c => c.DataContext.State));

            //for (int i = 0; i < sortOrderList.Count; i++)
            //{
            //    sortOrderList[i].gameObject.transform.SetSiblingIndex(i);
            //}

            int remainCount = GameDocument.Instance.FightManager.SelfCanDropPetNum;
            UI_CardRemain.text = string.Format(GameDocument.Instance.StrLib[4180], remainCount);
        }

        public void OnUpdate()
        {
            updateLeftAndRightOffsetIcon();

            _updateCooldownMask();

            //点击了非ui的地方
            if (Input.GetMouseButtonUp(0) && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                if (moushDownPos == Input.mousePosition)
                {
                    if (clickBounds.Contains(Input.mousePosition))
                    {
                        OnClickRegion();
                    }
                }
            }
            if (Input.GetMouseButtonDown(0))
            {
                moushDownPos = Input.mousePosition;
            }
        }

        void updateLeftAndRightOffsetIcon()
        {
            if (UI_CardList.rect.width < CardScoll_Rect.rect.width)
            {
                UI_BtnLeft.gameObject.SetActiveEx(false);
                UI_BtnRight.gameObject.SetActiveEx(false);
            }
            else
            {
                UI_BtnLeft.gameObject.SetActiveEx(CardScoll.horizontalNormalizedPosition > 0);
                UI_BtnRight.gameObject.SetActiveEx(CardScoll.horizontalNormalizedPosition < 1);
            }
        }

        private bool m_isInCooldown;
        private float coolDownTime;
        void OnEnterGlobalCooldown()
        {
            m_isInCooldown = true;
            coolDownTime = GameDocument.Instance.FightManager.DropPetCD;
        }

        void OnEndGlobalCooldown()
        {
            m_isInCooldown = false;
        }


        private void _updateCooldownMask()
        {
            progressBar.gameObject.SetActive(UI_CardList.childCount > 0);
            if (m_isInCooldown)
            {
                coolDownTime -= Time.deltaTime;
                progressBar.fillAmount = 1 - coolDownTime / GameDocument.Instance.FightManager.DropPetCD;
            }
            else
            {
                progressBar.fillAmount = 1;
            }
        }
    }
}
