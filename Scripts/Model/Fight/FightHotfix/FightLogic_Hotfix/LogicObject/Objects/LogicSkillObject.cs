using FightLogic_Hotfix.Scripts.LogicObject;

public abstract class LogicSkillObject : LogicObjectBase
{
    public LogicSkillObject(LogicObjectType objectType) : base(objectType)
    {
    }

    public abstract LogicLiveObject Caster { get; }
}
