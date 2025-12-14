using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;
using System;
using ETHotfix.PetUtils;
using Excel;

namespace ETHotfix
{
    /// <summary>
    /// 宠物选择界面
    /// </summary>
    [UIViewModel("SelectPet", EnumUIType.Window)]
    public partial class SelectPet : UIViewModelBase
    {
        private PetViewManager petViewManager;
        private PetDelegateManager petDelegateManager;
        private SelectPetItem selectPetItemInfo;

        private List<SelectPetItem.ISelectPetItem> petItems;
        /// <summary>
        /// 已经选中的宠物
        /// </summary>
        private List<SelectPetItem.ISelectPetItem> selectedItems;
        private List<SelectPetItem> allPetItems;
        public PetInfo petInfoSave;
        private int pitchOnCount = 0;
        private int count = 0;
        int compoundIndex;
        event Action<int, List<PetInfo>> AdvancedAction;
        bool isTask = false;
        protected override void OnAwake()
        {
            petViewManager = GameDocument.Instance.PetViewManager;
            petDelegateManager = GameDocument.Instance.PetDelegateManager;

            petItems = new List<SelectPetItem.ISelectPetItem>();
            selectedItems = new List<SelectPetItem.ISelectPetItem>();
            selectBtn_ButtonEx.onClick.Add(() =>
            {
                this.Hide();
                AdvancedAction?.Invoke(compoundIndex, selectedItems.Select((it) => it.PetInfo).ToList());
            });
            close.onClick.Add(() => { this.Hide(); });
        }

        private void Init()
        {

        }
        /// <summary>
        /// 任务
        /// </summary>
        /// <param name="taskLoadPet"></param>
        /// <param name="taskInfo"></param>
        /// <param name="petinfos"></param>
        public void LoadSelectViewPet(TaskLoadPet taskLoadPet, TaskInfo taskInfo, PetInfo[] petinfos, Action<int, List<PetInfo>> onSelected)
        {
            isTask = true;
            petItems.Clear();
            selectedItems.Clear();
            List<PetInfo> hasOccupied = new List<PetInfo>();//已经被其他部位占用
            for (int i = 0; i < petinfos.Length; i++)
            {
                if ((petinfos[i] != null) && (i != (int)taskLoadPet))
                {
                    hasOccupied.Add(petinfos[i]);
                }
            }
            foreach (var data in petViewManager.PetDataInfoDic)
            {
                if ((hasOccupied.FirstOrDefault((it) => it.petProto.Id == data.Value.petProto.Id) != null))//过滤掉被其他部位占用的宠物
                {
                    continue;
                }
                PetSelectItemContext petSelect = null;
                switch (taskLoadPet)
                {
                    case TaskLoadPet.Quality:
                        if (data.Value.Rarity >= taskInfo.petmission.RequiredPetRarity && taskInfo.petmission.RequiredPetRarity != 0 && data.Value.petProto.PetMissionStatus == 0)
                        {
                            petSelect = new PetSelectItemContext() { PetInfo = data.Value };
                        }
                        break;
                    case TaskLoadPet.Type:
                        if (data.Value.PetConfig.pettype == taskInfo.petmission.RequiredPetType && taskInfo.petmission.RequiredPetType != 0 && data.Value.petProto.PetMissionStatus == 0)
                        {
                            petSelect = new PetSelectItemContext() { PetInfo = data.Value };
                        }
                        break;
                        //case TaskLoadPet.Star:
                        //    if (data.Value.petProto.PetStar >= taskInfo.petmission.RequiredPetStar && taskInfo.petmission.RequiredPetStar != 0 && data.Value.petProto.PetMissionStatus == 0)
                        //    {
                        //        petSelect = new PetSelectItemContext() { Petinfo = data.Value };
                        //    }
                        //    break;
                }
                if (petSelect != null)
                {
                    petItems.Add(petSelect);
                    if ((petinfos[(int)taskLoadPet] != null) && (petinfos[(int)taskLoadPet].petProto.Id == data.Value.petProto.Id))
                    {
                        selectedItems.Add(petSelect);
                    }
                }
            }
            petItems = petItems.OrderByDescending(s => s.PetInfo.Rarity * 10000000 - s.PetInfo.PetConfig.petid).ToList();
            LoadPet(petItems, 1, (int)taskLoadPet, selectedItems, onSelected);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        /// <param name="count"></param>
        /// <param name="index"></param>
        /// <param name="selectedPetItems"></param>
        /// <param name="onSelected"></param>
        public void LoadPet(List<SelectPetItem.ISelectPetItem> items, int count, int index, List<SelectPetItem.ISelectPetItem> selectedPetItems, Action<int, List<PetInfo>> onSelected)
        {
            selectedItems = selectedPetItems;
            foreach (var it in selectedItems)
                ((PetSelectItemContext)it).IsSelected = true;
            compoundIndex = index;
            petItems = items;
            pitchOnCount = count;
            AdvancedAction = onSelected;
            selectPetScrollView_LoopListView.UpdateList<SelectPetItem.ISelectPetItem, SelectPetItem>(this, petItems, (item) =>
            {
                item.selectPetItemActipon = SelectPetInfo;
            });
            NoItem.gameObject.SetActive(petItems.Count == 0);
            if (GameDocument.Instance.PetViewManager.PetDataInfoDic.Count > 0)
            {
                if (petItems.Count == 0)
                    NoItem.SetTip(GameDocument.Instance.StrLib[2304]);
            }
            else
            {
                NoItem.SetTip(GameDocument.Instance.StrLib[2302]);
            }

        }

        private void ChoesIt(SelectPetItem item)
        {
            if (selectedItems.Count >= pitchOnCount)
            {
                if (selectedItems.Count > 0)
                {
                    ((PetSelectItemContext)selectedItems[0]).IsSelected = false;//当选择过多时 取消之前的选中
                    selectedItems.RemoveAt(0);
                }
                else
                {
                    Debug.LogError("配置错误");
                    return;
                }
            }
            selectedItems.Add(item.petItem);
            item.SelectThis(true);
        }

        public void SelectPetInfo(SelectPetItem item)
        {
            if (selectedItems.FirstOrDefault(s => s.PetInfo.petProto.Id == item.petItem.PetInfo.petProto.Id) != null)
            {
                selectedItems.Remove(item.petItem);
                item.SelectThis(false);
            }
            else
            {

                //if (item.petItem.PetInfo.petProto.IsInTeam()) //
                //{
                //    TerminateTeamMessageBox.Invoke(item.petItem.PetInfo.InsId, (s) =>
                //    {
                //        if (s)
                //        {
                //            ChoesIt(item);
                //        }
                //    });
                //}
                //else
                {
                    ChoesIt(item);
                }


                //return;
            }
            selectPetScrollView_LoopListView.RefreshAllShownItem();//刷新
        }
    }

    public enum TaskLoadPet
    {
        Quality,
        Type,
    }
    public enum SelectPetLoad
    {
        Property,
        Delegate
    }


    public class PetSelectItemContext : SelectPetItem.ISelectPetItem
    {
        public PetInfo PetInfo { get; set; }
        public bool IsSelected { get; set; }
        public bool IsShowInTeam { get; set; }
        public PetBaseProperties PetConfig { get; set; }
    }
}