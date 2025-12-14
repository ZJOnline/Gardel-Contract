using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetMissionLevel : HotfixConfigBase
    {
        /// <summary> 委托等级级 * </summary>
        private bool isInit_missionlv;
        private int _missionlv;
        public int missionlv
        {
            get
            {
                if (!isInit_missionlv) { isInit_missionlv = true; _missionlv = GetInt("missionlv"); }
                return _missionlv;
            }
        }

        /// <summary> 升级条件  </summary>
        private bool isInit_uptarget;
        private List<List<int>> _uptarget;
        public List<List<int>> uptarget
        {
            get
            {
                if (!isInit_uptarget) { isInit_uptarget = true; _uptarget = GetIntList2("uptarget"); }
                return _uptarget;
            }
        }

        /// <summary> 星级任务出现概率  </summary>
        private bool isInit_missinratio;
        private List<List<int>> _missinratio;
        public List<List<int>> missinratio
        {
            get
            {
                if (!isInit_missinratio) { isInit_missinratio = true; _missinratio = GetIntList2("missinratio"); }
                return _missinratio;
            }
        }

        /// <summary> 任务类型权重  </summary>
        private bool isInit_missiontypeweight;
        private List<List<int>> _missiontypeweight;
        public List<List<int>> missiontypeweight
        {
            get
            {
                if (!isInit_missiontypeweight) { isInit_missiontypeweight = true; _missiontypeweight = GetIntList2("missiontypeweight"); }
                return _missiontypeweight;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "missionlv":
					return missionlv;
				default:
					return null;
			}
		}
    }
}
