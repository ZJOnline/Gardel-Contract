using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;
using UnityEngine.UI;
using ETHotfix.Proto;
using System;
using System.Linq;

namespace ETHotfix
{
    /// <summary>
    /// 选择符文弹窗
    /// </summary>
    [UIViewModel("SelectRune", EnumUIType.Window)]
    public partial class SelectRune : UIViewModelBase
    {
        private List<SelectRuneItem.SelectRuneData> selectRuneItem;
        private List<SelectRuneItem.SelectRuneData> currentRuneItems;



        private string petId;
        private RuneManager manager;

        public delegate void OnRuneSendIdHandle(ETHotfix.Proto.Rune id);
        public OnRuneSendIdHandle OnRuneSendId;

        private List<Rune> runeList;
        private ETHotfix.Proto.Rune rune;
        public int petrunelocation;

        private SelectRuneItem pitchOn;
        public System.Action<Rune> SelectAction;
        private List<string> needShowRedPoint = new List<string>();

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            selectRuneItem = new List<SelectRuneItem.SelectRuneData>();

            close.onClick.Add(() => { this.Hide(); });
            selectBtn_ButtonEx.onClick.Add(() =>
            {
                if (rune != null)
                {
                    manager.PetRuneEquip(petId, new List<string>() { rune.Id });
                    this.Hide();
                }
            });
            RairtyToggleGroup.CommonInit();
            RairtyToggleGroup.ChoesChange += RairtyToggleGroup_ChoesChange;
            EquipToggle_SimpleToggle.ChoesAction += OnEquipToggle;
            EquipToggle_SimpleToggle.NotChoesIt();
        }

        private void OnEquipToggle(object arg1, bool arg2)
        {
            UpdateRuneList();
        }

        private void RairtyToggleGroup_ChoesChange()
        {
            UpdateRuneList();
        }

        private void UpdateRuneList()
        {
            currentRuneItems = selectRuneItem.Where((s) =>
            {
                var rarity = manager.GetPetRuneByIdx(s.rune.Id).petRuneConfig.runerarity;
                if (!EquipToggle_SimpleToggle.IsOn)
                {
                    if (string.IsNullOrEmpty(s.rune.RunePet))
                    {
                        if (RairtyToggleGroup.HasTargetRairty(rarity))
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    if (RairtyToggleGroup.HasTargetRairty(rarity))
                    {
                        return true;
                    }
                }
                return false;
            }).ToList();
            selectPetScrollView_LoopListView.UpdateList<SelectRuneItem.SelectRuneData, SelectRuneItem>(this, currentRuneItems, (item) =>
            {
                item.SelectRuneAction = SelectRuneInfo;
                item.SetDataAction = OnItemSetData;
            });
        }

        private void OnPetRuneUpdate()
        {
            UpdateRunePackageList();
        }
        protected override void OnShow()
        {
            manager.RuneUpdateAction += OnPetRuneUpdate;
            selectPetScrollView_ScrollRect.verticalNormalizedPosition = 1;

        }


        protected override void OnHide()
        {
            pitchOn = null;
            rune = null;
            manager.RuneUpdateAction -= OnPetRuneUpdate;
            EventManager.Dispatch(HotfixEventId.LookAllRuneRedPoint);
        }

        /// <summary>
        /// 符文背包初始化
        /// </summary>
        /// <param name="runeList"></param>
        /// <param name="capacity"></param>
        private void UpdateRunePackageList()
        {
            List<PetRuneInfo> runeList = manager.PetDescendingSortRunes;
            pitchOn = null;
            selectRuneItem.Clear();
            for (int i = 0; i < runeList.Count; i++)
            {
                if ((petrunelocation == manager.PetRuneBaseFindId(runeList[i].rune.RuneBookId).runetype) && (runeList[i].rune.RunePet != petId))
                {
                    Rune rune = runeList[i].rune;
                    selectRuneItem.Add(new SelectRuneItem.SelectRuneData()
                    {
                        rune = rune,
                        IsShowRePoint = ((needShowRedPoint != null) && needShowRedPoint.Contains(rune.Id))
                    });
                }
            }
            NoItem.gameObject.SetActive(selectRuneItem.Count == 0);
            if (manager.PetRuneInfo.Count > 0)
            {
                if (selectRuneItem.Count == 0)
                    NoItem.SetTip(GameDocument.Instance.StrLib[2303]);
            }
            else
            {
                NoItem.SetTip(GameDocument.Instance.StrLib[2301]);
            }
            UpdateRuneList();
        }

        private void OnItemSetData(SelectRuneItem item)
        {
            if (rune != null && item.selectItem.rune.Id == rune.Id)
            {
                rune = item.selectItem.rune;
                pitchOn = item;
                pitchOn.pitchOn.gameObject.SetActive(true);
            }
        }

        private void SelectRuneInfo(SelectRuneItem item)
        {
            if (item == null)
            {
                if (pitchOn != null)
                {
                    pitchOn.pitchOn.transform.gameObject.SetActive(false);
                }
                rune = null;
                pitchOn = null;
                return;
            }
            rune = item.selectItem.rune;
            if (pitchOn != null)
            {
                pitchOn.pitchOn.transform.gameObject.SetActive(false);
            }
            if (pitchOn == item)
            {//选中同一个 表示取消
                pitchOn = null;
                rune = null;
                return;
            }
            pitchOn = item;
            pitchOn.pitchOn.gameObject.SetActive(true);
            SelectAction?.Invoke(item.selectItem.rune);
        }
        public void CancleSelected()
        {
            SelectRuneInfo(null);
        }
        public void SetRuneInfo(int runelocation, string petId, List<Rune> runes, System.Action<Rune> selectAction)
        {
            SelectAction = selectAction;
            petrunelocation = runelocation;
            this.petId = petId;
            needShowRedPoint.Clear();
            foreach (var equipRune in runes)
            {
                var cfg = manager.PetRuneBaseFindId(equipRune.RuneBookId);
                if (cfg.runetype == runelocation)
                {
                    var lookRuneRedPointAgent = GameDocument.Instance.RedNoticeManager.LookRuneRedPointAgent;
                    var redPoint = lookRuneRedPointAgent.GetLookRuneRedPoint(equipRune.Id);
                    var list = redPoint.RedPointRuneList;
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            needShowRedPoint.Add(item.rune.Id);
                        }
                    }
                }
            }

            UpdateRunePackageList();
        }
    }
    public static class SelectRuneExtend
    {
        public static void EquipRune(this SelectRune selectRune, int runelocation, string petId, List<Rune> runes, Rune hasEquipRune)
        {
            selectRune.SetRuneInfo(runelocation, petId, runes, (Action<Rune>)((it) =>
             {
                 var equipView = GameDocument.Instance.UIManager.ShowUI<EquipRuneView>().LoadRuneInfo(it, petId, hasEquipRune);
                 equipView.CloseView = () =>
                 {
                     if (!TransObjUtil.IsGameObjectNull(selectRune.gameObject))
                         selectRune.CancleSelected();
                 };
                 equipView.EquipAction = (runeId) =>
                 {
                     var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it.RunePet);
                     if (petInfo != null)
                     {
                         MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1081], GameDocument.Instance.StrLib[(int)petInfo.PetConfig.petname].SetNameByQuality((int)petInfo.Rarity)), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (type) =>
                       {
                           if (type == MessageBox.MessageBoxStyleFlag.BTN_OK)
                           {
                               GameDocument.Instance.RuneManager.PetRuneEquip(petId, new List<string> { runeId });
                               selectRune.Hide();
                           }
                       });
                     }
                     else
                     {
                         GameDocument.Instance.RuneManager.PetRuneEquip(petId, new List<string> { runeId });
                         selectRune.Hide();
                     }
                 };
             }));
        }
    }
}