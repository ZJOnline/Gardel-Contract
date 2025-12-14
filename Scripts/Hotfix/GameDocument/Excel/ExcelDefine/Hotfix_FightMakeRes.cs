using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightMakeRes : HotfixConfigBase
    {
        /// <summary> 副本id * </summary>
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

        /// <summary> 显示  </summary>
        private bool isInit_headicon;
        private string _headicon;
        public string headicon
        {
            get
            {
                if (!isInit_headicon) { isInit_headicon = true; _headicon = GetString("headicon"); }
                return _headicon;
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
