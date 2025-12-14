using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public enum ExplodeExtParamType
{
    AddDmgRate = 1,//百分比增加伤害
}

[SkillEffect(SkillEffectType.Explode)]
public class SkillEffect_Explode : SkillEffectBase
{
    private int _explodeId;
    private PetSkillExplodeConfig _config;
    private Fix64 _radius;
    private List<SkillEffectBase> _skillEffectList;

    private List<SkillEffectBase> _normalList;
    private List<SkillEffect_StorageToAOE> _storageToAOEList;
    private SkillEffectParam _skillEffectParam;
    protected override void OnInit()
    {
        _explodeId = (int)_args[2];
        _config = LogicConfigManager.Instance.PetSkillExplodeConfig_id[_explodeId];
        _radius = (Fix64)_config.radius;
        _skillEffectList = SkillEffectManager.Instance.ObtainList(_config.skilleffect);
        _normalList = new List<SkillEffectBase>();
        _storageToAOEList = new List<SkillEffect_StorageToAOE>();
        _skillEffectParam = new SkillEffectParam();
        for (var i = 0; i < _skillEffectList.Count; i++)
        {
            var skillEffect = _skillEffectList[i];
            switch (_skillEffectList[i].EffectType)
            {
                case SkillEffectType.StorageToAOE:
                    _storageToAOEList.Add(skillEffect as SkillEffect_StorageToAOE);
                    break;
                default:
                    _normalList.Add(skillEffect);
                    break;
            }
        }
    }

    protected override void OnDispose()
    {
        SkillEffectManager.Instance.FreeList(_skillEffectList);
        _skillEffectList = null;
        _normalList.Clear();
        _normalList = null;
        _storageToAOEList.Clear();
        _storageToAOEList = null;
        _skillEffectParam = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        DoExplode(target, attacker, count, param);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        //do nonthing
    }

    public void DoExplode(LogicObjectBase centerObject, LogicLiveObject attacker, int count, SkillEffectParam param)
    {
        //筛选爆炸命中对象
        List<LogicLiveObject> list = centerObject.BattleLogic.LogicObjectManager.GetLiveListInCircle(
            centerObject.LogicPos,
            _radius,
            attacker.Gid,
            attacker.Camp,
            (TARGET_CAMP_TYPE)_config.camp,
            _config.isignorbasement);
        if (!_config.ishitcentertarget && centerObject is LogicLiveObject centerLiveObject)
        {
            list.Remove(centerLiveObject);
        }

        //额外参数
        if (_config.extendparam != null && _config.extendparam.Count > 0)
        {
            ExplodeExtParamType type = (ExplodeExtParamType)_config.extendparam[0];
            switch (type)
            {
                case ExplodeExtParamType.AddDmgRate:
                    _skillEffectParam.dmgAddRate = list.Count * (Fix64)_config.extendparam[1];
                    break;
            }
        }

        //普通命中效果
        LogicLiveObject liveObject;
        for (var i = 0; i < list.Count; i++)
        {
            liveObject = list[i];
            for (var j = 0; j < _normalList.Count; j++)
            {
                _normalList[j].Do(attacker, liveObject, 1, _skillEffectParam);
            }
            if (_config.hitfxid > 0)
            {
                liveObject.CastEvent(LogicObjectEvent.BodyEffect, _config.hitfxid);
            }
        }

        //储存值AOE效果
        for (var i = 0; i < _storageToAOEList.Count; i++)
        {
            _storageToAOEList[i].DoStorageToAOE(attacker, list);
        }

        //爆炸特效
        if (_config.fxid > 0)
        {
            centerObject.CastEvent(LogicObjectEvent.BodyEffect, _config.fxid);
        }

        //爆炸音效
        if (_config.audioid > 0)
        {
            centerObject.BattleLogic.CastEvent(BattleEvent.PlayAudio, _config.audioid);
        }
    }
}
