using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GloryRoadStageConfig : HotfixConfigBase
    {
        /// <summary> 序号(阶段) * </summary>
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

        /// <summary> 阶段名  </summary>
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

        /// <summary> 阶段包含的范围  </summary>
        private bool isInit_range;
        private List<int> _range;
        public List<int> range
        {
            get
            {
                if (!isInit_range) { isInit_range = true; _range = GetIntList("range"); }
                return _range;
            }
        }

        /// <summary> 进阶提示  </summary>
        private bool isInit_tipsid;
        private int _tipsid;
        public int tipsid
        {
            get
            {
                if (!isInit_tipsid) { isInit_tipsid = true; _tipsid = GetInt("tipsid"); }
                return _tipsid;
            }
        }

        /// <summary> 失败提示  </summary>
        private bool isInit_failtipsid;
        private int _failtipsid;
        public int failtipsid
        {
            get
            {
                if (!isInit_failtipsid) { isInit_failtipsid = true; _failtipsid = GetInt("failtipsid"); }
                return _failtipsid;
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
