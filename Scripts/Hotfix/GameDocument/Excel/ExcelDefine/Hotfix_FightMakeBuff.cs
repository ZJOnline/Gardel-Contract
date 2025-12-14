using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightMakeBuff : HotfixConfigBase
    {
        /// <summary> FightMakeId(注意，只可用于PVE) * </summary>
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

        /// <summary> 己方Buff  </summary>
        private bool isInit_selfbuffs;
        private List<int> _selfbuffs;
        public List<int> selfbuffs
        {
            get
            {
                if (!isInit_selfbuffs) { isInit_selfbuffs = true; _selfbuffs = GetIntList("selfbuffs"); }
                return _selfbuffs;
            }
        }

        /// <summary> 敌方Buff  </summary>
        private bool isInit_enemybuffs;
        private List<int> _enemybuffs;
        public List<int> enemybuffs
        {
            get
            {
                if (!isInit_enemybuffs) { isInit_enemybuffs = true; _enemybuffs = GetIntList("enemybuffs"); }
                return _enemybuffs;
            }
        }

        /// <summary> 描述  </summary>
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
