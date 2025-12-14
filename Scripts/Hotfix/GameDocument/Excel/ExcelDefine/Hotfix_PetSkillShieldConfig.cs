using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillShieldConfig : HotfixConfigBase
    {
        /// <summary> 技能护盾id * </summary>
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

        /// <summary> 护盾持续时间  </summary>
        private bool isInit_duration;
        private float _duration;
        public float duration
        {
            get
            {
                if (!isInit_duration) { isInit_duration = true; _duration = GetFloat("duration"); }
                return _duration;
            }
        }

        /// <summary> 护盾特效(FightEffect)  </summary>
        private bool isInit_fxid;
        private int _fxid;
        public int fxid
        {
            get
            {
                if (!isInit_fxid) { isInit_fxid = true; _fxid = GetInt("fxid"); }
                return _fxid;
            }
        }

        /// <summary> 护盾吸收伤害比例  </summary>
        private bool isInit_reducerate;
        private float _reducerate;
        public float reducerate
        {
            get
            {
                if (!isInit_reducerate) { isInit_reducerate = true; _reducerate = GetFloat("reducerate"); }
                return _reducerate;
            }
        }

        /// <summary> 转化成生命比例  </summary>
        private bool isInit_converthprate;
        private float _converthprate;
        public float converthprate
        {
            get
            {
                if (!isInit_converthprate) { isInit_converthprate = true; _converthprate = GetFloat("converthprate"); }
                return _converthprate;
            }
        }

        /// <summary> 护盾初始血量类型  </summary>
        private bool isInit_inithptype;
        private int _inithptype;
        public int inithptype
        {
            get
            {
                if (!isInit_inithptype) { isInit_inithptype = true; _inithptype = GetInt("inithptype"); }
                return _inithptype;
            }
        }

        /// <summary> 护盾初始血量比例  </summary>
        private bool isInit_inithprate;
        private float _inithprate;
        public float inithprate
        {
            get
            {
                if (!isInit_inithprate) { isInit_inithprate = true; _inithprate = GetFloat("inithprate"); }
                return _inithprate;
            }
        }

        /// <summary> 护盾被打爆效果  </summary>
        private bool isInit_brokeneffect;
        private List<List<float>> _brokeneffect;
        public List<List<float>> brokeneffect
        {
            get
            {
                if (!isInit_brokeneffect) { isInit_brokeneffect = true; _brokeneffect = GetFloatList2("brokeneffect"); }
                return _brokeneffect;
            }
        }

        /// <summary> 护盾时间到效果  </summary>
        private bool isInit_timeouteffect;
        private List<List<float>> _timeouteffect;
        public List<List<float>> timeouteffect
        {
            get
            {
                if (!isInit_timeouteffect) { isInit_timeouteffect = true; _timeouteffect = GetFloatList2("timeouteffect"); }
                return _timeouteffect;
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
