using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaCpDifficultyConfig : HotfixConfigBase
    {
        /// <summary> 难度等级 * </summary>
        private bool isInit_lvl;
        private int _lvl;
        public int lvl
        {
            get
            {
                if (!isInit_lvl) { isInit_lvl = true; _lvl = GetInt("lvl"); }
                return _lvl;
            }
        }

        /// <summary> 图片资源  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lvl":
					return lvl;
				default:
					return null;
			}
		}
    }
}
