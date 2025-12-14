using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillExplodeConfig : HotfixConfigBase
    {
        /// <summary> 技能爆炸id * </summary>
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

        /// <summary> 目标阵营  </summary>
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

        /// <summary> 半径  </summary>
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

        /// <summary> 是否命中爆炸中心目标  </summary>
        private bool isInit_ishitcentertarget;
        private bool _ishitcentertarget;
        public bool ishitcentertarget
        {
            get
            {
                if (!isInit_ishitcentertarget) { isInit_ishitcentertarget = true; _ishitcentertarget = GetBool("ishitcentertarget"); }
                return _ishitcentertarget;
            }
        }

        /// <summary> 是忽略基地  </summary>
        private bool isInit_isignorbasement;
        private bool _isignorbasement;
        public bool isignorbasement
        {
            get
            {
                if (!isInit_isignorbasement) { isInit_isignorbasement = true; _isignorbasement = GetBool("isignorbasement"); }
                return _isignorbasement;
            }
        }

        /// <summary> 技能效果  </summary>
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

        /// <summary> 特效Id(FightEffect配置)  </summary>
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

        /// <summary> 受击特效  </summary>
        private bool isInit_hitfxid;
        private int _hitfxid;
        public int hitfxid
        {
            get
            {
                if (!isInit_hitfxid) { isInit_hitfxid = true; _hitfxid = GetInt("hitfxid"); }
                return _hitfxid;
            }
        }

        /// <summary> 音效Id  </summary>
        private bool isInit_audioid;
        private int _audioid;
        public int audioid
        {
            get
            {
                if (!isInit_audioid) { isInit_audioid = true; _audioid = GetInt("audioid"); }
                return _audioid;
            }
        }

        /// <summary> 额外参数  </summary>
        private bool isInit_extendparam;
        private List<float> _extendparam;
        public List<float> extendparam
        {
            get
            {
                if (!isInit_extendparam) { isInit_extendparam = true; _extendparam = GetFloatList("extendparam"); }
                return _extendparam;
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
