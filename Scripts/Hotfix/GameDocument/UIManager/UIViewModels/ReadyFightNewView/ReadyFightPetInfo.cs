using ETHotfix;
using ETHotfix.Proto;
using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class ReadyFightPetInfo
    {
        private int blood;
        private BattleSubTypeEnum battleSubTypeEnum;
        private IPetDisplay petDisplay;
        private bool isHelp;
        public ReadyFightPetInfo(IPetDisplay petDisplay, BattleSubTypeEnum battleSubTypeEnum, int blood, bool isHelp = false)
        {
            this.petDisplay = petDisplay;
            this.battleSubTypeEnum = battleSubTypeEnum;
            this.blood = blood;
            this.isHelp = isHelp;

        }

        public void SetBlood(int iblood)
        {
            blood = iblood;
        }
        public bool IsHelp => isHelp;
        public int Blood => blood;
        public BattleSubTypeEnum BattleSubType => battleSubTypeEnum;
        public IPetDisplay PetDisplay => petDisplay;
    }

}
