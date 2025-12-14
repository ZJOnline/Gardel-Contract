using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using GameCore.Layer;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using System.Linq;

public class LiveUnitAnimationCtrl : LiveUnitCtrlBase
{
    private SkeletonAnimation _sa;
    private List<string> _animationNameList;
    private TrackEntry _trackEntry;
    private string _animationName;
    private AnimationLoopEnum _loopEnum;
    private AnimationAddIdleEnum _addIdleEnum;

    private bool _isLoop;
    private bool _isAddIdle;
    private string _addIdleName;
    private bool _isWin;
    private float _speed = 1;
    private bool _isPause;

    public LiveUnitAnimationCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnReset()
    {


    }

    public override void OnDispose()
    {
        _sa = null;
        _animationName = null;
        _isPause = false;
        _isWin = false;
        _speed = 1;
        _trackEntry = null;
        DisposeTimeSpace();
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_trackEntry != null)
        {
            if (_isWin)
            {
                UpdateWin();
            }
            else
            {
                UpdateNormal();
            }
        }
    }

    private void UpdateNormal()
    {
        if (!_isLoop && _isAddIdle)
        {
            if (_trackEntry.IsComplete)
            {
                DoAddIdle();
            }
        }
    }

    private void UpdateWin()
    {
        if (_trackEntry.IsComplete)
        {
            DoAddWinLoop();
        }
    }

    public void InitAnimationCtrl(SkeletonAnimation sa)
    {
        _sa = sa;
        _sa.ClearState();
        SetSpeed(1);
        _animationNameList = _sa.Skeleton.Data.Animations.Select(animation => animation.Name).ToList();
        InitTimeSpace();
        InitAnimation();
    }

    private void InitTimeSpace()
    {
        Unit.TimeScaleCtrl.TimeScaleChange += OnTimeScaleChange;
    }

    private void DisposeTimeSpace()
    {
        Unit.TimeScaleCtrl.TimeScaleChange -= OnTimeScaleChange;
    }

    private void OnTimeScaleChange(float @new, float @old)
    {
        UpdateFinalSpeed();
    }


    public void SetAnimation(string animationName, AnimationLoopEnum loopEnum = AnimationLoopEnum.Auto, AnimationAddIdleEnum addIdleEnum = AnimationAddIdleEnum.Auto, float timeScale = -1, bool forcePlay = false)
    {
        _animationName = animationName;
        _loopEnum = loopEnum;
        _addIdleEnum = addIdleEnum;

        if (_sa == null)
        {
            return;
        }

        var realName = GetRealAnimationName(animationName);
        if (string.IsNullOrEmpty(realName))
            return;
        _isLoop = IsLoopAnimation(loopEnum, realName);
        _isAddIdle = IsAddIdle(addIdleEnum, realName);
        _addIdleName = GetAddIdleName(realName);
        if (forcePlay || _trackEntry == null || _trackEntry.Animation.Name != realName)
        {
            _trackEntry = _sa.AnimationState.SetAnimation(0, realName, _isLoop);
        }
        if (timeScale >= 0)
        {
            SetSpeed(timeScale);
        }
        else
        {
            SetSpeed(1);
        }
    }


    public void ShowWinAnimation()
    {
        if (_sa == null)
            return;
        if (_unitLive is UnitPet unitPet)
        {
            _isWin = true;
            if (_animationNameList.Contains(AnimationName.Win1))
            {
                SetAnimation(AnimationName.Win1, AnimationLoopEnum.No);
            }
            else if (_animationNameList.Contains(AnimationName.Win))
            {
                SetAnimation(AnimationName.Win, AnimationLoopEnum.No);
            }
            else
            {
                SetAnimation(AnimationName.Action, AnimationLoopEnum.No);
            }
            var winEffects = unitPet.LogicPet.PetConfig.wineffects1;
            for (var i = 0; i < winEffects.Count; i++)
            {
                EffectUtil.CreateBodyEffect(_unitLive.Gid, winEffects[i]);
            }
        }
    }

    private float _idleHitTime = -100f;
    public void ShowHitAnimation(HitDisturbType type)
    {
        if (_sa == null)
            return;

        switch (type)
        {
            case HitDisturbType.PathDisturb:
                SetAnimation(AnimationName.Hit, AnimationLoopEnum.No, AnimationAddIdleEnum.AddIdle);
                break;
            case HitDisturbType.NoDisturb:
                var curName = _trackEntry == null ? null : _trackEntry.Animation.Name;
                if (curName == AnimationName.Idle)
                {
                    if ((float)UnitLive.LogicLiveObject.BattleLogic.BattleTime - _idleHitTime > LogicConfigManager.Instance.GameConfig.idlehitcd)
                    {
                        _idleHitTime = LogicConfigManager.Instance.GameConfig.idlehitcd;
                        SetAnimation(AnimationName.Hit, AnimationLoopEnum.No, AnimationAddIdleEnum.AddIdle);
                    }
                }
                break;
            default:
                SetAnimation(AnimationName.Hit, AnimationLoopEnum.No, AnimationAddIdleEnum.AddIdle, forcePlay: true);
                break;
        }
    }

    private void DoAddWinLoop()
    {
        if (_unitLive is UnitPet unitPet)
        {
            if (_animationNameList.Contains(AnimationName.Win2))
            {
                SetAnimation(AnimationName.Win2, AnimationLoopEnum.Loop);
            }
            else
            {
                SetAnimation(AnimationName.Idle, AnimationLoopEnum.Loop);
            }
            var winEffects = unitPet.LogicPet.PetConfig.wineffects2;
            for (var i = 0; i < winEffects.Count; i++)
            {
                EffectUtil.CreateBodyEffect(_unitLive.Gid, winEffects[i]);
            }
        }
    }

    public void Pause()
    {
        _isPause = true;
        UpdateFinalSpeed();
    }

    public void Resume()
    {
        _isPause = false;
        UpdateFinalSpeed();
    }

    private void SetSpeed(float speed)
    {
        _speed = speed;
        UpdateFinalSpeed();
    }

    private void UpdateFinalSpeed()
    {
        if (_trackEntry != null)
        {
            if (_isPause)
            {
                _trackEntry.TimeScale = 0;
            }
            else
            {
                _trackEntry.TimeScale = _speed * Unit.TimeScaleCtrl.TimeScale;
            }
        }
    }

    private async void InitAnimation()
    {
        if (string.IsNullOrEmpty(_animationName))
        {
            int bornId = UnitLive.LogicLiveObject.LogicLiveData.bornId;
            PetBornConfig bornConfig = LogicConfigManager.Instance.PetBornConfig_id[bornId];
            if (string.IsNullOrEmpty(bornConfig.actionname) || !_animationNameList.Contains(bornConfig.actionname))
            {
                SetAnimation(AnimationName.Idle, AnimationLoopEnum.Loop, AnimationAddIdleEnum.No);
            }
            else
            {
                SetAnimation(bornConfig.actionname, AnimationLoopEnum.No, AnimationAddIdleEnum.AddIdle);
            }
        }
        else
        {
            SetAnimation(_animationName, _loopEnum, _addIdleEnum, _speed);
        }
        await Awaiters.NextFrame;
        if (_unit != null && _unit.Transform != null)
        {
            GameLayer.SetLayer(_unit.Transform.gameObject, GameLayer.FightSpineModel, true);
        }
    }

    private void DoAddIdle()
    {
        SetAnimation(_addIdleName, AnimationLoopEnum.Loop, AnimationAddIdleEnum.No);
    }



    private string GetRealAnimationName(string animationName)
    {
        if (UnitLive.LogicLiveObject.IsDead)
        {
            if (animationName != AnimationName.FakeDieDead)
            {
                animationName = AnimationName.Dead;
            }
        }
        else if (UnitLive.LogicLiveObject.IsFakeDead)
        {
            if (animationName == AnimationName.Hit || animationName == AnimationName.Down || animationName == AnimationName.Flick)
            {
                animationName = AnimationName.FakeDeadIdle;
            }
        }
        if (!_animationNameList.Contains(animationName))
        {
            return null;
        }
        return animationName;
    }

    public List<string> GetAnimationNameList()
    {
        return _animationNameList;
    }

    private bool IsLoopAnimation(AnimationLoopEnum loopEnum, string animationName)
    {
        if (animationName == AnimationName.Dead)
            return false;
        if (loopEnum == AnimationLoopEnum.Loop)
        {
            return true;
        }
        else if (loopEnum == AnimationLoopEnum.No)
        {
            return false;
        }
        else
        {
            switch (animationName)
            {
                case AnimationName.Idle:
                case AnimationName.Walk:
                    return true;
                default:
                    return false;
            }
        }
    }

    private bool IsAddIdle(AnimationAddIdleEnum addIdleEnum, string animationName)
    {
        if (string.IsNullOrEmpty(animationName))
            return false;
        if (addIdleEnum == AnimationAddIdleEnum.AddIdle)
        {
            return true;
        }
        else if (addIdleEnum == AnimationAddIdleEnum.No)
        {
            return false;
        }
        else
        {
            switch (animationName)
            {
                case AnimationName.Idle:
                case AnimationName.Walk:
                case AnimationName.Dead:
                case AnimationName.FakeDieDead:
                case AnimationName.Hit:
                    return false;
                default:
                    return true;
            }
        }
    }

    private string GetAddIdleName(string animationName)
    {
        if (string.IsNullOrEmpty(animationName))
            return AnimationName.Idle;
        switch (animationName)
        {
            case AnimationName.FakeDead:
                return AnimationName.FakeDeadIdle;
            default:
                return AnimationName.Idle;
        }
    }
}
