using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_EndlessAchivementConfig : HotfixConfigBase
    {
        /// <summary> 阶段ID * </summary>
        private bool isInit_stepid;
        private int _stepid;
        public int stepid
        {
            get
            {
                if (!isInit_stepid) { isInit_stepid = true; _stepid = GetInt("stepid"); }
                return _stepid;
            }
        }

        /// <summary> 起始层数  </summary>
        private bool isInit_startlayer;
        private int _startlayer;
        public int startlayer
        {
            get
            {
                if (!isInit_startlayer) { isInit_startlayer = true; _startlayer = GetInt("startlayer"); }
                return _startlayer;
            }
        }

        /// <summary> 阶段差  </summary>
        private bool isInit_layergap;
        private int _layergap;
        public int layergap
        {
            get
            {
                if (!isInit_layergap) { isInit_layergap = true; _layergap = GetInt("layergap"); }
                return _layergap;
            }
        }

        /// <summary> 节点奖励  </summary>
        private bool isInit_rewardlist;
        private List<int> _rewardlist;
        public List<int> rewardlist
        {
            get
            {
                if (!isInit_rewardlist) { isInit_rewardlist = true; _rewardlist = GetIntList("rewardlist"); }
                return _rewardlist;
            }
        }

        /// <summary> 最终节点关联神器ID  </summary>
        private bool isInit_artifactid;
        private int _artifactid;
        public int artifactid
        {
            get
            {
                if (!isInit_artifactid) { isInit_artifactid = true; _artifactid = GetInt("artifactid"); }
                return _artifactid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "stepid":
					return stepid;
				default:
					return null;
			}
		}
    }
}
