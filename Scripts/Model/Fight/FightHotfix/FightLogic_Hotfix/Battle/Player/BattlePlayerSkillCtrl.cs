using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class BattlePlayerSkillCtrl : BattlePlayerBaseCtrl
{
    //技能
    private List<PetSkillData> _skillList;
    private Dictionary<int, bool> _usedSkillDic = new Dictionary<int, bool>();
    protected override void OnInit()
    {
        _skillList = PlayerInfo.playerSkillList;
    }

    protected override void OnDispose()
    {
        _skillList = null;
    }

    public void UseSkill(int skillId, FixVector3 pos)
    {
        if (!_usedSkillDic.ContainsKey(skillId))
        {
            _battlePlayer.LogicPlayer.UseSkill(skillId, pos);
            _usedSkillDic[skillId] = true;
            if (_camp == BattleLogic.SelfCamp)
            {
                BattleLogic.EventComponent.Dispatch(ETModel.EventId.UsePlayerSkillForUI, skillId);
            }
        }
    }

    public bool IsSkillCanUse(int skillId)
    {
        return !_usedSkillDic.ContainsKey(skillId);
    }

    public List<PetSkillData> SkillList => _skillList;
}
