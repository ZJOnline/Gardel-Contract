using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistUnitPerform : HotfixConfigBase
    {
        /// <summary> Id * </summary>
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

        /// <summary> 动作名  </summary>
        private bool isInit_animationname;
        private string _animationname;
        public string animationname
        {
            get
            {
                if (!isInit_animationname) { isInit_animationname = true; _animationname = GetString("animationname"); }
                return _animationname;
            }
        }

        /// <summary> 动作播放时间  </summary>
        private bool isInit_animationtime;
        private float _animationtime;
        public float animationtime
        {
            get
            {
                if (!isInit_animationtime) { isInit_animationtime = true; _animationtime = GetFloat("animationtime"); }
                return _animationtime;
            }
        }

        /// <summary> 特效  </summary>
        private bool isInit_effectname;
        private string _effectname;
        public string effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetString("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 特效播放时间  </summary>
        private bool isInit_effecttime;
        private float _effecttime;
        public float effecttime
        {
            get
            {
                if (!isInit_effecttime) { isInit_effecttime = true; _effecttime = GetFloat("effecttime"); }
                return _effecttime;
            }
        }

        /// <summary> 特效持续时间  </summary>
        private bool isInit_effectduration;
        private float _effectduration;
        public float effectduration
        {
            get
            {
                if (!isInit_effectduration) { isInit_effectduration = true; _effectduration = GetFloat("effectduration"); }
                return _effectduration;
            }
        }

        /// <summary> 隐藏时间  </summary>
        private bool isInit_hidetime;
        private float _hidetime;
        public float hidetime
        {
            get
            {
                if (!isInit_hidetime) { isInit_hidetime = true; _hidetime = GetFloat("hidetime"); }
                return _hidetime;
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
