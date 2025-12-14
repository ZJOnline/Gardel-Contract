using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class VirtualFightConfig : ConfigBase
    {
        /// <summary>  纯客户端虚假战斗 * </summary>
        public int id;
        /// <summary> FightMakeId  </summary>
        public int fightmakeid;
        /// <summary> 己方宠物  </summary>
        public List<int> selfpets;
        /// <summary> 敌方宠物  </summary>
        public List<int> enemypets;
        /// <summary> 己方等级  </summary>
        public int selflevel;
        /// <summary> 敌方等级  </summary>
        public int enemylevel;
        /// <summary> 敌方名字  </summary>
        public int enemyname;
        /// <summary> 己方头像  </summary>
        public int selfavatar;
        /// <summary> 敌方头像  </summary>
        public int enemyavatar;
        /// <summary> 己方头像框  </summary>
        public int selfavatarborder;
        /// <summary> 敌方头像框  </summary>
        public int enemyavatarborder;
        /// <summary> 随机数  </summary>
        public int randomseed;
        /// <summary> 操作  </summary>
        public string operation;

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
