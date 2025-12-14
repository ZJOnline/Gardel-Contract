using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingPoint : HotfixConfigBase
    {
        /// <summary> 节点数据 * </summary>
        private bool isInit_pointid;
        private int _pointid;
        public int pointid
        {
            get
            {
                if (!isInit_pointid) { isInit_pointid = true; _pointid = GetInt("pointid"); }
                return _pointid;
            }
        }

        /// <summary> 所属地图  </summary>
        private bool isInit_mapid;
        private int _mapid;
        public int mapid
        {
            get
            {
                if (!isInit_mapid) { isInit_mapid = true; _mapid = GetInt("mapid"); }
                return _mapid;
            }
        }

        /// <summary> 子节点ID  </summary>
        private bool isInit_childnode;
        private List<int> _childnode;
        public List<int> childnode
        {
            get
            {
                if (!isInit_childnode) { isInit_childnode = true; _childnode = GetIntList("childnode"); }
                return _childnode;
            }
        }

        /// <summary> 节点位置  </summary>
        private bool isInit_position;
        private List<int> _position;
        public List<int> position
        {
            get
            {
                if (!isInit_position) { isInit_position = true; _position = GetIntList("position"); }
                return _position;
            }
        }

        /// <summary> 节点类型  </summary>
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

        /// <summary> 怪物配置  </summary>
        private bool isInit_fightmakeid;
        private List<int> _fightmakeid;
        public List<int> fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetIntList("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 奖励配置  </summary>
        private bool isInit_awards;
        private List<int> _awards;
        public List<int> awards
        {
            get
            {
                if (!isInit_awards) { isInit_awards = true; _awards = GetIntList("awards"); }
                return _awards;
            }
        }

        /// <summary> 积分配置  </summary>
        private bool isInit_jifen;
        private List<int> _jifen;
        public List<int> jifen
        {
            get
            {
                if (!isInit_jifen) { isInit_jifen = true; _jifen = GetIntList("jifen"); }
                return _jifen;
            }
        }

        /// <summary> 前置关卡  </summary>
        private bool isInit_prepoint;
        private List<List<int>> _prepoint;
        public List<List<int>> prepoint
        {
            get
            {
                if (!isInit_prepoint) { isInit_prepoint = true; _prepoint = GetIntList2("prepoint"); }
                return _prepoint;
            }
        }

        /// <summary> 阶段(对应商店商品的阶段字段)  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 节点层数阶段  </summary>
        private bool isInit_pointlevel;
        private int _pointlevel;
        public int pointlevel
        {
            get
            {
                if (!isInit_pointlevel) { isInit_pointlevel = true; _pointlevel = GetInt("pointlevel"); }
                return _pointlevel;
            }
        }

        /// <summary> 分支组  </summary>
        private bool isInit_pointgroup;
        private int _pointgroup;
        public int pointgroup
        {
            get
            {
                if (!isInit_pointgroup) { isInit_pointgroup = true; _pointgroup = GetInt("pointgroup"); }
                return _pointgroup;
            }
        }

        /// <summary> 触发羁绊点  </summary>
        private bool isInit_changepoint;
        private List<int> _changepoint;
        public List<int> changepoint
        {
            get
            {
                if (!isInit_changepoint) { isInit_changepoint = true; _changepoint = GetIntList("changepoint"); }
                return _changepoint;
            }
        }

        /// <summary> 福利商店  </summary>
        private bool isInit_fulishop;
        private int _fulishop;
        public int fulishop
        {
            get
            {
                if (!isInit_fulishop) { isInit_fulishop = true; _fulishop = GetInt("fulishop"); }
                return _fulishop;
            }
        }

        /// <summary> 对话条件  </summary>
        private bool isInit_saycondition;
        private List<List<int>> _saycondition;
        public List<List<int>> saycondition
        {
            get
            {
                if (!isInit_saycondition) { isInit_saycondition = true; _saycondition = GetIntList2("saycondition"); }
                return _saycondition;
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

        /// <summary> npc  </summary>
        private bool isInit_npc;
        private int _npc;
        public int npc
        {
            get
            {
                if (!isInit_npc) { isInit_npc = true; _npc = GetInt("npc"); }
                return _npc;
            }
        }

        /// <summary> 血量怪积分次数配置  </summary>
        private bool isInit_bloodmonster;
        private List<int> _bloodmonster;
        public List<int> bloodmonster
        {
            get
            {
                if (!isInit_bloodmonster) { isInit_bloodmonster = true; _bloodmonster = GetIntList("bloodmonster"); }
                return _bloodmonster;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pointid":
					return pointid;
				default:
					return null;
			}
		}
    }
}
