using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffFightUIEffect : HotfixConfigBase
    {
        /// <summary> BuffId * </summary>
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

        /// <summary> UI特效名  </summary>
        private bool isInit_effect;
        private string _effect;
        public string effect
        {
            get
            {
                if (!isInit_effect) { isInit_effect = true; _effect = GetString("effect"); }
                return _effect;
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
