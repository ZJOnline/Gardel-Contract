using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistDecipheringColumn : HotfixConfigBase
    {
        /// <summary> Id * </summary>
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

        /// <summary> 点亮特效  </summary>
        private bool isInit_lighteffect;
        private string _lighteffect;
        public string lighteffect
        {
            get
            {
                if (!isInit_lighteffect) { isInit_lighteffect = true; _lighteffect = GetString("lighteffect"); }
                return _lighteffect;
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
