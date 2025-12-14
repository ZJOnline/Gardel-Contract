using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public partial class UnitLive
{
    public List<string> GetAnimationNameList()
    {
        if (_animationCtrl != null)
        {
            return _animationCtrl.GetAnimationNameList();
        }
        return null;
    }


    public void SetAnimation(string animationName, AnimationLoopEnum loopEnum = AnimationLoopEnum.Auto, AnimationAddIdleEnum addIdleEnum = AnimationAddIdleEnum.Auto, float timeScale = -1)
    {
        if (IsPauseAnimation())
        {
            return;
        }
        _animationCtrl?.SetAnimation(animationName, loopEnum, addIdleEnum, timeScale);
    }

    public void ShowHitAnimation(HitDisturbType type)
    {
        if (IsPauseAnimation())
        {
            return;
        }
        _animationCtrl?.ShowHitAnimation(type);
    }

    public void ShowWinAnimation()
    {
        if (IsPauseAnimation())
        {
            return;
        }
        _animationCtrl?.ShowWinAnimation();
    }

    private bool IsPauseAnimation()
    {
        return LogicLiveObject != null && !LogicLiveObject.IsDispose && LogicLiveObject.IsPauseAnimation;
    }

    public void PauseAnimation()
    {
        _animationCtrl?.Pause();
    }

    public void ResumeAnimation()
    {
        _animationCtrl?.Resume();
    }
}
