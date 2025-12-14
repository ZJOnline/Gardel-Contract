using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TeamPosition : ConfigBase
    {
        /// <summary> 小队位置编号 * </summary>
        public int positionid;
        /// <summary> 解锁主线节点  </summary>
        public int unlocklv;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "positionid":
					return positionid;
				default:
					return null;
			}
		}
    }
}
