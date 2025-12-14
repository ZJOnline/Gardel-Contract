using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistJewelryConfig : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 消耗体力  </summary>
        private bool isInit_needstamina;
        private int _needstamina;
        public int needstamina
        {
            get
            {
                if (!isInit_needstamina) { isInit_needstamina = true; _needstamina = GetInt("needstamina"); }
                return _needstamina;
            }
        }

        /// <summary> 怪物预制件  </summary>
        private bool isInit_monsterprefab;
        private string _monsterprefab;
        public string monsterprefab
        {
            get
            {
                if (!isInit_monsterprefab) { isInit_monsterprefab = true; _monsterprefab = GetString("monsterprefab"); }
                return _monsterprefab;
            }
        }

        /// <summary> 怪物名称  </summary>
        private bool isInit_monstername;
        private int _monstername;
        public int monstername
        {
            get
            {
                if (!isInit_monstername) { isInit_monstername = true; _monstername = GetInt("monstername"); }
                return _monstername;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_monsterdesc;
        private int _monsterdesc;
        public int monsterdesc
        {
            get
            {
                if (!isInit_monsterdesc) { isInit_monsterdesc = true; _monsterdesc = GetInt("monsterdesc"); }
                return _monsterdesc;
            }
        }

        /// <summary> 挑战奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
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
