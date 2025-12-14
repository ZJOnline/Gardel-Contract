using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineCheckPointDesc : HotfixConfigBase
    {
        /// <summary> 关卡Id * </summary>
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

        /// <summary> 关卡所属章节  </summary>
        private bool isInit_mainlinemissionid;
        private int _mainlinemissionid;
        public int mainlinemissionid
        {
            get
            {
                if (!isInit_mainlinemissionid) { isInit_mainlinemissionid = true; _mainlinemissionid = GetInt("mainlinemissionid"); }
                return _mainlinemissionid;
            }
        }

        /// <summary> 关卡标题  </summary>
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

        /// <summary> 关卡内节点  </summary>
        private bool isInit_nodelist;
        private List<int> _nodelist;
        public List<int> nodelist
        {
            get
            {
                if (!isInit_nodelist) { isInit_nodelist = true; _nodelist = GetIntList("nodelist"); }
                return _nodelist;
            }
        }

        /// <summary> 完成奖励  </summary>
        private bool isInit_finishedreward;
        private int _finishedreward;
        public int finishedreward
        {
            get
            {
                if (!isInit_finishedreward) { isInit_finishedreward = true; _finishedreward = GetInt("finishedreward"); }
                return _finishedreward;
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
