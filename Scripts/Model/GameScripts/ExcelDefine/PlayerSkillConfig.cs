using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PlayerSkillConfig : ConfigBase
    {
        /// <summary> 技能id,技能等级 * </summary>
        public string key;
        /// <summary> 升级类型  </summary>
        public int uptype;
        /// <summary>   </summary>
        public int playerlv;
        /// <summary> 技能id  </summary>
        public int skillid;
        /// <summary> 技能等级  </summary>
        public int level;
        /// <summary> 升级消耗  </summary>
        public List<int> upconsume;
        /// <summary> 升级后增加属性  </summary>
        public List<List<int>> increaseproperty;
        /// <summary> 额外触发属性  </summary>
        public List<List<int>> extraproperty;
        /// <summary> 累计增加属性  </summary>
        public List<List<int>> cumuproperty;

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
