using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HelpTipContentConfig : HotfixConfigBase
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

        /// <summary> 元素分级（类型）  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 图片名  </summary>
        private bool isInit_pictureid;
        private string _pictureid;
        public string pictureid
        {
            get
            {
                if (!isInit_pictureid) { isInit_pictureid = true; _pictureid = GetString("pictureid"); }
                return _pictureid;
            }
        }

        /// <summary> 图片大小  </summary>
        private bool isInit_picturesize;
        private List<int> _picturesize;
        public List<int> picturesize
        {
            get
            {
                if (!isInit_picturesize) { isInit_picturesize = true; _picturesize = GetIntList("picturesize"); }
                return _picturesize;
            }
        }

        /// <summary> 字体大小  </summary>
        private bool isInit_fontsize;
        private int _fontsize;
        public int fontsize
        {
            get
            {
                if (!isInit_fontsize) { isInit_fontsize = true; _fontsize = GetInt("fontsize"); }
                return _fontsize;
            }
        }

        /// <summary> 元素内行间距  </summary>
        private bool isInit_fontinlinespacing;
        private float _fontinlinespacing;
        public float fontinlinespacing
        {
            get
            {
                if (!isInit_fontinlinespacing) { isInit_fontinlinespacing = true; _fontinlinespacing = GetFloat("fontinlinespacing"); }
                return _fontinlinespacing;
            }
        }

        /// <summary> 元素间行间距  </summary>
        private bool isInit_rowspacint;
        private int _rowspacint;
        public int rowspacint
        {
            get
            {
                if (!isInit_rowspacint) { isInit_rowspacint = true; _rowspacint = GetInt("rowspacint"); }
                return _rowspacint;
            }
        }

        /// <summary> 是否有前缀icon  </summary>
        private bool isInit_prefix;
        private int _prefix;
        public int prefix
        {
            get
            {
                if (!isInit_prefix) { isInit_prefix = true; _prefix = GetInt("prefix"); }
                return _prefix;
            }
        }

        /// <summary> 文本ID  </summary>
        private bool isInit_textcontent;
        private int _textcontent;
        public int textcontent
        {
            get
            {
                if (!isInit_textcontent) { isInit_textcontent = true; _textcontent = GetInt("textcontent"); }
                return _textcontent;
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
