using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RollCard : HotfixConfigBase
    {
        /// <summary> 唯一标识 * </summary>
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

        /// <summary> 卡池名字  </summary>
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

        /// <summary> 单抽消耗  </summary>
        private bool isInit_cost1;
        private List<int> _cost1;
        public List<int> cost1
        {
            get
            {
                if (!isInit_cost1) { isInit_cost1 = true; _cost1 = GetIntList("cost1"); }
                return _cost1;
            }
        }

        /// <summary> 十连消耗  </summary>
        private bool isInit_cost10;
        private List<int> _cost10;
        public List<int> cost10
        {
            get
            {
                if (!isInit_cost10) { isInit_cost10 = true; _cost10 = GetIntList("cost10"); }
                return _cost10;
            }
        }

        /// <summary> 单抽消耗2  </summary>
        private bool isInit_othercost1;
        private List<int> _othercost1;
        public List<int> othercost1
        {
            get
            {
                if (!isInit_othercost1) { isInit_othercost1 = true; _othercost1 = GetIntList("othercost1"); }
                return _othercost1;
            }
        }

        /// <summary> 十连消耗2  </summary>
        private bool isInit_othercost10;
        private List<int> _othercost10;
        public List<int> othercost10
        {
            get
            {
                if (!isInit_othercost10) { isInit_othercost10 = true; _othercost10 = GetIntList("othercost10"); }
                return _othercost10;
            }
        }

        /// <summary> 保底信息  </summary>
        private bool isInit_luckpool;
        private List<int> _luckpool;
        public List<int> luckpool
        {
            get
            {
                if (!isInit_luckpool) { isInit_luckpool = true; _luckpool = GetIntList("luckpool"); }
                return _luckpool;
            }
        }

        /// <summary> 卡池展示的魔灵  </summary>
        private bool isInit_showmodel;
        private List<int> _showmodel;
        public List<int> showmodel
        {
            get
            {
                if (!isInit_showmodel) { isInit_showmodel = true; _showmodel = GetIntList("showmodel"); }
                return _showmodel;
            }
        }

        /// <summary> 魔灵模型位置  </summary>
        private bool isInit_modelposition;
        private List<List<int>> _modelposition;
        public List<List<int>> modelposition
        {
            get
            {
                if (!isInit_modelposition) { isInit_modelposition = true; _modelposition = GetIntList2("modelposition"); }
                return _modelposition;
            }
        }

        /// <summary> 卡池类型  </summary>
        private bool isInit_enumcardpool;
        private int _enumcardpool;
        public int enumcardpool
        {
            get
            {
                if (!isInit_enumcardpool) { isInit_enumcardpool = true; _enumcardpool = GetInt("enumcardpool"); }
                return _enumcardpool;
            }
        }

        /// <summary> 概率信息  </summary>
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
