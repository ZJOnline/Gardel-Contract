using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArtifactConfig : ConfigBase
    {
        /// <summary> 神器ID * </summary>
        public int key;
        /// <summary> 关联玩家技能ID  </summary>
        public int playerskillid;
        /// <summary> 强化点位配置ID  </summary>
        public List<int> enhancepointid;
        /// <summary> 神器升星配置ID  </summary>
        public List<int> starconfgid;
        /// <summary> 神器美术效果预制件名称  </summary>
        public string artprefabname;
        /// <summary> 神器名称  </summary>
        public int name;
        /// <summary> 神器图标资源(选中)  </summary>
        public string iconres_selected;
        /// <summary> 神器图标资源(未选中)  </summary>
        public string iconres_unselected;
        /// <summary> 神器天赋  </summary>
        public List<List<int>> talent;
        /// <summary> 神器icon  </summary>
        public string icon;
        /// <summary> 神器图鉴icon  </summary>
        public string mapicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
