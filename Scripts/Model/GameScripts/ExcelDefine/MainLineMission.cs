using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineMission : ConfigBase
    {
        /// <summary> 章节Id * </summary>
        public int id;
        /// <summary> 章节资源  </summary>
        public string res;
        /// <summary> 类型  </summary>
        public int maptype;
        /// <summary> 奖励  </summary>
        public List<List<int>> rewards;
        /// <summary> 章节名字  </summary>
        public int title;
        /// <summary> 地图名称  </summary>
        public string mapname;
        /// <summary> 世界地图资源  </summary>
        public string worldmapres;
        /// <summary> 章节地图资源  </summary>
        public string mapres;
        /// <summary> 音效  </summary>
        public int audioid;
        /// <summary> 四格漫画Id  </summary>
        public int comics;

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
