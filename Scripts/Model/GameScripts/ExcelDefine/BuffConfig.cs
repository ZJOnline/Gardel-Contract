using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 是否是增益buff  </summary>
        public int isbenefit;
        /// <summary> 是否是控制buff  </summary>
        public int iscontrol;
        /// <summary> 死亡时不自动清除  </summary>
        public bool notclearwhendie;
        /// <summary> 持续时间  </summary>
        public float lifetime;
        /// <summary> 最大叠加层数  </summary>
        public int maxstackcount;
        /// <summary> 添加效果  </summary>
        public List<List<float>> addcmd;
        /// <summary> 循环效果  </summary>
        public List<List<float>> cyclecmd;
        /// <summary> 循环间隔  </summary>
        public float interval;
        /// <summary>
        ///Buff表现Id
        ///（BuffEffectGroup配置Id）
        /// </summary>
        public int buffeffectgroupid;
        /// <summary>
        ///Buff触发效果Id
        ///（SkillEffect有说明&
        ///BuffTriggerConfig配置）
        /// </summary>
        public List<int> triggerids;
        /// <summary>
        ///Buff特殊效果
        ///（SkillEffect有说明）
        /// </summary>
        public List<float> bufffunc;
        /// <summary> Buff特殊效果最大生效次数  </summary>
        public int bufffunctimes;
        /// <summary>
        ///战斗外带入的buff是否在出生前添加
        ///（出生前添加的buff改变属性不会飘字）
        /// </summary>
        public bool isprebornattach;
        /// <summary>
        ///固定战力1
        ///（战力公示括号里
        ///面的值）
        /// </summary>
        public int fixability1;
        /// <summary>
        ///固定战力2
        ///（战力公示括号外
        ///面的值）
        /// </summary>
        public int fixability2;
        /// <summary> 千分比战力加成  </summary>
        public int abilityaddtion;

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
