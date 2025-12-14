using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Plot : HotfixConfigBase
    {
        /// <summary> 剧情Id * </summary>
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

        /// <summary> 具体剧情  </summary>
        private bool isInit_plotres;
        private int _plotres;
        public int plotres
        {
            get
            {
                if (!isInit_plotres) { isInit_plotres = true; _plotres = GetInt("plotres"); }
                return _plotres;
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

        /// <summary> 动画  </summary>
        private bool isInit_anim;
        private int _anim;
        public int anim
        {
            get
            {
                if (!isInit_anim) { isInit_anim = true; _anim = GetInt("anim"); }
                return _anim;
            }
        }

        /// <summary> 半身像  </summary>
        private bool isInit_image;
        private string _image;
        public string image
        {
            get
            {
                if (!isInit_image) { isInit_image = true; _image = GetString("image"); }
                return _image;
            }
        }

        /// <summary> 图片资源  </summary>
        private bool isInit_showimage;
        private string _showimage;
        public string showimage
        {
            get
            {
                if (!isInit_showimage) { isInit_showimage = true; _showimage = GetString("showimage"); }
                return _showimage;
            }
        }

        /// <summary> 显示的名字  </summary>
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

        /// <summary> 分支  </summary>
        private bool isInit_branchlist;
        private List<int> _branchlist;
        public List<int> branchlist
        {
            get
            {
                if (!isInit_branchlist) { isInit_branchlist = true; _branchlist = GetIntList("branchlist"); }
                return _branchlist;
            }
        }

        /// <summary> 后续剧情  </summary>
        private bool isInit_nextplotidlist;
        private List<int> _nextplotidlist;
        public List<int> nextplotidlist
        {
            get
            {
                if (!isInit_nextplotidlist) { isInit_nextplotidlist = true; _nextplotidlist = GetIntList("nextplotidlist"); }
                return _nextplotidlist;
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
