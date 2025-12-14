using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RarityConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 战斗血条品质图片  </summary>
        private bool isInit_fighticon;
        private string _fighticon;
        public string fighticon
        {
            get
            {
                if (!isInit_fighticon) { isInit_fighticon = true; _fighticon = GetString("fighticon"); }
                return _fighticon;
            }
        }

        /// <summary> 是否是高阶  </summary>
        private bool isInit_ishigh;
        private bool _ishigh;
        public bool ishigh
        {
            get
            {
                if (!isInit_ishigh) { isInit_ishigh = true; _ishigh = GetBool("ishigh"); }
                return _ishigh;
            }
        }

        /// <summary> 背景图片  </summary>
        private bool isInit_bgicon;
        private string _bgicon;
        public string bgicon
        {
            get
            {
                if (!isInit_bgicon) { isInit_bgicon = true; _bgicon = GetString("bgicon"); }
                return _bgicon;
            }
        }

        /// <summary> 名字颜色  </summary>
        private bool isInit_namecolor;
        private string _namecolor;
        public string namecolor
        {
            get
            {
                if (!isInit_namecolor) { isInit_namecolor = true; _namecolor = GetString("namecolor"); }
                return _namecolor;
            }
        }

        /// <summary> 宠物品质标签名  </summary>
        private bool isInit_tag;
        private int _tag;
        public int tag
        {
            get
            {
                if (!isInit_tag) { isInit_tag = true; _tag = GetInt("tag"); }
                return _tag;
            }
        }

        /// <summary>   </summary>
        private bool isInit_tagicon;
        private string _tagicon;
        public string tagicon
        {
            get
            {
                if (!isInit_tagicon) { isInit_tagicon = true; _tagicon = GetString("tagicon"); }
                return _tagicon;
            }
        }

        /// <summary> 有光的品质图片  </summary>
        private bool isInit_haloicon;
        private string _haloicon;
        public string haloicon
        {
            get
            {
                if (!isInit_haloicon) { isInit_haloicon = true; _haloicon = GetString("haloicon"); }
                return _haloicon;
            }
        }

        /// <summary> 钻石形状的品质图片  </summary>
        private bool isInit_diammonicon;
        private string _diammonicon;
        public string diammonicon
        {
            get
            {
                if (!isInit_diammonicon) { isInit_diammonicon = true; _diammonicon = GetString("diammonicon"); }
                return _diammonicon;
            }
        }

        /// <summary> 气泡  </summary>
        private bool isInit_bubblebg;
        private string _bubblebg;
        public string bubblebg
        {
            get
            {
                if (!isInit_bubblebg) { isInit_bubblebg = true; _bubblebg = GetString("bubblebg"); }
                return _bubblebg;
            }
        }

        /// <summary> 可变icon  </summary>
        private bool isInit_uncertainicon;
        private string _uncertainicon;
        public string uncertainicon
        {
            get
            {
                if (!isInit_uncertainicon) { isInit_uncertainicon = true; _uncertainicon = GetString("uncertainicon"); }
                return _uncertainicon;
            }
        }

        /// <summary> 抽卡背景  </summary>
        private bool isInit_drawcardbg;
        private string _drawcardbg;
        public string drawcardbg
        {
            get
            {
                if (!isInit_drawcardbg) { isInit_drawcardbg = true; _drawcardbg = GetString("drawcardbg"); }
                return _drawcardbg;
            }
        }

        /// <summary> 训练营卡包名字  </summary>
        private bool isInit_trainpackname;
        private int _trainpackname;
        public int trainpackname
        {
            get
            {
                if (!isInit_trainpackname) { isInit_trainpackname = true; _trainpackname = GetInt("trainpackname"); }
                return _trainpackname;
            }
        }

        /// <summary> 核心魔灵装饰物  </summary>
        private bool isInit_petcoredecoration;
        private string _petcoredecoration;
        public string petcoredecoration
        {
            get
            {
                if (!isInit_petcoredecoration) { isInit_petcoredecoration = true; _petcoredecoration = GetString("petcoredecoration"); }
                return _petcoredecoration;
            }
        }

        /// <summary> 核心魔灵背景  </summary>
        private bool isInit_petcorebg;
        private string _petcorebg;
        public string petcorebg
        {
            get
            {
                if (!isInit_petcorebg) { isInit_petcorebg = true; _petcorebg = GetString("petcorebg"); }
                return _petcorebg;
            }
        }

        /// <summary> 非核心魔灵背景  </summary>
        private bool isInit_nopetcorebg;
        private string _nopetcorebg;
        public string nopetcorebg
        {
            get
            {
                if (!isInit_nopetcorebg) { isInit_nopetcorebg = true; _nopetcorebg = GetString("nopetcorebg"); }
                return _nopetcorebg;
            }
        }

        /// <summary> 魔灵碎片图片  </summary>
        private bool isInit_fragmenticon;
        private string _fragmenticon;
        public string fragmenticon
        {
            get
            {
                if (!isInit_fragmenticon) { isInit_fragmenticon = true; _fragmenticon = GetString("fragmenticon"); }
                return _fragmenticon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
