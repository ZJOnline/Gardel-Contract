using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BraveChallengePoint : HotfixConfigBase
    {
        /// <summary> 关卡Id * </summary>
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

        /// <summary> 节点类型  </summary>
        private bool isInit_pointtype;
        private int _pointtype;
        public int pointtype
        {
            get
            {
                if (!isInit_pointtype) { isInit_pointtype = true; _pointtype = GetInt("pointtype"); }
                return _pointtype;
            }
        }

        /// <summary> 标题  </summary>
        private bool isInit_title;
        private int _title;
        public int title
        {
            get
            {
                if (!isInit_title) { isInit_title = true; _title = GetInt("title"); }
                return _title;
            }
        }

        /// <summary> 获胜条件  </summary>
        private bool isInit_windesc;
        private int _windesc;
        public int windesc
        {
            get
            {
                if (!isInit_windesc) { isInit_windesc = true; _windesc = GetInt("windesc"); }
                return _windesc;
            }
        }

        /// <summary> 节点名字  </summary>
        private bool isInit_nodename;
        private int _nodename;
        public int nodename
        {
            get
            {
                if (!isInit_nodename) { isInit_nodename = true; _nodename = GetInt("nodename"); }
                return _nodename;
            }
        }

        /// <summary> 大尺寸图片  </summary>
        private bool isInit_bigicon;
        private int _bigicon;
        public int bigicon
        {
            get
            {
                if (!isInit_bigicon) { isInit_bigicon = true; _bigicon = GetInt("bigicon"); }
                return _bigicon;
            }
        }

        /// <summary> 小尺寸图片  </summary>
        private bool isInit_smallicon;
        private int _smallicon;
        public int smallicon
        {
            get
            {
                if (!isInit_smallicon) { isInit_smallicon = true; _smallicon = GetInt("smallicon"); }
                return _smallicon;
            }
        }

        /// <summary> 特效  </summary>
        private bool isInit_effect;
        private int _effect;
        public int effect
        {
            get
            {
                if (!isInit_effect) { isInit_effect = true; _effect = GetInt("effect"); }
                return _effect;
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
