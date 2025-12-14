using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingLuckHideBuff : HotfixConfigBase
    {
        /// <summary> 参数配置  </summary>
        private bool isInit_configformat;
        private List<int> _configformat;
        public List<int> configformat
        {
            get
            {
                if (!isInit_configformat) { isInit_configformat = true; _configformat = GetIntList("configformat"); }
                return _configformat;
            }
        }

        /// <summary> 隐藏BUFF  </summary>
        private bool isInit_buff;
        private int _buff;
        public int buff
        {
            get
            {
                if (!isInit_buff) { isInit_buff = true; _buff = GetInt("buff"); }
                return _buff;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
