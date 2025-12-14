using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineEpisodeNodeConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 显示的名称  </summary>
        public int showname;
        /// <summary> 显示的图片  </summary>
        public string showimage;
        /// <summary> 位置x  </summary>
        public float x;
        /// <summary> y  </summary>
        public float y;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 奖励  </summary>
        public List<List<int>> showreward;
        /// <summary> 前剧情  </summary>
        public List<int> beforeplot;
        /// <summary> 阵容  </summary>
        public int fightmakeid;
        /// <summary> 后剧情  </summary>
        public List<int> laterplot;
        /// <summary> 剧情回顾起始Id  </summary>
        public int reviewplot;
        /// <summary> 助阵宠物池  </summary>
        public List<int> helppetpool;
        /// <summary> 可选助阵宠物个数  </summary>
        public int helppetnum;
        /// <summary> 玩家预设技能id  </summary>
        public List<List<int>> playerskill;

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
