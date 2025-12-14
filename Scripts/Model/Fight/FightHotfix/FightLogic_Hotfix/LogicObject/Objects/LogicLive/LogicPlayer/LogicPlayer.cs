using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicPlayer : LogicLiveObject
{
    private LogicPlayerSkillCtrl _playerSkillCtrl;
    public LogicPlayer(LogicObjectType objectType) : base(objectType)
    {
        _playerSkillCtrl = new LogicPlayerSkillCtrl(this);
        _summonCtrl = new LogicSummonCtrl(this);
    }

    public override void OnDispose()
    {
        _playerSkillCtrl.Dispose();
        base.OnDispose();
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        _playerSkillCtrl.Update(deltaTime);
        base.OnUpdate(deltaTime);
    }

    internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
    {
        base.OnSetData(battleLogic, logicData);
        LogicPlayerData playerData = logicData as LogicPlayerData;
        _playerSkillCtrl.InitSkillCtrl(playerData.skillList);
    }

    public override void AddSkill(int skillId, int skillLevel)
    {
        _playerSkillCtrl?.AddSkill(skillId, skillLevel);
    }

    public override void RemoveSkill(int skillId)
    {
        _playerSkillCtrl?.RemoveSkill(skillId);
    }

    public override void AddReplaceSkill(int oldSkillId, int newSkillId, Fix64 replaceRate)
    {
        _playerSkillCtrl?.AddReplaceSkill(oldSkillId, newSkillId, replaceRate);
    }

    public override void RemoveReplaceSkill(int skillId)
    {
        _playerSkillCtrl?.RemoveReplaceSkill(skillId);
    }

    public void UseSkill(int skillId, FixVector3 pos)
    {
        _playerSkillCtrl.UseSkill(skillId, pos);
    }

    public override void UseSkill(SkillInfo skillInfo, bool ignorReplace)
    {
        _playerSkillCtrl.UseSkill(skillInfo, FixVector3.Zero, ignorReplace);
    }

    public override List<SkillEffectBase> GetSkillEffectList(int skillId)
    {
        return _playerSkillCtrl.GetSkillEffectList(skillId);
    }

    public override LogicSkill GetSkill(int skillId)
    {
        return _playerSkillCtrl.GetSkill(skillId);
    }

    public override SkillEffectBase GetSkillEffectWithRate(int skillId, int index)
    {
        return _playerSkillCtrl.GetSkillEffectWithRate(skillId, index);
    }

    public override bool IsSelectable => false;
}
