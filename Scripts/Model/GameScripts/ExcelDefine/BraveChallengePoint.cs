using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BraveChallengePoint : ConfigBase
    {
        /// <summary> 关卡Id * </summary>
        public int id;
        /// <summary> 节点类型  </summary>
        public int pointtype;
        /// <summary> 标题  </summary>
        public int title;
        /// <summary> 获胜条件  </summary>
        public int windesc;
        /// <summary> 节点名字  </summary>
        public int nodename;
        /// <summary> 大尺寸图片  </summary>
        public int bigicon;
        /// <summary> 小尺寸图片  </summary>
        public int smallicon;
        /// <summary> 特效  </summary>
        public int effect;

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
