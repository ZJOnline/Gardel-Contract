using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewForeignInvasionBuildingsConfig : ConfigBase
    {
        /// <summary> 建筑ID * </summary>
        public int buildingid;
        /// <summary> 解放奖励  </summary>
        public List<List<int>> freerewards;
        /// <summary> 战斗场景  </summary>
        public int fightmake;
        /// <summary> 陨石大小  </summary>
        public float stonesize;
        /// <summary> 陨石延迟时间  </summary>
        public float delaytime;
        /// <summary> 陨石的爆炸位置  </summary>
        public float y;
        /// <summary> 加载火的预制件名称  </summary>
        public string firename;
        /// <summary> 火的位置  </summary>
        public float firey;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "buildingid":
					return buildingid;
				default:
					return null;
			}
		}
    }
}
