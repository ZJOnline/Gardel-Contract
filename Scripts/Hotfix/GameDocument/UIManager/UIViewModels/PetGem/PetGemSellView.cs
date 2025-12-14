using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("PetGemSellView", EnumUIType.Window)]
    public partial class PetGemSellView : UIViewModelBase
    {
        Dictionary<string, IPetGemSelectItemDataContext> dischargePetItems = new Dictionary<string, IPetGemSelectItemDataContext>();
        Dictionary<string, PetGemInfo> petGemLeaveDataSave = new Dictionary<string, PetGemInfo>();

        Dictionary<int, int> currentRes = new Dictionary<int, int>();

        const int OneKeyMax = 10;
        const int tipRarity = 4;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);

            SellBtn_ButtonEx.onClick.Add(() =>
            {
                bool tip = false;
                foreach (var item in petGemLeaveDataSave.Values)
                {
                    if (item.Rarity >= tipRarity)
                    {
                        tip = true;
                        break;
                    }
                }
                if (tip)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[5030000], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CLOSE, (flag) =>
                     {
                         if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                         {
                             GameDocument.Instance.PetGemManager.PetGemSell(petGemLeaveDataSave.Keys.ToList());
                         }
                     });
                }
                else
                {
                    GameDocument.Instance.PetGemManager.PetGemSell(petGemLeaveDataSave.Keys.ToList());
                }

            });
            allPutIn_ButtonEx.onClick.Add(() =>
            {
                Onekey();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemRemove += PetGemManager_OnPetGemRemove;
            InitItem();
        }
        private void PetGemManager_OnPetGemRemove(List<PetGemInfo> obj)
        {
            dischargePetItems.Clear();
            petGemLeaveDataSave.Clear();
            InitItem();
        }
        private void Onekey()
        {
            var all = dischargePetItems.Values.ToList();
            int count = 0;
            var oneIndex = 0;
            for (int i = all.Count-1; i >= 0; i--)
            {
                if (all[i].select)//选中了的就不加了
                    continue;
                if (!all[i].petgeminfo.CanOneKeyPetGemLeaveLeave())
                    continue;
                if (count < OneKeyMax)
                {
                    if (!petGemLeaveDataSave.ContainsKey(all[i].petgeminfo.Id))
                    {
                        if (count == OneKeyMax - 1)
                        {
                            oneIndex = i;
                        }
                        all[i].select = true;
                        petGemLeaveDataSave.Add(all[i].petgeminfo.Id, all[i].petgeminfo);
                        count++;
                    }
                }
            }
            PetGemScrollView_LoopListView.MovePanelToItemIndex(oneIndex, 0);
            SetCurrentRes();
        }
        private void InitItem()
        {
            var infolist = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort;
            foreach (var item in infolist)
            {
                dischargePetItems.Add(item.gem.Id, new PetGemSelectData()
                {
                    petgeminfo = item,
                    select = false
                });
            }
            List<IPetGemSelectItemDataContext> list = new List<IPetGemSelectItemDataContext>();
            if (dischargePetItems.Count > 0)
            {
                Left.gameObject.SetActive(true);
                LeaveNoPanle_NoItemTip.gameObject.SetActive(false);
                list = addNullPetGemInfo(dischargePetItems.Values.ToList());
            }
            else
            {
                Left.gameObject.SetActive(false);
                LeaveNoPanle_NoItemTip.gameObject.SetActive(true);
            }

            PetGemScrollView_LoopListView.UpdateList<IPetGemSelectItemDataContext, PetGemSaleItem>(this, list, (item) =>
            {
                item.action = clickItem;
            });
            SetCurrentRes();
        }

        private List<IPetGemSelectItemDataContext> addNullPetGemInfo(List<IPetGemSelectItemDataContext> petGemSelectItemDatas)
        {
            if (petGemSelectItemDatas.Count < 30)
            {
                for (int i = dischargePetItems.Count; i < 30; i++)
                    petGemSelectItemDatas.Add(null);
            }
            else
            {
                if (dischargePetItems.Count % 30 != 0)
                {
                    var count = dischargePetItems.Count;
                    for (int i = 0; i < (6 - count % 6); i++)
                        petGemSelectItemDatas.Add(null);
                }
            }
            return petGemSelectItemDatas;
        }
        private void clickItem(PetGemSaleItem petGemSaleItem)
        {
            if (petGemSaleItem.gemInfo == null) { return; }
            if (petGemSaleItem.IsSelect)
            {
                if (petGemLeaveDataSave.ContainsKey(petGemSaleItem.gemInfo.gem.Id))
                {
                    BackPet(petGemSaleItem.gemInfo.gem.Id);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(petGemSaleItem.gemInfo.gem.GemPet)) //宝石被装备
                {
                    var oldPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petGemSaleItem.gemInfo.gem.GemPet);
                    if (oldPetInfo != null)
                    {
                        var tips = string.Format(GameDocument.Instance.StrLib[691], oldPetInfo.Name.SetNameByQuality(oldPetInfo.Rarity));
                        //todo zss
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], tips, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.PetGemManager.PetGemUnEquip(petGemSaleItem.gemInfo.gem.Id, () =>
                                {
                                    SelectPet(petGemSaleItem);
                                    SetCurrentRes();
                                });

                            }
                        });
                    }
                    else
                    {
                        GameDocument.Instance.PetGemManager.PetGemUnEquip(petGemSaleItem.gemInfo.gem.Id, () =>
                        {
                            SelectPet(petGemSaleItem);
                            SetCurrentRes();
                        });
                    }
                }
                else
                {
                    SelectPet(petGemSaleItem);
                    SetCurrentRes();
                }

            }

        }

        private void BackPet(string id)
        {
            if (dischargePetItems.ContainsKey(id))
            {
                dischargePetItems[id].select = false;
                PetGemScrollView_LoopListView.RefreshAllShownItem();
                petGemLeaveDataSave.Remove(id);
                SetCurrentRes();
            }

        }

        private void SelectPet(PetGemSaleItem item)
        {
            petGemLeaveDataSave.Add(item.gemInfo.gem.Id, item.gemInfo);
            item.IsSelect = true;
            if (dischargePetItems.ContainsKey(item.gemInfo.gem.Id))
            {
                dischargePetItems[item.gemInfo.gem.Id].select = true;

            }
        }

        public void SetCurrentRes()
        {
            currentRes.Clear();
            List<RewardView> res = new List<RewardView>();
            foreach (PetGemInfo info in petGemLeaveDataSave.Values)
            {
                foreach (var it in info.AdvancesConfig.gemsellreward)
                {
                    if (it[0] == (int)RewardTypeEnum.RteGold || it[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                    {
                        if (!currentRes.ContainsKey(it[0]))
                        {
                            currentRes[it[0]] = 0;
                        }
                        currentRes[it[0]] += it[2];
                    }
                    else if (it.Count > 1)
                    {
                        if (it[0] == (int)RewardTypeEnum.RteItem)//物品
                        {
                            if (!currentRes.ContainsKey(it[0]))
                            {
                                currentRes[it[1]] = 0;
                            }
                            currentRes[it[1]] += it[2];
                        }
                        if (it[0] == (int)RewardTypeEnum.RteGem) //宝石不叠加
                        {
                            res.Add(new RewardView(it));
                        }
                    }
                }
                foreach (var it in info.Gemsale)
                {
                    if (it[0] == (int)RewardTypeEnum.RteGold || it[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                    {
                        if (!currentRes.ContainsKey(it[0]))
                        {
                            currentRes[it[0]] = 0;
                        }
                        currentRes[it[0]] += it[2];
                    }
                    else if (it.Count > 1)
                    {
                        if (it[0] == (int)RewardTypeEnum.RteItem)//物品
                        {
                            if (!currentRes.ContainsKey(it[1]))
                            {
                                currentRes[it[1]] = 0;
                            }
                            currentRes[it[1]] += it[2];
                        }

                        if (it[0] == (int)RewardTypeEnum.RteGem) //宝石不叠加
                        {
                            res.Add(new RewardView(it));
                        }
                    }
                }
            }
            foreach (var item in currentRes.Keys)
            {
                if (item == (int)RewardTypeEnum.RteGold)
                {
                    res.Insert(0, new RewardView(RewardTypeEnum.RteGold, 0, currentRes[item]));
                }
                else if (item == (int)RewardTypeEnum.RteDiamond)
                {
                    res.Insert(1, new RewardView(RewardTypeEnum.RteDiamond, 0, currentRes[item]));
                }
                else
                {
                    res.Add(new RewardView(RewardTypeEnum.RteItem, item, currentRes[item]));
                }
            }
            res = res.OrderByDescending(s => s.Quality).ToList();

            ResScrollView_LoopListView.UpdateList<RewardView, CommItem>(this, res);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemRemove -= PetGemManager_OnPetGemRemove;
            dischargePetItems.Clear();
            petGemLeaveDataSave.Clear();
            currentRes.Clear();
        }
    }
}
