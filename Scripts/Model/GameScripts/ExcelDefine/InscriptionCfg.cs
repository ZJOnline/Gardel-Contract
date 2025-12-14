using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class InscriptionCfg : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 图标  </summary>
        public string icon;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 铭文品质  </summary>
        public int rarity;
        /// <summary> 铭文类型  </summary>
        public int type;
        /// <summary> 提供属性  </summary>
        public List<List<int>> property;
        /// <summary> 提供buff  </summary>
        public List<int> buffdata;
        /// <summary> 铸刻消耗  </summary>
        public List<List<int>> equipconsume;
        /// <summary> 进阶概率(千分之)  </summary>
        public int probability;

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
