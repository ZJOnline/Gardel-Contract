using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetMissionDescription : HotfixConfigBase
    {
        /// <summary> 委托描述ID * </summary>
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

        /// <summary> 委托描述内容  </summary>
        private bool isInit_stringsourceid;
        private int _stringsourceid;
        public int stringsourceid
        {
            get
            {
                if (!isInit_stringsourceid) { isInit_stringsourceid = true; _stringsourceid = GetInt("stringsourceid"); }
                return _stringsourceid;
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
