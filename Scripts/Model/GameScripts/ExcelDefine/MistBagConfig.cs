using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistBagConfig : ConfigBase
    {
        /// <summary> 资源袋id * </summary>
        public int bagid;
        /// <summary> 资源袋特效资源  </summary>
        public string bageffectprefab;
        /// <summary> 资源袋图标资源  </summary>
        public string bagicon;
        /// <summary> 资源袋图标缩放比例  </summary>
        public float scale;
        /// <summary> 资源袋类型 (0:金币 1:生命石 2:钻石 3:精炼石)  </summary>
        public int rewardtype;
        /// <summary> 资源数量  </summary>
        public int rewardcount;
        /// <summary> 资源进度值  </summary>
        public int bagprogress;
        /// <summary> 拾取时播放特效  </summary>
        public string takeeffect;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "bagid":
					return bagid;
				default:
					return null;
			}
		}
    }
}
