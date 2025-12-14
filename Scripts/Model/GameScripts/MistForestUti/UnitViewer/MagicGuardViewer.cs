using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace GameClass
{
    public class MagicGuardViewer : MistCommonViewer
    {
        public Transform LineEffectNode;
        private MagicGuardUnit _magicGuardUnit;
        private MistLineEffect _lineEffect;
        private UnitViewer _targetViewer;

        private GameObject _buffEffect;

        protected override bool needUpdateWhenLocalPlayerCantSee => true;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _magicGuardUnit = dataContext as MagicGuardUnit;
            _magicGuardUnit.OnPropertyChangedEvent += OnPropertyChange;
            CreateLineEffect();
            RefreshLineEffectActive();
            CreateBuffEffect();
        }

        protected override void OnDispose()
        {
            _magicGuardUnit.OnPropertyChangedEvent -= OnPropertyChange;
            _magicGuardUnit = null;
            _targetViewer = null;
            DisposeLineEffect();
            DisposeBuffEffect();
            base.OnDispose();
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (_targetViewer == null)
            {
                var targetUnit = MistBattleEnvironment.Instance.GetUnitById(_magicGuardUnit.MasterTargetId);
                if (targetUnit != null)
                {
                    _targetViewer = MistBattleEnvironment.Instance.GetViewerByUnit(targetUnit);
                }
            }
            if (_targetViewer != null)
            {
                _lineEffect.Update(LineEffectNode.position, _targetViewer.VisualRoot.position);
            }
        }

        private void CreateLineEffect()
        {
            _lineEffect = new MistLineEffect(LineEffectNode);
            _lineEffect.SetEffectName("mist_guard_line");
        }

        private void DisposeLineEffect()
        {
            _lineEffect.Dispose();
            _lineEffect = null;
        }

        private void RefreshLineEffectActive()
        {
            _lineEffect.SetActive(_magicGuardUnit.LifeState == ETModel.Proto.LifeStateEnum.LseSurvival);
        }

        private void CreateBuffEffect()
        {
            int extBuffId = _magicGuardUnit.ExtBuffId;
            if (extBuffId > 0)
            {
                var buffCfg = LogicConfigManager.Instance.GetExcelData<MistFightBuff>()["id"][extBuffId];
                if (buffCfg != null && !string.IsNullOrEmpty(buffCfg.effectname))
                {
                    _buffEffect = CreateEffect(buffCfg.effectname);
                }
            }
        }

        private void DisposeBuffEffect()
        {
            if (_buffEffect != null)
            {
                ReleaseEffect(_buffEffect);
                _buffEffect = null;
            }
        }

        private void OnPropertyChange(MistUnitPropTypeEnum prop, long newVlaue, long oldValue)
        {
            if (prop == MistUnitPropTypeEnum.MuptLifeState)
            {
                RefreshLineEffectActive();
            }
        }
    }
}