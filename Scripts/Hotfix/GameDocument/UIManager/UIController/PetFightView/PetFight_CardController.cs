using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using System.Linq;

namespace ETHotfix
{
    public interface IPetFight_CardController
    {
        void InitCardPool(List<PetFight_CardItem.ICardItemData> cardItemDataList);
        void AddCard(params PetFight_CardItem.ICardItemData[] addDatas);
        void ChangeCardState(string petIndex, CardStateEnum state);
        Transform GetCardUITransByIndex(int index);
    }
    public class PetFight_CardController : UIControllerBase, IUIUpdator, IPetFight_CardController
    {
        [UIFieldInit("CardContent")]
        RectTransform UI_CardList;
        [UIFieldInit("CardScoll")]
        ScrollRect CardScoll;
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

        Dictionary<string, PetFight_CardItem> CardItems = new Dictionary<string, PetFight_CardItem>();
        GameObjectPool cardItemPool;

        protected override void OnAwake()
        {
            cardItemPool = GameObjectPool.CreateSetActivePool("ItemPool", gameObject.transform);
        }

        public void InitCardPool(List<PetFight_CardItem.ICardItemData> cardItemDataList)
        {
            foreach (var item in CardItems.Values)
            {
                cardItemPool.Release(item.gameObject);
            }
            CardItems.Clear();

            for (int i = 0; i < cardItemDataList.Count; i++)
            {
                var cardItemData = cardItemDataList[i];
                var go = cardItemPool.Get(CardItemTemplate, UI_CardList);
                var itemUI = AddMissingController<PetFight_CardItem>(go);
                itemUI.SetData(cardItemData, CardScoll);
                CardItems.Add(cardItemData.Id, itemUI);
            }

            UpdateCardCountAndSortItem();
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
                var itemUI = AddMissingController<PetFight_CardItem>(go);
                itemUI.SetData(item, CardScoll);

                CardItems[item.Id] = itemUI;
            }

            UpdateCardCountAndSortItem();
        }

        public void ChangeCardState(string petIndex, CardStateEnum state)
        {
            if (CardItems.TryGetValue(petIndex, out PetFight_CardItem value))
            {
                value.ChangeState(state);
            }

            UpdateCardCountAndSortItem();
        }

        private List<PetFight_CardItem> sortOrderList = new List<PetFight_CardItem>();
        public void UpdateCardCountAndSortItem()
        {
            sortOrderList.Clear();
            sortOrderList.AddRange(CardItems.Values.OrderBy(c => c.DataContext.State));

            for (int i = 0; i < sortOrderList.Count; i++)
            {
                sortOrderList[i].gameObject.transform.SetSiblingIndex(i);
            }

            int remainCount = GameDocument.Instance.FightManager.SelfCanDropPetNum;
            UI_CardRemain.text = string.Format(GameDocument.Instance.StrLib[4180], remainCount);
        }

        public void OnUpdate()
        {
            updateLeftAndRightOffsetIcon();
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


    }
}
