using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSpineConfig : HotfixConfigBase
    {
        /// <summary> Spine资源名 * </summary>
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

        /// <summary> 特效  </summary>
        private bool isInit_effects;
        private List<string> _effects;
        public List<string> effects
        {
            get
            {
                if (!isInit_effects) { isInit_effects = true; _effects = GetStringList("effects"); }
                return _effects;
            }
        }

        /// <summary> 特效皮肤Id  </summary>
        private bool isInit_effectskinid;
        private int _effectskinid;
        public int effectskinid
        {
            get
            {
                if (!isInit_effectskinid) { isInit_effectskinid = true; _effectskinid = GetInt("effectskinid"); }
                return _effectskinid;
            }
        }

        /// <summary> UI中偏移  </summary>
        private bool isInit_uioffset;
        private List<float> _uioffset;
        public List<float> uioffset
        {
            get
            {
                if (!isInit_uioffset) { isInit_uioffset = true; _uioffset = GetFloatList("uioffset"); }
                return _uioffset;
            }
        }

        /// <summary> UI中缩放比例  </summary>
        private bool isInit_uiscale;
        private float _uiscale;
        public float uiscale
        {
            get
            {
                if (!isInit_uiscale) { isInit_uiscale = true; _uiscale = GetFloat("uiscale"); }
                return _uiscale;
            }
        }

        /// <summary> 战斗场景缩放比例  </summary>
        private bool isInit_scenescale;
        private float _scenescale;
        public float scenescale
        {
            get
            {
                if (!isInit_scenescale) { isInit_scenescale = true; _scenescale = GetFloat("scenescale"); }
                return _scenescale;
            }
        }

        /// <summary> 特效缩放比例  </summary>
        private bool isInit_effectscale;
        private float _effectscale;
        public float effectscale
        {
            get
            {
                if (!isInit_effectscale) { isInit_effectscale = true; _effectscale = GetFloat("effectscale"); }
                return _effectscale;
            }
        }

        /// <summary> 宠物范围半径  </summary>
        private bool isInit_rangeradias;
        private float _rangeradias;
        public float rangeradias
        {
            get
            {
                if (!isInit_rangeradias) { isInit_rangeradias = true; _rangeradias = GetFloat("rangeradias"); }
                return _rangeradias;
            }
        }

        /// <summary> 宠物受击点高度  </summary>
        private bool isInit_hitpos;
        private float _hitpos;
        public float hitpos
        {
            get
            {
                if (!isInit_hitpos) { isInit_hitpos = true; _hitpos = GetFloat("hitpos"); }
                return _hitpos;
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
