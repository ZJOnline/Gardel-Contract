using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightFormulaFactor : ConfigBase
    {
        /// <summary> 战斗公式系数 * </summary>
        public int id;
        /// <summary> 基础伤害计算公式种族克制系数  </summary>
        public Fix64 racerestraint;
        /// <summary> 伤害公式调整系数  </summary>
        public Fix64 dmgcommonfactor;
        /// <summary> 最大暴击概率(百分比)  </summary>
        public Fix64 maxcriticalrate;
        /// <summary> 最小命中概率(百分比)  </summary>
        public Fix64 minaccuracyrate;
        /// <summary> 最小暴击倍率(百分比)  </summary>
        public Fix64 mincriticalpowerrate;
        /// <summary> 最大暴击倍率(百分比)  </summary>
        public Fix64 maxcriticalpowerrate;
        /// <summary> 命中率参数1  </summary>
        public Fix64 hitparam1;
        /// <summary> 命中率参数2  </summary>
        public Fix64 hitparams2;
        /// <summary> 暴击率参数1  </summary>
        public Fix64 criticalparam1;
        /// <summary> 暴击率参数2  </summary>
        public Fix64 criticalparam2;
        /// <summary> 爆伤率参数1  </summary>
        public Fix64 criticalpowerparam1;
        /// <summary> 爆伤率参数2  </summary>
        public Fix64 criticalpowerparam2;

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
