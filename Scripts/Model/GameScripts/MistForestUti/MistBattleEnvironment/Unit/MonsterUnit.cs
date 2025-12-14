using ETModel.Proto;
using UnityEngine;

namespace GameClass
{
    public class MonsterUnit : MovableUnit
    {
        /// <summary> 怪物皮肤 </summary>
        public int MonsterFightCfgId => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptMonsterFightCfgId);

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                if (player.IsBattling) return false;
                if (player.IsBossWaiting) return false;

                return true;
            }
            return false;
        }
        public MonsterUnit(NetPropertyMeta meta) : base(meta)
        {
        }
    }
}
