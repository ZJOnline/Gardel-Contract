using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetMissionLevel : ConfigBase
    {
        /// <summary> 委托等级级 * </summary>
        public int missionlv;
        /// <summary> 升级条件  </summary>
        public List<List<int>> uptarget;
        /// <summary> 星级任务出现概率  </summary>
        public List<List<int>> missinratio;
        /// <summary> 任务类型权重  </summary>
        public List<List<int>> missiontypeweight;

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
