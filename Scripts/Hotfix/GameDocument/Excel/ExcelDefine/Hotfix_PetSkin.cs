using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkin : HotfixConfigBase
    {
        /// <summary> 标识 * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 宠物模型Id  </summary>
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

        /// <summary> 显示头像  </summary>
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
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
