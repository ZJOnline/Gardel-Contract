using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetGemConfigAdvance : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public string id;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 宝石类型  </summary>
        public int gemtype;
        /// <summary> 宝石星级  </summary>
        public int star;
        /// <summary> 基础附加属性  </summary>
        public List<List<int>> advanceproperties;
        /// <summary> 进阶资源消耗  </summary>
        public List<List<int>> advancesourceconsume;
        /// <summary> 进阶宝石消耗  </summary>
        public List<List<int>> advancegemconsume;
        /// <summary> 宝石出售（还原）  </summary>
        public List<List<int>> gemsale;
        /// <summary> （还原）宝石出售消耗（降阶）  </summary>
        public List<int> gemsaleconsume;
        /// <summary> 出售宝石获得  </summary>
        public List<List<int>> gemsellreward;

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
