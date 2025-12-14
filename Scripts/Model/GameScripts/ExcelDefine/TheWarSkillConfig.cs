using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarSkillConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 技能ID  </summary>
        public int skillid;
        /// <summary> 技能等级  </summary>
        public int skilllevel;
        /// <summary> 对应Buff  </summary>
        public int buffid;
        /// <summary> SkillIcon  </summary>
        public string icon;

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
