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
    [UIViewModel("CustomProbabilityView", EnumUIType.Window)]
    public partial class CustomProbabilityView : UIViewModelBase
    {
        private int currentType;
        List<SelectPetItem.ISelectPetItem> selectPetItems => seletPetItemDic[currentType];
        Dictionary<int, List<SelectPetItem.ISelectPetItem>> seletPetItemDic = new Dictionary<int, List<SelectPetItem.ISelectPetItem>>();
        ThatCardManager cardManager;
        const int maxItemCount = 25;
        /// <summary>
        /// 每行的个数
        /// </summary>
        const int countEachLine = 5;
        const int minRarity = 3;
        protected override void OnAwake()
        {
            cardManager = GameDocument.Instance.ThatCardManager;
            foreach (int it in Enum.GetValues(typeof(PetType)))
            {
                seletPetItemDic.Add(it, new List<SelectPetItem.ISelectPetItem>());
            }
            foreach (var it in GameDocument.Instance.PetMapManager.PetMaps[0])
            {
                PetInfo map = it.GetPetInfo();
                if (map.PetConfig.isoptional)
                {
                    PetSelectItemContext item = new PetSelectItemContext() { IsSelected = cardManager.IsPetSelected(map.Id), IsShowInTeam = false, PetConfig = map.PetConfig };
                    seletPetItemDic[item.PetConfig.pettype].Add(item);
                }
            }
            foreach (var it in seletPetItemDic)
            {
                int count = it.Value.Count;
                if (it.Value.Count < maxItemCount)
                {
                    for (int i = 0; i < maxItemCount - count; i++)
                    {
                        it.Value.Add(null);
                    }
                }
                else if (it.Value.Count % countEachLine != 0)
                {
                    for (int i = 0; i < countEachLine - (count % countEachLine); i++)
                    {
                        it.Value.Add(null);
                    }
                }
            }
            close.onClick.Add(OnClose);
            foreach (var it in CustomProSelectPets_CustomProSelectPets)
            {
                it.ClickAction = OnCustomProSelectPets;
            }
        }

        private void OnClose()
        {
            //有空位
            bool hasVoid = false;
            foreach (var it in cardManager.SelectedPetDic)
            {
                for (int i = 0; i < cardManager.drawCardConfig.selectedeachpettypelimit; i++)
                {
                    if (it.Value.PetIndex.FindIndexEx((item) => item.Index == i) == -1)
                    {//表示有空位
                        hasVoid = true;
                        break;
                    }
                }
            }
            if (hasVoid)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1455], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                 {
                     if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         Hide();
                     }
                 });
            }
            else
            {
                Hide();
            }
        }

        private void RefreshSeletPets()
        {
            foreach (var it in CustomProSelectPets_CustomProSelectPets)
            {
                it.SetCurrentPetType(currentType);
            }
            selectPetScrollView_LoopListView.UpdateList<SelectPetItem.ISelectPetItem, SelectPetItem>(this, selectPetItems, (it) => it.selectPetItemActipon = OnSelectPet);
        }

        private void OnCustomProSelectPets(int obj)
        {
            currentType = obj;
            RefreshSeletPets();

        }
        private void CardManager_SelectUpdate(int arg1, int arg2)
        {
            RefreshList();
        }

        void RefreshList()
        {
            foreach (var it in selectPetItems)
            {
                if (it == null)
                    continue;
                PetSelectItemContext s = (PetSelectItemContext)it;
                s.IsSelected = cardManager.IsPetSelected(it.PetConfig.petid);
            }
            selectPetScrollView_LoopListView.RefreshAllShownItem();
        }
        private void OnSelectPet(SelectPetItem obj)
        {
            int id = obj.petItem.PetConfig.petid;
            bool IsSelected = cardManager.IsPetSelected(id);
            if (IsSelected)
            {
                cardManager.ReqCancelSelectedPet(id);
            }
            else
            {
                PetBaseProperties config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(id);
                for (int i = 0; i < cardManager.drawCardConfig.selectedeachpettypelimit; i++)
                {
                    bool findIt = cardManager.SelectedPetDic[config.pettype].PetIndex.FirstOrDefault((it) => it.Index == i) != null;
                    if (!findIt)
                    {
                        cardManager.ReqSetSelectedPet(id, i);
                        break;
                    }
                }
            }
        }


        protected override void OnShow()
        {
            cardManager.SelectUpdate += CardManager_SelectUpdate;

            currentType = 0;
            RefreshSeletPets();
            selectPetScrollView_LoopListView.MovePanelToItemIndex(0, 0);
        }

        protected override void OnHide()
        {
            cardManager.SelectUpdate -= CardManager_SelectUpdate;
        }
    }
}