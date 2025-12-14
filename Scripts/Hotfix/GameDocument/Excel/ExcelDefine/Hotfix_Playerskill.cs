using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Playerskill : HotfixConfigBase
    {
        /// <summary> 技能ID * </summary>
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

        /// <summary> 技能名称  </summary>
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

        /// <summary> 技能图标ID  </summary>
        private bool isInit_skillres;
        private string _skillres;
        public string skillres
        {
            get
            {
                if (!isInit_skillres) { isInit_skillres = true; _skillres = GetString("skillres"); }
                return _skillres;
            }
        }

        /// <summary> 解锁等级  </summary>
        private bool isInit_unlock;
        private int _unlock;
        public int unlock
        {
            get
            {
                if (!isInit_unlock) { isInit_unlock = true; _unlock = GetInt("unlock"); }
                return _unlock;
            }
        }

        /// <summary> 技能描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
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
