using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineEpisodePlotReviewConfig : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 显示的名称  </summary>
        private bool isInit_sayname;
        private int _sayname;
        public int sayname
        {
            get
            {
                if (!isInit_sayname) { isInit_sayname = true; _sayname = GetInt("sayname"); }
                return _sayname;
            }
        }

        /// <summary> 显示的文本  </summary>
        private bool isInit_descid;
        private int _descid;
        public int descid
        {
            get
            {
                if (!isInit_descid) { isInit_descid = true; _descid = GetInt("descid"); }
                return _descid;
            }
        }

        /// <summary> 后续分支Id  </summary>
        private bool isInit_branchlist;
        private List<int> _branchlist;
        public List<int> branchlist
        {
            get
            {
                if (!isInit_branchlist) { isInit_branchlist = true; _branchlist = GetIntList("branchlist"); }
                return _branchlist;
            }
        }

        /// <summary> 后续Id  </summary>
        private bool isInit_nextid;
        private int _nextid;
        public int nextid
        {
            get
            {
                if (!isInit_nextid) { isInit_nextid = true; _nextid = GetInt("nextid"); }
                return _nextid;
            }
        }

        /// <summary> Plot表Id  </summary>
        private bool isInit_plotid;
        private int _plotid;
        public int plotid
        {
            get
            {
                if (!isInit_plotid) { isInit_plotid = true; _plotid = GetInt("plotid"); }
                return _plotid;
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
