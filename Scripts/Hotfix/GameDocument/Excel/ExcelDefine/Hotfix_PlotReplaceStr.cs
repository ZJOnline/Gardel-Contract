using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PlotReplaceStr : HotfixConfigBase
    {
        /// <summary> 剧情Id * </summary>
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

        /// <summary> 性别  </summary>
        private bool isInit_male;
        private int _male;
        public int male
        {
            get
            {
                if (!isInit_male) { isInit_male = true; _male = GetInt("male"); }
                return _male;
            }
        }

        /// <summary> 性别  </summary>
        private bool isInit_female;
        private int _female;
        public int female
        {
            get
            {
                if (!isInit_female) { isInit_female = true; _female = GetInt("female"); }
                return _female;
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
