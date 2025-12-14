using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 是否是增益buff  </summary>
        private bool isInit_isbenefit;
        private int _isbenefit;
        public int isbenefit
        {
            get
            {
                if (!isInit_isbenefit) { isInit_isbenefit = true; _isbenefit = GetInt("isbenefit"); }
                return _isbenefit;
            }
        }

        /// <summary> 是否是控制buff  </summary>
        private bool isInit_iscontrol;
        private int _iscontrol;
        public int iscontrol
        {
            get
            {
                if (!isInit_iscontrol) { isInit_iscontrol = true; _iscontrol = GetInt("iscontrol"); }
                return _iscontrol;
            }
        }

        /// <summary> 死亡时不自动清除  </summary>
        private bool isInit_notclearwhendie;
        private bool _notclearwhendie;
        public bool notclearwhendie
        {
            get
            {
                if (!isInit_notclearwhendie) { isInit_notclearwhendie = true; _notclearwhendie = GetBool("notclearwhendie"); }
                return _notclearwhendie;
            }
        }

        /// <summary> 持续时间  </summary>
        private bool isInit_lifetime;
        private float _lifetime;
        public float lifetime
        {
            get
            {
                if (!isInit_lifetime) { isInit_lifetime = true; _lifetime = GetFloat("lifetime"); }
                return _lifetime;
            }
        }

        /// <summary> 最大叠加层数  </summary>
        private bool isInit_maxstackcount;
        private int _maxstackcount;
        public int maxstackcount
        {
            get
            {
                if (!isInit_maxstackcount) { isInit_maxstackcount = true; _maxstackcount = GetInt("maxstackcount"); }
                return _maxstackcount;
            }
        }

        /// <summary> 添加效果  </summary>
        private bool isInit_addcmd;
        private List<List<float>> _addcmd;
        public List<List<float>> addcmd
        {
            get
            {
                if (!isInit_addcmd) { isInit_addcmd = true; _addcmd = GetFloatList2("addcmd"); }
                return _addcmd;
            }
        }

        /// <summary> 循环效果  </summary>
        private bool isInit_cyclecmd;
        private List<List<float>> _cyclecmd;
        public List<List<float>> cyclecmd
        {
            get
            {
                if (!isInit_cyclecmd) { isInit_cyclecmd = true; _cyclecmd = GetFloatList2("cyclecmd"); }
                return _cyclecmd;
            }
        }

        /// <summary> 循环间隔  </summary>
        private bool isInit_interval;
        private float _interval;
        public float interval
        {
            get
            {
                if (!isInit_interval) { isInit_interval = true; _interval = GetFloat("interval"); }
                return _interval;
            }
        }

        /// <summary>
        ///Buff表现Id
        ///（BuffEffectGroup配置Id）
        /// </summary>
        private bool isInit_buffeffectgroupid;
        private int _buffeffectgroupid;
        public int buffeffectgroupid
        {
            get
            {
                if (!isInit_buffeffectgroupid) { isInit_buffeffectgroupid = true; _buffeffectgroupid = GetInt("buffeffectgroupid"); }
                return _buffeffectgroupid;
            }
        }

        /// <summary>
        ///Buff触发效果Id
        ///（SkillEffect有说明&
        ///BuffTriggerConfig配置）
        /// </summary>
        private bool isInit_triggerids;
        private List<int> _triggerids;
        public List<int> triggerids
        {
            get
            {
                if (!isInit_triggerids) { isInit_triggerids = true; _triggerids = GetIntList("triggerids"); }
                return _triggerids;
            }
        }

        /// <summary>
        ///Buff特殊效果
        ///（SkillEffect有说明）
        /// </summary>
        private bool isInit_bufffunc;
        private List<float> _bufffunc;
        public List<float> bufffunc
        {
            get
            {
                if (!isInit_bufffunc) { isInit_bufffunc = true; _bufffunc = GetFloatList("bufffunc"); }
                return _bufffunc;
            }
        }

        /// <summary> Buff特殊效果最大生效次数  </summary>
        private bool isInit_bufffunctimes;
        private int _bufffunctimes;
        public int bufffunctimes
        {
            get
            {
                if (!isInit_bufffunctimes) { isInit_bufffunctimes = true; _bufffunctimes = GetInt("bufffunctimes"); }
                return _bufffunctimes;
            }
        }

        /// <summary>
        ///战斗外带入的buff是否在出生前添加
        ///（出生前添加的buff改变属性不会飘字）
        /// </summary>
        private bool isInit_isprebornattach;
        private bool _isprebornattach;
        public bool isprebornattach
        {
            get
            {
                if (!isInit_isprebornattach) { isInit_isprebornattach = true; _isprebornattach = GetBool("isprebornattach"); }
                return _isprebornattach;
            }
        }

        /// <summary>
        ///固定战力1
        ///（战力公示括号里
        ///面的值）
        /// </summary>
        private bool isInit_fixability1;
        private int _fixability1;
        public int fixability1
        {
            get
            {
                if (!isInit_fixability1) { isInit_fixability1 = true; _fixability1 = GetInt("fixability1"); }
                return _fixability1;
            }
        }

        /// <summary>
        ///固定战力2
        ///（战力公示括号外
        ///面的值）
        /// </summary>
        private bool isInit_fixability2;
        private int _fixability2;
        public int fixability2
        {
            get
            {
                if (!isInit_fixability2) { isInit_fixability2 = true; _fixability2 = GetInt("fixability2"); }
                return _fixability2;
            }
        }

        /// <summary> 千分比战力加成  </summary>
        private bool isInit_abilityaddtion;
        private int _abilityaddtion;
        public int abilityaddtion
        {
            get
            {
                if (!isInit_abilityaddtion) { isInit_abilityaddtion = true; _abilityaddtion = GetInt("abilityaddtion"); }
                return _abilityaddtion;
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
