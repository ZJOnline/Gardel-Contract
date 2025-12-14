using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistScheduleConfig : HotfixConfigBase
    {
        /// <summary> 事件类型 * </summary>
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

        /// <summary> 结束生成小地图显示对象  </summary>
        private bool isInit_showinminimapwhenclosing;
        private List<int> _showinminimapwhenclosing;
        public List<int> showinminimapwhenclosing
        {
            get
            {
                if (!isInit_showinminimapwhenclosing) { isInit_showinminimapwhenclosing = true; _showinminimapwhenclosing = GetIntList("showinminimapwhenclosing"); }
                return _showinminimapwhenclosing;
            }
        }

        /// <summary> 事件名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 事件描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
            }
        }

        /// <summary> 事件奖励展示  </summary>
        private bool isInit_rewards;
        private List<List<int>> _rewards;
        public List<List<int>> rewards
        {
            get
            {
                if (!isInit_rewards) { isInit_rewards = true; _rewards = GetIntList2("rewards"); }
                return _rewards;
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
