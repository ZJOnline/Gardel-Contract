using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.PetUtils;
using Google.Protobuf.Collections;
using System.Collections;

namespace ETHotfix
{
    [UIViewModel("PetGemSaleView", EnumUIType.Window)]
    public partial class PetGemSaleView : UIViewModelBase
    {
        public const int maxLeaveNumber = 8;
        List<IPetGemSelectItemDataContext> dischargePetItems = new List<IPetGemSelectItemDataContext>();

        PetGemInfo[] petGemLeaveDataSave = new PetGemInfo[maxLeaveNumber];
        Dictionary<int, int> currentRes = new Dictionary<int, int>();

        Dictionary<int, int> ConsumeRes = new Dictionary<int, int>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            allPutIn_ButtonEx.onClick.Add(() => { OneKeyLeave(); });
            SaleBtn_ButtonEx.onClick.Add(() =>
            {
                RepeatedField<string> gemId = new RepeatedField<string>();
                if (GetSavePetCount() <= 0) { return; }
                for (int i = 0; i < petGemLeaveDataSave.Length; i++)
                {
                    if (petGemLeaveDataSave[i] != null)
                        gemId.Add(petGemLeaveDataSave[i].gem.Id);
                }
                if (gemId.Count > 0)
                {
                    GameDocument.Instance.PetGemManager.PetGemSale(gemId);
                }
                SaleBtn_ButtonEx.interactable = false;

            });
        }
        void CleanPetData()
        {
            for (int i = 0; i < petGemLeaveDataSave.Length; i++)
            {
                petGemLeaveDataSave[i] = null;
            }
            currentRes.Clear();
            ConsumeRes.Clear();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemSaleUpDate += PetGemManager_OnPetGemSaleUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemAdd += PetGemManager_OnPetGemAdd;
            GameDocument.Instance.PetGemManager.OnPetGemRemove += PetGemManager_OnPetGemRemove;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
            SaleBtn_ButtonEx.interactable = true;
            PetGemManager_OnPetGemUpDate();
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string GemId)
        {
            var findId = dischargePetItems.FirstOrDefault(s => s != null && s.petgeminfo != null && s.petgeminfo.Id == GemId);
            if (findId != null)
            {
                var info = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort.FirstOrDefault(s => s.Id == GemId);
                if (info!=null)
                {
                    findId.DoUpdate(info);
                }
            }
        }

        private void PetGemManager_OnPetGemRemove(List<PetGemInfo> obj)
        {
            // PetGemManager_OnPetGemUpDate();
        }

        private void PetGemManager_OnPetGemAdd(List<PetGemInfo> obj)
        {
            PetGemManager_OnPetGemSaleUpDate();
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            var infolist = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort;
            dischargePetItems.Clear();
            CleanPetData();
            InitPetGemLeave();
            foreach (var item in infolist)
            {
                //1品质 1星不显示出来
                if (item.Level == PetGemManager.InitLevel)
                {
                    continue;
                }
                dischargePetItems.Add(new PetGemSelectData()
                {
                    petgeminfo = item,
                    select = false
                });
            }
            if (dischargePetItems.Count > 0)
            {
                Left.gameObject.SetActive(true);
                LeaveNoPanle_NoItemTip.gameObject.SetActive(false);
                addNullPetGemInfo();
            }
            else
            {
                Left.gameObject.SetActive(false);
                LeaveNoPanle_NoItemTip.gameObject.SetActive(true);
            }
            PetGemLeaveScrollView_LoopListView.UpdateList<IPetGemSelectItemDataContext, PetGemSaleItem>(this, dischargePetItems, (item) =>
            {
                item.action = clickItem;
            });
            SetCurrentRes();
        }

        private void PetGemManager_OnPetGemSaleUpDate()
        {
            StartCoroutine(PetLeaveViewUpdate());
        }
        public float effectShowTime = 1f;
        private IEnumerator PetLeaveViewUpdate()
        {
            foreach (var it in RecyclePetGemItem_PetGemLeaveHurdleItem)
            {
                if (it.petgeminfo != null)
                {
                    StartCoroutine(it.PlayEffect(effectShowTime));
                }
            }
            yield return new WaitForSeconds(0.1f);
            CleanPetData();

            SetCurrentRes();

            PetGemManager_OnPetGemUpDate();

            for (int i = 0; i < RecyclePetGemItem_PetGemLeaveHurdleItem.Count; i++)
            {
                RecyclePetGemItem_PetGemLeaveHurdleItem[i].SetInfo(null);
            }
            SaleBtn_ButtonEx.interactable = true;

        }
        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemSaleUpDate -= PetGemManager_OnPetGemSaleUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemAdd -= PetGemManager_OnPetGemAdd;
            GameDocument.Instance.PetGemManager.OnPetGemRemove -= PetGemManager_OnPetGemRemove;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
            for (int i = 0; i < RecyclePetGemItem_PetGemLeaveHurdleItem.Count; i++)
            {
                RecyclePetGemItem_PetGemLeaveHurdleItem[i].LeaveHurdleItemAction -= BackPet;
            }
            StopAllCoroutines();
        }
        List<PetGemInfo> tempPetGemInfos = new List<PetGemInfo>();
        public void SetCurrentRes()
        {
            tempPetGemInfos.Clear();
            foreach (PetGemInfo data in petGemLeaveDataSave)
            {
                if (data != null)
                    tempPetGemInfos.Add(data);
            }
            currentRes.Clear();
            ConsumeRes.Clear();
            List<RewardView> res = new List<RewardView>();
            foreach (PetGemInfo info in tempPetGemInfos)
            {
                foreach (var it in info.AdvancesConfig.gemsale)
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
                if (info.AdvancesConfig.gemsaleconsume.Count == 3)
                {
                    var consumList = info.AdvancesConfig.gemsaleconsume;
                    if (consumList[0] == (int)RewardTypeEnum.RteGold || consumList[0] == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                    {
                        if (!ConsumeRes.ContainsKey(consumList[0]))
                        {
                            ConsumeRes[consumList[0]] = 0;
                        }
                        ConsumeRes[consumList[0]] += consumList[2];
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

            List<RewardView> Consumeres = new List<RewardView>();
            foreach (var item in ConsumeRes.Keys)
            {
                if (item == (int)RewardTypeEnum.RteGold)
                {
                    Consumeres.Add(new RewardView(RewardTypeEnum.RteGold, 0, ConsumeRes[item]));
                }
                else if (item == (int)RewardTypeEnum.RteDiamond)
                {
                    Consumeres.Add(new RewardView(RewardTypeEnum.RteDiamond, 0, ConsumeRes[item]));
                }
            }

            resItemGrid_UIControlPool.UpdateList<RewardView, CommItem>(res);

            consumeBar_ConsumeBar.gameObject.SetActive(Consumeres.Count > 0);
            if (Consumeres.Count > 0)
            {
                consumeBar_ConsumeBar.SetRewardView(Consumeres[0], true, true);
            }
        }


        private void InitPetGemLeave()
        {
            for (int i = 0; i < RecyclePetGemItem_PetGemLeaveHurdleItem.Count; i++)
            {
                RecyclePetGemItem_PetGemLeaveHurdleItem[i].SetInfo(null);
                RecyclePetGemItem_PetGemLeaveHurdleItem[i].RestListenr().LeaveHurdleItemAction += BackPet;
            }
        }

        private void addNullPetGemInfo()
        {
            if (dischargePetItems.Count < 36)
            {
                for (int i = dischargePetItems.Count; i < 36; i++)
                    dischargePetItems.Add(null);
            }
            else
            {
                if (dischargePetItems.Count % 36 != 0)
                {
                    var count = dischargePetItems.Count;
                    for (int i = 0; i < (6 - count % 6); i++)
                        dischargePetItems.Add(null);
                }
            }
        }
        private void clickItem(PetGemSaleItem petGemSaleItem)
        {
            if (petGemSaleItem.gemInfo == null) { return; }
            if (petGemSaleItem.IsSelect)
            {
                foreach (PetGemInfo petgem in petGemLeaveDataSave)
                {
                    if (petgem == petGemSaleItem.gemInfo)
                    {//选中同一个表示取消
                        BackPet(petGemSaleItem.gemInfo.gem.Id);
                        return;
                    }
                }
            }
            if (GetSavePetCount() >= maxLeaveNumber) { return; }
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
            //else if (petGemSaleItem.gemInfo.petGemConfig.rarity >= 4) //宝石品质
            //{
            //    //todo zss
            //    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[693], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
            //    {
            //        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
            //        {
            //            SelectPet(petGemSaleItem);
            //            SetCurrentRes();
            //        }
            //    });
            //}
            else
            {
                SelectPet(petGemSaleItem);
                SetCurrentRes();
            }

        }

        void BackPet(PetGemLeaveHurdleItem item)
        {
            BackPet(item.petgeminfo.gem.Id);
        }
        private void BackPet(string id)
        {
            int index = RecyclePetGemItem_PetGemLeaveHurdleItem.FindIndexEx((it) => it.petgeminfo != null && it.petgeminfo.gem.Id == id);
            IPetGemSelectItemDataContext petAlltem = dischargePetItems.FirstOrDefault((it) => it.petgeminfo != null && it.petgeminfo.gem.Id == id);
            petAlltem.select = false;
            PetGemLeaveScrollView_LoopListView.RefreshAllShownItem();

            //重新赋值
            RecyclePetGemItem_PetGemLeaveHurdleItem[index].SetInfo(null);

            petGemLeaveDataSave[index] = null;
            SetCurrentRes();
        }

        private void SelectPet(PetGemSaleItem item)
        {
            int index = GetFirstNull();
            RecyclePetGemItem_PetGemLeaveHurdleItem[index].SetInfo(item.gemInfo);

            item.IsSelect = true;
            FindLeaveItem(item.gemInfo.gem.Id).select = true;
            petGemLeaveDataSave[index] = item.gemInfo;

        }

        public void OneKeyLeave()
        {
            int saveCount = GetSavePetCount();
            if (saveCount >= maxLeaveNumber || saveCount >= dischargePetItems.Count)
            {
                return;
            }
            int index = GetFirstNull();
            for (int i = 0; i < dischargePetItems.Count; i++)
            {
                if (dischargePetItems[i] == null)
                    continue;
                if (dischargePetItems[i].select)//选中了的就不加了
                    continue;
                if (!dischargePetItems[i].petgeminfo.CanOneKeyPetGemLeaveLeave())
                    continue;
                if (index >= petGemLeaveDataSave.Length)
                {
                    break;
                }
                for (; index < petGemLeaveDataSave.Length; index++)
                {
                    if (!HasKeyData(index))
                    {
                        petGemLeaveDataSave[index] = dischargePetItems[i].petgeminfo;
                        RecyclePetGemItem_PetGemLeaveHurdleItem[index].SetInfo(petGemLeaveDataSave[index]);
                        dischargePetItems[i].select = true;
                        index++;
                        break;
                    }
                }
            }
            PetGemLeaveScrollView_LoopListView.RefreshAllShownItem();
            SetCurrentRes();
        }

        public IPetGemSelectItemDataContext FindLeaveItem(string id)
        {
            foreach (var it in dischargePetItems)
                if (it.petgeminfo.gem.Id == id)
                {
                    return it;
                }
            return null;
        }

        int GetSavePetCount()
        {
            int count = 0;
            for (int i = 0; i < petGemLeaveDataSave.Length; i++)
            {
                if (HasKeyData(i))
                    count++;
            }
            return count;
        }
        bool HasKeyData(int key)
        {
            return petGemLeaveDataSave[key] != null;
        }
        int GetFirstNull()
        {
            for (int i = 0; i < petGemLeaveDataSave.Length; i++)
            {
                if (!HasKeyData(i))
                    return i;
            }
            return petGemLeaveDataSave.Length - 1;
        }

    }
}
