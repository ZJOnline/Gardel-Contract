using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingLuckHideBuff : ConfigBase
    {
        /// <summary> 参数配置  </summary>
        public List<int> configformat;
        /// <summary> 隐藏BUFF  </summary>
        public int buff;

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
