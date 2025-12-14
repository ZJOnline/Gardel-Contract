using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Basement : HotfixConfigBase
    {
        /// <summary> 基地Id * </summary>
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

        /// <summary> 名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 形象id（PetSpineConfig)  </summary>
        private bool isInit_spineid;
        private int _spineid;
        public int spineid
        {
            get
            {
                if (!isInit_spineid) { isInit_spineid = true; _spineid = GetInt("spineid"); }
                return _spineid;
            }
        }

        /// <summary> 头像Id  </summary>
        private bool isInit_headid;
        private int _headid;
        public int headid
        {
            get
            {
                if (!isInit_headid) { isInit_headid = true; _headid = GetInt("headid"); }
                return _headid;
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
