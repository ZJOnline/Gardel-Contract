using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_VIPConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 总经验  </summary>
        private bool isInit_needtotalexp;
        private int _needtotalexp;
        public int needtotalexp
        {
            get
            {
                if (!isInit_needtotalexp) { isInit_needtotalexp = true; _needtotalexp = GetInt("needtotalexp"); }
                return _needtotalexp;
            }
        }

        /// <summary> 标题  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_desc;
        private List<int> _desc;
        public List<int> desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetIntList("desc"); }
                return _desc;
            }
        }

        /// <summary> 等级礼包  </summary>
        private bool isInit_lvgiftbag;
        private List<List<int>> _lvgiftbag;
        public List<List<int>> lvgiftbag
        {
            get
            {
                if (!isInit_lvgiftbag) { isInit_lvgiftbag = true; _lvgiftbag = GetIntList2("lvgiftbag"); }
                return _lvgiftbag;
            }
        }

        /// <summary> 金币兑换加成  </summary>
        private bool isInit_glodexaddtion;
        private int _glodexaddtion;
        public int glodexaddtion
        {
            get
            {
                if (!isInit_glodexaddtion) { isInit_glodexaddtion = true; _glodexaddtion = GetInt("glodexaddtion"); }
                return _glodexaddtion;
            }
        }

        /// <summary> 金币兑换次数上限  </summary>
        private bool isInit_goldexupperlimit;
        private int _goldexupperlimit;
        public int goldexupperlimit
        {
            get
            {
                if (!isInit_goldexupperlimit) { isInit_goldexupperlimit = true; _goldexupperlimit = GetInt("goldexupperlimit"); }
                return _goldexupperlimit;
            }
        }

        /// <summary> 挂机产出加成  </summary>
        private bool isInit_onhookexaddtion;
        private List<List<int>> _onhookexaddtion;
        public List<List<int>> onhookexaddtion
        {
            get
            {
                if (!isInit_onhookexaddtion) { isInit_onhookexaddtion = true; _onhookexaddtion = GetIntList2("onhookexaddtion"); }
                return _onhookexaddtion;
            }
        }

        /// <summary> 宠物委托每日可完成次数  </summary>
        private bool isInit_petmissiondailytimes;
        private int _petmissiondailytimes;
        public int petmissiondailytimes
        {
            get
            {
                if (!isInit_petmissiondailytimes) { isInit_petmissiondailytimes = true; _petmissiondailytimes = GetInt("petmissiondailytimes"); }
                return _petmissiondailytimes;
            }
        }

        /// <summary> 虚空秘境免费复活次数  </summary>
        private bool isInit_patrolreborntimes;
        private int _patrolreborntimes;
        public int patrolreborntimes
        {
            get
            {
                if (!isInit_patrolreborntimes) { isInit_patrolreborntimes = true; _patrolreborntimes = GetInt("patrolreborntimes"); }
                return _patrolreborntimes;
            }
        }

        /// <summary> 增加可购买资源副本的次数  </summary>
        private bool isInit_buyrescopylimit;
        private int _buyrescopylimit;
        public int buyrescopylimit
        {
            get
            {
                if (!isInit_buyrescopylimit) { isInit_buyrescopylimit = true; _buyrescopylimit = GetInt("buyrescopylimit"); }
                return _buyrescopylimit;
            }
        }

        /// <summary> 每日快速挂机次数上限  </summary>
        private bool isInit_quickonhooktimes;
        private int _quickonhooktimes;
        public int quickonhooktimes
        {
            get
            {
                if (!isInit_quickonhooktimes) { isInit_quickonhooktimes = true; _quickonhooktimes = GetInt("quickonhooktimes"); }
                return _quickonhooktimes;
            }
        }

        /// <summary> 迷雾森林获取额外资源点千分比  </summary>
        private bool isInit_gainmistbagextrarate;
        private int _gainmistbagextrarate;
        public int gainmistbagextrarate
        {
            get
            {
                if (!isInit_gainmistbagextrarate) { isInit_gainmistbagextrarate = true; _gainmistbagextrarate = GetInt("gainmistbagextrarate"); }
                return _gainmistbagextrarate;
            }
        }

        /// <summary> 精品商城属性次数限制  </summary>
        private bool isInit_boutiquemanualrefreshlimit;
        private int _boutiquemanualrefreshlimit;
        public int boutiquemanualrefreshlimit
        {
            get
            {
                if (!isInit_boutiquemanualrefreshlimit) { isInit_boutiquemanualrefreshlimit = true; _boutiquemanualrefreshlimit = GetInt("boutiquemanualrefreshlimit"); }
                return _boutiquemanualrefreshlimit;
            }
        }

        /// <summary> 契约者试炼复活次数  </summary>
        private bool isInit_bravechallengereborntimes;
        private int _bravechallengereborntimes;
        public int bravechallengereborntimes
        {
            get
            {
                if (!isInit_bravechallengereborntimes) { isInit_bravechallengereborntimes = true; _bravechallengereborntimes = GetInt("bravechallengereborntimes"); }
                return _bravechallengereborntimes;
            }
        }

        /// <summary> 竞技场购买门票上限  </summary>
        private bool isInit_arenaticketbuylimit;
        private int _arenaticketbuylimit;
        public int arenaticketbuylimit
        {
            get
            {
                if (!isInit_arenaticketbuylimit) { isInit_arenaticketbuylimit = true; _arenaticketbuylimit = GetInt("arenaticketbuylimit"); }
                return _arenaticketbuylimit;
            }
        }

        /// <summary> 抓鬼免费次数  </summary>
        private bool isInit_ghostbusterfreecount;
        private int _ghostbusterfreecount;
        public int ghostbusterfreecount
        {
            get
            {
                if (!isInit_ghostbusterfreecount) { isInit_ghostbusterfreecount = true; _ghostbusterfreecount = GetInt("ghostbusterfreecount"); }
                return _ghostbusterfreecount;
            }
        }

        /// <summary> 挂机时间  </summary>
        private bool isInit_onhooktime;
        private int _onhooktime;
        public int onhooktime
        {
            get
            {
                if (!isInit_onhooktime) { isInit_onhooktime = true; _onhooktime = GetInt("onhooktime"); }
                return _onhooktime;
            }
        }

        /// <summary> 资源副本加成百分比  </summary>
        private bool isInit_rescopyexaddtion;
        private int _rescopyexaddtion;
        public int rescopyexaddtion
        {
            get
            {
                if (!isInit_rescopyexaddtion) { isInit_rescopyexaddtion = true; _rescopyexaddtion = GetInt("rescopyexaddtion"); }
                return _rescopyexaddtion;
            }
        }

        /// <summary> 风暴之塔次数增加  </summary>
        private bool isInit_plusboostowertimes;
        private int _plusboostowertimes;
        public int plusboostowertimes
        {
            get
            {
                if (!isInit_plusboostowertimes) { isInit_plusboostowertimes = true; _plusboostowertimes = GetInt("plusboostowertimes"); }
                return _plusboostowertimes;
            }
        }

        /// <summary> 矿区每日奖励限制加成  </summary>
        private bool isInit_minedailyrewardexrate;
        private int _minedailyrewardexrate;
        public int minedailyrewardexrate
        {
            get
            {
                if (!isInit_minedailyrewardexrate) { isInit_minedailyrewardexrate = true; _minedailyrewardexrate = GetInt("minedailyrewardexrate"); }
                return _minedailyrewardexrate;
            }
        }

        /// <summary> 矿区奖励加成*1000  </summary>
        private bool isInit_mineexaddition;
        private int _mineexaddition;
        public int mineexaddition
        {
            get
            {
                if (!isInit_mineexaddition) { isInit_mineexaddition = true; _mineexaddition = GetInt("mineexaddition"); }
                return _mineexaddition;
            }
        }

        /// <summary> boss塔挑战次数  </summary>
        private bool isInit_bosstowerchallengetimes;
        private int _bosstowerchallengetimes;
        public int bosstowerchallengetimes
        {
            get
            {
                if (!isInit_bosstowerchallengetimes) { isInit_bosstowerchallengetimes = true; _bosstowerchallengetimes = GetInt("bosstowerchallengetimes"); }
                return _bosstowerchallengetimes;
            }
        }

        /// <summary> 好友数量上限  </summary>
        private bool isInit_friendlimit;
        private int _friendlimit;
        public int friendlimit
        {
            get
            {
                if (!isInit_friendlimit) { isInit_friendlimit = true; _friendlimit = GetInt("friendlimit"); }
                return _friendlimit;
            }
        }

        /// <summary> 友情卡每日获取上限  </summary>
        private bool isInit_frienditemgainlimit;
        private int _frienditemgainlimit;
        public int frienditemgainlimit
        {
            get
            {
                if (!isInit_frienditemgainlimit) { isInit_frienditemgainlimit = true; _frienditemgainlimit = GetInt("frienditemgainlimit"); }
                return _frienditemgainlimit;
            }
        }

        /// <summary> 购买等级礼包价格  </summary>
        private bool isInit_buylvlgiftprice;
        private List<List<int>> _buylvlgiftprice;
        public List<List<int>> buylvlgiftprice
        {
            get
            {
                if (!isInit_buylvlgiftprice) { isInit_buylvlgiftprice = true; _buylvlgiftprice = GetIntList2("buylvlgiftprice"); }
                return _buylvlgiftprice;
            }
        }

        /// <summary> 组队/擂台幻境集结玩法每周可购买复活次数  </summary>
        private bool isInit_cpdailyrevive;
        private int _cpdailyrevive;
        public int cpdailyrevive
        {
            get
            {
                if (!isInit_cpdailyrevive) { isInit_cpdailyrevive = true; _cpdailyrevive = GetInt("cpdailyrevive"); }
                return _cpdailyrevive;
            }
        }

        /// <summary> 组队/擂台幻境集结玩法每周可购买的次数  </summary>
        private bool isInit_cpweeklybuycount;
        private int _cpweeklybuycount;
        public int cpweeklybuycount
        {
            get
            {
                if (!isInit_cpweeklybuycount) { isInit_cpweeklybuycount = true; _cpweeklybuycount = GetInt("cpweeklybuycount"); }
                return _cpweeklybuycount;
            }
        }

        /// <summary> 石头峡谷刷新购买上限  </summary>
        private bool isInit_stonrriftrefreshlimitbuy;
        private int _stonrriftrefreshlimitbuy;
        public int stonrriftrefreshlimitbuy
        {
            get
            {
                if (!isInit_stonrriftrefreshlimitbuy) { isInit_stonrriftrefreshlimitbuy = true; _stonrriftrefreshlimitbuy = GetInt("stonrriftrefreshlimitbuy"); }
                return _stonrriftrefreshlimitbuy;
            }
        }

        /// <summary> 石头峡谷偷取买上限  </summary>
        private bool isInit_stonrriftsteallimitbuy;
        private int _stonrriftsteallimitbuy;
        public int stonrriftsteallimitbuy
        {
            get
            {
                if (!isInit_stonrriftsteallimitbuy) { isInit_stonrriftsteallimitbuy = true; _stonrriftsteallimitbuy = GetInt("stonrriftsteallimitbuy"); }
                return _stonrriftsteallimitbuy;
            }
        }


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
