using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistWorldMapConfig : ConfigBase
    {
        /// <summary> 地图ID * </summary>
        public int mapid;
        /// <summary> 地图规则  </summary>
        public int maprule;
        /// <summary> 地图等级  </summary>
        public int level;
        /// <summary> 地图别名  </summary>
        public int mapname;
        /// <summary> 推荐战力  </summary>
        public int battlepower;
        /// <summary> 地图瓦片预设 * </summary>
        public string maptileprefab;
        /// <summary> 地图大小  </summary>
        public List<int> mapsize;
        /// <summary> 安全区域  </summary>
        public List<int> saferegion;
        /// <summary> 地图宝箱列表(品质)  </summary>
        public List<int> boxlootlist;
        /// <summary> MistRuleUI表Id  </summary>
        public int mistruleid;
        /// <summary> 加载界面背景  </summary>
        public string loadingbg;
        /// <summary> 加载界面描述图片  </summary>
        public string loadingdescimg;
        /// <summary> 加载界面随机Tips  </summary>
        public int loadingrandomtipid;
        /// <summary> 小地图传送阵配置  </summary>
        public List<List<int>> teleporterlist;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				case "maptileprefab":
					return maptileprefab;
				default:
					return null;
			}
		}
    }
}
