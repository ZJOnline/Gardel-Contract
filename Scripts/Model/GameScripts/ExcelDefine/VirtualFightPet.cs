using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class VirtualFightPet : ConfigBase
    {
        /// <summary> 纯客户端战斗宠物Id * </summary>
        public int id;
        /// <summary> 对应宠物配置  </summary>
        public int petcfgid;
        /// <summary>
        ///上阵时间+上阵坐标
        ///{时间,x坐标,z坐标}
        /// </summary>
        public List<float> triggerparam;
        /// <summary>
        ///上阵朝向
        ///0:自动（己方朝右，敌方朝左）
        ///1：朝右
        ///2：朝左
        /// </summary>
        public int facedir;
        /// <summary> 属性  </summary>
        public List<List<int>> properties;
        /// <summary> 技能  </summary>
        public List<int> skills;
        /// <summary> 等级  </summary>
        public int level;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 宠物范围半径  </summary>
        public float rangeradias;
        /// <summary> 宠物受击点高度  </summary>
        public float hitpos;
        /// <summary> 出生配置Id  </summary>
        public int bornid;
        /// <summary> 死亡配置Id  </summary>
        public int deathid;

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
