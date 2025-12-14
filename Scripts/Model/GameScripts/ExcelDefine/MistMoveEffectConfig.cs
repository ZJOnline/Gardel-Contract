using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistMoveEffectConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 过期时间  </summary>
        public int expiretime;
        /// <summary> 加成数值  </summary>
        public List<List<int>> showadditionamount;
        /// <summary> UI特效预制件  </summary>
        public string effectprefab;
        /// <summary> 场景特效预制件  </summary>
        public string sceneeffect;
        /// <summary> 拖尾名称  </summary>
        public int name;
        /// <summary> 详细描述  </summary>
        public int description;
        /// <summary> 获得条件  </summary>
        public int qualify;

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
