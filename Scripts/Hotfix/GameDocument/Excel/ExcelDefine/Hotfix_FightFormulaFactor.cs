using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightFormulaFactor : HotfixConfigBase
    {
        /// <summary> 战斗公式系数 * </summary>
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

        /// <summary> 基础伤害计算公式种族克制系数  </summary>
        private bool isInit_racerestraint;
        private Fix64 _racerestraint;
        public Fix64 racerestraint
        {
            get
            {
                if (!isInit_racerestraint) { isInit_racerestraint = true; _racerestraint = GetFix64("racerestraint"); }
                return _racerestraint;
            }
        }

        /// <summary> 伤害公式调整系数  </summary>
        private bool isInit_dmgcommonfactor;
        private Fix64 _dmgcommonfactor;
        public Fix64 dmgcommonfactor
        {
            get
            {
                if (!isInit_dmgcommonfactor) { isInit_dmgcommonfactor = true; _dmgcommonfactor = GetFix64("dmgcommonfactor"); }
                return _dmgcommonfactor;
            }
        }

        /// <summary> 最大暴击概率(百分比)  </summary>
        private bool isInit_maxcriticalrate;
        private Fix64 _maxcriticalrate;
        public Fix64 maxcriticalrate
        {
            get
            {
                if (!isInit_maxcriticalrate) { isInit_maxcriticalrate = true; _maxcriticalrate = GetFix64("maxcriticalrate"); }
                return _maxcriticalrate;
            }
        }

        /// <summary> 最小命中概率(百分比)  </summary>
        private bool isInit_minaccuracyrate;
        private Fix64 _minaccuracyrate;
        public Fix64 minaccuracyrate
        {
            get
            {
                if (!isInit_minaccuracyrate) { isInit_minaccuracyrate = true; _minaccuracyrate = GetFix64("minaccuracyrate"); }
                return _minaccuracyrate;
            }
        }

        /// <summary> 最小暴击倍率(百分比)  </summary>
        private bool isInit_mincriticalpowerrate;
        private Fix64 _mincriticalpowerrate;
        public Fix64 mincriticalpowerrate
        {
            get
            {
                if (!isInit_mincriticalpowerrate) { isInit_mincriticalpowerrate = true; _mincriticalpowerrate = GetFix64("mincriticalpowerrate"); }
                return _mincriticalpowerrate;
            }
        }

        /// <summary> 最大暴击倍率(百分比)  </summary>
        private bool isInit_maxcriticalpowerrate;
        private Fix64 _maxcriticalpowerrate;
        public Fix64 maxcriticalpowerrate
        {
            get
            {
                if (!isInit_maxcriticalpowerrate) { isInit_maxcriticalpowerrate = true; _maxcriticalpowerrate = GetFix64("maxcriticalpowerrate"); }
                return _maxcriticalpowerrate;
            }
        }

        /// <summary> 命中率参数1  </summary>
        private bool isInit_hitparam1;
        private Fix64 _hitparam1;
        public Fix64 hitparam1
        {
            get
            {
                if (!isInit_hitparam1) { isInit_hitparam1 = true; _hitparam1 = GetFix64("hitparam1"); }
                return _hitparam1;
            }
        }

        /// <summary> 命中率参数2  </summary>
        private bool isInit_hitparams2;
        private Fix64 _hitparams2;
        public Fix64 hitparams2
        {
            get
            {
                if (!isInit_hitparams2) { isInit_hitparams2 = true; _hitparams2 = GetFix64("hitparams2"); }
                return _hitparams2;
            }
        }

        /// <summary> 暴击率参数1  </summary>
        private bool isInit_criticalparam1;
        private Fix64 _criticalparam1;
        public Fix64 criticalparam1
        {
            get
            {
                if (!isInit_criticalparam1) { isInit_criticalparam1 = true; _criticalparam1 = GetFix64("criticalparam1"); }
                return _criticalparam1;
            }
        }

        /// <summary> 暴击率参数2  </summary>
        private bool isInit_criticalparam2;
        private Fix64 _criticalparam2;
        public Fix64 criticalparam2
        {
            get
            {
                if (!isInit_criticalparam2) { isInit_criticalparam2 = true; _criticalparam2 = GetFix64("criticalparam2"); }
                return _criticalparam2;
            }
        }

        /// <summary> 爆伤率参数1  </summary>
        private bool isInit_criticalpowerparam1;
        private Fix64 _criticalpowerparam1;
        public Fix64 criticalpowerparam1
        {
            get
            {
                if (!isInit_criticalpowerparam1) { isInit_criticalpowerparam1 = true; _criticalpowerparam1 = GetFix64("criticalpowerparam1"); }
                return _criticalpowerparam1;
            }
        }

        /// <summary> 爆伤率参数2  </summary>
        private bool isInit_criticalpowerparam2;
        private Fix64 _criticalpowerparam2;
        public Fix64 criticalpowerparam2
        {
            get
            {
                if (!isInit_criticalpowerparam2) { isInit_criticalpowerparam2 = true; _criticalpowerparam2 = GetFix64("criticalpowerparam2"); }
                return _criticalpowerparam2;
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
