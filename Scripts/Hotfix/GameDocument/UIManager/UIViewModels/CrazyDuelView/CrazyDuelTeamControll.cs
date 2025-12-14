using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CrazyDuelTeamControll : UIControllerBase
    {
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;

        public Action HideAction;

        protected override void OnAwake()
        {
            
        }


        protected override async void OnShow()
        {
            EventManager.Regist(HotfixEventId.CrazyDuelTeamDataChanged, aaaaaaaa);
             aaaaaaaa();
        }

        private async void aaaaaaaa()
        {
            var team = await GameDocument.Instance.CrazyDuelManager.QueryCrazyDuelTeam();
            List<ICrazyDueTeamDisplay> list = new List<ICrazyDueTeamDisplay>();

            foreach (var item in team)
            {
                List<IPetDisplay> pets = new List<IPetDisplay>();
                foreach (var pet in item.PetMap)
                {
                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(pet.PetIdx);
                    if (petInfo != null)
                    {
                        pets.Add(petInfo);
                    }
                }
               var power= FightPowerUtils.GetPetSumFighting(pets, true, true);
                list.Add(new CrazyDueDispInfo() {  PowerCount=power ,petDisplays = pets, parameter = item });
            }
            LoopListScrollView_LoopListView.UpdateList<ICrazyDueTeamDisplay, CrazyDuelTeamItem>(this, list);
            LoopListScrollView_LoopListView.gameObject.SetActive(true);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.CrazyDuelTeamDataChanged, aaaaaaaa);
        }
    }


    public class CrazyDueDispInfo : ICrazyDueTeamDisplay
    {
        public long PowerCount  { get; set; }

        public int BattleCount { get; set; }

        public float Winrate { get; set; }

        public List<IPetDisplay> petDisplays { get; set; }

        public object parameter { get; set; }
    }
}
