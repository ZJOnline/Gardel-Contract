using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarMapConfig : ConfigBase
    {
        /// <summary> 地图名字 * </summary>
        public string mapname;
        /// <summary> 地图宠物校正等级  </summary>
        public int petverifylevel;
        /// <summary> 体力最大上限  </summary>
        public int maxenergy;
        /// <summary> 地图常驻特效Prefab  </summary>
        public List<string> effectlist;
        /// <summary> 地图选择效果Z轴  </summary>
        public float selectz;
        /// <summary> 是否显示Boss格子圣水加成UI  </summary>
        public bool showholywaterbossplusui;
        /// <summary> 是否显示Boss格子远征币加成UI  </summary>
        public bool showwargoldbossplusui;
        /// <summary> 是否显示Boss格子开门资源加成UI  </summary>
        public bool shodoorpointbossplusui;
        /// <summary> 是否显示开门资源条UI  </summary>
        public bool showdoorpointbar;
        /// <summary> 玩法名称  </summary>
        public int name;
        /// <summary> 显示的奖励  </summary>
        public List<List<int>> showreward;
        /// <summary> 显示的背景图  </summary>
        public string backimage;
        /// <summary> 背景上的图片  </summary>
        public string titleimage;
        /// <summary> 规则说明  </summary>
        public int ruledesc;
        /// <summary> 规则说明图片  </summary>
        public List<string> ruleimage;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapname":
					return mapname;
				default:
					return null;
			}
		}
    }
}
