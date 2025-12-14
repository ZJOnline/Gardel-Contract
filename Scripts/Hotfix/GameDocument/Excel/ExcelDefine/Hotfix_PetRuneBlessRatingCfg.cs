using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneBlessRatingCfg : HotfixConfigBase
    {
        /// <summary> 键 * </summary>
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

        /// <summary> 符文品质  </summary>
        private bool isInit_runerarity;
        private int _runerarity;
        public int runerarity
        {
            get
            {
                if (!isInit_runerarity) { isInit_runerarity = true; _runerarity = GetInt("runerarity"); }
                return _runerarity;
            }
        }

        /// <summary> 祝福评级  </summary>
        private bool isInit_blesslevel;
        private int _blesslevel;
        public int blesslevel
        {
            get
            {
                if (!isInit_blesslevel) { isInit_blesslevel = true; _blesslevel = GetInt("blesslevel"); }
                return _blesslevel;
            }
        }

        /// <summary> 提供基础属性  </summary>
        private bool isInit_offerproperty;
        private int _offerproperty;
        public int offerproperty
        {
            get
            {
                if (!isInit_offerproperty) { isInit_offerproperty = true; _offerproperty = GetInt("offerproperty"); }
                return _offerproperty;
            }
        }

        /// <summary> 提供额外基础属性提示  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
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
