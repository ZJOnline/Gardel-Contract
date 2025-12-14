using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingLuck : HotfixConfigBase
    {
        /// <summary> 祝福卡ID * </summary>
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

        /// <summary> 类别  </summary>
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

        /// <summary> 参数配置  </summary>
        private bool isInit_configformat;
        private List<List<int>> _configformat;
        public List<List<int>> configformat
        {
            get
            {
                if (!isInit_configformat) { isInit_configformat = true; _configformat = GetIntList2("configformat"); }
                return _configformat;
            }
        }

        /// <summary> 固定buff  </summary>
        private bool isInit_buff;
        private int _buff;
        public int buff
        {
            get
            {
                if (!isInit_buff) { isInit_buff = true; _buff = GetInt("buff"); }
                return _buff;
            }
        }

        /// <summary> 祝福卡图标  </summary>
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

        /// <summary> 特殊祝福卡卡面效果  </summary>
        private bool isInit_speres;
        private string _speres;
        public string speres
        {
            get
            {
                if (!isInit_speres) { isInit_speres = true; _speres = GetString("speres"); }
                return _speres;
            }
        }

        /// <summary> 祝福卡名称  </summary>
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

        /// <summary> 祝福卡描述  </summary>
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

        /// <summary> 品质  </summary>
        private bool isInit_grade;
        private int _grade;
        public int grade
        {
            get
            {
                if (!isInit_grade) { isInit_grade = true; _grade = GetInt("grade"); }
                return _grade;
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
