using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistBuffConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 名称  </summary>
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

        /// <summary> 描述  </summary>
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

        /// <summary> buff持续时间  </summary>
        private bool isInit_lifetime;
        private int _lifetime;
        public int lifetime
        {
            get
            {
                if (!isInit_lifetime) { isInit_lifetime = true; _lifetime = GetInt("lifetime"); }
                return _lifetime;
            }
        }

        /// <summary> 最大堆叠数  </summary>
        private bool isInit_maxstackcount;
        private int _maxstackcount;
        public int maxstackcount
        {
            get
            {
                if (!isInit_maxstackcount) { isInit_maxstackcount = true; _maxstackcount = GetInt("maxstackcount"); }
                return _maxstackcount;
            }
        }

        /// <summary> 是否是读条buff  </summary>
        private bool isInit_isprogressbuff;
        private bool _isprogressbuff;
        public bool isprogressbuff
        {
            get
            {
                if (!isInit_isprogressbuff) { isInit_isprogressbuff = true; _isprogressbuff = GetBool("isprogressbuff"); }
                return _isprogressbuff;
            }
        }

        /// <summary> 是否是Debuff  </summary>
        private bool isInit_isdebuff;
        private bool _isdebuff;
        public bool isdebuff
        {
            get
            {
                if (!isInit_isdebuff) { isInit_isdebuff = true; _isdebuff = GetBool("isdebuff"); }
                return _isdebuff;
            }
        }

        /// <summary> buff特效  </summary>
        private bool isInit_effect;
        private string _effect;
        public string effect
        {
            get
            {
                if (!isInit_effect) { isInit_effect = true; _effect = GetString("effect"); }
                return _effect;
            }
        }

        /// <summary> buff出现特效  </summary>
        private bool isInit_showeffect;
        private string _showeffect;
        public string showeffect
        {
            get
            {
                if (!isInit_showeffect) { isInit_showeffect = true; _showeffect = GetString("showeffect"); }
                return _showeffect;
            }
        }

        /// <summary> buff出现音效  </summary>
        private bool isInit_showsound;
        private int _showsound;
        public int showsound
        {
            get
            {
                if (!isInit_showsound) { isInit_showsound = true; _showsound = GetInt("showsound"); }
                return _showsound;
            }
        }

        /// <summary> buff出现动作  </summary>
        private bool isInit_showanimation;
        private string _showanimation;
        public string showanimation
        {
            get
            {
                if (!isInit_showanimation) { isInit_showanimation = true; _showanimation = GetString("showanimation"); }
                return _showanimation;
            }
        }

        /// <summary> 是否展示在buff栏位  </summary>
        private bool isInit_showinbuffbar;
        private bool _showinbuffbar;
        public bool showinbuffbar
        {
            get
            {
                if (!isInit_showinbuffbar) { isInit_showinbuffbar = true; _showinbuffbar = GetBool("showinbuffbar"); }
                return _showinbuffbar;
            }
        }

        /// <summary> buff出现时是否弹出文字提示  </summary>
        private bool isInit_showtext;
        private bool _showtext;
        public bool showtext
        {
            get
            {
                if (!isInit_showtext) { isInit_showtext = true; _showtext = GetBool("showtext"); }
                return _showtext;
            }
        }

        /// <summary> buff描述  </summary>
        private bool isInit_buffdescribe;
        private int _buffdescribe;
        public int buffdescribe
        {
            get
            {
                if (!isInit_buffdescribe) { isInit_buffdescribe = true; _buffdescribe = GetInt("buffdescribe"); }
                return _buffdescribe;
            }
        }

        /// <summary> buff图标  </summary>
        private bool isInit_bufficon;
        private string _bufficon;
        public string bufficon
        {
            get
            {
                if (!isInit_bufficon) { isInit_bufficon = true; _bufficon = GetString("bufficon"); }
                return _bufficon;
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
