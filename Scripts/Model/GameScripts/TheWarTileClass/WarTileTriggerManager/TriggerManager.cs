using ETModel.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WarTileTriggers
{
    [Serializable]
    public class TriggerManager
    {
        [SerializeField]
        public List<WarTileTrigger> Triggers = new List<WarTileTrigger>();

        [NonSerialized] //防止Unity序列化递归报错
        public WarTile HostWarTile;

        private Dictionary<TheWarCellPropertyEnum, List<WarTileTrigger>> triggerMap;

        public void Setup(WarTile hostWarTile)
        {
            HostWarTile = hostWarTile;
            foreach (var trigger in Triggers)
                trigger.HostManager = this;
        }

        public void RaisePropertyChanged(
            TheWarCellPropertyEnum propertyType,
            long newValue)
        {
            _prepareTriggerMap();

            if (triggerMap.TryGetValue(propertyType, out List<WarTileTrigger> triggers))
            {
                if (triggers == null) return;

                foreach (var trigger in triggers) trigger.DetermineAndExecute(newValue, false);
            }
        }

        /// <summary> 直接执行所有触发器的最终行为(如果满足触发条件) </summary>
        public void UpdateToFinalState()
        {
            foreach (var trigger in Triggers)
            {
                var newValue = HostWarTile.GetValue(trigger.ListenType);
                trigger.DetermineAndExecute(newValue, true);
            }
        }

        /// <summary> 取消所有Trigger中正在执行的触发器行为 </summary>
        public void CancelTriggerExecuting()
        {
            foreach (var trigger in Triggers)
            {
                trigger.CancelActionIfExecuting();
            }
        }

        private void _prepareTriggerMap()
        {
            if (triggerMap == null)
            {
                triggerMap = new Dictionary<TheWarCellPropertyEnum, List<WarTileTrigger>>();
                foreach (var trigger in Triggers)
                {
                    if (!triggerMap.ContainsKey(trigger.ListenType))
                        triggerMap.Add(trigger.ListenType, new List<WarTileTrigger>());

                    triggerMap[trigger.ListenType].Add(trigger);
                }
            }
        }
    }
}
