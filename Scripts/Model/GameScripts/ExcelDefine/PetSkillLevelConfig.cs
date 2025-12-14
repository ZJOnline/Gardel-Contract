using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillLevelConfig : ConfigBase
    {
        /// <summary> 技能id,技能等级 * </summary>
        public string key;
        /// <summary> 技能id  </summary>
        public int skillid;
        /// <summary> 技能等级  </summary>
        public int level;
        /// <summary> 解锁等级  </summary>
        public int unlocklvl;
        /// <summary> 解锁进化等级  </summary>
        public int unlockevolution;
        /// <summary> 上场时技能cd  </summary>
        public int initcd;
        /// <summary> 技能使用后cd  </summary>
        public int cd;
        /// <summary> 时停时长  </summary>
        public Fix64 freezetimeduration;
        /// <summary> 命中效果生效概率  </summary>
        public List<int> abilityrate;
        /// <summary> 技能命中效果列表  </summary>
        public List<List<float>> abilitylist;
        /// <summary> 技能命中目标减少大招cd  </summary>
        public Fix64 reduceultimateskillcd;
        /// <summary> 初始自带技能效果  </summary>
        public List<List<float>> initskilleffect;
        /// <summary> 技能选择阵营，仅用于入场技能、玩家技能拖动到战场上施放前，改变相同阵营宠物材质效果  </summary>
        public int targetcamptype;
        /// <summary> 技能描述参数  </summary>
        public List<float> nextdescparam;
        /// <summary> 技能描述  </summary>
        public int nextdesc;
        /// <summary> 技能描述参数  </summary>
        public List<float> descparam;
        /// <summary> 技能描述  </summary>
        public int desc;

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
