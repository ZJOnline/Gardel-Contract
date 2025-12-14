using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistDynamicBtn : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 按钮文字  </summary>
        private bool isInit_btnword;
        private int _btnword;
        public int btnword
        {
            get
            {
                if (!isInit_btnword) { isInit_btnword = true; _btnword = GetInt("btnword"); }
                return _btnword;
            }
        }

        /// <summary> 按钮图片名  </summary>
        private bool isInit_btnimg;
        private string _btnimg;
        public string btnimg
        {
            get
            {
                if (!isInit_btnimg) { isInit_btnimg = true; _btnimg = GetString("btnimg"); }
                return _btnimg;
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
