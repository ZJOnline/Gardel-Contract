using ETModel.Proto;
using GameClass;
using UnityEngine;

public class CommonBoxViewer : UnitViewer
{
    public Transform BoxEffectNode;

    private GameObject _boxEffectGo;
    private GameObject _rebornCDBottomEffectGo;
    private GameObject _rebornCDTopEffectGo;
    private GameObject _lockedEffectGo;

    CommonBoxUnit BoxDataContext => DataContext as CommonBoxUnit;

    public override void Init(MistUnit dataContext)
    {
        base.Init(dataContext);
        DataContext.OnPropertyChangedEvent += OnPropertyChange;
#if UNITY_EDITOR
        if (BoxDataContext.BoxConfig == null)
        {
            _boxEffectGo = CreateEffect("mist_diaoluo_xinzang_01", BoxEffectNode, 0);
            return;
        }
#endif
        CreateBoxEffect();
        RefreshRebornCDEffect();
        RefreshLockedEffect();
    }

    protected override void OnDispose()
    {
        base.OnDispose();
        DataContext.OnPropertyChangedEvent -= OnPropertyChange;
        DisposeBoxEffect();
        DisposeRebornCDEffect();
        DisposeLockedEffect();
    }

    private void CreateBoxEffect()
    {
        _boxEffectGo = CreateEffect(BoxDataContext.BoxConfig.prefabname, BoxEffectNode, 0);
    }

    private void DisposeBoxEffect()
    {
        if (_boxEffectGo != null)
        {
            ReleaseEffect(_boxEffectGo);
            _boxEffectGo = null;
        }
    }

    private void RefreshRebornCDEffect()
    {
        bool isShow = DataContext.LifeState == LifeStateEnum.LseDead;
        if (isShow)
        {
            CreateRebornEffect();
        }
        else
        {
            DisposeRebornCDEffect();
        }
    }

    private void CreateRebornEffect()
    {
        if (BoxDataContext.BoxConfig == null)
            return;
        if (_rebornCDBottomEffectGo == null)
        {
            _rebornCDBottomEffectGo = CreateEffect(BoxDataContext.BoxConfig.reborncdbottomeffect, LayerRoot, 1);
        }
        if (_rebornCDTopEffectGo == null)
        {
            _rebornCDTopEffectGo = CreateEffect(BoxDataContext.BoxConfig.reborncdtopeffect, LayerRoot, -1);
        }
    }

    private void DisposeRebornCDEffect()
    {
        if (_rebornCDBottomEffectGo != null)
        {
            ReleaseEffect(_rebornCDBottomEffectGo);
            _rebornCDBottomEffectGo = null;
        }
        if (_rebornCDTopEffectGo != null)
        {
            ReleaseEffect(_rebornCDTopEffectGo);
            _rebornCDTopEffectGo = null;
        }
    }

    private void RefreshLockedEffect()
    {
        if (BoxDataContext.IsLocked)
        {
            CreateLockedEffect();
        }
        else
        {
            DisposeLockedEffect();
        }
    }

    private void CreateLockedEffect()
    {
        if (_lockedEffectGo == null)
        {
            _lockedEffectGo = CreateEffect("mist_baoxiangdun", BoxEffectNode, 0);
        }
    }

    private void DisposeLockedEffect()
    {
        if (_lockedEffectGo != null)
        {
            ReleaseEffect(_lockedEffectGo);
            _lockedEffectGo = null;
        }
    }

    private void OnPropertyChange(MistUnitPropTypeEnum prop, long oldValue, long newValue)
    {
        switch (prop)
        {
            case MistUnitPropTypeEnum.MuptLifeState:
                RefreshRebornCDEffect();
                break;
            case MistUnitPropTypeEnum.MuptSealBoxState:
            case MistUnitPropTypeEnum.MuptMagicGuardUnlockCount:
                RefreshLockedEffect();
                break;
        }
    }



    private GameObject CreateEffect(string effectName, Transform parent, float z)
    {
        if (string.IsNullOrEmpty(effectName))
            return null;
        GameObject go = MistBattleEnvironment.MistEffectGetter.Invoke(effectName);
        if (go == null)
            return null;

        go.transform.SetParent(parent);
        go.transform.localScale = Vector3.one;
        go.transform.localPosition = new Vector3(0, 0, z);
        return go;
    }


}
