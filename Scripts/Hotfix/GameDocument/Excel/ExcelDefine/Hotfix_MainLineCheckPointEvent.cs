using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineCheckPointEvent : HotfixConfigBase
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

        /// <summary> 地图Id  </summary>
        private bool isInit_mapid;
        private int _mapid;
        public int mapid
        {
            get
            {
                if (!isInit_mapid) { isInit_mapid = true; _mapid = GetInt("mapid"); }
                return _mapid;
            }
        }

        /// <summary> 事件Id  </summary>
        private bool isInit_eventid;
        private int _eventid;
        public int eventid
        {
            get
            {
                if (!isInit_eventid) { isInit_eventid = true; _eventid = GetInt("eventid"); }
                return _eventid;
            }
        }

        /// <summary> 条件类型  </summary>
        private bool isInit_effectcondition;
        private int _effectcondition;
        public int effectcondition
        {
            get
            {
                if (!isInit_effectcondition) { isInit_effectcondition = true; _effectcondition = GetInt("effectcondition"); }
                return _effectcondition;
            }
        }

        /// <summary> 事件参数  </summary>
        private bool isInit_parameter;
        private string _parameter;
        public string parameter
        {
            get
            {
                if (!isInit_parameter) { isInit_parameter = true; _parameter = GetString("parameter"); }
                return _parameter;
            }
        }

        /// <summary> 第一次播放时机  </summary>
        private bool isInit_playtime;
        private int _playtime;
        public int playtime
        {
            get
            {
                if (!isInit_playtime) { isInit_playtime = true; _playtime = GetInt("playtime"); }
                return _playtime;
            }
        }

        /// <summary> 切换动画播放的时机  </summary>
        private bool isInit_playtime2;
        private int _playtime2;
        public int playtime2
        {
            get
            {
                if (!isInit_playtime2) { isInit_playtime2 = true; _playtime2 = GetInt("playtime2"); }
                return _playtime2;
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

        /// <summary> 播放前是否移动到指定特效位置  </summary>
        private bool isInit_ismove;
        private bool _ismove;
        public bool ismove
        {
            get
            {
                if (!isInit_ismove) { isInit_ismove = true; _ismove = GetBool("ismove"); }
                return _ismove;
            }
        }

        /// <summary> 特效持续时间  </summary>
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

        /// <summary> spine创建的位置  </summary>
        private bool isInit_spinepos;
        private string _spinepos;
        public string spinepos
        {
            get
            {
                if (!isInit_spinepos) { isInit_spinepos = true; _spinepos = GetString("spinepos"); }
                return _spinepos;
            }
        }

        /// <summary> 移动到位置  </summary>
        private bool isInit_posxy;
        private string _posxy;
        public string posxy
        {
            get
            {
                if (!isInit_posxy) { isInit_posxy = true; _posxy = GetString("posxy"); }
                return _posxy;
            }
        }

        /// <summary> 是否在节点前面  </summary>
        private bool isInit_isfront;
        private bool _isfront;
        public bool isfront
        {
            get
            {
                if (!isInit_isfront) { isInit_isfront = true; _isfront = GetBool("isfront"); }
                return _isfront;
            }
        }

        /// <summary> 切换是否特效  </summary>
        private bool isInit_effecttype;
        private int _effecttype;
        public int effecttype
        {
            get
            {
                if (!isInit_effecttype) { isInit_effecttype = true; _effecttype = GetInt("effecttype"); }
                return _effecttype;
            }
        }

        /// <summary> 恢复的动画状态  </summary>
        private bool isInit_recoveryeffect;
        private string _recoveryeffect;
        public string recoveryeffect
        {
            get
            {
                if (!isInit_recoveryeffect) { isInit_recoveryeffect = true; _recoveryeffect = GetString("recoveryeffect"); }
                return _recoveryeffect;
            }
        }

        /// <summary> 中间过渡动画  </summary>
        private bool isInit_transitioneffect;
        private string _transitioneffect;
        public string transitioneffect
        {
            get
            {
                if (!isInit_transitioneffect) { isInit_transitioneffect = true; _transitioneffect = GetString("transitioneffect"); }
                return _transitioneffect;
            }
        }

        /// <summary> 过渡动画持续时间  </summary>
        private bool isInit_transitiontime;
        private float _transitiontime;
        public float transitiontime
        {
            get
            {
                if (!isInit_transitiontime) { isInit_transitiontime = true; _transitiontime = GetFloat("transitiontime"); }
                return _transitiontime;
            }
        }

        /// <summary> 切换动画的名字  </summary>
        private bool isInit_endname;
        private string _endname;
        public string endname
        {
            get
            {
                if (!isInit_endname) { isInit_endname = true; _endname = GetString("endname"); }
                return _endname;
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
