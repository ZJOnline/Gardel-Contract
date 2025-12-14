using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftConfig : HotfixConfigBase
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

        /// <summary> 事件对应文字介绍id(0是占位用,不用改)  </summary>
        private bool isInit_eventdesc;
        private List<int> _eventdesc;
        public List<int> eventdesc
        {
            get
            {
                if (!isInit_eventdesc) { isInit_eventdesc = true; _eventdesc = GetIntList("eventdesc"); }
                return _eventdesc;
            }
        }

        /// <summary> 购买刷新次数消耗  </summary>
        private bool isInit_refreshbuyconsume;
        private List<int> _refreshbuyconsume;
        public List<int> refreshbuyconsume
        {
            get
            {
                if (!isInit_refreshbuyconsume) { isInit_refreshbuyconsume = true; _refreshbuyconsume = GetIntList("refreshbuyconsume"); }
                return _refreshbuyconsume;
            }
        }

        /// <summary> 购买偷取次数消耗  </summary>
        private bool isInit_stealbuyconsume;
        private List<int> _stealbuyconsume;
        public List<int> stealbuyconsume
        {
            get
            {
                if (!isInit_stealbuyconsume) { isInit_stealbuyconsume = true; _stealbuyconsume = GetIntList("stealbuyconsume"); }
                return _stealbuyconsume;
            }
        }

        /// <summary> 每日偷取次数(基础)  </summary>
        private bool isInit_canstealtime;
        private int _canstealtime;
        public int canstealtime
        {
            get
            {
                if (!isInit_canstealtime) { isInit_canstealtime = true; _canstealtime = GetInt("canstealtime"); }
                return _canstealtime;
            }
        }

        /// <summary> 世界地图每日刷新次数(基础)  </summary>
        private bool isInit_worldmaprefreshtime;
        private int _worldmaprefreshtime;
        public int worldmaprefreshtime
        {
            get
            {
                if (!isInit_worldmaprefreshtime) { isInit_worldmaprefreshtime = true; _worldmaprefreshtime = GetInt("worldmaprefreshtime"); }
                return _worldmaprefreshtime;
            }
        }

        /// <summary> 预设留言  </summary>
        private bool isInit_messgeid;
        private List<int> _messgeid;
        public List<int> messgeid
        {
            get
            {
                if (!isInit_messgeid) { isInit_messgeid = true; _messgeid = GetIntList("messgeid"); }
                return _messgeid;
            }
        }

        /// <summary> 不同种族魔灵驻守介绍(第一条是没有驻守情况)  </summary>
        private bool isInit_pettypedesc;
        private List<int> _pettypedesc;
        public List<int> pettypedesc
        {
            get
            {
                if (!isInit_pettypedesc) { isInit_pettypedesc = true; _pettypedesc = GetIntList("pettypedesc"); }
                return _pettypedesc;
            }
        }

        /// <summary> 魔灵驻守需要的矿区等级  </summary>
        private bool isInit_defendpetneedriftlv;
        private int _defendpetneedriftlv;
        public int defendpetneedriftlv
        {
            get
            {
                if (!isInit_defendpetneedriftlv) { isInit_defendpetneedriftlv = true; _defendpetneedriftlv = GetInt("defendpetneedriftlv"); }
                return _defendpetneedriftlv;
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
