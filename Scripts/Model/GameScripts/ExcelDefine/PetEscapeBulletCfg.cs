using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetEscapeBulletCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> icon  </summary>
        public string icon;
        /// <summary> 子弹类型  </summary>
        public int type;
        /// <summary> 碰撞盒大小  </summary>
        public List<int> collidersize;
        /// <summary> 图片大小  </summary>
        public List<int> iconsize;
        /// <summary> 增加血量  </summary>
        public int addblood;
        /// <summary> 增加积分  </summary>
        public int addscore;
        /// <summary> 速度  </summary>
        public int speed;
        /// <summary> 音效  </summary>
        public int aduio;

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
