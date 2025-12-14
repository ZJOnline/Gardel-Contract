using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightBalance : HotfixConfigBase
    {
        /// <summary> 类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 高战力/低战力  </summary>
        private bool isInit_ratio;
        private float _ratio;
        public float ratio
        {
            get
            {
                if (!isInit_ratio) { isInit_ratio = true; _ratio = GetFloat("ratio"); }
                return _ratio;
            }
        }

        /// <summary> 高战力效果加成  </summary>
        private bool isInit_ability;
        private List<List<float>> _ability;
        public List<List<float>> ability
        {
            get
            {
                if (!isInit_ability) { isInit_ability = true; _ability = GetFloatList2("ability"); }
                return _ability;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
