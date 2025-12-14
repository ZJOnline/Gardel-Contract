using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using LitJson;
using ETHotfix.PetUtils;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("PetGemInscriptionEquipView", EnumUIType.Window)]
    public partial class PetGemInscriptionEquipView : UIViewModelBase, IRevertableUI
    {
        public const int maxLeaveNumber = 2;
        InscriptionInfo[] inscriptionLeaveDataSave = new InscriptionInfo[maxLeaveNumber];
        List<IInscriptiontemDataContext> inscriptionSelects = new List<IInscriptiontemDataContext>();
        Dictionary<int, int> ConsumeRes = new Dictionary<int, int>();
        private PetGemInfo petGemInfo;
        private List<InscriptionInfo> list = new List<InscriptionInfo>();

        private PetGemInscriptionEquipSelectItem operatingObj;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });

            equipBtn_ButtonEx.onClick.Add(() =>
            {
                if (operatingObj != null)
                {
                    if (ResUtil.TryUseResNotShowTips(operatingObj.CurInfo.Cfg.equipconsume))
                        GameDocument.Instance.PetGemInscriptionManager.InscriptionEquip(operatingObj.CurInfo.CfgId, petGemInfo.gem.Id);
                }

            });

        }
        public  void RevertUI()
        {
            RestData();
            PetGemManager_OnPetGemUpDate();
            DataChangeUpdate();

        }
        protected override void OnShow()
        {
            operatingObj = null;
            InitInscriptionLeave();
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemInscriptionManager.InscriptionDataChangeAction += DataChangeUpdate;
            DataChangeUpdate();
        }
        public void SetData(PetGemInfo petGemInfo)
        {
            if (petGemInfo != null)
            {
                this.petGemInfo = petGemInfo;
                for (int i = 0; i < equipItem_PetGemInscriptionEquipSelectItem.Count; i++)
                {
                    if (petGemInfo.InscriptionSlots.Count > i)
                    {
                        equipItem_PetGemInscriptionEquipSelectItem[i].SetData(petGemInfo.InscriptionSlots[i], i);
                        inscriptionLeaveDataSave[i] = equipItem_PetGemInscriptionEquipSelectItem[i].CurInfo;
                    }
                }
            }
            calcCost();
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            if (petGemInfo != null)
            {
                SetData(petGemInfo);
            }
        }

        private void DataChangeUpdate()
        {
            operatingObj = null;
            inscriptionSelects.Clear();
            list.Clear();
            list.AddRange(GameDocument.Instance.PetGemInscriptionManager.PetGemInscriptionInfoListByDesc);
            foreach (var item in list)
            {
                if (item.Cfg.type > 0)
                {
                    inscriptionSelects.Add(new InscriptionSelectData() { info = item.ShallowCopy(), select = false });
                }
            }
            addNullPetGemInfo(inscriptionSelects);
            NoItemTip.gameObject.SetActive(inscriptionSelects.Count == 0);
            PetGemInsScrollView_LoopListView.UpdateList<IInscriptiontemDataContext, PetGemInscriptionControllerItem>(this, inscriptionSelects, (item) =>
            {
                item.AddAction = add;
                item.LessAction = less;
            });
            calcCost();
        }

        private void add(PetGemInscriptionControllerItem item)
        {
            if (item.CurData == null) { return; }
            if (operatingObj != null)
            {
                SelectItemSub(operatingObj);
                //less(operatingObj);
            }
            if (GetSaveInfoCount() >= maxLeaveNumber) { return; }
            var it = FindAllItem(item.CurData.info.CfgId);
            int index = GetFirstNull();
            if (index != -1 && equipItem_PetGemInscriptionEquipSelectItem[index].inscriptionSlot.IsOpen && it != null && it.info != null && it.info.Number > 0)
            {
                dataSub(it);
                inscriptionLeaveDataSave[index] = item.CurData.info;
                equipItem_PetGemInscriptionEquipSelectItem[index].SetData(item.CurData.info);
                operatingObj = equipItem_PetGemInscriptionEquipSelectItem[index];
            }
            if (operatingObj != null)
            {

                Name.text = GameDocument.Instance.StrLib[operatingObj.CurInfo.Cfg.name];
                baseProperty_UIControlPool.gameObject.SetActive(operatingObj.CurInfo.Cfg.property.Count > 0);
                propertyItemGrid_UIControlPool.gameObject.SetActive(operatingObj.CurInfo.Cfg.buffdata.Count > 0);
                baseProperty_UIControlPool.UpdateList<List<int>, PropertyItem>(operatingObj.CurInfo.Cfg.property);
                propertyItemGrid_UIControlPool.UpdateList<int, InscriptionFloatTipViewItem>(operatingObj.CurInfo.Cfg.buffdata);
            }
            calcCost();
        }

        private void addNullPetGemInfo(List<IInscriptiontemDataContext> petGemItems)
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


        private void less(PetGemInscriptionControllerItem item)
        {
            if (item.CurData == null) { return; }
            //if (operatingObj == item)
            {
                var it = FindAllItem(item.CurData.info.CfgId);
                if (it != null && it.info != null)
                {

                    var index = FindLeaveItem(item.CurData.info.CfgId);
                    if (index != -1 && equipItem_PetGemInscriptionEquipSelectItem[index].inscriptionSlot.IsOpen)
                    {
                        dataAdd(it);
                        inscriptionLeaveDataSave[index] = null;
                        equipItem_PetGemInscriptionEquipSelectItem[index].SetData(null);
                    }
                }
                operatingObj = null;
            }
            calcCost();
        }
        private void dataSub(IInscriptiontemDataContext it)
        {
            it.select = true;
            it.info.Number--;
            it.DoUpdate(it.info);
        }
        private void dataAdd(IInscriptiontemDataContext it)
        {
            it.select = false;
            it.info.Number++;
            it.DoUpdate(it.info);
        }
        private void calcCost()
        {
            ConsumeRes.Clear();
            selectObject.gameObject.SetActive(operatingObj != null);
            noselectObject.gameObject.SetActive(operatingObj == null);
            if (operatingObj == null)
            {
                bool isFull = false;
                if (petGemInfo != null)
                {
                    isFull = true;
                    foreach (var item in petGemInfo.InscriptionSlots)
                    {
                        if (string.IsNullOrEmpty(item.InsId))
                        {
                            isFull = false; break;
                        }
                    }
                }
                NoSelectTipDesc.text = isFull == false ? GameDocument.Instance.StrLib[2659] : GameDocument.Instance.StrLib[2660];
            }
            equipBtn_ButtonEx.interactable = operatingObj != null;
            consumeBar_ConsumeBar.gameObject.SetActive(operatingObj != null);
            if (operatingObj != null&& operatingObj.CurInfo!=null)
            {
                consumeBar_ConsumeBar.SetCfgInfo(operatingObj.CurInfo.Cfg.equipconsume[0], true, true);
            }
        }

        private void SelectItemSub(PetGemInscriptionEquipSelectItem selectItem)
        {
            if (selectItem.CurInfo != null)
            {
                if (string.IsNullOrEmpty(selectItem.CurInfo.Guid))
                {
                    var it = FindAllItem(selectItem.CurInfo.CfgId);
                    if (it != null && it.info != null)
                    {
                        var index = selectItem.Index;
                        if (index != -1 && selectItem.inscriptionSlot.IsOpen)
                        {
                            dataAdd(it);
                            inscriptionLeaveDataSave[index] = null;
                            equipItem_PetGemInscriptionEquipSelectItem[index].SetData(null);
                        }
                    }
                }
                else
                {
                    GameDocument.Instance.PetGemInscriptionManager.InscriptionUnEquip(selectItem.CurInfo.Guid, petGemInfo.gem.Id);
                }
                operatingObj = null;
            }
            calcCost();
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemInscriptionManager.InscriptionDataChangeAction -= DataChangeUpdate;
            ConsumeRes.Clear();
            inscriptionSelects.Clear();
            RestData();
        }
        private void InitInscriptionLeave()
        {
            for (int i = 0; i < equipItem_PetGemInscriptionEquipSelectItem.Count; i++)
            {
                equipItem_PetGemInscriptionEquipSelectItem[i].RestListenr().action += SelectItemSub;
            }
        }
        private void RestData()
        {
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                inscriptionLeaveDataSave[i] = null;
            }
        }

        public IInscriptiontemDataContext FindAllItem(int id)
        {
            foreach (var it in inscriptionSelects)
                if (it.info.CfgId == id)
                {
                    return it;
                }
            return null;
        }
        public int FindLeaveItem(int cfgId)
        {
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                if (inscriptionLeaveDataSave[i] != null && inscriptionLeaveDataSave[i].CfgId == cfgId)
                    return i;
            }
            return -1;
        }

        public int FindLeaveItemByInfo(InscriptionInfo cfgId)
        {
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                if (inscriptionLeaveDataSave[i] != null && inscriptionLeaveDataSave[i] == cfgId)
                    return i;
            }
            return -1;
        }

        int GetSaveInfoCountById(int cfgId)
        {
            int count = 0;
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                if (inscriptionLeaveDataSave[i] != null && inscriptionLeaveDataSave[i].CfgId == cfgId)
                    count++;
            }
            return count;
        }

        int GetSaveInfoCount()
        {
            int count = 0;
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                if (HasKeyData(i))
                    count++;
            }
            return count;
        }
        bool HasKeyData(int key)
        {
            return inscriptionLeaveDataSave[key] != null;
        }
        int GetFirstNull()
        {
            for (int i = 0; i < equipItem_PetGemInscriptionEquipSelectItem.Count; i++)
            {

                if (equipItem_PetGemInscriptionEquipSelectItem[i].CurInfo == null)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
