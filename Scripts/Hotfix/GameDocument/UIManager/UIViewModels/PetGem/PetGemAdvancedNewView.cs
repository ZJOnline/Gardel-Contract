using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PetGemAdvancedNewView", EnumUIType.Window)]
    public partial class PetGemAdvancedNewView : UIViewModelBase
    {
        public List<PetGemAdvancedData> allPetGemItems = new List<PetGemAdvancedData>();
        Dictionary<string, PetGemAdvancedData> cache = new Dictionary<string, PetGemAdvancedData>();
        public Dictionary<RarityStar, List<PetGemAdvancedData>> RarityStarDic = new Dictionary<RarityStar, List<PetGemAdvancedData>>();

        public event Action<PetGemAdvancedData, PetGemAdvancedData> OnSelectItemChanged;

        public int fiterType = 0;
        private Toggle lastClickToggle;
        private List<PetGemInfo> infolist = new List<PetGemInfo>();
        private bool needGemConsume;//是否需要消耗同级宝石
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(() => { Hide(); });
            foreach (var it in Toggle_Toggle) 
            {
                it.onValueChanged.Add((s) =>
                {
                    if (s)
                    {
                        PetToggle(it.gameObject.transform.GetSiblingIndex());
                    }
                });
            }

            Btn_Ok_ButtonEx.onClick.Add(() =>
            {
                if (SelectNode_PetGemAdvancedNewViewSelectNode != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null &&
                (needGemConsume && SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial != null || !needGemConsume))
                {
                    var needLv = SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.petGemConfig.advanceneedplayerlv;
                    if (GameDocument.Instance.PlayerManager.PlayerLv>= needLv)
                    {
                        List<string> materialIds = needGemConsume ? new List<string>() { SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial.petgeminfo.Id } : new List<string>();
                        GameDocument.Instance.PetGemManager.PetGemStarUp(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Id, materialIds);
                    }
                    else
                    {
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1379],needLv));
                    }
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate += PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
        }
        private void PetGemManager_OnPetGemStarUpDate()
        {
            Hide();
            return;
            PetGemInfo curInfo = null;
            if (SelectNode_PetGemAdvancedNewViewSelectNode != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo != null)
            {
                curInfo = SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo;
            }
            SetData(curInfo);
        }
        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {

        }

        void PetToggle(int index)
        {
            lastClickToggle = Toggle_Toggle[index];
            fiterType = index;
            List<PetGemAdvancedData> temp = null;
            if (fiterType != 0)
                temp = allPetGemItems.Where(s => s != null && s.petgeminfo.GemType == fiterType).ToList();
            else
            {
                temp = allPetGemItems;
            }
            addNullPetGemInfo(temp);
            PetGemLeaveScrollView_LoopListView.UpdateList<PetGemAdvancedData, PetGemAdvancedViewItem>(this, temp, (item) =>
            {
                item.clickAction = ClickItem;
            }, false);
        }

        private void addNullPetGemInfo(List<PetGemAdvancedData> petGemItems)
        {
            if (petGemItems != null)
            {
                if (petGemItems.Count < 30)
                {
                    for (int i = petGemItems.Count; i < 30; i++)
                        petGemItems.Add(null);
                }
                else
                {
                    if (petGemItems.Count % 30 != 0)
                    {
                        var count = petGemItems.Count;
                        for (int i = 0; i < (7 - count % 7); i++)
                            petGemItems.Add(null);
                    }
                }
            }
        }

        private PetGemAdvancedData CurSelectData;
        public void SetData(PetGemInfo petGem)
        {
            allPetGemItems.Clear();
            cache.Clear();
            RarityStarDic.Clear();
            infolist.Clear();

            infolist.AddRange(GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort);

            if (petGem != null && petGem.Star >= PetGemManager.MaxStar && petGem.Rarity >= PetGemManager.MaxRarity)
            {
                petGem = null;
            }

            foreach (var item in infolist)
            {
                if (item.gem.GemLockStatus == 1 && petGem != null && item.gem.Id != petGem.Id || item.Star >= PetGemManager.MaxStar && item.Rarity >= PetGemManager.MaxRarity ||
                    petGem != null && item.Star != petGem.Star || petGem != null && item.Rarity != petGem.Rarity)
                {
                    continue;
                }
                var data = new PetGemAdvancedData()
                {
                    petgeminfo = item,
                    select = false,
                    isLock = false,
                    ismaterial = false
                };
                if (item.Id != petGem.Id)
                {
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
                else
                {
                    CurSelectData = data;
                }

            }

            List<PetGemAdvancedData> temp = new List<PetGemAdvancedData>(allPetGemItems);
            if (fiterType != 0)
            {
                temp = allPetGemItems.Where(s => s != null && s.petgeminfo.GemType == fiterType).ToList(); ;
            }

            addNullPetGemInfo(temp);


            //进阶材料是否需要同级宝石，若不需要则隐藏左侧宝石选择列表
            this.needGemConsume = petGem.AdvancesConfig.advancegemconsume != null && petGem.AdvancesConfig.advancegemconsume.Count > 0;
            Left_LayoutElement.gameObject.SetActive(this.needGemConsume);


            if (CurSelectData != null )
            {
                SelectNode_PetGemAdvancedNewViewSelectNode.SetData(CurSelectData, this);
            }
            else
            {
                SelectNode_PetGemAdvancedNewViewSelectNode.SetData(null, this);
            }

            PetGemLeaveScrollView_LoopListView.UpdateList<PetGemAdvancedData, PetGemAdvancedViewItem>(this, temp, (item) =>
            {
                item.clickAction = ClickItem;
            }, false);

            //BG2.gameObject.SetActive(allPetGemItems.Count > 0);
            NoPanle_NoItemTip.gameObject.SetActive(false);

            //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null ||
            //    (SelectNode.SelectpetGem != null && SelectNode.needmaterial != null && SelectNode.SelectpetGem.petgeminfo.Star < PetGemManager.MaxStar ||
            //   SelectNode.SelectpetGem != null && SelectNode.needmaterial != null && SelectNode.SelectpetGem.petgeminfo.Rarity < PetGemManager.MaxRarity);
            CheckConfirmButtonState();
        }

        public void CancelSelect(string idx, bool ismaterial)
        {
            if (cache.ContainsKey(idx))
            {
                if (ismaterial)
                {
                    cache[idx].ismaterial = false;
                    SelectNode_PetGemAdvancedNewViewSelectNode.SetMaterial(null);
                }
                else
                {
                    cache[idx].select = false;
                    SelectNode_PetGemAdvancedNewViewSelectNode.SetData(null, this);
                }
            }
            OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
            CheckConfirmButtonState();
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

        private void ClickItem(PetGemAdvancedViewItem petGemItem)
        {
            if (petGemItem.CurData.ismaterial == true)
            {
                petGemItem.CurData.ismaterial = false;
                SelectNode_PetGemAdvancedNewViewSelectNode.SetMaterial(null);
                //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null;
                CheckConfirmButtonState();
                OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
            }
            else
            {
                if (SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem == null)
                {
                    SelectNode_PetGemAdvancedNewViewSelectNode.SetData(petGemItem.CurData, this);
                    petGemItem.IsSelect = true;
                    petGemItem.CurData.select = true;
                    //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null;
                    CheckConfirmButtonState();
                    OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
                }
                else
                {
                    if (SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Id == petGemItem.CurData.petgeminfo.Id)
                    {
                        petGemItem.CurData.select = false;
                        SelectNode_PetGemAdvancedNewViewSelectNode.SetData(null, this);
                        petGemItem.IsSelect = false;
                        //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null;
                        CheckConfirmButtonState();
                        OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(petGemItem.CurData.petgeminfo.GemPet))
                        {
                            SelectNode_PetGemAdvancedNewViewSelectNode.SetMaterial(petGemItem.CurData);
                            //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null;
                            CheckConfirmButtonState();
                            OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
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
                                            SelectNode_PetGemAdvancedNewViewSelectNode.SetMaterial(petGemItem.CurData);
                                            //Btn_Ok_ButtonEx.interactable = SelectNode.SelectpetGem != null && SelectNode.needmaterial != null;
                                            CheckConfirmButtonState();
                                            OnSelectItemChanged?.Invoke(SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem, SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial);
                                        });
                                    }
                                });
                            }
                        }
                    }
                }
            }
        }

        private void CheckConfirmButtonState()
        {
            if (this.needGemConsume)
            {
                Btn_Ok_ButtonEx.interactable = SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial != null ||
                    SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Star < PetGemManager.MaxStar ||
                   SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.needmaterial != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Rarity < PetGemManager.MaxRarity;
            }
            else
            {
                //若不需要消耗同级宝石，不用判断SelectNode.needmaterial
                Btn_Ok_ButtonEx.interactable = SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null ||
                    SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Star < PetGemManager.MaxStar ||
                   SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem != null && SelectNode_PetGemAdvancedNewViewSelectNode.SelectpetGem.petgeminfo.Rarity < PetGemManager.MaxRarity;

            }
            //Debug.LogWarning($"SelectpetGem {SelectNode.SelectpetGem}; needmaterial {SelectNode.needmaterial};Star {SelectNode.SelectpetGem.petgeminfo.Star < PetGemManager.MaxStar};Rarity {SelectNode.SelectpetGem.petgeminfo.Rarity < PetGemManager.MaxRarity}");
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate -= PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
        }
    }
}
