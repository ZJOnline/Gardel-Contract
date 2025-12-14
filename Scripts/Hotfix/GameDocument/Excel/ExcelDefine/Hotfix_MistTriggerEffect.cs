using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistTriggerEffect : HotfixConfigBase
    {
        /// <summary> 特效ID * </summary>
        private bool isInit_effectid;
        private int _effectid;
        public int effectid
        {
            get
            {
                if (!isInit_effectid) { isInit_effectid = true; _effectid = GetInt("effectid"); }
                return _effectid;
            }
        }

        /// <summary> 特效资源名称  </summary>
        private bool isInit_effectres;
        private string _effectres;
        public string effectres
        {
            get
            {
                if (!isInit_effectres) { isInit_effectres = true; _effectres = GetString("effectres"); }
                return _effectres;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "effectid":
					return effectid;
				default:
					return null;
			}
		}
    }
}
