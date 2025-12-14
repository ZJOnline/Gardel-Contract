using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightPetType : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        SkillTargetPriorityPetType priorityPetType = priority as SkillTargetPriorityPetType;
        Fix64 weight = Fix64.Thousand;
        if (target is LogicPet logicPet)
        {
            int petType = (int)logicPet.PetClass;
            int index = priorityPetType.typeList.IndexOf(petType);
            if(index >= 0)
            {
                weight = (Fix64)index;
            }
        }
        return weight;
    }
}
