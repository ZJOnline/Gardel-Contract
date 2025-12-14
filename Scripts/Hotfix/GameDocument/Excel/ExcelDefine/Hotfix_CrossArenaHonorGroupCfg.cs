using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaHonorGroupCfg : HotfixConfigBase
    {
        /// <summary> 分组 * </summary>
        private bool isInit_group;
        private int _group;
        public int group
        {
            get
            {
                if (!isInit_group) { isInit_group = true; _group = GetInt("group"); }
                return _group;
            }
        }

        /// <summary> 预制名  </summary>
        private bool isInit_prefab;
        private string _prefab;
        public string prefab
        {
            get
            {
                if (!isInit_prefab) { isInit_prefab = true; _prefab = GetString("prefab"); }
                return _prefab;
            }
        }

        /// <summary> 名字  </summary>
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

        /// <summary> 红点  </summary>
        private bool isInit_redpointname;
        private string _redpointname;
        public string redpointname
        {
            get
            {
                if (!isInit_redpointname) { isInit_redpointname = true; _redpointname = GetString("redpointname"); }
                return _redpointname;
            }
        }

        /// <summary> 分组包含的大分类  </summary>
        private bool isInit_bigtypelist;
        private List<int> _bigtypelist;
        public List<int> bigtypelist
        {
            get
            {
                if (!isInit_bigtypelist) { isInit_bigtypelist = true; _bigtypelist = GetIntList("bigtypelist"); }
                return _bigtypelist;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "group":
					return group;
				default:
					return null;
			}
		}
    }
}
