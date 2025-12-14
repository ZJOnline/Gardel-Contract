using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

public class UnitPet : UnitLive
{
    public UnitPet(UnitType unitType) : base(unitType)
    {
        _skillInteractCtrl = new LiveUnitSkillInteractCtrl(this);
        _avatarCtrl = new LiveUnitAvatarCtrl(this);
        _animationCtrl = new LiveUnitAnimationCtrl(this);
        _sizeCtrl = new LiveUnitSizeCtrl(this);
        _hudCtrl = new LiveUnitHudCtrl(this);
        //_orderCtrl = new UnitOrderCtrl(this);
        _moveCtrl = new UnitMoveCtrl(this);
        _rotateCtrl = new UnitRotateCtrl(this);
        _buffCtrl = new LiveUnitBuffCtrl(this);
        _shieldCtrl = new LiveUnitShieldCtrl(this);
        _aroundBulletCtrl = new LiveUnitAroundBulletCtrl(this);
        _fightHudCtrl = new LiveUnitFightHudCtrl(this);
        _rushCtrl = new LiveUnitRushCtrl(this);
    }

    protected override void OnDispose()
    {
        LogicPet = null;
        base.OnDispose();
    }


    protected override async void OnSetData(LogicObjectBase logicObject)
    {
        base.OnSetData(logicObject);

        LogicPet = logicObject as LogicPet;
        
        //脚底阴影
        _sizeCtrl.InitSizeCtrl(_spineConfig.rangeradias);
        //移动
        _moveCtrl.InitMoveCtrl(LogicPet.Speed);
        //环绕子弹表现控制
        _aroundBulletCtrl.InitAroundBulletCtrl();
        //模型
        AvatarModel avatarModel = await _avatarCtrl.InitAvatarCtrl(_spineConfig.id, _spineConfig.scenescale, null, _spineConfig.effects.ToArray());
        if (avatarModel != null)
        {
            //动作
            _animationCtrl.InitAnimationCtrl(avatarModel.SkeletonAnimation);
            //buff
            _buffCtrl.InitBuffCtrl();
            //护盾
            _shieldCtrl.InitShieldCtrl();
            //头顶血条
            if (!LogicPet.IsBoss || LogicLiveObject.BattleLogic.BattleRuleType != BattleRuleEnum.ActivityBoss)//活动boss战斗中的boss不显示血条
            {
                _hudCtrl.InitHudCtrl();
            }
            PlayBornAudio();
        }
        
    }

    public LogicPet LogicPet { get; private set; }

    private void PlayBornAudio()
    {
        if (Camp == LogicLiveObject.BattleLogic.SelfCamp
            && LogicPet != null
            && LogicPet.PetConfig != null
            && !BattleDataConverter.IsVirtualFight(LogicPet.BattleLogic.BattleSubType))
        {
            List<List<int>> audioIdList = LogicPet.PetConfig.bornaudioidlist;
            int count = audioIdList.Count;
            if (count > 0)
            {
                var audioId = MonoMathUtils.RandomByWeight(audioIdList);
                FightViewer.BattleView?.PlayAudio(audioId, false);
            }
        }
    }
}
