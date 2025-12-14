using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PointCopyCfg : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 任务类型  </summary>
        private bool isInit_missiontype;
        private int _missiontype;
        public int missiontype
        {
            get
            {
                if (!isInit_missiontype) { isInit_missiontype = true; _missiontype = GetInt("missiontype"); }
                return _missiontype;
            }
        }

        /// <summary> 战斗阵容  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 消耗道具数量  </summary>
        private bool isInit_consume;
        private int _consume;
        public int consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetInt("consume"); }
                return _consume;
            }
        }

        /// <summary> 积分目标  </summary>
        private bool isInit_pointtarget;
        private int _pointtarget;
        public int pointtarget
        {
            get
            {
                if (!isInit_pointtarget) { isInit_pointtarget = true; _pointtarget = GetInt("pointtarget"); }
                return _pointtarget;
            }
        }

        /// <summary> 积分目标奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
            }
        }

        /// <summary> 副本难度  </summary>
        private bool isInit_fitdifficult;
        private int _fitdifficult;
        public int fitdifficult
        {
            get
            {
                if (!isInit_fitdifficult) { isInit_fitdifficult = true; _fitdifficult = GetInt("fitdifficult"); }
                return _fitdifficult;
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
