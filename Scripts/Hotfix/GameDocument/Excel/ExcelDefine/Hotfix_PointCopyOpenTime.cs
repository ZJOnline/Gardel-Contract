using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PointCopyOpenTime : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 开始时间  </summary>
        private bool isInit_starttime;
        private List<int> _starttime;
        public List<int> starttime
        {
            get
            {
                if (!isInit_starttime) { isInit_starttime = true; _starttime = GetIntList("starttime"); }
                return _starttime;
            }
        }

        /// <summary> 结束时间  </summary>
        private bool isInit_endtime;
        private List<int> _endtime;
        public List<int> endtime
        {
            get
            {
                if (!isInit_endtime) { isInit_endtime = true; _endtime = GetIntList("endtime"); }
                return _endtime;
            }
        }

        /// <summary> 副本任务列  </summary>
        private bool isInit_fightlist;
        private List<int> _fightlist;
        public List<int> fightlist
        {
            get
            {
                if (!isInit_fightlist) { isInit_fightlist = true; _fightlist = GetIntList("fightlist"); }
                return _fightlist;
            }
        }

        /// <summary> 积分任务列  </summary>
        private bool isInit_pointlist;
        private List<int> _pointlist;
        public List<int> pointlist
        {
            get
            {
                if (!isInit_pointlist) { isInit_pointlist = true; _pointlist = GetIntList("pointlist"); }
                return _pointlist;
            }
        }

        /// <summary> 介绍  </summary>
        private bool isInit_describ;
        private int _describ;
        public int describ
        {
            get
            {
                if (!isInit_describ) { isInit_describ = true; _describ = GetInt("describ"); }
                return _describ;
            }
        }

        /// <summary> 名称  </summary>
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

        /// <summary> 展示宠物形象ID  </summary>
        private bool isInit_showpetid;
        private int _showpetid;
        public int showpetid
        {
            get
            {
                if (!isInit_showpetid) { isInit_showpetid = true; _showpetid = GetInt("showpetid"); }
                return _showpetid;
            }
        }

        /// <summary> 门票掉落  </summary>
        private bool isInit_dropticket;
        private List<int> _dropticket;
        public List<int> dropticket
        {
            get
            {
                if (!isInit_dropticket) { isInit_dropticket = true; _dropticket = GetIntList("dropticket"); }
                return _dropticket;
            }
        }

        /// <summary> 副本额外文字描述(支持图片格式 ::图片名::)  </summary>
        private bool isInit_extratext;
        private int _extratext;
        public int extratext
        {
            get
            {
                if (!isInit_extratext) { isInit_extratext = true; _extratext = GetInt("extratext"); }
                return _extratext;
            }
        }

        /// <summary> 副本掉落奖励展示  </summary>
        private bool isInit_showreward;
        private int _showreward;
        public int showreward
        {
            get
            {
                if (!isInit_showreward) { isInit_showreward = true; _showreward = GetInt("showreward"); }
                return _showreward;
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
