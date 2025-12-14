using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Plot : ConfigBase
    {
        /// <summary> 剧情Id * </summary>
        public int id;
        /// <summary> 具体剧情  </summary>
        public int plotres;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 动画  </summary>
        public int anim;
        /// <summary> 半身像  </summary>
        public string image;
        /// <summary> 图片资源  </summary>
        public string showimage;
        /// <summary> 显示的名字  </summary>
        public int name;
        /// <summary> 分支  </summary>
        public List<int> branchlist;
        /// <summary> 后续剧情  </summary>
        public List<int> nextplotidlist;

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
