using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 事件对应文字介绍id(0是占位用,不用改)  </summary>
        public List<int> eventdesc;
        /// <summary> 购买刷新次数消耗  </summary>
        public List<int> refreshbuyconsume;
        /// <summary> 购买偷取次数消耗  </summary>
        public List<int> stealbuyconsume;
        /// <summary> 每日偷取次数(基础)  </summary>
        public int canstealtime;
        /// <summary> 世界地图每日刷新次数(基础)  </summary>
        public int worldmaprefreshtime;
        /// <summary> 预设留言  </summary>
        public List<int> messgeid;
        /// <summary> 不同种族魔灵驻守介绍(第一条是没有驻守情况)  </summary>
        public List<int> pettypedesc;
        /// <summary> 魔灵驻守需要的矿区等级  </summary>
        public int defendpetneedriftlv;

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
