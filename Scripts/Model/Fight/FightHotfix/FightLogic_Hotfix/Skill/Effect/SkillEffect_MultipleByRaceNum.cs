using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.MultipleByRaceNum)]
public class SkillEffect_MultipleByRaceNum : SkillEffectBase
{
    private SkillEffectBase _skillEffect;
    private bool _isTargetCamp;
    private int _race;

    protected override void OnInit()
    {
        List<float> skillEffectArgs = new List<float>(_args.Count - 1);
        for (var i = 0; i < _args.Count; i++)
        {
            if (i == 2)
            {
                _isTargetCamp = (int)_args[i] == 0;
            }
            else if (i == 3)
            {
                _race = (int)_args[i];
            }
            else
            {
                skillEffectArgs.Add(_args[i]);
            }
        }
        _skillEffect = SkillEffectManager.Instance.Obtain(skillEffectArgs);
    }


    protected override void OnDispose()
    {
        SkillEffectManager.Instance.Free(_skillEffect);
        _skillEffect = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        CampEnum camp = GetCamp(target.Camp, _isTargetCamp);
        int num = target.BattleLogic.BondComponent.GetPetNumByRace(camp, _race);
        _skillEffect.Do(attacker, defender, count * num, param);
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        CampEnum camp = GetCamp(target.Camp, _isTargetCamp);
        int num = target.BattleLogic.BondComponent.GetPetNumByRace(camp, _race);
        _skillEffect.Undo(attacker, defender, count * num);
    }

    private CampEnum GetCamp(CampEnum targetCamp, bool isTargetCamp)
    {
        if (_isTargetCamp)
        {
            return targetCamp;
        }
        else
        {
            return targetCamp == CampEnum.Blue ? CampEnum.Red : CampEnum.Blue;
        }
    }
}
