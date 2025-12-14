using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistUnitImageConfig : HotfixConfigBase
    {
        /// <summary> Key * </summary>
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

        /// <summary> 名字色值  </summary>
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

        /// <summary> Spine资源名称  </summary>
        private bool isInit_spinename;
        private string _spinename;
        public string spinename
        {
            get
            {
                if (!isInit_spinename) { isInit_spinename = true; _spinename = GetString("spinename"); }
                return _spinename;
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

        /// <summary> 特效偏移  </summary>
        private bool isInit_effectoffset;
        private List<float> _effectoffset;
        public List<float> effectoffset
        {
            get
            {
                if (!isInit_effectoffset) { isInit_effectoffset = true; _effectoffset = GetFloatList("effectoffset"); }
                return _effectoffset;
            }
        }

        /// <summary> 图片名  </summary>
        private bool isInit_imagename;
        private string _imagename;
        public string imagename
        {
            get
            {
                if (!isInit_imagename) { isInit_imagename = true; _imagename = GetString("imagename"); }
                return _imagename;
            }
        }

        /// <summary> 轴心  </summary>
        private bool isInit_pivot;
        private int _pivot;
        public int pivot
        {
            get
            {
                if (!isInit_pivot) { isInit_pivot = true; _pivot = GetInt("pivot"); }
                return _pivot;
            }
        }

        /// <summary> 缩放比例  </summary>
        private bool isInit_scale;
        private List<float> _scale;
        public List<float> scale
        {
            get
            {
                if (!isInit_scale) { isInit_scale = true; _scale = GetFloatList("scale"); }
                return _scale;
            }
        }

        /// <summary>
        ///死亡表现Id
        ///（MistUnitPerform配置Id）
        /// </summary>
        private bool isInit_deadperformid;
        private int _deadperformid;
        public int deadperformid
        {
            get
            {
                if (!isInit_deadperformid) { isInit_deadperformid = true; _deadperformid = GetInt("deadperformid"); }
                return _deadperformid;
            }
        }

        /// <summary> 自动气泡Id  </summary>
        private bool isInit_mistunitwordid;
        private int _mistunitwordid;
        public int mistunitwordid
        {
            get
            {
                if (!isInit_mistunitwordid) { isInit_mistunitwordid = true; _mistunitwordid = GetInt("mistunitwordid"); }
                return _mistunitwordid;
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
