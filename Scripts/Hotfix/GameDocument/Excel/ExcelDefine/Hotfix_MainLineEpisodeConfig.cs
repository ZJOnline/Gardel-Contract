using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineEpisodeConfig : HotfixConfigBase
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

        /// <summary> 插曲资源  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
            }
        }

        /// <summary> 插曲名称  </summary>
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

        /// <summary> 梗概  </summary>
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

        /// <summary> 包含的关卡Id  </summary>
        private bool isInit_episondenodeid;
        private List<int> _episondenodeid;
        public List<int> episondenodeid
        {
            get
            {
                if (!isInit_episondenodeid) { isInit_episondenodeid = true; _episondenodeid = GetIntList("episondenodeid"); }
                return _episondenodeid;
            }
        }

        /// <summary>   </summary>
        private bool isInit_nodebgres;
        private string _nodebgres;
        public string nodebgres
        {
            get
            {
                if (!isInit_nodebgres) { isInit_nodebgres = true; _nodebgres = GetString("nodebgres"); }
                return _nodebgres;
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
