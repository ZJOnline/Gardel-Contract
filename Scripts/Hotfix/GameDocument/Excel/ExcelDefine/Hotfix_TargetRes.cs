using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TargetRes : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 功能名称  </summary>
        private bool isInit_functionname;
        private int _functionname;
        public int functionname
        {
            get
            {
                if (!isInit_functionname) { isInit_functionname = true; _functionname = GetInt("functionname"); }
                return _functionname;
            }
        }

        /// <summary> 功能图片  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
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
