using ETModel.Proto;
using UnityEngine;

namespace GameClass
{
    public class MagicCircleViewer : UnitViewer
    {
        public ParticleSystem[] MagicLines;
        public MagicCircleSwitch[] Switches;


        private MagicCircleUnit _circleUnit;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _circleUnit = dataContext as MagicCircleUnit;
            DataContext.OnPropertyChangedEvent += OnPropertyChange;

            InitSwitches();
            RefreshMagicLines();
        }

        protected override void OnDispose()
        {
            DataContext.OnPropertyChangedEvent -= OnPropertyChange;
            base.OnDispose();
        }

        private void OnPropertyChange(MistUnitPropTypeEnum prop, long oldValue, long newValue)
        {
            switch (prop)
            {
                case MistUnitPropTypeEnum.MuptMagicLightFlag:
                    RefreshMagicLines();
                    break;
            }
        }

        private void InitSwitches()
        {
            for (var i = 0; i < Switches.Length; i++)
            {
                Switches[i].Init(DataContext.UnitId, i + 1);
            }
        }

        private void RefreshMagicLines()
        {
            for (var i = 0; i < MagicLines.Length; i++)
            {
                var line = MagicLines[i];
                bool isLight = _circleUnit.IsLight(i);
                line.gameObject.SetActive(isLight);
            }
        }
    }
}

