using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class VIPConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 总经验  </summary>
        public int needtotalexp;
        /// <summary> 标题  </summary>
        public int name;
        /// <summary> 描述  </summary>
        public List<int> desc;
        /// <summary> 等级礼包  </summary>
        public List<List<int>> lvgiftbag;
        /// <summary> 金币兑换加成  </summary>
        public int glodexaddtion;
        /// <summary> 金币兑换次数上限  </summary>
        public int goldexupperlimit;
        /// <summary> 挂机产出加成  </summary>
        public List<List<int>> onhookexaddtion;
        /// <summary> 宠物委托每日可完成次数  </summary>
        public int petmissiondailytimes;
        /// <summary> 虚空秘境免费复活次数  </summary>
        public int patrolreborntimes;
        /// <summary> 增加可购买资源副本的次数  </summary>
        public int buyrescopylimit;
        /// <summary> 每日快速挂机次数上限  </summary>
        public int quickonhooktimes;
        /// <summary> 迷雾森林获取额外资源点千分比  </summary>
        public int gainmistbagextrarate;
        /// <summary> 精品商城属性次数限制  </summary>
        public int boutiquemanualrefreshlimit;
        /// <summary> 契约者试炼复活次数  </summary>
        public int bravechallengereborntimes;
        /// <summary> 竞技场购买门票上限  </summary>
        public int arenaticketbuylimit;
        /// <summary> 抓鬼免费次数  </summary>
        public int ghostbusterfreecount;
        /// <summary> 挂机时间  </summary>
        public int onhooktime;
        /// <summary> 资源副本加成百分比  </summary>
        public int rescopyexaddtion;
        /// <summary> 风暴之塔次数增加  </summary>
        public int plusboostowertimes;
        /// <summary> 矿区每日奖励限制加成  </summary>
        public int minedailyrewardexrate;
        /// <summary> 矿区奖励加成*1000  </summary>
        public int mineexaddition;
        /// <summary> boss塔挑战次数  </summary>
        public int bosstowerchallengetimes;
        /// <summary> 好友数量上限  </summary>
        public int friendlimit;
        /// <summary> 友情卡每日获取上限  </summary>
        public int frienditemgainlimit;
        /// <summary> 购买等级礼包价格  </summary>
        public List<List<int>> buylvlgiftprice;
        /// <summary> 组队/擂台幻境集结玩法每周可购买复活次数  </summary>
        public int cpdailyrevive;
        /// <summary> 组队/擂台幻境集结玩法每周可购买的次数  </summary>
        public int cpweeklybuycount;
        /// <summary> 石头峡谷刷新购买上限  </summary>
        public int stonrriftrefreshlimitbuy;
        /// <summary> 石头峡谷偷取买上限  </summary>
        public int stonrriftsteallimitbuy;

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
