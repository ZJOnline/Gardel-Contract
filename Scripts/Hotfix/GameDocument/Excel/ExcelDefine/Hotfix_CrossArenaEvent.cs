using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaEvent : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 执行类型  </summary>
        private bool isInit_exetype;
        private int _exetype;
        public int exetype
        {
            get
            {
                if (!isInit_exetype) { isInit_exetype = true; _exetype = GetInt("exetype"); }
                return _exetype;
            }
        }

        /// <summary> 战斗ID  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_award;
        private List<List<int>> _award;
        public List<List<int>> award
        {
            get
            {
                if (!isInit_award) { isInit_award = true; _award = GetIntList2("award"); }
                return _award;
            }
        }

        /// <summary> 奖励2（二选一奖励）  </summary>
        private bool isInit_award2;
        private List<List<int>> _award2;
        public List<List<int>> award2
        {
            get
            {
                if (!isInit_award2) { isInit_award2 = true; _award2 = GetIntList2("award2"); }
                return _award2;
            }
        }

        /// <summary> 事件标题  </summary>
        private bool isInit_title;
        private int _title;
        public int title
        {
            get
            {
                if (!isInit_title) { isInit_title = true; _title = GetInt("title"); }
                return _title;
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
