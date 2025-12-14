using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GameClass.UI;
using System.Collections.Generic;
using System;
using Google.Protobuf.Collections;
using System.Linq;

namespace ETHotfix
{
    public interface IInscriptiontemDataContext
    {
        InscriptionInfo info { get; }
        bool select { get; set; }

        event Action OnDataUpdated;
        void DoUpdate(InscriptionInfo info);
    }
    public class InscriptionSelectData : IInscriptiontemDataContext
    {
        public InscriptionInfo info { get; set; }

        public event Action OnDataUpdated;
        public bool select { get; set; }

        public void DoUpdate(InscriptionInfo tInfo)
        {
            info = tInfo;
            OnDataUpdated?.Invoke();
        }

    }

    public class PetGemInscriptionController : UIControllerBase, IRevertableUI
    {
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;
        [UIFieldInit("Item")]
        public List<ETHotfix.PetGemInscriptionSelectItem> Item;
        [UIFieldInit("OneKeyStartBtn")]
        public CImage OneKeyStartBtn_Image;
        [UIFieldInit("OneKeyStartBtn")]
        public ButtonEx OneKeyStartBtn_ButtonEx;
        [UIFieldInit("UpStartBtn")]
        public CImage UpStartBtn_Image;
        [UIFieldInit("UpStartBtn")]
        public ButtonEx UpStartBtn_ButtonEx;
        [UIFieldInit("TipDesc")]
        public GameClass.UI.LocalizationText TipDesc;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;

        public const int maxLeaveNumber = 5;

        InscriptionInfo[] inscriptionLeaveDataSave = new InscriptionInfo[maxLeaveNumber];
        List<IInscriptiontemDataContext> inscriptionSelects = new List<IInscriptiontemDataContext>();

        private int curRarity;

        public int CurRarity
        {
            get => curRarity; set
            {
                curRarity = value;
                if (curRarity >= PetGemInscriptionManager.MaxRarity)
                {
                    TipDesc.text = GameDocument.Instance.StrLib[2665];
                }
                else
                {
                   var count= GetSaveInfoCount();
                    if (count<2)
                    {
                        TipDesc.text = GameDocument.Instance.StrLib[2663];
                    }
                    else
                    {
                        var sumProbability = 0;
                        for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
                        {
                            if (HasKeyData(i))
                                sumProbability += inscriptionLeaveDataSave[i].Cfg.probability;
                        }
                        TipDesc.text = string.Format( GameDocument.Instance.StrLib[2664],(int)(sumProbability/PropertyUtil.PROPERTY_RATE*100)+"%");
                    }
                }
                EventManager.Dispatch(HotfixEventId.OnSelectInscriptionAction, curRarity);
            }
        }

        public void RevertUI()
        {
            DataChangeUpdate();

        }

        protected override void OnAwake()
        {
            OneKeyStartBtn_ButtonEx.onClick.Add(() =>
            {
                foreach (var item in Item)
                {
                    item.Less_Btn_ButtonEx.onClick?.Invoke();
                }
                int TempRarity = 0;
                for (int i = 0; i < inscriptionSelects.Count; i++)
                {
                    TempRarity = inscriptionSelects[i].info.Cfg.rarity;
                    long TempNumer = inscriptionSelects[i].info.Number;
                    for (int j = i + 1; j < inscriptionSelects.Count; j++)
                    {
                        if (TempRarity == inscriptionSelects[j].info.Cfg.rarity)
                        {
                            TempNumer += inscriptionSelects[j].info.Number;
                        }
                    }
                    if (TempNumer >= 2)
                    {
                        break;
                    }
                    if (i== inscriptionSelects.Count-1)
                    {
                        TempRarity = 0;
                    }
                }
                if (TempRarity!=0)
                {
                    foreach (var item in inscriptionSelects)
                    {
                        if (TempRarity == item.info.Cfg.rarity)
                        {
                            var number = item.info.Number;
                            for (int i = 0; i < number; i++)
                            {
                                if (GetSaveInfoCount() >= maxLeaveNumber) { return; }
                                int index = GetFirstNull();
                                if (Item[index].IsLock==false&& item.info.Number > 0)
                                {
                                    ItemSub(item);
                                    inscriptionLeaveDataSave[index] = item.info;
                                    Item[index].SetData(item.info, index);
                                    CurRarity = item.info.Cfg.rarity;
                                }
                            }
                        }
                    }
                }
                else
                {
                    TipsView.ShowTipsView(2666);
                }
            });


            UpStartBtn_ButtonEx.onClick.Add(() =>
            {
                RepeatedField<int> insId = new RepeatedField<int>();
                if (GetSaveInfoCount() <2)
                {
                    TipsView.ShowTipsView(2667);
                    return; }
                for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
                {
                    if (inscriptionLeaveDataSave[i] != null)
                        insId.Add(inscriptionLeaveDataSave[i].CfgId);
                }
                GameDocument.Instance.PetGemInscriptionManager.InscriptionRarityUp(insId, new RepeatedField<string>());
            });

        }

        private static void ItemSub(IInscriptiontemDataContext item)
        {
            item.select = true;
            item.info.Number--;
            item.DoUpdate(item.info);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemInscriptionManager.InscriptionDataChangeAction -= DataChangeUpdate;
            inscriptionSelects.Clear();
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                inscriptionLeaveDataSave[i] = null;
            }
            for (int i = 0; i < Item.Count; i++)
            {
                Item[i].action -= sss;
            }
        }


        private void InitInscriptionLeave()
        {
            for (int i = 0; i < Item.Count; i++)
            {
                Item[i].SetData(null, i);
                Item[i].RestListenr().action += sss;
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemInscriptionManager.InscriptionDataChangeAction += DataChangeUpdate;
            DataChangeUpdate();
        }

        private void DataChangeUpdate()
        {
            CurRarity = 0;
            inscriptionSelects.Clear();
       
            var list = GameDocument.Instance.PetGemInscriptionManager.PetGemInscriptionInfoList;
            NoItemTip.gameObject.SetActive(list.Count == 0);
            InitInscriptionLeave();
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                inscriptionLeaveDataSave[i] = null;
            }
            foreach (var item in list)
            {
                inscriptionSelects.Add(new InscriptionSelectData() { info = item.ShallowCopy(), select = false });
            }
            LoopListScrollView_LoopListView.UpdateList<IInscriptiontemDataContext, PetGemInscriptionControllerItem>(this, inscriptionSelects, (item) =>
            {
                item.OnSelectInscriptInfo(CurRarity);
                item.AddAction = add;
                item.LessAction = less;
            });
            if (CurRarity != 0)
            {
                CurRarity = CurRarity;
            }
        }
        private void add(PetGemInscriptionControllerItem item)
        {
            if (item.CurData == null) { return; }
            if (GetSaveInfoCount() >= maxLeaveNumber) { return; }
            int index = GetFirstNull();
            var it = FindAllItem(item.CurData.info.CfgId);
            if (it != null && it.info != null && it.info.Number > 0)
            {
                if (CurRarity == 0 || CurRarity == item.CurData.info.Cfg.rarity)
                {
                    if (Item[index].IsLock==false)
                    {
                        ItemSub(it);
                        inscriptionLeaveDataSave[index] = item.CurData.info;
                        Item[index].SetData(item.CurData.info, index);
                        CurRarity = item.CurData.info.Cfg.rarity;
                    }
                }
            }

        }

        private void less(PetGemInscriptionControllerItem item)
        {
            if (item.CurData == null) { return; }
            var it = FindAllItem(item.CurData.info.CfgId);
            if (it != null && it.info != null)
            {
                var index = FindLeaveItem(item.CurData.info.CfgId);
                if (index != -1)
                {
                    item.IsSelect = GetSaveInfoCountById(it.info.CfgId) > 1;
                    it.select = item.IsSelect;
                    it.info.Number++;
                    it.DoUpdate(it.info);
                    inscriptionLeaveDataSave[index] = null;
                    Item[index].SetData(null, index);
                }
            }
            CurRarity = GetSaveInfoCount() == 0 ? 0 : CurRarity;
        }

        private void sss(PetGemInscriptionSelectItem selectItem)
        {
            if (selectItem.CurInfo != null)
            {
                var it = FindAllItem(selectItem.CurInfo.CfgId);
                if (it != null && it.info != null)
                {
                    var index = selectItem.Index;
                    if (index != -1)
                    {
                        it.select = GetSaveInfoCountById(it.info.CfgId) > 1;
                        it.info.Number++;
                        it.DoUpdate(it.info);
                        inscriptionLeaveDataSave[index] = null;
                        Item[index].SetData(null, index);
                    }
                }
                CurRarity = GetSaveInfoCount() == 0 ? 0 : CurRarity;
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
            for (int i = 0; i < inscriptionLeaveDataSave.Length; i++)
            {
                if (!HasKeyData(i))
                    return i;
            }
            return inscriptionLeaveDataSave.Length - 1;
        }
    }
}
