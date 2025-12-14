using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineEpisodeConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 插曲资源  </summary>
        public string res;
        /// <summary> 插曲名称  </summary>
        public int name;
        /// <summary> 梗概  </summary>
        public int desc;
        /// <summary> 包含的关卡Id  </summary>
        public List<int> episondenodeid;
        /// <summary>   </summary>
        public string nodebgres;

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
