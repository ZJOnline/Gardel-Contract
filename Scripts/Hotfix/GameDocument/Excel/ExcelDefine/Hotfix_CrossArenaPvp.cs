using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaPvp : HotfixConfigBase
    {
        /// <summary> 唯一标识,不要去改 * </summary>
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

        /// <summary> 彩头  </summary>
        private bool isInit_consume;
        private List<List<int>> _consume;
        public List<List<int>> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList2("consume"); }
                return _consume;
            }
        }

        /// <summary> 战力区间(按照玩家战力的百分比分子,左为最小,右为最大)  </summary>
        private bool isInit_powerlimit;
        private List<int> _powerlimit;
        public List<int> powerlimit
        {
            get
            {
                if (!isInit_powerlimit) { isInit_powerlimit = true; _powerlimit = GetIntList("powerlimit"); }
                return _powerlimit;
            }
        }

        /// <summary> 等级区间(按照玩家等级的百分比分子,左为最小,右为最大)  </summary>
        private bool isInit_levellimit;
        private List<int> _levellimit;
        public List<int> levellimit
        {
            get
            {
                if (!isInit_levellimit) { isInit_levellimit = true; _levellimit = GetIntList("levellimit"); }
                return _levellimit;
            }
        }

        /// <summary> 最大禁用宠物限制数量  </summary>
        private bool isInit_blackpetnum;
        private int _blackpetnum;
        public int blackpetnum
        {
            get
            {
                if (!isInit_blackpetnum) { isInit_blackpetnum = true; _blackpetnum = GetInt("blackpetnum"); }
                return _blackpetnum;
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
