using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class BlockGridUnit : MistUnit
    {
        private Vector2Int _intPosition;
        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            return false;
        }

        public BlockGridUnit(NetPropertyMeta meta) : base(meta)
        {
            _intPosition = Vector2Int.FloorToInt(meta.Position);
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            UpdateBlock();

        }

        public override void Dismiss()
        {
            MistBattleEnvironment.Instance.RemoveObstacle(_intPosition);
            base.Dismiss();
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);
            if(changeProperty == MistUnitPropTypeEnum.MuptLifeState)
            {
                UpdateBlock();
            }
        }

        private void UpdateBlock()
        {
            if (LifeState == LifeStateEnum.LseSurvival)
            {
                MistBattleEnvironment.Instance.AddObstacle(_intPosition);
            }
            else
            {
                MistBattleEnvironment.Instance.RemoveObstacle(_intPosition);
            }
        }
    }
}
