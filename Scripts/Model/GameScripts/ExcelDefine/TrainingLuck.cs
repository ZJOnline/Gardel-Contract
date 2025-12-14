using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingLuck : ConfigBase
    {
        /// <summary> 祝福卡ID * </summary>
        public int id;
        /// <summary> 类别  </summary>
        public int type;
        /// <summary> 参数配置  </summary>
        public List<List<int>> configformat;
        /// <summary> 固定buff  </summary>
        public int buff;
        /// <summary> 祝福卡图标  </summary>
        public string icon;
        /// <summary> 特殊祝福卡卡面效果  </summary>
        public string speres;
        /// <summary> 祝福卡名称  </summary>
        public int name;
        /// <summary> 祝福卡描述  </summary>
        public int desc;
        /// <summary> 品质  </summary>
        public int grade;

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
