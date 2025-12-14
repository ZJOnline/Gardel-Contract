using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillConfig : HotfixConfigBase
    {
        /// <summary> ID * </summary>
        private bool isInit_skillid;
        private int _skillid;
        public int skillid
        {
            get
            {
                if (!isInit_skillid) { isInit_skillid = true; _skillid = GetInt("skillid"); }
                return _skillid;
            }
        }

        /// <summary> 中文名  </summary>
        private bool isInit_skillname;
        private int _skillname;
        public int skillname
        {
            get
            {
                if (!isInit_skillname) { isInit_skillname = true; _skillname = GetInt("skillname"); }
                return _skillname;
            }
        }

        /// <summary> 是否展示  </summary>
        private bool isInit_showonui;
        private int _showonui;
        public int showonui
        {
            get
            {
                if (!isInit_showonui) { isInit_showonui = true; _showonui = GetInt("showonui"); }
                return _showonui;
            }
        }

        /// <summary> 图标  </summary>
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

        /// <summary> 技能种类  </summary>
        private bool isInit_kind;
        private int _kind;
        public int kind
        {
            get
            {
                if (!isInit_kind) { isInit_kind = true; _kind = GetInt("kind"); }
                return _kind;
            }
        }

        /// <summary> 技能标签（位操作）  </summary>
        private bool isInit_flag;
        private int _flag;
        public int flag
        {
            get
            {
                if (!isInit_flag) { isInit_flag = true; _flag = GetInt("flag"); }
                return _flag;
            }
        }

        /// <summary> 主动技能优先级  </summary>
        private bool isInit_priority;
        private int _priority;
        public int priority
        {
            get
            {
                if (!isInit_priority) { isInit_priority = true; _priority = GetInt("priority"); }
                return _priority;
            }
        }

        /// <summary> 是否有技能编辑器编辑的数据  </summary>
        private bool isInit_hasskillinfo;
        private int _hasskillinfo;
        public int hasskillinfo
        {
            get
            {
                if (!isInit_hasskillinfo) { isInit_hasskillinfo = true; _hasskillinfo = GetInt("hasskillinfo"); }
                return _hasskillinfo;
            }
        }

        /// <summary> 不可打基地  </summary>
        private bool isInit_nothitbasement;
        private bool _nothitbasement;
        public bool nothitbasement
        {
            get
            {
                if (!isInit_nothitbasement) { isInit_nothitbasement = true; _nothitbasement = GetBool("nothitbasement"); }
                return _nothitbasement;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "skillid":
					return skillid;
				default:
					return null;
			}
		}
    }
}
