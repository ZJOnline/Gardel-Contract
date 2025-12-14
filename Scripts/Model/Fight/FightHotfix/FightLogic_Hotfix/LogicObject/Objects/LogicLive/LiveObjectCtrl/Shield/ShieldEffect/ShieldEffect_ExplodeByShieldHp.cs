using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class ShieldEffect_ExplodeByShieldHp : ShieldEffect_Base
{
    private int _explodeId;
    private PetSkillExplodeConfig _config;
    private Fix64 _radius;
    protected override void OnInit()
    {
        _explodeId = (int)_args[1];
        _config = LogicConfigManager.Instance.PetSkillExplodeConfig_id[_explodeId];
        _radius = (Fix64)_config.radius;
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        LogicLiveObject attacker = _logicShield.Data.attacker;
        List<LogicLiveObject> list = attacker.BattleLogic.LogicObjectManager.GetLiveListInCircle(_logicShield.Owner.LogicPos, _radius, attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.Enemy, true);
        for (var i = 0; i < list.Count; i++)
        {
            list[i].Damaged(_logicShield.RemainHp, FIGHT_HUD_TYPE.NormalDmg, attacker);
        }
        _logicShield.Owner.CastEvent(LogicObjectEvent.BodyEffect, _config.fxid);
        attacker.BattleLogic.CastEvent(BattleEvent.PlayAudio, _config.audioid);
    }
}
