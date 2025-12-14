using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_QuickChat : HotfixConfigBase
    {
        /// <summary> 快速聊天配置 * </summary>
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

        /// <summary> 配置对应语言  </summary>
        private bool isInit_stringresid;
        private int _stringresid;
        public int stringresid
        {
            get
            {
                if (!isInit_stringresid) { isInit_stringresid = true; _stringresid = GetInt("stringresid"); }
                return _stringresid;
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
