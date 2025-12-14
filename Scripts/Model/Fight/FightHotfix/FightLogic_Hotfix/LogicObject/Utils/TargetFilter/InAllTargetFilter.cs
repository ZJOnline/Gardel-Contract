using System;
using System.Collections.Generic;
using System.Text;

namespace FightLogic_Hotfix.Scripts.LogicObject.Utils.TargetFilter
{
    public class InAllTargetFilter : BaseTargetFilter
    {
        protected override bool IsInRange(LogicLiveObject liveObject, object[] datas)
        {
            return true;
        }
    }
}
