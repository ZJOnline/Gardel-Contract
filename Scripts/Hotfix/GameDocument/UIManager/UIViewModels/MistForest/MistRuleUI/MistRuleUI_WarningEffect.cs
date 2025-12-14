using ETHotfix;
using ETModel;
using GameClass;
using UnityEngine;
using static MistWolfSystem;

public class MistRuleUI_WarningEffect : UIControllerBase
{
    [UIFieldInit("WarningEffect")]
    public CImage WarningEffect_Image;
    [UIFieldInit("WarningEffect")]
    public DG.Tweening.DOTweenAnimation WarningEffect_DOTweenAnimation;

    protected override void OnShow()
    {
        base.OnShow();
        EventManager.Regist(EventId.WolfWarnEffectState, UpdateState);
        UpdateState();
    }

    protected override void OnHide()
    {
        base.OnHide();
        EventManager.UnRegist(EventId.WolfWarnEffectState, UpdateState);
    }

    private void UpdateState()
    {
        SetState(MistBattleEnvironment.Instance.CurWolfWarnEffectState);
    }

    public void SetState(WolfWarnEffectState state)
    {
        switch (state)
        {
            case WolfWarnEffectState.None:
                WarningEffect_Image.gameObject.SetActive(false);
                break;
            case WolfWarnEffectState.Warnning:
                WarningEffect_Image.gameObject.SetActive(true);
                WarningEffect_Image.color = Color.white;
                break;
            case WolfWarnEffectState.Dangours:
                WarningEffect_Image.gameObject.SetActive(true);
                WarningEffect_Image.color = Color.red;
                break;
        }
    }
}
