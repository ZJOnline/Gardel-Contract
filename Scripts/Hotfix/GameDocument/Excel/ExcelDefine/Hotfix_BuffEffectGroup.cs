using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffEffectGroup : HotfixConfigBase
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

        /// <summary> 特效名  </summary>
        private bool isInit_effectname;
        private string _effectname;
        public string effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetString("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 特效挂点  </summary>
        private bool isInit_effectpoint;
        private int _effectpoint;
        public int effectpoint
        {
            get
            {
                if (!isInit_effectpoint) { isInit_effectpoint = true; _effectpoint = GetInt("effectpoint"); }
                return _effectpoint;
            }
        }

        /// <summary> 是否是多层特效  </summary>
        private bool isInit_isseries;
        private bool _isseries;
        public bool isseries
        {
            get
            {
                if (!isInit_isseries) { isInit_isseries = true; _isseries = GetBool("isseries"); }
                return _isseries;
            }
        }

        /// <summary> 多层特效时，最顶层是否有特效  </summary>
        private bool isInit_hasmaxstackeffect;
        private bool _hasmaxstackeffect;
        public bool hasmaxstackeffect
        {
            get
            {
                if (!isInit_hasmaxstackeffect) { isInit_hasmaxstackeffect = true; _hasmaxstackeffect = GetBool("hasmaxstackeffect"); }
                return _hasmaxstackeffect;
            }
        }

        /// <summary> 材质效果  </summary>
        private bool isInit_style;
        private int _style;
        public int style
        {
            get
            {
                if (!isInit_style) { isInit_style = true; _style = GetInt("style"); }
                return _style;
            }
        }

        /// <summary> 特效组  </summary>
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

        /// <summary> 特效优先级  </summary>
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

        /// <summary> 战斗通用飘字  </summary>
        private bool isInit_fighthud;
        private int _fighthud;
        public int fighthud
        {
            get
            {
                if (!isInit_fighthud) { isInit_fighthud = true; _fighthud = GetInt("fighthud"); }
                return _fighthud;
            }
        }

        /// <summary> 链状特效  </summary>
        private bool isInit_lineeffectname;
        private string _lineeffectname;
        public string lineeffectname
        {
            get
            {
                if (!isInit_lineeffectname) { isInit_lineeffectname = true; _lineeffectname = GetString("lineeffectname"); }
                return _lineeffectname;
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
