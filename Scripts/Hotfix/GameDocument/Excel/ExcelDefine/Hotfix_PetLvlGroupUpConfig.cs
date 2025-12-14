using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetLvlGroupUpConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 攻防血成长系数  </summary>
        private bool isInit_factor;
        private List<List<int>> _factor;
        public List<List<int>> factor
        {
            get
            {
                if (!isInit_factor) { isInit_factor = true; _factor = GetIntList2("factor"); }
                return _factor;
            }
        }

        /// <summary> 怪物攻防血成长系数  </summary>
        private bool isInit_monsterfactor;
        private List<List<int>> _monsterfactor;
        public List<List<int>> monsterfactor
        {
            get
            {
                if (!isInit_monsterfactor) { isInit_monsterfactor = true; _monsterfactor = GetIntList2("monsterfactor"); }
                return _monsterfactor;
            }
        }

        /// <summary> 其他属性成长系数  </summary>
        private bool isInit_otherfactors;
        private List<List<int>> _otherfactors;
        public List<List<int>> otherfactors
        {
            get
            {
                if (!isInit_otherfactors) { isInit_otherfactors = true; _otherfactors = GetIntList2("otherfactors"); }
                return _otherfactors;
            }
        }

        /// <summary> 怪物其他属性成长系数  </summary>
        private bool isInit_monsterotherfactors;
        private List<List<int>> _monsterotherfactors;
        public List<List<int>> monsterotherfactors
        {
            get
            {
                if (!isInit_monsterotherfactors) { isInit_monsterotherfactors = true; _monsterotherfactors = GetIntList2("monsterotherfactors"); }
                return _monsterotherfactors;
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
