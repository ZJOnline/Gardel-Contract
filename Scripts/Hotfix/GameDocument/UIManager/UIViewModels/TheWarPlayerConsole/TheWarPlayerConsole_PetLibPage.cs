using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class TheWarPlayerConsole_PetLibPage : UIControllerBase
    {
        [UIFieldInit("petNumbers")]
        public UnityEngine.UI.Text petNumbers_Text;
        [UIFieldInit("petType")]
        public ETHotfix.PetTypeCurrecy petType_PetTypeCurrecy;
        [UIFieldInit("petList")]
        public SuperScrollView.LoopListView petList_LoopListView;
        [UIFieldInit("Btn_EditTeam")]
        public Button Btn_EditTeam;

        protected override void OnAwake()
        {
            petType_PetTypeCurrecy.ChoesAction = OnFilterChanged;
            Btn_EditTeam.onClick.Add(OnClickEditTeam);
        }

        private void OnClickEditTeam()
        {
            GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteTheWar, TeamTypeEnum.TteTheWar);
        }

        private void OnFilterChanged(PetType obj)
        {
            UpdatePetList();
        }

        private void OnChoesSort(SortPetEnum obj)
        {
            UpdatePetList();
        }

        protected override void OnShow()
        {
            UpdatePetList();
        }

        private void UpdatePetList()
        {
            petList_LoopListView.gameObject.SetActive(false);

            if (GameDocument.Instance.TheWarManager.Environment == null) return;
            if (GameDocument.Instance.TheWarManager.Environment.PlayerPetPool == null) return;

            var petPool = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool;
            var petInfoList = petPool.GetPetPoolInfo();

            petNumbers_Text.text = $"{GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.CurrentConf.maxpetcount}/{petInfoList.Count}";

            var filterOp = petType_PetTypeCurrecy.CurrentSelectType;
            IEnumerable<TheWarPetInfo> temp = petInfoList;
            if (filterOp != PetType.All)
            {
                temp = temp.Where(p => !p.HasPetData || p.PetType == (int)filterOp);
            }

            petList_LoopListView.UpdateList<TheWarPetInfo, PetLibSlotItem>(this, temp.ToList());
            petList_LoopListView.gameObject.SetActive(true);
        }
    }
}
