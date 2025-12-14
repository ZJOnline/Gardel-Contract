using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistUnitImageConfig : ConfigBase
    {
        /// <summary> Key * </summary>
        public int key;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 名字色值  </summary>
        public string namecolor;
        /// <summary> Spine资源名称  </summary>
        public string spinename;
        /// <summary> 特效名  </summary>
        public string effectname;
        /// <summary> 特效偏移  </summary>
        public List<float> effectoffset;
        /// <summary> 图片名  </summary>
        public string imagename;
        /// <summary> 轴心  </summary>
        public int pivot;
        /// <summary> 缩放比例  </summary>
        public List<float> scale;
        /// <summary>
        ///死亡表现Id
        ///（MistUnitPerform配置Id）
        /// </summary>
        public int deadperformid;
        /// <summary> 自动气泡Id  </summary>
        public int mistunitwordid;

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
