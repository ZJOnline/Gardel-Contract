using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class TreasureBagUnit : MistUnit
    {
        public bool IsLooted => lootedTimeDuration > 0;
        public string BagIcon { get; private set; }
        public string BagEffect { get; private set; }
        public float ScaleFactor { get; private set; }
        public string takeEffectName { get; private set; }
        public int RewardCount { get; private set; }
        public int RewardType { get; private set; }

        /// <summary> 吸收者 </summary>
        public MistUnit Taker { get; set; }

        public int BagConfigId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptBagType);

        private float lootedTimeDuration;

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher.IsLocalUnit)
            {
                if (IsLooted) return false;

                if (RewardType == 3 && MistBattleEnvironment.CheckItemLimited(10000)) //检测精炼石是否已达到上限
                {
                    lootedTimeDuration = 5f;
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.LootPackLimited, 10000);
                    return false;
                }

                lootedTimeDuration = 5f;
                return true;
            }
            return false;
        }

        public TreasureBagUnit(NetPropertyMeta meta) : base(meta) { }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (lootedTimeDuration > 0)
                lootedTimeDuration -= Time.deltaTime;
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);

            if (BagConfigId != 0)
            {
                var conf = MistBattleEnvironment.Instance.GetBagConfig(BagConfigId);
                if (conf != null)
                {
                    BagIcon = conf.bagicon;
                    BagEffect = conf.bageffectprefab;
                    ScaleFactor = conf.scale;
                    takeEffectName = conf.takeeffect;
                    RewardCount = conf.rewardcount;
                    RewardType = conf.rewardtype;
                }
            }
        }

        public override void Dismiss()
        {
            base.Dismiss();

            BagEffect = null;
            BagIcon = null;
            lootedTimeDuration = 0;
            ScaleFactor = default;
            Taker = null;
        }
    }
}
