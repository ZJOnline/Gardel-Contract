using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MaxValueCfg : HotfixConfigBase
    {
        /// <summary> 段位 * </summary>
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

        /// <summary> 宠物等级  </summary>
        private bool isInit_petlvl;
        private int _petlvl;
        public int petlvl
        {
            get
            {
                if (!isInit_petlvl) { isInit_petlvl = true; _petlvl = GetInt("petlvl"); }
                return _petlvl;
            }
        }

        /// <summary> 宠物品质  </summary>
        private bool isInit_petrarity;
        private int _petrarity;
        public int petrarity
        {
            get
            {
                if (!isInit_petrarity) { isInit_petrarity = true; _petrarity = GetInt("petrarity"); }
                return _petrarity;
            }
        }

        /// <summary> 进化等级  </summary>
        private bool isInit_petevolvelv;
        private int _petevolvelv;
        public int petevolvelv
        {
            get
            {
                if (!isInit_petevolvelv) { isInit_petevolvelv = true; _petevolvelv = GetInt("petevolvelv"); }
                return _petevolvelv;
            }
        }

        /// <summary> 宠物品质  </summary>
        private bool isInit_pettype;
        private int _pettype;
        public int pettype
        {
            get
            {
                if (!isInit_pettype) { isInit_pettype = true; _pettype = GetInt("pettype"); }
                return _pettype;
            }
        }

        /// <summary> 职业  </summary>
        private bool isInit_petclass;
        private int _petclass;
        public int petclass
        {
            get
            {
                if (!isInit_petclass) { isInit_petclass = true; _petclass = GetInt("petclass"); }
                return _petclass;
            }
        }

        /// <summary> 核心魔灵  </summary>
        private bool isInit_petcore;
        private int _petcore;
        public int petcore
        {
            get
            {
                if (!isInit_petcore) { isInit_petcore = true; _petcore = GetInt("petcore"); }
                return _petcore;
            }
        }

        /// <summary> 宠物id最大值  </summary>
        private bool isInit_petmaxid;
        private int _petmaxid;
        public int petmaxid
        {
            get
            {
                if (!isInit_petmaxid) { isInit_petmaxid = true; _petmaxid = GetInt("petmaxid"); }
                return _petmaxid;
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
