using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FunctionOpenLvConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 功能名称  </summary>
        public int functionname;
        /// <summary> 是否在主界面上播放开发特效  </summary>
        public bool iseffect;
        /// <summary> 功能图片  </summary>
        public string res;
        /// <summary> 解锁类型  </summary>
        public int unlocktype;
        /// <summary> 解锁需要(与解锁类型对应)  </summary>
        public int unlockneed;
        /// <summary> 功能描述  </summary>
        public int desc;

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
