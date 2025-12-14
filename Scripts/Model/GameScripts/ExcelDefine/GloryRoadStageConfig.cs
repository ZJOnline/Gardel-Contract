using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GloryRoadStageConfig : ConfigBase
    {
        /// <summary> 序号(阶段) * </summary>
        public int id;
        /// <summary> 阶段名  </summary>
        public int name;
        /// <summary> 阶段包含的范围  </summary>
        public List<int> range;
        /// <summary> 进阶提示  </summary>
        public int tipsid;
        /// <summary> 失败提示  </summary>
        public int failtipsid;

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
