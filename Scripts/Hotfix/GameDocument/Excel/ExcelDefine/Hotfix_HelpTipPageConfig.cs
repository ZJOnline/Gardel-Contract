using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HelpTipPageConfig : HotfixConfigBase
    {
        /// <summary> 唯一标识 * </summary>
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

        /// <summary> 待显示元素列表，按顺序显示  </summary>
        private bool isInit_contents;
        private List<List<int>> _contents;
        public List<List<int>> contents
        {
            get
            {
                if (!isInit_contents) { isInit_contents = true; _contents = GetIntList2("contents"); }
                return _contents;
            }
        }

        /// <summary> 备注  </summary>
        private bool isInit_description;
        private string _description;
        public string description
        {
            get
            {
                if (!isInit_description) { isInit_description = true; _description = GetString("description"); }
                return _description;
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
