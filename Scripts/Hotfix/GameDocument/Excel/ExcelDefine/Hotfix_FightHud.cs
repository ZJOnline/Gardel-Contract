using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightHud : HotfixConfigBase
    {
        /// <summary> 飘字类型*10 + 飘字方类型 * </summary>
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

        /// <summary> 初始位置偏移  </summary>
        private bool isInit_offsety;
        private float _offsety;
        public float offsety
        {
            get
            {
                if (!isInit_offsety) { isInit_offsety = true; _offsety = GetFloat("offsety"); }
                return _offsety;
            }
        }

        /// <summary> 文字组合样式  </summary>
        private bool isInit_textstyle;
        private int _textstyle;
        public int textstyle
        {
            get
            {
                if (!isInit_textstyle) { isInit_textstyle = true; _textstyle = GetInt("textstyle"); }
                return _textstyle;
            }
        }

        /// <summary> 动画样式  </summary>
        private bool isInit_animationstyle;
        private int _animationstyle;
        public int animationstyle
        {
            get
            {
                if (!isInit_animationstyle) { isInit_animationstyle = true; _animationstyle = GetInt("animationstyle"); }
                return _animationstyle;
            }
        }

        /// <summary> 队列  </summary>
        private bool isInit_queueindex;
        private int _queueindex;
        public int queueindex
        {
            get
            {
                if (!isInit_queueindex) { isInit_queueindex = true; _queueindex = GetInt("queueindex"); }
                return _queueindex;
            }
        }

        /// <summary> 文字  </summary>
        private bool isInit_word;
        private string _word;
        public string word
        {
            get
            {
                if (!isInit_word) { isInit_word = true; _word = GetString("word"); }
                return _word;
            }
        }

        /// <summary> 文字英文版  </summary>
        private bool isInit_worden;
        private string _worden;
        public string worden
        {
            get
            {
                if (!isInit_worden) { isInit_worden = true; _worden = GetString("worden"); }
                return _worden;
            }
        }

        /// <summary> 文字繁体版  </summary>
        private bool isInit_wordt;
        private string _wordt;
        public string wordt
        {
            get
            {
                if (!isInit_wordt) { isInit_wordt = true; _wordt = GetString("wordt"); }
                return _wordt;
            }
        }

        /// <summary> 符号  </summary>
        private bool isInit_sign;
        private string _sign;
        public string sign
        {
            get
            {
                if (!isInit_sign) { isInit_sign = true; _sign = GetString("sign"); }
                return _sign;
            }
        }

        /// <summary> 数字  </summary>
        private bool isInit_value;
        private string _value;
        public string value
        {
            get
            {
                if (!isInit_value) { isInit_value = true; _value = GetString("value"); }
                return _value;
            }
        }

        /// <summary> 克制  </summary>
        private bool isInit_restraint;
        private string _restraint;
        public string restraint
        {
            get
            {
                if (!isInit_restraint) { isInit_restraint = true; _restraint = GetString("restraint"); }
                return _restraint;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
