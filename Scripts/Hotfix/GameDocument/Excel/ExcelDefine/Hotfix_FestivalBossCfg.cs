using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FestivalBossCfg : HotfixConfigBase
    {
        /// <summary> 属性Id * </summary>
        private bool isInit_petid;
        private int _petid;
        public int petid
        {
            get
            {
                if (!isInit_petid) { isInit_petid = true; _petid = GetInt("petid"); }
                return _petid;
            }
        }

        /// <summary> 特效1  </summary>
        private bool isInit_effects;
        private List<string> _effects;
        public List<string> effects
        {
            get
            {
                if (!isInit_effects) { isInit_effects = true; _effects = GetStringList("effects"); }
                return _effects;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "petid":
					return petid;
				default:
					return null;
			}
		}
    }
}
