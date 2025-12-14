using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaClientRobot : HotfixConfigBase
    {
        /// <summary> 玩家组(1,2,3) * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 离开机器人数量  </summary>
        private bool isInit_leave_num;
        private List<List<int>> _leave_num;
        public List<List<int>> leave_num
        {
            get
            {
                if (!isInit_leave_num) { isInit_leave_num = true; _leave_num = GetIntList2("leave_num"); }
                return _leave_num;
            }
        }

        /// <summary> 离开到进入时间  </summary>
        private bool isInit_leave_to_enter_time;
        private List<List<int>> _leave_to_enter_time;
        public List<List<int>> leave_to_enter_time
        {
            get
            {
                if (!isInit_leave_to_enter_time) { isInit_leave_to_enter_time = true; _leave_to_enter_time = GetIntList2("leave_to_enter_time"); }
                return _leave_to_enter_time;
            }
        }

        /// <summary> 进入机器人数量  </summary>
        private bool isInit_enter_num;
        private List<List<int>> _enter_num;
        public List<List<int>> enter_num
        {
            get
            {
                if (!isInit_enter_num) { isInit_enter_num = true; _enter_num = GetIntList2("enter_num"); }
                return _enter_num;
            }
        }

        /// <summary> 进入到离开时间  </summary>
        private bool isInit_enter_to_leave_time;
        private List<List<int>> _enter_to_leave_time;
        public List<List<int>> enter_to_leave_time
        {
            get
            {
                if (!isInit_enter_to_leave_time) { isInit_enter_to_leave_time = true; _enter_to_leave_time = GetIntList2("enter_to_leave_time"); }
                return _enter_to_leave_time;
            }
        }

        /// <summary> 气泡内容(StringResRandom)  </summary>
        private bool isInit_chat_random_id;
        private List<List<int>> _chat_random_id;
        public List<List<int>> chat_random_id
        {
            get
            {
                if (!isInit_chat_random_id) { isInit_chat_random_id = true; _chat_random_id = GetIntList2("chat_random_id"); }
                return _chat_random_id;
            }
        }

        /// <summary> 气泡间隔时间  </summary>
        private bool isInit_chat_interval;
        private List<List<int>> _chat_interval;
        public List<List<int>> chat_interval
        {
            get
            {
                if (!isInit_chat_interval) { isInit_chat_interval = true; _chat_interval = GetIntList2("chat_interval"); }
                return _chat_interval;
            }
        }

        /// <summary> 气泡持续时间  </summary>
        private bool isInit_chat_duration;
        private List<List<int>> _chat_duration;
        public List<List<int>> chat_duration
        {
            get
            {
                if (!isInit_chat_duration) { isInit_chat_duration = true; _chat_duration = GetIntList2("chat_duration"); }
                return _chat_duration;
            }
        }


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
