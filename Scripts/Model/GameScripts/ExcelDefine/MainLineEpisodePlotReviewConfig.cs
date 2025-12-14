using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineEpisodePlotReviewConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 显示的名称  </summary>
        public int sayname;
        /// <summary> 显示的文本  </summary>
        public int descid;
        /// <summary> 后续分支Id  </summary>
        public List<int> branchlist;
        /// <summary> 后续Id  </summary>
        public int nextid;
        /// <summary> Plot表Id  </summary>
        public int plotid;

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
