using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArenaDan : ConfigBase
    {
        /// <summary> 段位 * </summary>
        public int id;
        /// <summary> 段位名字  </summary>
        public int name;
        /// <summary> 竞技场名字  </summary>
        public int arenaname;
        /// <summary> 竞技场名字图片  </summary>
        public string nameimg;
        /// <summary> 竞技场名字地图  </summary>
        public string namebgimg;
        /// <summary> 晋级到下一段位需要分数  </summary>
        public int upgradescore;
        /// <summary> 晋级到下一段位需要排名  </summary>
        public int upgraderanking;
        /// <summary> 晋级需要击杀直升次数  </summary>
        public int upgradedirectcount;
        /// <summary> 是否需要段位结算  </summary>
        public bool needsettledan;
        /// <summary> 段位达到奖励  </summary>
        public List<List<int>> danreachreward;
        /// <summary> 称号id  </summary>
        public int titleid;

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
