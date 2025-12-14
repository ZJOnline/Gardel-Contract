using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicPlayerSkillCtrl : LiveObjectCtrlBase
{
    private Dictionary<int, LogicSkill> _skillDic;
    private Dictionary<int, SkillReplaceData> _replaceDic = new Dictionary<int, SkillReplaceData>();
    public LogicPlayerSkillCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
        _skillDic = new Dictionary<int, LogicSkill>();
    }

    protected override void OnDispose()
    {
        foreach (var logicSkill in _skillDic.Values)
        {
            logicSkill.OnDispose(true);
        }
        _skillDic.Clear();
        _replaceDic.Clear();
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        foreach (var logicSkill in _skillDic.Values)
        {
            logicSkill.OnUpdate(deltaTime);
        }
    }

    internal void InitSkillCtrl(List<PetSkillData> skillList)
    {
        if (skillList == null)
            return;
        for (var i = 0; i < skillList.Count; i++)
        {
            var skillData = skillList[i];
            AddSkill(skillData.skillId, skillData.skillLevel);
        }
    }

    public void AddSkill(int skillId, int skillLevel)
    {
        if (_skillDic.ContainsKey(skillId))
            return;
        PetSkillConfig skillConfig = PetConfigUtil.GetSkillConfig(skillId);
        PetSkillLevelConfig skillLvlConfig = PetConfigUtil.GetSkillLevelConfig(skillId, skillLevel);
        AddLogicSkill(skillConfig, skillLvlConfig);
    }

    internal void RemoveSkill(int skillId)
    {
        if (_skillDic.TryGetValue(skillId, out LogicSkill logicSkill))
        {
            logicSkill.OnDispose(true);
            _skillDic.Remove(skillId);
        }
    }

    private void AddLogicSkill(PetSkillConfig petSkillConfig, PetSkillLevelConfig petSkillLevelConfig)
    {
        int skillId = petSkillConfig.skillid;
        LogicSkill logicSkill = new LogicSkill(LogicLiveObject, this, petSkillConfig, petSkillLevelConfig);
        _skillDic[skillId] = logicSkill;

        SkillInfo skillInfo = PetConfigUtil.GetPetSkillInfo(skillId);
        if (skillInfo != null)
        {
            logicSkill.InitSkillInfo(skillInfo);
            logicSkill.DoInitSkillEffect();
        }
    }


    public LogicSkill GetSkill(int skillId, SkillInfo skillInfo = null)
    {
        if (_skillDic.TryGetValue(skillId, out LogicSkill logicSkill))
        {
            if (skillInfo != null)
            {
                logicSkill.InitSkillInfo(skillInfo);
            }
        }
        else
        {
            Log.Error("没有或尚未解锁技能：" + skillId);
        }
        return logicSkill;
    }

    internal void UseSkill(int skillId, FixVector3 pos)
    {
        var skill = GetSkill(skillId);
        UseSkillAction(skill, pos);
    }

    internal void UseSkill(SkillInfo skillInfo, FixVector3 pos, bool ignorReplace)
    {
        var skill = GetSkill(skillInfo.skillId, skillInfo);
        UseSkillAction(skill, pos, ignorReplace);
    }

    private void UseSkillAction(LogicSkill skill, FixVector3 pos, bool ignorReplace = false)
    {
        if (skill == null)
            return;
        LogicSkill realSkill = ReplaceSkill(skill, ignorReplace, out bool isSuccReplace);
        if (realSkill == null || realSkill.SkillInfo == null)
            return;
        realSkill.UseSkill(pos);
    }

    private LogicSkill ReplaceSkill(LogicSkill skill, bool ignorReplace, out bool isSuccReplace)
    {
        LogicSkill realSkill;
        if (ignorReplace)
        {
            realSkill = skill;
            isSuccReplace = false;
        }
        else
        {
            realSkill = CheckRealSkill(skill, out isSuccReplace);
        }
        return realSkill;
    }

    private LogicSkill CheckRealSkill(LogicSkill skill, out bool isSuccReplace)
    {
        isSuccReplace = false;
        if (_replaceDic.ContainsKey(skill.SkillId))
        {
            SkillReplaceData data = _replaceDic[skill.SkillId];
            if (LogicLiveObject.BattleLogic.Random.IsInRate(data.replaceRate))
            {
                int realSkillId = data.newSkillId;
                LogicSkill realSkill = GetSkill(realSkillId);
                if (realSkill != null)
                {
                    isSuccReplace = true;
                    return realSkill;
                }
            }
        }
        return skill;
    }

    public List<SkillEffectBase> GetSkillEffectList(int skillId)
    {
        LogicSkill logicSkill = GetSkill(skillId);
        if (logicSkill != null)
        {
            return logicSkill.GetSkillEffectList();
        }
        return null;
    }

    public SkillEffectBase GetSkillEffectWithRate(int skillId, int index)
    {
        LogicSkill logicSkill = GetSkill(skillId);
        if (logicSkill != null)
        {
            return logicSkill.GetSkillEffectWithRate(skillId, index);
        }
        return null;
    }

    private SkillEffectBase GetSkillEffect(int skillId, int index)
    {
        List<SkillEffectBase> list = GetSkillEffectList(skillId);
        if (list != null && index < list.Count)
        {
            return list[index];
        }
        return null;
    }

    public void AddReplaceSkill(int oldSkillId, int newSkillId, Fix64 replaceRate)
    {
        var newSkill = GetSkill(newSkillId);
        if (newSkill != null)
        {
            _replaceDic[oldSkillId] = new SkillReplaceData
            {
                oldSkillId = oldSkillId,
                newSkillId = newSkillId,
                replaceRate = replaceRate,
            };
        }
    }

    public void RemoveReplaceSkill(int skillId)
    {
        if (_replaceDic.ContainsKey(skillId))
        {
            _replaceDic.Remove(skillId);
        }
    }
}
