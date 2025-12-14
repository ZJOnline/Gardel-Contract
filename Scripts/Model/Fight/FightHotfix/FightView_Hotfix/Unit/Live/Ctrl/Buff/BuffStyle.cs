using Excel;

public class BuffStyle : ITimer
{
    private BuffBase _buffBase;
    private LiveUnitBuffCtrl _buffCtrl;
    private Effect _effect;
    private LineEffect _lineEffect;
    private int _curStackCount;
    private UnitLive _unitAttacker;

    public BuffEffectGroup EffectGroupConfig => _buffBase.EffectGroupConfig;
    public BuffBase Buff => _buffBase;


    public BuffStyle(LiveUnitBuffCtrl buffCtrl, BuffBase buffBase)
    {
        _buffCtrl = buffCtrl;
        _buffBase = buffBase;
    }

    public void OnShow()
    {
        ShowFightHud();
        CreateEffect(_buffBase);
        CreateLineEffect(_buffBase);
        CreateMaterialStyle(_buffBase);
    }

    public void OnDispose()
    {
        DisposeEffect();
        DisposeLineEffect();
        DisposeMaterialStyle();
        _buffCtrl = null;
        _buffBase = null;
    }

    public void UpdateOverlap()
    {
        if (_curStackCount != _buffBase.RealStackCount)
        {
            DisposeEffect();
            CreateEffect(_buffBase);
        }
    }


    private void OnUpdate()
    {
        if (_lineEffect != null)
        {
            if (_unitAttacker == null)
            {
                _unitAttacker = UnitManager.Instance.GetUpdateUnit(_buffBase.Attacker.Gid) as UnitLive;
                if (_unitAttacker == null)
                {
                    DisposeLineEffect();
                    return;
                }
            }
            if (_unitAttacker.LogicLiveObject != null && !_unitAttacker.LogicLiveObject.IsDead)
            {
                _lineEffect.Update(_buffCtrl.UnitLive.GetHitPoint().position, _unitAttacker.GetHitPoint().position);
            }
            else
            {
                DisposeLineEffect();
            }
        }
    }

    private void ShowFightHud()
    {
        if (EffectGroupConfig.fighthud > 0)
        {
            _buffBase.Owner.CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.FightHudCommon, EffectGroupConfig.fighthud);
        }
    }

    private void CreateEffect(BuffBase buff)
    {
        BuffEffectGroup config = buff.EffectGroupConfig;
        string effectName = config.effectname;
        if (string.IsNullOrEmpty(effectName))
        {
            _curStackCount = 0;
            return;
        }

        if (config.isseries)
        {
            _curStackCount = buff.RealStackCount;
            if (config.hasmaxstackeffect || !buff.IsMaxStack)
            {

                effectName = string.Format("{0}_{1}", effectName, _curStackCount);
            }
            else
            {
                effectName = null;
            }
        }
        else
        {
            _curStackCount = 1;
        }

        if (!string.IsNullOrEmpty(effectName))
        {
            EffectStartData data = new EffectStartData();
            data.effectName = effectName;
            data.playTime = -1;
            data.modelEffectPointIndex = config.effectpoint;
            data.hostGid = _buffCtrl.UnitLive.Gid;
            data.casterGid = buff.Attacker.Gid;
            data.isFollowRotation = true;
            data.isFollowVisible = true;
            _effect = EffectManager.Instance.CreateEffect();
            _effect.OnStart(data);
        }
    }

    private void DisposeEffect()
    {
        if (_effect != null)
        {
            _effect.OnDispose();
            _effect = null;
        }
    }

    private void CreateLineEffect(BuffBase buffBase)
    {
        if (_lineEffect == null)
        {
            BuffEffectGroup config = buffBase.EffectGroupConfig;
            if (!string.IsNullOrEmpty(config.lineeffectname))
            {
                LineEffectData data = new LineEffectData();
                data.effectName = config.lineeffectname;
                data.owner = _buffCtrl.UnitLive;
                _lineEffect = new LineEffect();
                _lineEffect.SetData(data);
                TimerManager.Instance.AddUpdateAction(this, OnUpdate);
            }
        }
    }

    private void DisposeLineEffect()
    {
        if (_lineEffect != null)
        {
            _lineEffect.Dispose();
            _lineEffect = null;
            TimerManager.Instance.RemoveUpdateAction(this, OnUpdate);
        }
    }

    private void CreateMaterialStyle(BuffBase buff)
    {
        if (buff.EffectGroupConfig.style > 0)
        {
            _buffCtrl.UnitLive.SetMatFlash(AvatarMainFlashType.Buff, buff.EffectGroupConfig.style, float.MaxValue, false);
        }
    }

    private void DisposeMaterialStyle()
    {
        if (_buffBase.EffectGroupConfig.style > 0)
        {
            _buffCtrl.UnitLive.StopMatFlash(AvatarMainFlashType.Buff, _buffBase.EffectGroupConfig.style);
        }
    }
}
