using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class EquipPage_PetItem : UIControllerBase, ILoopListItem<TheWarPetInfo>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItem;
        [UIFieldInit("InTeamFlag")]
        public GameObject InTeamFlag;

        public void SetData(TheWarPetInfo data)
        {
            PetItem.SetPet(data.ToDisplayData(), true);
            var teamType = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetPetInTeam(data);
            if (teamType == ETModel.Proto.WarTeamType.WttNull)
            {
                InTeamFlag.SetActiveEx(false);
            }
            else
            {
                InTeamFlag.SetActiveEx(true);
            }
        }
    }
}
