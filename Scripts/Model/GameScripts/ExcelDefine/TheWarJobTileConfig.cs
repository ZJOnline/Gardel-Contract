using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarJobTileConfig : ConfigBase
    {
        /// <summary> 职位等级 * </summary>
        public int id;
        /// <summary> 最大携带宠物数  </summary>
        public int maxpetcount;
        /// <summary> 队伍最大宠物数  </summary>
        public int teammaxpetcount;
        /// <summary> 最大占领格子数  </summary>
        public int maxoccupygirdcount;
        /// <summary> 最大进阶等级  </summary>
        public int maxtechlevel;
        /// <summary> 达成条件  </summary>
        public List<int> achievecondition;
        /// <summary> 职位奖励  </summary>
        public List<List<int>> jobtilereward;
        /// <summary> 职位名称  </summary>
        public int jobtilename;
        /// <summary> 职位图标  </summary>
        public string icon;
        /// <summary> 聊天用的背景  </summary>
        public string chaticon;
        /// <summary> 聊天用的颜色  </summary>
        public string chatcolor1;
        /// <summary> 聊天用的颜色  </summary>
        public string chatcolor2;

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
