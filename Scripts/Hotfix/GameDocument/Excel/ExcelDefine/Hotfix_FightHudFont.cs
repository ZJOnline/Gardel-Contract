using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightHudFont : HotfixConfigBase
    {
        /// <summary> 图片名 * </summary>
        private bool isInit_pic;
        private string _pic;
        public string pic
        {
            get
            {
                if (!isInit_pic) { isInit_pic = true; _pic = GetString("pic"); }
                return _pic;
            }
        }

        /// <summary> 编码  </summary>
        private bool isInit_code;
        private int _code;
        public int code
        {
            get
            {
                if (!isInit_code) { isInit_code = true; _code = GetInt("code"); }
                return _code;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pic":
					return pic;
				default:
					return null;
			}
		}
    }
}
