using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PlotAffect : HotfixConfigBase
    {
        /// <summary> NodeId * </summary>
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

        /// <summary>  影响node的剧情id  </summary>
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

        /// <summary> 新NodeId  </summary>
        private bool isInit_newnodeid;
        private int _newnodeid;
        public int newnodeid
        {
            get
            {
                if (!isInit_newnodeid) { isInit_newnodeid = true; _newnodeid = GetInt("newnodeid"); }
                return _newnodeid;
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
