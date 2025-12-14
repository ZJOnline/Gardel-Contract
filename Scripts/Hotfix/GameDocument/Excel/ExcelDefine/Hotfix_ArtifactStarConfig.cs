using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArtifactStarConfig : HotfixConfigBase
    {
        /// <summary> 神器星级配置ID * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 升星消耗  </summary>
        private bool isInit_upconsume;
        private List<int> _upconsume;
        public List<int> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 提供属性  </summary>
        private bool isInit_increaseproperty;
        private List<List<int>> _increaseproperty;
        public List<List<int>> increaseproperty
        {
            get
            {
                if (!isInit_increaseproperty) { isInit_increaseproperty = true; _increaseproperty = GetIntList2("increaseproperty"); }
                return _increaseproperty;
            }
        }

        /// <summary> 星级技能描述(总览)  </summary>
        private bool isInit_skill_desc_total;
        private int _skill_desc_total;
        public int skill_desc_total
        {
            get
            {
                if (!isInit_skill_desc_total) { isInit_skill_desc_total = true; _skill_desc_total = GetInt("skill_desc_total"); }
                return _skill_desc_total;
            }
        }

        /// <summary> 星级技能描述(分级)  </summary>
        private bool isInit_skill_desc_lvl;
        private int _skill_desc_lvl;
        public int skill_desc_lvl
        {
            get
            {
                if (!isInit_skill_desc_lvl) { isInit_skill_desc_lvl = true; _skill_desc_lvl = GetInt("skill_desc_lvl"); }
                return _skill_desc_lvl;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
