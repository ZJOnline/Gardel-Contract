using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class VoidStoneConfig : ConfigBase
    {
        /// <summary> 宝石id * </summary>
        public int id;
        /// <summary> 稀有度  </summary>
        public int rarity;
        /// <summary> 宝石等级  </summary>
        public int lv;
        /// <summary> 资源返还等级  </summary>
        public int resourcelv;
        /// <summary> 需要宠物等级  </summary>
        public int needpetlv;
        /// <summary> 属性类型(升级锁定属性时,会查找下一等级相同值的虚空宝石)  </summary>
        public int propertytype;
        /// <summary> 基础属性  </summary>
        public List<List<int>> properties;
        /// <summary> 升级消耗  </summary>
        public List<List<int>> upconsume;
        /// <summary> 转换消耗  </summary>
        public List<List<int>> changeconsume;
        /// <summary> 锁定消耗  </summary>
        public List<List<int>> lockconsume;
        /// <summary> icon  </summary>
        public string icon;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 介绍  </summary>
        public int desc;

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
