using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillAroundBullet : ConfigBase
    {
        /// <summary> 环绕子弹Id * </summary>
        public int id;
        /// <summary> 是否自动发射  </summary>
        public bool isautoemit;
        /// <summary>
        ///索敌半径
        ///(由单体技能释放时，此字段无效)
        /// </summary>
        public float radius;
        /// <summary>
        ///目标阵营
        ///(由单体技能释放时，此字段无效)
        /// </summary>
        public int camp;
        /// <summary> 发射速度  </summary>
        public float emitspeed;
        /// <summary>
        ///子弹特效
        ///(FightEffect)
        /// </summary>
        public int fxid;
        /// <summary> 最大数量  </summary>
        public int maxnum;
        /// <summary> 发射时间间隔  </summary>
        public float interval;
        /// <summary> 围绕中心点  </summary>
        public List<float> aroundcenter;
        /// <summary> 环绕半径  </summary>
        public float aroundradias;
        /// <summary> 环绕速度  </summary>
        public float aroundspeed;
        /// <summary> 发射偏移点  </summary>
        public List<float> emitpoint;
        /// <summary> 命中效果  </summary>
        public List<List<float>> skilleffect;
        /// <summary> 命中特效Id  </summary>
        public int hiteffectid;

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
