using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingPoint : ConfigBase
    {
        /// <summary> 节点数据 * </summary>
        public int pointid;
        /// <summary> 所属地图  </summary>
        public int mapid;
        /// <summary> 子节点ID  </summary>
        public List<int> childnode;
        /// <summary> 节点位置  </summary>
        public List<int> position;
        /// <summary> 节点类型  </summary>
        public int type;
        /// <summary> 怪物配置  </summary>
        public List<int> fightmakeid;
        /// <summary> 奖励配置  </summary>
        public List<int> awards;
        /// <summary> 积分配置  </summary>
        public List<int> jifen;
        /// <summary> 前置关卡  </summary>
        public List<List<int>> prepoint;
        /// <summary> 阶段(对应商店商品的阶段字段)  </summary>
        public int level;
        /// <summary> 节点层数阶段  </summary>
        public int pointlevel;
        /// <summary> 分支组  </summary>
        public int pointgroup;
        /// <summary> 触发羁绊点  </summary>
        public List<int> changepoint;
        /// <summary> 福利商店  </summary>
        public int fulishop;
        /// <summary> 对话条件  </summary>
        public List<List<int>> saycondition;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> npc  </summary>
        public int npc;
        /// <summary> 血量怪积分次数配置  </summary>
        public List<int> bloodmonster;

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
