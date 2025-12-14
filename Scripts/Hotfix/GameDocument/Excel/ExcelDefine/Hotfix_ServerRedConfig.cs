using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ServerRedConfig : HotfixConfigBase
    {
        /// <summary> 红点id * </summary>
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

        /// <summary> 红点类型  </summary>
        private bool isInit_redtype;
        private int _redtype;
        public int redtype
        {
            get
            {
                if (!isInit_redtype) { isInit_redtype = true; _redtype = GetInt("redtype"); }
                return _redtype;
            }
        }

        /// <summary> 客户端依赖的协议id  </summary>
        private bool isInit_clientctrlmessageid;
        private List<int> _clientctrlmessageid;
        public List<int> clientctrlmessageid
        {
            get
            {
                if (!isInit_clientctrlmessageid) { isInit_clientctrlmessageid = true; _clientctrlmessageid = GetIntList("clientctrlmessageid"); }
                return _clientctrlmessageid;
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
