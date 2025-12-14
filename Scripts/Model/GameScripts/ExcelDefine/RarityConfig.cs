using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RarityConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int key;
        /// <summary> 战斗血条品质图片  </summary>
        public string fighticon;
        /// <summary> 是否是高阶  </summary>
        public bool ishigh;
        /// <summary> 背景图片  </summary>
        public string bgicon;
        /// <summary> 名字颜色  </summary>
        public string namecolor;
        /// <summary> 宠物品质标签名  </summary>
        public int tag;
        /// <summary>   </summary>
        public string tagicon;
        /// <summary> 有光的品质图片  </summary>
        public string haloicon;
        /// <summary> 钻石形状的品质图片  </summary>
        public string diammonicon;
        /// <summary> 气泡  </summary>
        public string bubblebg;
        /// <summary> 可变icon  </summary>
        public string uncertainicon;
        /// <summary> 抽卡背景  </summary>
        public string drawcardbg;
        /// <summary> 训练营卡包名字  </summary>
        public int trainpackname;
        /// <summary> 核心魔灵装饰物  </summary>
        public string petcoredecoration;
        /// <summary> 核心魔灵背景  </summary>
        public string petcorebg;
        /// <summary> 非核心魔灵背景  </summary>
        public string nopetcorebg;
        /// <summary> 魔灵碎片图片  </summary>
        public string fragmenticon;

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
