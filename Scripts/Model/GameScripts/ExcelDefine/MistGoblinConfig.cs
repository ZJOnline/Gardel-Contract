using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistGoblinConfig : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 快速逃跑随机点  </summary>
        public List<List<int>> escapepos;
        /// <summary> 待机气泡  </summary>
        public int idleword;
        /// <summary> 逃跑气泡  </summary>
        public int escapeword;
        /// <summary> 捕获气泡  </summary>
        public int deadword;
        /// <summary> 快速逃跑气泡  </summary>
        public int quickescapeword;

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
