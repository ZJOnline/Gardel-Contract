using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaScene : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 排队个数  </summary>
        public int queuenum;
        /// <summary> 道场解锁特权等级  </summary>
        public int honorlv;
        /// <summary> 上擂消耗  </summary>
        public List<int> uptablexh;
        /// <summary> 擂台准备时间S  </summary>
        public int readytime;
        /// <summary> 结算时间S  </summary>
        public int settletime;
        /// <summary> 两玩家打雷估计时间  </summary>
        public int vstime;
        /// <summary> 积分系数  </summary>
        public int graderate;
        /// <summary> 任务积分系数  </summary>
        public int taskgraderate;
        /// <summary> 连胜积分  </summary>
        public List<int> wingradecot;
        /// <summary> 积分奖励  </summary>
        public List<int> awardgrade;
        /// <summary> 擂台名字  </summary>
        public int name;
        /// <summary> 资源图  </summary>
        public string resimg;
        /// <summary> 背景资源  </summary>
        public string bgres;
        /// <summary> 道场进阶BOSS  </summary>
        public int boss;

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
