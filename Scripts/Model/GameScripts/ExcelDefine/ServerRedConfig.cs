using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ServerRedConfig : ConfigBase
    {
        /// <summary> 红点id * </summary>
        public int id;
        /// <summary> 红点类型  </summary>
        public int redtype;
        /// <summary> 客户端依赖的协议id  </summary>
        public List<int> clientctrlmessageid;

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
