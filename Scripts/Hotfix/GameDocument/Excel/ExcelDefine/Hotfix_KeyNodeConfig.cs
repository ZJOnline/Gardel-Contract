using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_KeyNodeConfig : HotfixConfigBase
    {
        /// <summary> 关键节点id * </summary>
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

        /// <summary> 主线节点  </summary>
        private bool isInit_mainlinenodeid;
        private int _mainlinenodeid;
        public int mainlinenodeid
        {
            get
            {
                if (!isInit_mainlinenodeid) { isInit_mainlinenodeid = true; _mainlinenodeid = GetInt("mainlinenodeid"); }
                return _mainlinenodeid;
            }
        }

        /// <summary> 完成奖励  </summary>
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

        /// <summary> 任务id  </summary>
        private bool isInit_missionids;
        private List<int> _missionids;
        public List<int> missionids
        {
            get
            {
                if (!isInit_missionids) { isInit_missionids = true; _missionids = GetIntList("missionids"); }
                return _missionids;
            }
        }

        /// <summary> 任务图片  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 任务背景描述  </summary>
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

        /// <summary> 目标提示  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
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

        /// <summary> 剧情回顾  </summary>
        private bool isInit_plotreview;
        private int _plotreview;
        public int plotreview
        {
            get
            {
                if (!isInit_plotreview) { isInit_plotreview = true; _plotreview = GetInt("plotreview"); }
                return _plotreview;
            }
        }

        /// <summary> 标题名字  </summary>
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

        /// <summary> 奖励icon  </summary>
        private bool isInit_rewardicon;
        private int _rewardicon;
        public int rewardicon
        {
            get
            {
                if (!isInit_rewardicon) { isInit_rewardicon = true; _rewardicon = GetInt("rewardicon"); }
                return _rewardicon;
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
