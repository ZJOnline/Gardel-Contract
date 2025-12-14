using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArenaLeague : ConfigBase
    {
        /// <summary> 联赛 * </summary>
        public int id;
        /// <summary> 联赛名字  </summary>
        public int name;
        /// <summary> 开始段位  </summary>
        public int startdan;
        /// <summary> 结束段位  </summary>
        public int enddan;
        /// <summary> 可使用小队数量以及宠物个数  </summary>
        public List<List<int>> canuseteamnumandpetcount;
        /// <summary> 联赛提示文字  </summary>
        public int tip;
        /// <summary> 解锁提示文字  </summary>
        public int locktip;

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
