using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using Spine.Unity;
using System.Diagnostics;
using UnityEngine;

public static class MistAnimationParam
{
    public const string IsMove = "IsMove";          //是否移动 bool
    public const string MoveSpeed = "MoveSpeed";    //移速 float
    public const string IsDead = "IsDead";          //是否死亡 bool
    public const string IdleType = "IdleType";      //待机类型 int
}

public class UnitViewerSkinModel
{
    private MistUnit _unit;
    private MovableUnit _movableUnit;
    private string _spineName;

    private Transform _parent;
    private GameObject _modelGo;
    private Transform _modelTrans;
    private Animator _animator;
    public SkeletonMecanim SM { private set; get; }


#if DEBUG_MISTBATTLE
    public GameObject StartPos { get; private set; }
    public GameObject EndPos { get; private set; }
#endif

    public UnitViewerSkinModel(Transform parent)
    {
        _parent = parent;
    }

    public void SetMistUnit(MistUnit mistUnit, string spineName)
    {
        _unit = mistUnit;
        _spineName = spineName;
        _movableUnit = mistUnit as MovableUnit;
        _unit.BuffSlot.OnBuffAdded += BuffSlot_OnBuffAddAction;
        _unit.OnPropertyChangedEvent += OnPropertyChange;
        CreateModel();
        CreatePos();

        InitAnimation();
    }

    public void Dispose()
    {
        if (_unit != null)
        {
            _unit.BuffSlot.OnBuffAdded -= BuffSlot_OnBuffAddAction;
            _unit.OnPropertyChangedEvent -= OnPropertyChange;
            _unit = null;
            _movableUnit = null;
            DisposeModel();
            DisposePos();
        }
    }

    public void Update()
    {
        if (_movableUnit != null)
        {
            UpdateToward();
            UpdatePos();
            UpdateAnimation();
        }
    }

    private void UpdateToward()
    {
        if (_modelTrans != null)
        {
            var toward = _movableUnit.Toward;
            if (toward != Vector2.zero)
            {
                if (_movableUnit.IsBattling && _movableUnit.BattlingType != MistUnit.BattleingTypeEnum.Single)
                {
                    if(_movableUnit.BattlingSide == MistUnit.BattleSide.Left)
                    {
                        _modelTrans.localScale = Vector3.one;
                    }
                    else
                    {
                        _modelTrans.localScale = new Vector3(-1, 1, 1);
                    }
                }
                else
                {
                    _modelTrans.localScale = new Vector3(toward.x < 0 ? -1 : 1, 1, 1);
                }
            }
        }
    }


    private void CreateModel()
    {
        string spineName = _spineName;
        if (!string.IsNullOrEmpty(spineName))
        {
            _modelGo = MistBattleEnvironment.MistSpineGetter.Invoke(spineName);
            _modelTrans = _modelGo.transform;
            _modelTrans.SetParent(_parent);
            _modelTrans.localPosition = Vector3.zero;
            _modelTrans.localScale = Vector3.one;
            _animator = _modelGo.GetComponentInChildren<Animator>();
            SM = _modelGo.GetComponentInChildren<SkeletonMecanim>();
        }
    }

    private void DisposeModel()
    {
        MistBattleEnvironment.MistSpineReleaser.Invoke(_modelGo);
        _modelGo = null;
        _modelTrans = null;
        _animator = null;
        SM = null;
    }


    private void BuffSlot_OnBuffAddAction(Buff buff)
    {
        string animationName = buff.BuffConfig.showanimation;
        if (!string.IsNullOrEmpty(animationName))
        {
            AnimationPlay(animationName);
        }
    }

    private void OnPropertyChange(MistUnitPropTypeEnum propType, long oldValue, long newValue)
    {
        switch (propType)
        {
            case MistUnitPropTypeEnum.MuptLifeState:
                RefreshLifeState();
                break;
            case MistUnitPropTypeEnum.MuptActivityBossStage:
                RefreshIdleType();
                break;
        }
    }


    #region Animation
    private void InitAnimation()
    {
        RefreshLifeState();
        RefreshIdleType();
    }

    private void RefreshLifeState()
    {
        AnimationSetBool(MistAnimationParam.IsDead, _unit.LifeState == LifeStateEnum.LseDead);
    }

    private void RefreshIdleType()
    {
        if (_unit is ActivityBossUnit bossUnit)
        {
            AnimationSetInt(MistAnimationParam.IsDead, bossUnit.Stage == 2 ? 2 : 1);
        }
    }

    private void UpdateAnimation()
    {
        if (_movableUnit != null)
        {
            AnimationSetBool(MistAnimationParam.IsMove, _movableUnit.IsMoving);
            AnimationSetFloat(MistAnimationParam.MoveSpeed, _movableUnit.MoveSpeed);
        }
    }

    public void AnimationPlay(string animationName)
    {
        _animator?.Play(animationName);
    }

    public void AnimationSetFloat(string name, float value)
    {
        _animator?.SetFloat(name, value);
    }

    public void AnimationSetInt(string name, int value)
    {
        _animator?.SetInteger(name, value);
    }

    public void AnimationSetBool(string name, bool value)
    {
        _animator?.SetBool(name, value);
    }
    #endregion



    #region Debug Pos
    [Conditional("DEBUG_MISTBATTLE")]
    private void CreatePos()
    {
#if DEBUG_MISTBATTLE
        if (_movableUnit != null)
        {
            if (StartPos == null)
            {
                StartPos = GameObject.Instantiate(UnitViewer.DebugMovePositionTemplate, _parent.parent);
                StartPos.GetComponent<SpriteRenderer>().color = Color.green;
            }
            if (EndPos == null)
                EndPos = GameObject.Instantiate(UnitViewer.DebugMovePositionTemplate, _parent.parent);
            StartPos.SetActive(true);
            EndPos.SetActive(true);
        }
#endif
    }

    [Conditional("DEBUG_MISTBATTLE")]
    private void DisposePos()
    {
#if DEBUG_MISTBATTLE
        if (StartPos != null)
        {
            StartPos.SetActive(false);
        }
        if (EndPos != null)
        {
            EndPos.SetActive(false);
        }
#endif
    }

    [Conditional("DEBUG_MISTBATTLE")]
    private void UpdatePos()
    {
#if DEBUG_MISTBATTLE
        if (_movableUnit != null)
        {
            if (StartPos != null && EndPos != null)
            {
                StartPos.SetActive(_movableUnit != null);
                EndPos.SetActive(_movableUnit != null);
                if (_movableUnit != null)
                {
                    Vector3 temp = MistUnit.LogicPos2UnityPos(_movableUnit.MoveStartPos);
                    temp.z = -10;
                    StartPos.transform.position = temp;
                    temp = MistUnit.LogicPos2UnityPos(_movableUnit.MoveTargetPos);
                    temp.z = -10;
                    EndPos.transform.position = temp;
                }
            }
        }
#endif
    }
    #endregion
}
