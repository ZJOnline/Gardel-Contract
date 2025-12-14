using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.Path;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    /// <summary>
    /// 宠物
    /// </summary>
    public class LogicPet : LogicLiveObject
    {
        private LogicPetData _petData;
        private PetBaseProperties _petConfig;
        private PetClass _petClass;
        public LogicPet(LogicObjectType objectType) : base(objectType)
        {
            _summonCtrl = new LogicSummonCtrl(this);
            _shieldCtrl = new LogicShieldCtrl(this);
            _aroundBulletCtrl = new LogicAroundBulletCtrl(this);
            _haloCtrl = new LogicHaloCtrl(this);
            _buffCtrl = new LogicBuffCtrl(this);
            _skillCtrl = new LogicSkillCtrl(this);
            _skillInteractCtrl = new LogicSkillInteractCtrl(this);
            _pathCtrl = new LogicPathCtrl(this);
            _aiCtrl = new LogicAICtrl(this);
            _bornCtrl = new LogicBornCtrl(this);
            _deathCtrl = new LogicDeathCtrl(this);
            _rushCtrl = new LogicRushCtrl(this);
            _scaleCtrl = new LogicScaleCtrl(this);
        }

        private void AddListerners()
        {
            if (IsBoss && BattleLogic.BattleRuleType == BattleRuleEnum.ActivityBoss)
            {
                EventCtrl.Regist<BuffData, int>(LogicEventCtrl.LogicEventId.AttachBuffPost, AttachBuffPost);
            }
        }

        private void RemoveListerners()
        {
            if (IsBoss && BattleLogic.BattleRuleType == BattleRuleEnum.ActivityBoss)
            {
                EventCtrl.UnRegist<BuffData, int>(LogicEventCtrl.LogicEventId.AttachBuffPost, AttachBuffPost);
            }
        }

        public override void OnDispose()
        {
            RemoveListerners();
            base.OnDispose();
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            base.OnSetData(battleLogic, logicData);
            _petData = logicData as LogicPetData;
            _petConfig = PetConfigUtil.GetPetConfig(_petData.petCfgId);
            _petClass = _petConfig == null ? PetClass.None : (PetClass)_petConfig.petclass;
            AddListerners();
            _battleLogic.EventComponent.Dispatch(EventId.PetCreate, this);

            //技能
            _skillCtrl?.InitSkillCtrl(_petData.skillList);

            //boss放大
            if (IsBoss)
            {
                _scaleCtrl.ChangeZoomScale((Fix64)LogicConfigManager.Instance.GameConfig.bossscale * _petData.scale);
                if (BattleLogic.BattleRuleType == BattleRuleEnum.ActivityBoss)
                {
                    IsInfiniteHp = true;
                }
                AddSpecialState(FightSpecialStateEnum.ControlFree);
            }
            else
            {
                _scaleCtrl.ChangeZoomScale(_petData.scale);
            }

            //初始自带buff
            InitBuff(_petData.initBuffList);
            //出生前附加Buff
            _battleLogic.AttachExtendBuffs(this, true);
            //出生配置
            _bornCtrl.InitBornCtrl(_petData.bornId, OnBorn);
        }

        private void OnBorn()
        {
            //寻路
            _pathCtrl?.InitPathCtrl(Speed);
            //环绕子弹
            _aroundBulletCtrl?.InitAroundBulletCtrl();
            //出生后附加Buff
            _battleLogic.AttachExtendBuffs(this, false);
            //AI
            EnableAI(_isAIEnable);
            BattleLogic.EventComponent.Dispatch(EventId.PetBorn);
            CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.OnBorn);
        }

        private void InitBuff(List<int> buffList)
        {
            if (_buffCtrl != null && buffList != null)
            {
                for (var i = 0; i < buffList.Count; i++)
                {
                    BuffProcessor.AttachBuff(this, buffList[i], this);
                }
            }
        }

        protected override void CurHpChangeByType(Fix64 changeHp)
        {
            base.CurHpChangeByType(changeHp);
            if (IsBoss)
            {
                _battleLogic.EventComponent.Dispatch(EventId.FightDmgBoss, changeHp);
            }
        }

        protected override void CurHpChangePreProcess(Fix64 changeHp)
        {
            base.CurHpChangePreProcess(changeHp);
            if (IsBoss)
            {
                if (changeHp < Fix64.Zero)
                {
                    _battleLogic.EventComponent.Dispatch(EventId.FightDmgBossPreProcess, changeHp);
                }
            }
        }

        protected override void KillByType()
        {
            base.KillByType();

            if (IsMonster)
            {
                _battleLogic.EventComponent.Dispatch(ETModel.EventId.KillMonster, this);
            }
            if (IsBoss)
            {
                _battleLogic.EventComponent.Dispatch(ETModel.EventId.KillBoss, this);
            }
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.PetDead, this);
        }

        private void AttachBuffPost(BuffData buffData, int count)
        {
            BuffBase buffBase = GetBuff(buffData.configId);
            if (buffBase != null)
            {
                BattleLogic.UpdateDisplayBuff(Camp, buffData.configId, buffBase.RealStackCount);
            }
        }

        private bool IsMonster => BattleLogic.BattleType == C_BattleTypeEnum.PVE && Camp == BattleLogic.EnemyCamp;
        public bool IsBoss => _petData.isBoss;
        public PetBaseProperties PetConfig => _petConfig;

        public int PetCfgId => _petData.petCfgId;
        public string PetIndex => _petData.petIndex;

        public LogicPetData PetData => _petData;

        public PetClass PetClass => _petClass;

        public override int Level => _petData.petLevel;

        public override int Race => _petConfig == null ? 0 : _petConfig.pettype;
        public override int Rarity => _petData == null ? base.Rarity : _petData.petRarity;
    }
}
