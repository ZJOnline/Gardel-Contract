using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetWarcryEffectConfig : HotfixConfigBase
    {
        /// <summary> ID * </summary>
        private bool isInit_skillid;
        private int _skillid;
        public int skillid
        {
            get
            {
                if (!isInit_skillid) { isInit_skillid = true; _skillid = GetInt("skillid"); }
                return _skillid;
            }
        }

        /// <summary> 特效资源名  </summary>
        private bool isInit_effectres;
        private string _effectres;
        public string effectres
        {
            get
            {
                if (!isInit_effectres) { isInit_effectres = true; _effectres = GetString("effectres"); }
                return _effectres;
            }
        }

        /// <summary> 特效速度  </summary>
        private bool isInit_effectspeed;
        private float _effectspeed;
        public float effectspeed
        {
            get
            {
                if (!isInit_effectspeed) { isInit_effectspeed = true; _effectspeed = GetFloat("effectspeed"); }
                return _effectspeed;
            }
        }

        /// <summary> 动画名  </summary>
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

        /// <summary> 持续时间(s)  </summary>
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

        /// <summary> 文字图片  </summary>
        private bool isInit_wordimg;
        private string _wordimg;
        public string wordimg
        {
            get
            {
                if (!isInit_wordimg) { isInit_wordimg = true; _wordimg = GetString("wordimg"); }
                return _wordimg;
            }
        }

        /// <summary> 文字图片X坐标  </summary>
        private bool isInit_wordposx;
        private float _wordposx;
        public float wordposx
        {
            get
            {
                if (!isInit_wordposx) { isInit_wordposx = true; _wordposx = GetFloat("wordposx"); }
                return _wordposx;
            }
        }

        /// <summary> 文字图片Y坐标  </summary>
        private bool isInit_wordposy;
        private float _wordposy;
        public float wordposy
        {
            get
            {
                if (!isInit_wordposy) { isInit_wordposy = true; _wordposy = GetFloat("wordposy"); }
                return _wordposy;
            }
        }

        /// <summary> 文字出现时间  </summary>
        private bool isInit_wordappeartime;
        private float _wordappeartime;
        public float wordappeartime
        {
            get
            {
                if (!isInit_wordappeartime) { isInit_wordappeartime = true; _wordappeartime = GetFloat("wordappeartime"); }
                return _wordappeartime;
            }
        }

        /// <summary> 文字持续时间  </summary>
        private bool isInit_wordduration;
        private float _wordduration;
        public float wordduration
        {
            get
            {
                if (!isInit_wordduration) { isInit_wordduration = true; _wordduration = GetFloat("wordduration"); }
                return _wordduration;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "skillid":
					return skillid;
				default:
					return null;
			}
		}
    }
}
