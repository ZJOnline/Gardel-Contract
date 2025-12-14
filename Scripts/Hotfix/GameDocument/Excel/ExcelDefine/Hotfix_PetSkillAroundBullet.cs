using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillAroundBullet : HotfixConfigBase
    {
        /// <summary> 环绕子弹Id * </summary>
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

        /// <summary> 是否自动发射  </summary>
        private bool isInit_isautoemit;
        private bool _isautoemit;
        public bool isautoemit
        {
            get
            {
                if (!isInit_isautoemit) { isInit_isautoemit = true; _isautoemit = GetBool("isautoemit"); }
                return _isautoemit;
            }
        }

        /// <summary>
        ///索敌半径
        ///(由单体技能释放时，此字段无效)
        /// </summary>
        private bool isInit_radius;
        private float _radius;
        public float radius
        {
            get
            {
                if (!isInit_radius) { isInit_radius = true; _radius = GetFloat("radius"); }
                return _radius;
            }
        }

        /// <summary>
        ///目标阵营
        ///(由单体技能释放时，此字段无效)
        /// </summary>
        private bool isInit_camp;
        private int _camp;
        public int camp
        {
            get
            {
                if (!isInit_camp) { isInit_camp = true; _camp = GetInt("camp"); }
                return _camp;
            }
        }

        /// <summary> 发射速度  </summary>
        private bool isInit_emitspeed;
        private float _emitspeed;
        public float emitspeed
        {
            get
            {
                if (!isInit_emitspeed) { isInit_emitspeed = true; _emitspeed = GetFloat("emitspeed"); }
                return _emitspeed;
            }
        }

        /// <summary>
        ///子弹特效
        ///(FightEffect)
        /// </summary>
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

        /// <summary> 最大数量  </summary>
        private bool isInit_maxnum;
        private int _maxnum;
        public int maxnum
        {
            get
            {
                if (!isInit_maxnum) { isInit_maxnum = true; _maxnum = GetInt("maxnum"); }
                return _maxnum;
            }
        }

        /// <summary> 发射时间间隔  </summary>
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

        /// <summary> 围绕中心点  </summary>
        private bool isInit_aroundcenter;
        private List<float> _aroundcenter;
        public List<float> aroundcenter
        {
            get
            {
                if (!isInit_aroundcenter) { isInit_aroundcenter = true; _aroundcenter = GetFloatList("aroundcenter"); }
                return _aroundcenter;
            }
        }

        /// <summary> 环绕半径  </summary>
        private bool isInit_aroundradias;
        private float _aroundradias;
        public float aroundradias
        {
            get
            {
                if (!isInit_aroundradias) { isInit_aroundradias = true; _aroundradias = GetFloat("aroundradias"); }
                return _aroundradias;
            }
        }

        /// <summary> 环绕速度  </summary>
        private bool isInit_aroundspeed;
        private float _aroundspeed;
        public float aroundspeed
        {
            get
            {
                if (!isInit_aroundspeed) { isInit_aroundspeed = true; _aroundspeed = GetFloat("aroundspeed"); }
                return _aroundspeed;
            }
        }

        /// <summary> 发射偏移点  </summary>
        private bool isInit_emitpoint;
        private List<float> _emitpoint;
        public List<float> emitpoint
        {
            get
            {
                if (!isInit_emitpoint) { isInit_emitpoint = true; _emitpoint = GetFloatList("emitpoint"); }
                return _emitpoint;
            }
        }

        /// <summary> 命中效果  </summary>
        private bool isInit_skilleffect;
        private List<List<float>> _skilleffect;
        public List<List<float>> skilleffect
        {
            get
            {
                if (!isInit_skilleffect) { isInit_skilleffect = true; _skilleffect = GetFloatList2("skilleffect"); }
                return _skilleffect;
            }
        }

        /// <summary> 命中特效Id  </summary>
        private bool isInit_hiteffectid;
        private int _hiteffectid;
        public int hiteffectid
        {
            get
            {
                if (!isInit_hiteffectid) { isInit_hiteffectid = true; _hiteffectid = GetInt("hiteffectid"); }
                return _hiteffectid;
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
