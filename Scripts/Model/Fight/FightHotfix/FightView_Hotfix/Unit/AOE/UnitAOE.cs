using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using GameCore.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnitAOE : UnitBase
{
    private LogicAOE _logicAOE;
    private Effect _aoeEffect;
    public UnitAOE(UnitType unitType) : base(unitType)
    {
    }

    protected override void OnReset()
    {
        base.OnReset();
    }

    protected override void OnDispose()
    {
        _logicAOE = null;
        DisposeEffect();
        base.OnDispose();
#if UNITY_EDITOR
        DisposeAEORender();
#endif
    }

    protected override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
#if UNITY_EDITOR
        UpdateAOERenderPos();
#endif
    }

    protected override void OnSetData(LogicObjectBase logicObject)
    {
        _logicAOE = logicObject as LogicAOE;
        Transform.localEulerAngles = _logicAOE.Caster.Forward == FaceDir.Left ? new Vector3(0, 180, 0) : Vector3.zero;
        CreatEffect();
#if UNITY_EDITOR
        CreateAOERender();
#endif
    }

    private void CreatEffect()
    {
        AOEEffectInfo aoeEffectInfo = _logicAOE.LogicAOEData.aoeInfo.effectInfo;
        if (aoeEffectInfo.aoeEffectType == SKILL_AOE_EFFECT_TYPE.Range)
        {
            var effect = EffectUtil.CreateFollowEffect(_logicAOE.Gid, _logicAOE.Caster.Gid, aoeEffectInfo.skillEffectInfo, aoeEffectInfo.isFollowAOE);
            if (aoeEffectInfo.skillEffectInfo.effectTime < 0)
            {
                _aoeEffect = effect;
            }
        }
    }

    private void DisposeEffect()
    {
        if (_aoeEffect != null)
        {
            _aoeEffect.OnDispose();
            _aoeEffect = null;
        }
    }


    private SpriteRenderer _aoeRender;
    private Transform _aoeRenderTrans;
    private void CreateAOERender()
    {
        if (!GameDefine.OpenFightVisual)
            return;
        var rangeInfo = _logicAOE.LogicAOEData.aoeInfo.rangeInfo;
        if (rangeInfo.rangeType == SKILL_RANGE_TYPE.Range)
        {
            var aoeInfo = _logicAOE.LogicAOEData.aoeInfo;
            switch (rangeInfo.shape)
            {

                case SKILL_AOE_RANGE_SHAPE.Circle:
                    _aoeRender = VisualUtil.CreateCircle();
                    GameObjectUtil.AttachChild(GameObject, _aoeRender.gameObject);
                    _aoeRenderTrans = _aoeRender.transform;
                    _aoeRenderTrans.localScale = new Vector3(2 * rangeInfo.radias, 2 * rangeInfo.radias / FightMapSetting.XZ_RATIO);
                    break;
                case SKILL_AOE_RANGE_SHAPE.Rectangle:
                    _aoeRender = VisualUtil.CreateSquare();
                    GameObjectUtil.AttachChild(GameObject, _aoeRender.gameObject);
                    _aoeRenderTrans = _aoeRender.transform;
                    _aoeRender.transform.localScale = new Vector3(rangeInfo.xLength, rangeInfo.zLength / FightMapSetting.XZ_RATIO);
                    break;
            }

            _aoeRender.sortingOrder = DepthConst.AREA_RANGE_VISUAL;
        }
    }

    private void UpdateAOERenderPos()
    {
        if (!GameDefine.OpenFightVisual)
            return;
        if (_aoeRenderTrans != null)
        {
            _aoeRenderTrans.position = _logicAOE.LogicPos.LogicPosToViewPos();
        }
    }

    private void DisposeAEORender()
    {
        if (!GameDefine.OpenFightVisual)
            return;
        if (_aoeRenderTrans != null)
        {
            Object.Destroy(_aoeRenderTrans.gameObject, 0.5f);
            _aoeRenderTrans = null;
            _aoeRender = null;
        }
    }
}
