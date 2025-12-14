using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Linq;
using System.Collections.Generic;
using ETModel.Proto;

namespace ETHotfix
{
    public class PetLibSlotItem : UIControllerBase, ILoopListItem<TheWarPetInfo>
    {
        [UIFieldInit("LockFlag")]
        public GameObject LockFlag;
        [UIFieldInit("AddFlag")]
        public GameObject AddFlag;
        [UIFieldInit("CommPetItem")]
        public CommPetItem petItem;
        [UIFieldInit("PetSlotItem")]
        public ButtonEx ClickBtn;
        [UIFieldInit("ReplaceFlag")]
        public GameObject ReplaceFlag;
        [UIFieldInit("Blood")]
        public Slider BloodSlider;
        [UIFieldInit("UnlockController")]
        public TheWarJobController unLockController;
        [UIFieldInit("StationFlag")]
        public GameObject StationFlag;
        [UIFieldInit("InTeamFlag")]
        public GameObject InTeamFlag;

        public TheWarPetInfo DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClick);
            EventManager.Regist(ETModel.EventId.TheWarPetPoolUpdate, OnUpdateUI);
        }
        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.TheWarPetPoolUpdate, OnUpdateUI);
        }

        private void OnUpdateUI()
        {
            if (DataContext == null) return;

            SetData(DataContext);
        }

        private void OnClick()
        {
            if (DataContext.IsLockedPetSlot) return;

            var pets = GameDocument.Instance.PetViewManager.FindPetsByType(0);
            var petList = new List<IPetDisplay>();
            foreach (var pet in pets) //剔除已添加的宠物
            {
                var petInSlot = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetInfoByIdx(long.Parse(pet.insId));
                if (petInSlot != null) continue;
                petList.Add(pet.GetPetInfo());
            }

            if (petList.Count == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3496]);
                return;
            }

            if (DataContext.EnableAdd)
            {
                //获得所有空位格的索引
                List<int> emptySlotIndex = new List<int>();
                var petPoolSlots = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetPoolInfo();
                for (int i = 0; i < petPoolSlots.Count; i++)
                {
                    if (petPoolSlots[i].EnableAdd) emptySlotIndex.Add(i);
                }

                var selectorUI = GameDocument.Instance.UIManager.ShowUI<TheWarPetSelector>();
                selectorUI.BeginMutiSelect(
                    petList, emptySlotIndex.Count,
                    (selections) =>
                 {
                     TheWarPetPool.PoolEditInfo[] info = new TheWarPetPool.PoolEditInfo[selections.Count];
                     for (int i = 0; i < selections.Count; i++)
                     {
                         var selectPet = selections[i];
                         info[i].addpetIdx = selectPet.InsId;
                         info[i].index = emptySlotIndex[i];
                     }
                     GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.AddPetToPool(info);
                 }, true);
                selectorUI.MutiSelectLimitedTipId = 3969;
            }
            else if (DataContext.HasPetData) //执行宠物替换逻辑
            {
                var ui = GameDocument.Instance.UIManager.ShowUI<TheWarPetSelector>();
                ui.BeginSelect(
                    petList,
                    (selectPet) =>
                    {
                        int index = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetIndex(DataContext);
                        GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.AddPetToPool(new TheWarPetPool.PoolEditInfo { addpetIdx = selectPet.InsId, index = index });
                    }, true);
                ui.SetUIReplace();
            }
        }

        public void SetData(TheWarPetInfo data)
        {
            DataContext = data;

            if (data.HasPetData)
            {
                petItem.gameObject.SetActiveEx(true);
                petItem.SetPet(data.ToDisplayData(), true);
                ReplaceFlag.gameObject.SetActiveEx(true);
                BloodSlider.maxValue = 1000;
                BloodSlider.value = data.HPFactor;

                WarTeamType warTeamType = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetPetInTeam(data);
                InTeamFlag.SetActive(warTeamType != WarTeamType.WttNull);
                StationFlag.SetActiveEx(data.IsResident);
            }
            else
            {
                InTeamFlag.SetActiveEx(false);
                StationFlag.SetActiveEx(false);
                petItem.gameObject.SetActiveEx(false);
                ReplaceFlag.gameObject.SetActiveEx(false);

                var unlockJobTileLevel = data.GetUnLockJobTileLevel();
                if (unlockJobTileLevel >= GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.JobTileLevel + 1)
                {
                    unLockController.gameObject.SetActiveEx(true);
                    unLockController.SetData(unlockJobTileLevel);
                }
                else
                {
                    unLockController.gameObject.SetActiveEx(false);
                }
            }

            LockFlag.gameObject.SetActiveEx(data.IsLockedPetSlot);
            AddFlag.gameObject.SetActiveEx(data.EnableAdd);
        }
    }
}
