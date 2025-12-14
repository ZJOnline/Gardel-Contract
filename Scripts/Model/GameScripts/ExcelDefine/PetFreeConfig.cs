using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetFreeConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 放生类型  </summary>
        public int freetype;
        /// <summary> 宠物等级  </summary>
        public int lvl;
        /// <summary> 解除契约奖励  </summary>
        public List<List<int>> rewardbylvl;
        /// <summary> 重订契约奖励  </summary>
        public List<List<int>> reorderbylvl;
        /// <summary> 核心魔灵解除契约奖励  </summary>
        public List<List<int>> petcorereward;
        /// <summary> 核心魔灵重订契约奖励  </summary>
        public List<List<int>> petcorereorder;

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
