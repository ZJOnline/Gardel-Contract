using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Item : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 物品名称  </summary>
        public int name;
        /// <summary> 物品品质  </summary>
        public int quality;
        /// <summary> 资源名称  </summary>
        public string icon;
        /// <summary> 道具提示  </summary>
        public int tips;
        /// <summary> 物品描述  </summary>
        public int desc_tips;
        /// <summary> 快速道具时间标签  </summary>
        public int desc_time;
        /// <summary> 是否可使用  </summary>
        public bool usable;
        /// <summary> 必得奖励  </summary>
        public List<List<int>> mustreward;
        /// <summary> 参数名  </summary>
        public string paramname;
        /// <summary> 详细参数  </summary>
        public List<List<int>> paramstr;
        /// <summary> 随机奖励  </summary>
        public List<List<int>> randomrewards;
        /// <summary> 是否可贩卖  </summary>
        public bool salable;
        /// <summary> 贩卖可获得  </summary>
        public List<List<int>> gainaftersell;
        /// <summary> 特殊类型  </summary>
        public int specialtype;
        /// <summary> 道具使用等级  </summary>
        public int useneedlv;
        /// <summary> 是否带高级角标  </summary>
        public bool isusecorner;
        /// <summary> 是否显示宝箱内容  </summary>
        public bool isshowtreasurechest;
        /// <summary> 使用消耗道具(优先消耗前面的道具)  </summary>
        public List<List<int>> usecostitem;
        /// <summary> 道具每日使用次数限制  </summary>
        public int dailyusetimeslimit;
        /// <summary> 盲盒标题图  </summary>
        public string blindtitleimg;
        /// <summary> 宝箱层数  </summary>
        public int layer;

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
