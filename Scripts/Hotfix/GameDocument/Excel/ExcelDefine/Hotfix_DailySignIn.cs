using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DailySignIn : HotfixConfigBase
    {
        /// <summary> 累积签到天数 * </summary>
        private bool isInit_cumusignindays;
        private int _cumusignindays;
        public int cumusignindays
        {
            get
            {
                if (!isInit_cumusignindays) { isInit_cumusignindays = true; _cumusignindays = GetInt("cumusignindays"); }
                return _cumusignindays;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_signinreward;
        private List<List<int>> _signinreward;
        public List<List<int>> signinreward
        {
            get
            {
                if (!isInit_signinreward) { isInit_signinreward = true; _signinreward = GetIntList2("signinreward"); }
                return _signinreward;
            }
        }

        /// <summary> 模板ID  </summary>
        private bool isInit_templateid;
        private int _templateid;
        public int templateid
        {
            get
            {
                if (!isInit_templateid) { isInit_templateid = true; _templateid = GetInt("templateid"); }
                return _templateid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "cumusignindays":
					return cumusignindays;
				default:
					return null;
			}
		}
    }
}
