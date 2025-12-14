using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HelpConfig : HotfixConfigBase
    {
        /// <summary> 帮助名字 * </summary>
        private bool isInit_name;
        private string _name;
        public string name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetString("name"); }
                return _name;
            }
        }

        /// <summary> 帮助内容  </summary>
        private bool isInit_content;
        private int _content;
        public int content
        {
            get
            {
                if (!isInit_content) { isInit_content = true; _content = GetInt("content"); }
                return _content;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "name":
					return name;
				default:
					return null;
			}
		}
    }
}
