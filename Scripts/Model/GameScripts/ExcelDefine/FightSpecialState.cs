using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightSpecialState : ConfigBase
    {
        /// <summary> 特殊效果Id * </summary>
        public int id;
        /// <summary> 是否战斗飘字  </summary>
        public bool isshowhud;
        /// <summary> 是否可寻路  </summary>
        public bool canpath;
        /// <summary> 是否可放普攻  </summary>
        public bool canusenormalattack;
        /// <summary> 是否可放技能  </summary>
        public bool canuseskill;
        /// <summary> 是否可被技能选中  </summary>
        public bool canbeselected;
        /// <summary> 是否会受到伤害  </summary>
        public bool canbedmged;
        /// <summary> 是否暂停动作  </summary>
        public bool ispauseanimation;
        /// <summary> 是否暂停技能CD  </summary>
        public bool ispauseskillcd;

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
