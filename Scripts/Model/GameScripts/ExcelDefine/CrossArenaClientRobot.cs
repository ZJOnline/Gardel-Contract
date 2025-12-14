using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaClientRobot : ConfigBase
    {
        /// <summary> 玩家组(1,2,3) * </summary>
        public int id;
        /// <summary> 离开机器人数量  </summary>
        public List<List<int>> leave_num;
        /// <summary> 离开到进入时间  </summary>
        public List<List<int>> leave_to_enter_time;
        /// <summary> 进入机器人数量  </summary>
        public List<List<int>> enter_num;
        /// <summary> 进入到离开时间  </summary>
        public List<List<int>> enter_to_leave_time;
        /// <summary> 气泡内容(StringResRandom)  </summary>
        public List<List<int>> chat_random_id;
        /// <summary> 气泡间隔时间  </summary>
        public List<List<int>> chat_interval;
        /// <summary> 气泡持续时间  </summary>
        public List<List<int>> chat_duration;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
