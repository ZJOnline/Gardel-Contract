using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftEffect : ConfigBase
    {
        /// <summary> 矿id  </summary>
        public int id;
        /// <summary> 矿等级  </summary>
        public int level;
        /// <summary> 特效资源  </summary>
        public string res;
        /// <summary> 特效坐标（百分比）  </summary>
        public List<int> pos;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
