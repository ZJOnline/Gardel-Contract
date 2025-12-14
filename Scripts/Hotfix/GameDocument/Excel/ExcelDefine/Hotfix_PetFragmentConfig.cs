using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetFragmentConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 物品名称  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 资源名称1  </summary>
        private bool isInit_icon1;
        private string _icon1;
        public string icon1
        {
            get
            {
                if (!isInit_icon1) { isInit_icon1 = true; _icon1 = GetString("icon1"); }
                return _icon1;
            }
        }

        /// <summary> 资源名称2  </summary>
        private bool isInit_icon2;
        private string _icon2;
        public string icon2
        {
            get
            {
                if (!isInit_icon2) { isInit_icon2 = true; _icon2 = GetString("icon2"); }
                return _icon2;
            }
        }

        /// <summary> 物品描述  </summary>
        private bool isInit_desc_tips;
        private int _desc_tips;
        public int desc_tips
        {
            get
            {
                if (!isInit_desc_tips) { isInit_desc_tips = true; _desc_tips = GetInt("desc_tips"); }
                return _desc_tips;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_debrisrarity;
        private int _debrisrarity;
        public int debrisrarity
        {
            get
            {
                if (!isInit_debrisrarity) { isInit_debrisrarity = true; _debrisrarity = GetInt("debrisrarity"); }
                return _debrisrarity;
            }
        }

        /// <summary> 融合数量  </summary>
        private bool isInit_amount;
        private int _amount;
        public int amount
        {
            get
            {
                if (!isInit_amount) { isInit_amount = true; _amount = GetInt("amount"); }
                return _amount;
            }
        }

        /// <summary> 宠物类型  </summary>
        private bool isInit_debristype;
        private int _debristype;
        public int debristype
        {
            get
            {
                if (!isInit_debristype) { isInit_debristype = true; _debristype = GetInt("debristype"); }
                return _debristype;
            }
        }

        /// <summary> 对应宠物图鉴id  </summary>
        private bool isInit_petid;
        private int _petid;
        public int petid
        {
            get
            {
                if (!isInit_petid) { isInit_petid = true; _petid = GetInt("petid"); }
                return _petid;
            }
        }

        /// <summary> 宠物核心  </summary>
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
