using Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public class LogicUIModelData : LogicLiveData
    {
        public bool useSceneScale;

        public override LogicObjectType type => LogicObjectType.UIModel;
    }
}
