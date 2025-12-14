using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace GameClass
{
    public class SealColumnViewer : MistCommonViewer
    {
        private GameObject _lightEffect;
        private SealColumnUnit _sealColumnUnit;
        private MistSealColumn _config;
        private bool _isTriggerEnter;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _sealColumnUnit = dataContext as SealColumnUnit;
            _config = LogicConfigManager.Instance.GetExcelData<MistSealColumn>()["id"][dataContext.ConfigId];
            DataContext.OnPropertyChangedEvent += OnPropertyChange;
            UpdateState();
        }

        protected override void OnDispose()
        {
            DataContext.OnPropertyChangedEvent -= OnPropertyChange;
            ReleaseLightEffect();
            OnTriggerExit2D(null);
            base.OnDispose();
        }

        protected override void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
            EventManager.Dispatch(EventId.ShowSealColumnButton, true, DataContext);
            _isTriggerEnter = true;
        }

        protected override void OnTriggerExit2D(UnityEngine.Collider2D collision)
        {
            if(_isTriggerEnter)
            {
                _isTriggerEnter = false;
                base.OnTriggerExit2D(collision);
                EventManager.Dispatch(EventId.ShowSealColumnButton, false, DataContext);
            }
        }

        private void OnPropertyChange(MistUnitPropTypeEnum prop, long newValue, long oldValue)
        {
            switch (prop)
            {
                case MistUnitPropTypeEnum.MuptSealColumnState:
                    UpdateState();
                    break;
            }
        }

        private void UpdateState()
        {
            if (_sealColumnUnit.IsLight)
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

