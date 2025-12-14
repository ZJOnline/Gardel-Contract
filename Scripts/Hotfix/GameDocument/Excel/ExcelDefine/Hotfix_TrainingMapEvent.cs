using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingMapEvent : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 提示内容  </summary>
        private bool isInit_tips;
        private int _tips;
        public int tips
        {
            get
            {
                if (!isInit_tips) { isInit_tips = true; _tips = GetInt("tips"); }
                return _tips;
            }
        }

        /// <summary> 选项奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
            }
        }

        /// <summary> 后续事件  </summary>
        private bool isInit_events;
        private List<int> _events;
        public List<int> events
        {
            get
            {
                if (!isInit_events) { isInit_events = true; _events = GetIntList("events"); }
                return _events;
            }
        }

        /// <summary> 选项按钮  </summary>
        private bool isInit_btntext;
        private int _btntext;
        public int btntext
        {
            get
            {
                if (!isInit_btntext) { isInit_btntext = true; _btntext = GetInt("btntext"); }
                return _btntext;
            }
        }

        /// <summary> NPC头像  </summary>
        private bool isInit_npcheadimg;
        private string _npcheadimg;
        public string npcheadimg
        {
            get
            {
                if (!isInit_npcheadimg) { isInit_npcheadimg = true; _npcheadimg = GetString("npcheadimg"); }
                return _npcheadimg;
            }
        }

        /// <summary> NPC名字  </summary>
        private bool isInit_npcname;
        private int _npcname;
        public int npcname
        {
            get
            {
                if (!isInit_npcname) { isInit_npcname = true; _npcname = GetInt("npcname"); }
                return _npcname;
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
