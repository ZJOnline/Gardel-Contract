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
    [UIViewModel("PetGemAdvancedView", EnumUIType.Window)]
    public partial class PetGemAdvancedView : UIViewModelBase
    {
        public List<PetGemAdvancedData> allPetGemItems = new List<PetGemAdvancedData>();
        Dictionary<string, PetGemAdvancedData> cache = new Dictionary<string, PetGemAdvancedData>();
        public Dictionary<RarityStar, List<PetGemAdvancedData>> RarityStarDic = new Dictionary<RarityStar, List<PetGemAdvancedData>>();

        public event Action<PetGemAdvancedData, PetGemAdvancedData> OnSelectItemChanged;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_Ok_ButtonEx.onClick.Add(() =>
            {
                if (SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null)
                {
                    var consume = SelectPetGemNode.SelectpetGem.petgeminfo.AdvancesConfig.advancesourceconsume;
                    if (consume.Count > 0)
                    {
                        if (ResUtil.TryUseResNotShowTips(consume))
                        {
                            if (SelectPetGemNode.needmaterial != null)
                            {
                                GameDocument.Instance.UIManager.ShowUI<PetGemAttributesView>().SetData(SelectPetGemNode.SelectpetGem.petgeminfo,
                                    () =>
                                    {
                                        GameDocument.Instance.PetGemManager.PetGemStarUp(SelectPetGemNode.SelectpetGem.petgeminfo.Id,
                                         new List<string>() { SelectPetGemNode.needmaterial.petgeminfo.Id });
                                    }); ;

                            }
                        }
                    }
                }
            });
            Btn_OneKey_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemOneKeyAdvancedView>();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate += PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {

        }

        private void PetGemManager_OnPetGemStarUpDate()
        {
            SetData(null);
        }

        private void addNullPetGemInfo()
        {
            if (allPetGemItems.Count < 14)
            {
                for (int i = allPetGemItems.Count; i < 14; i++)
                    allPetGemItems.Add(null);
            }
            else
            {
                if (allPetGemItems.Count % 14 != 0)
                {
                    var count = allPetGemItems.Count;
                    for (int i = 0; i < (7 - count % 7); i++)
                        allPetGemItems.Add(null);
                }
            }
        }
        public void SetData(PetGemInfo petGem)
        {
            allPetGemItems.Clear();
            cache.Clear();
            RarityStarDic.Clear();
            var infolist = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort;
            foreach (var item in infolist)
            {
                //if (item.Star >= PetGemManager.MaxStar && item.Rarity >= PetGemManager.MaxRarity)
                //{
                //    continue;
                //}
                var data = new PetGemAdvancedData()
                {
                    petgeminfo = item,
                    select = false,
                    isLock = false,
                    ismaterial = false
                };
                if (!cache.ContainsKey(item.gem.Id))
                {
                    cache[item.gem.Id] = data;
                }
                allPetGemItems.Add(data);

                var key3 = new RarityStar() { rarity = item.Rarity, star = item.Star };
                if (!RarityStarDic.ContainsKey(key3))
                {
                    RarityStarDic[key3] = new List<PetGemAdvancedData>();
                }
                RarityStarDic[key3].Add(data);
            }

            addNullPetGemInfo();

            if (petGem != null && cache.ContainsKey(petGem.gem.Id))
            {
                SelectPetGemNode.SetData(cache[petGem.gem.Id], this);
                cache[petGem.gem.Id].select = true;
            }
            else
            {
                SelectPetGemNode.SetData(null, this);
            }

            PetGemScrollView_LoopListView.UpdateList<PetGemAdvancedData, PetGemAdvancedViewItem>(this, allPetGemItems, (item) =>
            {
                item.clickAction = ClickItem;
            },false);


            Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null||
                (SelectPetGemNode.SelectpetGem != null&& SelectPetGemNode.SelectpetGem.petgeminfo.Star<PetGemManager.MaxStar||
               SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.SelectpetGem.petgeminfo.Rarity < PetGemManager.MaxRarity);
        }

        public List<PetGemAdvancedData> GetRarityStar(int Rarity, int Star)
        {
            var key = new RarityStar() { rarity = Rarity, star = Star };
            if (RarityStarDic.ContainsKey(key))
            {
                return RarityStarDic[key];

            }
            return new List<PetGemAdvancedData>();
        }

        public void CancelSelect(string idx,bool ismaterial)
        {
            if (cache.ContainsKey(idx))
            {
                if (ismaterial)
                {
                    cache[idx].ismaterial = false;
                    SelectPetGemNode.SetMaterial(null);
                }
                else
                {
                    cache[idx].select = false;
                    SelectPetGemNode.SetData(null, this);
                }
            }
            OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
        }

        private void ClickItem(PetGemAdvancedViewItem petGemItem)
        {
            if (petGemItem.CurData.ismaterial == true)
            {
                petGemItem.CurData.ismaterial = false;
                SelectPetGemNode.SetMaterial(null);
                Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null;
                OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
            }
            else
            {
                if (SelectPetGemNode.SelectpetGem == null)
                {
                    SelectPetGemNode.SetData(petGemItem.CurData, this);
                    petGemItem.IsSelect = true;
                    petGemItem.CurData.select = true;
                    Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null;
                    OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
                }
                else
                {
                    if (SelectPetGemNode.SelectpetGem.petgeminfo.Id == petGemItem.CurData.petgeminfo.Id)
                    {
                        petGemItem.CurData.select = false;
                        SelectPetGemNode.SetData(null, this);
                        petGemItem.IsSelect = false;
                        Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null;
                        OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(petGemItem.CurData.petgeminfo.GemPet))
                        {
                            SelectPetGemNode.SetMaterial(petGemItem.CurData);
                            Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null;
                            OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
                        }
                        else
                        {
                            var oldPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petGemItem.CurData.petgeminfo.GemPet);
                            if (oldPetInfo != null)
                            {
                                var tips = string.Format(GameDocument.Instance.StrLib[691], oldPetInfo.Name.SetNameByQuality(oldPetInfo.Rarity));
                                MessageBox.Invoke(GameDocument.Instance.StrLib[333], tips, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                                {
                                    if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                    {
                                        GameDocument.Instance.PetGemManager.PetGemUnEquip(petGemItem.CurData.petgeminfo.Id, () =>
                                        {
                                            SelectPetGemNode.SetMaterial(petGemItem.CurData);
                                            Btn_Ok_ButtonEx.interactable = SelectPetGemNode.SelectpetGem != null && SelectPetGemNode.needmaterial != null;
                                            OnSelectItemChanged?.Invoke(SelectPetGemNode.SelectpetGem, SelectPetGemNode.needmaterial);
                                        });
                                    }
                                });
                            }
                        }
                    }
                }
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate -= PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
        }

    }
}
