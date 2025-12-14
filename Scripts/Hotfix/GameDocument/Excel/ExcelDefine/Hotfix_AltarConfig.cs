using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AltarConfig : HotfixConfigBase
    {
        /// <summary> 祭坛id * </summary>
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

        /// <summary> 祭坛名字  </summary>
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

        /// <summary> 祭坛消耗  </summary>
        private bool isInit_price;
        private List<int> _price;
        public List<int> price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetIntList("price"); }
                return _price;
            }
        }

        /// <summary> 祭坛icon  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 抽卡几率  </summary>
        private bool isInit_probabilitydesc;
        private List<List<int>> _probabilitydesc;
        public List<List<int>> probabilitydesc
        {
            get
            {
                if (!isInit_probabilitydesc) { isInit_probabilitydesc = true; _probabilitydesc = GetIntList2("probabilitydesc"); }
                return _probabilitydesc;
            }
        }

        /// <summary> 保底抽次  </summary>
        private bool isInit_mustgetdrawtimes;
        private int _mustgetdrawtimes;
        public int mustgetdrawtimes
        {
            get
            {
                if (!isInit_mustgetdrawtimes) { isInit_mustgetdrawtimes = true; _mustgetdrawtimes = GetInt("mustgetdrawtimes"); }
                return _mustgetdrawtimes;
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
