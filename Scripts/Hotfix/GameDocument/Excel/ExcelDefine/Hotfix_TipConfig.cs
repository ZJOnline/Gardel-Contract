using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TipConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private string _id;
        public string id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetString("id"); }
                return _id;
            }
        }

        /// <summary> 提示标题  </summary>
        private bool isInit_title;
        private int _title;
        public int title
        {
            get
            {
                if (!isInit_title) { isInit_title = true; _title = GetInt("title"); }
                return _title;
            }
        }

        /// <summary> 提示类容  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
            }
        }

        /// <summary> 介绍  </summary>
        private bool isInit_introduce;
        private string _introduce;
        public string introduce
        {
            get
            {
                if (!isInit_introduce) { isInit_introduce = true; _introduce = GetString("introduce"); }
                return _introduce;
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
