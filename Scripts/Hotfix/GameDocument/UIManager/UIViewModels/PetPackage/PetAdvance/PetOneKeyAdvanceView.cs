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
    public class OnekeyData
    {
        public List<PetAdvanceResources> pets;
        public bool Selected;
    }
    [UIViewModel("PetOneKeyAdvanceView", EnumUIType.Window)]
    public partial class PetOneKeyAdvanceView : UIViewModelBase
    {

        Dictionary<int, List<OnekeyData>> petdatas = new Dictionary<int, List<OnekeyData>>();
        PetAdvanceManager manager;
        List<List<PetAdvanceResources>> pets = new List<List<PetAdvanceResources>>();
        public System.Action SendMessageAction;
        int selectRarity;
        List<int> rarityList = new List<int>();
        List<CommToggleData> commToggleDatas = new List<CommToggleData>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetAdvanceManager;
            Btn_Close.onClick.Add(Hide);
            Btn_Advance_ButtonEx.onClick.Add(OnAdvance);

            for (int i = PetAdvancedCenter.OneKeyStartRairty; i <= PetAdvancedCenter.OneKeyEndRairty; i++)
            {
                petdatas.Add(i, new List<OnekeyData>());
            }
            tip.text = string.Format(GameDocument.Instance.StrLib[4505],GameDocument.Instance.GameConfig.maxpetadvancenum);
        }

        private void OnAdvance()
        {
            pets.Clear();
            foreach (var it in petdatas[selectRarity])
            {
                if (it.Selected)
                    pets.Add(it.pets);
            }
            manager.OneKeyAdvance(pets);
            SendMessageAction?.Invoke();
            Hide();
        }

        protected override void OnClickMask()
        {

        }

        private void UpdateList()
        {
            list_LoopListView.UpdateList<OnekeyData, AdvanceOneKeyItem>(this, petdatas[selectRarity], (it) => it.Selected = Selected);
            list_LoopListView.MovePanelToItemIndex(0, 0);
        }

        public void SetInfo(Dictionary<int, List<List<PetAdvanceResources>>> dic)
        {
            foreach (var item in petdatas)
            {
                item.Value.Clear();
            }
            rarityList.Clear();
            commToggleDatas.Clear();
            foreach (var pets in dic)
            {
                foreach (var it in pets.Value)
                {
                    OnekeyData onkeyData = new OnekeyData() { pets = it, Selected = true };
                    petdatas[pets.Key].Add(onkeyData);
                }
                if (pets.Value.Count > 0)
                {
                    rarityList.Add(pets.Key);
                }
            }
            rarityList = rarityList.OrderByDescending(s => s).ToList();
            for (int i = 0; i < rarityList.Count; i++)
            {
                var rarity = rarityList[i];
                if (i == 0)
                {
                    selectRarity = rarity;
                }
                commToggleDatas.Add(new CommToggleData() { Name = GameDocument.Instance.StrLib[rarity.GetRarityInfo().Cfg.tag], parameter = rarity, ToggleGroup = toggles_ToggleGroup });
            }
            toggles_UIControlPool.UpdateList<CommToggleData, CommToggle>(commToggleDatas, (s) =>
            {
                if (s.parameter is int rarity)
                {
                    if (rarity == selectRarity)
                    {
                        s.ChoesIt();
                    }
                }
                s.ChoesAction = OnChose;
            });
            UpdateList();

            RefreshView();
        }

        private void OnChose(object arg1, bool arg2)
        {
            if (arg2&&arg1 is int rartiy) {

                selectRarity = rartiy;
                UpdateList();
                RefreshView();
            }
        }

        private void RefreshView()
        {
            pets.Clear();
            foreach (var it in petdatas[selectRarity])
            {
                if (it.Selected)
                    pets.Add(it.pets);
            }
            Btn_Advance_ButtonEx.interactable = pets.Count > 0;
        }

        private void Selected(bool obj)
        {
            RefreshView();
        }
    }
}