using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBaseProperties : ConfigBase
    {
        /// <summary> ID * </summary>
        public int petid;
        /// <summary> 宠物核心  </summary>
        public int petcore;
        /// <summary> 中文名  </summary>
        public int petname;
        /// <summary> 显示资源  </summary>
        public string petres;
        /// <summary> 图鉴显示  </summary>
        public int showmap;
        /// <summary> 初始品质  </summary>
        public int startrarity;
        /// <summary> 最大品质  </summary>
        public int maxrarity;
        /// <summary> 类型  </summary>
        public int attacktype;
        /// <summary> 职业  </summary>
        public int petclass;
        /// <summary> 种族  </summary>
        public int pettype;
        /// <summary> 标签  </summary>
        public List<int> pettag;
        /// <summary> 进化动作展示  </summary>
        public string petawakeaction;
        /// <summary> 觉醒最高等级  </summary>
        public int maxuplvl;
        /// <summary> 宠物属性*10000  </summary>
        public List<List<int>> petproperties;
        /// <summary> 射程修正系数*1000  </summary>
        public int petextraproperties;
        /// <summary> 射程  </summary>
        public int shootrange;
        /// <summary> 目标  </summary>
        public int shoottarget;
        /// <summary> 技能{技能1,技能2,技能3,技能4}  </summary>
        public List<int> skill;
        /// <summary> 碎片编号 * </summary>
        public int petdebrisid;
        /// <summary> 出生配置Id  </summary>
        public int bornid;
        /// <summary> 死亡配置Id  </summary>
        public int deathid;
        /// <summary> 宠物描述  </summary>
        public int story;
        /// <summary> 已完成宠物  </summary>
        public int petfinished;
        /// <summary> 三选一展示  </summary>
        public string threetooneres;
        /// <summary>
        ///UI点击音效
        ///{{Id2,权重1}|{Id2,权重2}}
        /// </summary>
        public List<List<int>> uiaudioidlist;
        /// <summary>
        ///出场音效
        ///{{Id2,权重1}|{Id2,权重2}}
        /// </summary>
        public List<List<int>> bornaudioidlist;
        /// <summary> 胜利动作1特效  </summary>
        public List<int> wineffects1;
        /// <summary> 胜利动作2特效  </summary>
        public List<int> wineffects2;
        /// <summary> UI中播放的技能  </summary>
        public List<int> uiskills;
        /// <summary> 简短定位描述  </summary>
        public int sortdes;
        /// <summary> 基础介绍  </summary>
        public int basedesc;
        /// <summary> 自选魔灵是否显示  </summary>
        public bool isoptional;
        /// <summary> 属性模板  </summary>
        public int propertymodel;
        /// <summary> 每次受击减少必杀技cd（秒）  </summary>
        public Fix64 reduceskillcdperhited;
        /// <summary>
        ///一定时间内受击减少必杀技cd上限
        ///一定时间配在GameConfig.ReduceSkillCdPerHitedDuration
        /// </summary>
        public Fix64 reduceskillcdperhitedlmt;
        /// <summary> 半身像  </summary>
        public string half_drawicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "petid":
					return petid;
				case "petdebrisid":
					return petdebrisid;
				default:
					return null;
			}
		}
    }
}
