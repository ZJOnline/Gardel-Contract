using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TeamPosition : HotfixConfigBase
    {
        /// <summary> 小队位置编号 * </summary>
        private bool isInit_positionid;
        private int _positionid;
        public int positionid
        {
            get
            {
                if (!isInit_positionid) { isInit_positionid = true; _positionid = GetInt("positionid"); }
                return _positionid;
            }
        }

        /// <summary> 解锁主线节点  </summary>
        private bool isInit_unlocklv;
        private int _unlocklv;
        public int unlocklv
        {
            get
            {
                if (!isInit_unlocklv) { isInit_unlocklv = true; _unlocklv = GetInt("unlocklv"); }
                return _unlocklv;
            }
        }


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
