using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineNodeSpecial : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 节点类型  </summary>
        private bool isInit_nodetype;
        private int _nodetype;
        public int nodetype
        {
            get
            {
                if (!isInit_nodetype) { isInit_nodetype = true; _nodetype = GetInt("nodetype"); }
                return _nodetype;
            }
        }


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
