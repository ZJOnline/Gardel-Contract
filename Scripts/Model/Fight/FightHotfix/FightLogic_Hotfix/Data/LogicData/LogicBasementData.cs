using System;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public class LogicBasementData : LogicLiveData
    {
        public override LogicObjectType type => LogicObjectType.Basement;
    }
}
