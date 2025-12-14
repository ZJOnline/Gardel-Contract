using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BattleSubTypeConfig : ConfigBase
    {
        /// <summary> 战斗子类型 * </summary>
        public int id;
        /// <summary> 战力天平介入类型（-1为永不介入）  </summary>
        public int fightbalancetype;
        /// <summary> 战力天平介入时机  </summary>
        public float fightbalanceratio;
        /// <summary> 失败是否显示再次挑战按钮  </summary>
        public bool enabletryagain;
        /// <summary> PVE敌方是否计算羁绊buff  </summary>
        public bool hasmonsterbondbuff;
        /// <summary> 是否可以跳过战斗  </summary>
        public bool isjumpbattle;
        /// <summary> 初始是否跳过  </summary>
        public bool isinitjumpbattle;
        /// <summary> 战斗失败后再次跳过提示  </summary>
        public int jumpbattletip;
        /// <summary> 是否需要支持回放  </summary>
        public bool supportedplayback;
        /// <summary> 自动战斗开关共享组Id  </summary>
        public int autofightswitchgroup;
        /// <summary> 战斗宠物场上数量上限  </summary>
        public int battlepetlimit;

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
