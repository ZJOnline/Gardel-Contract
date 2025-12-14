using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistPlayerSkillCfg : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 图标  </summary>
        public string icon;
        /// <summary> 分组  </summary>
        public int groupid;
        /// <summary> 是否显示  </summary>
        public bool isshowui;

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
