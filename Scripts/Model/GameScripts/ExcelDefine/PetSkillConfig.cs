using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillConfig : ConfigBase
    {
        /// <summary> ID * </summary>
        public int skillid;
        /// <summary> 中文名  </summary>
        public int skillname;
        /// <summary> 是否展示  </summary>
        public int showonui;
        /// <summary> 图标  </summary>
        public string icon;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 技能种类  </summary>
        public int kind;
        /// <summary> 技能标签（位操作）  </summary>
        public int flag;
        /// <summary> 主动技能优先级  </summary>
        public int priority;
        /// <summary> 是否有技能编辑器编辑的数据  </summary>
        public int hasskillinfo;
        /// <summary> 不可打基地  </summary>
        public bool nothitbasement;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "skillid":
					return skillid;
				default:
					return null;
			}
		}
    }
}
