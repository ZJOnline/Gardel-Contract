using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistOptionalBoxConfig : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 可选列表  </summary>
        private bool isInit_optionallist;
        private List<List<int>> _optionallist;
        public List<List<int>> optionallist
        {
            get
            {
                if (!isInit_optionallist) { isInit_optionallist = true; _optionallist = GetIntList2("optionallist"); }
                return _optionallist;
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
