using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace GameClass
{
    public class DecipheringColumnViewer : MistCommonViewer
    {
        private GameObject _lightEffect;
        private DecipheringColumnUnit _decipheringColumnUnit;
        private MistDecipheringColumn _config;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _decipheringColumnUnit = dataContext as DecipheringColumnUnit;
            _config = LogicConfigManager.Instance.GetExcelData<MistDecipheringColumn>()["id"][dataContext.ConfigId];
            DataContext.OnPropertyChangedEvent += OnPropertyChange;

            UpdateState();
        }

        protected override void OnDispose()
        {
            DataContext.OnPropertyChangedEvent -= OnPropertyChange;
            ReleaseLightEffect();
            base.OnDispose();
        }

        protected void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            if(_decipheringColumnUnit.LifeState == LifeStateEnum.LseSurvival && _decipheringColumnUnit.CanInteract)
            {
                MistBattleEnvironment.Instance.EventInvoker.SendTouchTarget(MistBattleEnvironment.Instance.LocalPlayer.UnitId, DataContext.UnitId);
            }
        }

        private void OnPropertyChange(MistUnitPropTypeEnum prop, long newValue, long oldValue)
        {
            switch (prop)
            {
                case MistUnitPropTypeEnum.MuptDecipheringColumnSwitch:
                    UpdateState();
                    break;
            }
        }

        private void UpdateState()
        {
            if (_decipheringColumnUnit.IsLight)
            {
                ShowLightEffect();
            }
            else
            {
                HideLightEffect();
            }
        }

        private void ShowLightEffect()
        {
            if (_lightEffect == null)
            {
                _lightEffect = CreateEffect(_config.lighteffect);
            }
            else
            {
                _lightEffect.SetActive(true);
            }
        }

        private void HideLightEffect()
        {
            _lightEffect?.SetActive(false);
        }

        private void ReleaseLightEffect()
        {
            if (_lightEffect != null)
            {
                ReleaseEffect(_lightEffect);
                _lightEffect = null;
            }
        }
    }
}

