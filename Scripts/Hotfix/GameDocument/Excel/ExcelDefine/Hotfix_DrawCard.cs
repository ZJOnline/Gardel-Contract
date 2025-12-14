using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DrawCard : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 抽卡最高品质  </summary>
        private bool isInit_highestquality;
        private int _highestquality;
        public int highestquality
        {
            get
            {
                if (!isInit_highestquality) { isInit_highestquality = true; _highestquality = GetInt("highestquality"); }
                return _highestquality;
            }
        }

        /// <summary> 抽卡自选单个种族选择个数限制  </summary>
        private bool isInit_selectedeachpettypelimit;
        private int _selectedeachpettypelimit;
        public int selectedeachpettypelimit
        {
            get
            {
                if (!isInit_selectedeachpettypelimit) { isInit_selectedeachpettypelimit = true; _selectedeachpettypelimit = GetInt("selectedeachpettypelimit"); }
                return _selectedeachpettypelimit;
            }
        }

        /// <summary> 友情抽卡消耗  </summary>
        private bool isInit_frienddrawcardconsume;
        private List<int> _frienddrawcardconsume;
        public List<int> frienddrawcardconsume
        {
            get
            {
                if (!isInit_frienddrawcardconsume) { isInit_frienddrawcardconsume = true; _frienddrawcardconsume = GetIntList("frienddrawcardconsume"); }
                return _frienddrawcardconsume;
            }
        }

        /// <summary> 单次友情增长经验值  </summary>
        private bool isInit_eachfriendexp;
        private int _eachfriendexp;
        public int eachfriendexp
        {
            get
            {
                if (!isInit_eachfriendexp) { isInit_eachfriendexp = true; _eachfriendexp = GetInt("eachfriendexp"); }
                return _eachfriendexp;
            }
        }

        /// <summary> 普通抽卡保底抽卡次数  </summary>
        private bool isInit_commonmustdrawcount;
        private int _commonmustdrawcount;
        public int commonmustdrawcount
        {
            get
            {
                if (!isInit_commonmustdrawcount) { isInit_commonmustdrawcount = true; _commonmustdrawcount = GetInt("commonmustdrawcount"); }
                return _commonmustdrawcount;
            }
        }

        /// <summary> 普通抽卡单次消耗道具  </summary>
        private bool isInit_commomdrawcardconsumeitem;
        private int _commomdrawcardconsumeitem;
        public int commomdrawcardconsumeitem
        {
            get
            {
                if (!isInit_commomdrawcardconsumeitem) { isInit_commomdrawcardconsumeitem = true; _commomdrawcardconsumeitem = GetInt("commomdrawcardconsumeitem"); }
                return _commomdrawcardconsumeitem;
            }
        }

        /// <summary> 普通抽卡单次消耗钻石数量  </summary>
        private bool isInit_commondrawcarddiamond;
        private int _commondrawcarddiamond;
        public int commondrawcarddiamond
        {
            get
            {
                if (!isInit_commondrawcarddiamond) { isInit_commondrawcarddiamond = true; _commondrawcarddiamond = GetInt("commondrawcarddiamond"); }
                return _commondrawcarddiamond;
            }
        }

        /// <summary> 普通抽卡单次增加的经验值  </summary>
        private bool isInit_eachcommonexp;
        private int _eachcommonexp;
        public int eachcommonexp
        {
            get
            {
                if (!isInit_eachcommonexp) { isInit_eachcommonexp = true; _eachcommonexp = GetInt("eachcommonexp"); }
                return _eachcommonexp;
            }
        }

        /// <summary> 普通抽卡钻石折扣  </summary>
        private bool isInit_drawcommondiamonddiscount;
        private int _drawcommondiamonddiscount;
        public int drawcommondiamonddiscount
        {
            get
            {
                if (!isInit_drawcommondiamonddiscount) { isInit_drawcommondiamonddiscount = true; _drawcommondiamonddiscount = GetInt("drawcommondiamonddiscount"); }
                return _drawcommondiamonddiscount;
            }
        }

        /// <summary> 开启高级抽卡需要的经验值  </summary>
        private bool isInit_openhighcardneedexp;
        private List<int> _openhighcardneedexp;
        public List<int> openhighcardneedexp
        {
            get
            {
                if (!isInit_openhighcardneedexp) { isInit_openhighcardneedexp = true; _openhighcardneedexp = GetIntList("openhighcardneedexp"); }
                return _openhighcardneedexp;
            }
        }

        /// <summary> 高级单抽累积概率增长  </summary>
        private bool isInit_singlehightcardrateincrease;
        private int _singlehightcardrateincrease;
        public int singlehightcardrateincrease
        {
            get
            {
                if (!isInit_singlehightcardrateincrease) { isInit_singlehightcardrateincrease = true; _singlehightcardrateincrease = GetInt("singlehightcardrateincrease"); }
                return _singlehightcardrateincrease;
            }
        }

        /// <summary> 低级召唤书配置Id  </summary>
        private bool isInit_lowbookcfgid;
        private int _lowbookcfgid;
        public int lowbookcfgid
        {
            get
            {
                if (!isInit_lowbookcfgid) { isInit_lowbookcfgid = true; _lowbookcfgid = GetInt("lowbookcfgid"); }
                return _lowbookcfgid;
            }
        }

        /// <summary> 高级召唤书配置Id  </summary>
        private bool isInit_highbookcfgid;
        private int _highbookcfgid;
        public int highbookcfgid
        {
            get
            {
                if (!isInit_highbookcfgid) { isInit_highbookcfgid = true; _highbookcfgid = GetInt("highbookcfgid"); }
                return _highbookcfgid;
            }
        }

        /// <summary> 高级抽卡中途重置消耗1  </summary>
        private bool isInit_unfinishedresetfirst;
        private List<int> _unfinishedresetfirst;
        public List<int> unfinishedresetfirst
        {
            get
            {
                if (!isInit_unfinishedresetfirst) { isInit_unfinishedresetfirst = true; _unfinishedresetfirst = GetIntList("unfinishedresetfirst"); }
                return _unfinishedresetfirst;
            }
        }

        /// <summary> 高级抽卡中途重置消耗2  </summary>
        private bool isInit_unfinishedresetseconed;
        private List<int> _unfinishedresetseconed;
        public List<int> unfinishedresetseconed
        {
            get
            {
                if (!isInit_unfinishedresetseconed) { isInit_unfinishedresetseconed = true; _unfinishedresetseconed = GetIntList("unfinishedresetseconed"); }
                return _unfinishedresetseconed;
            }
        }

        /// <summary> 高级抽卡花费  </summary>
        private bool isInit_drawhighcardconsume;
        private List<int> _drawhighcardconsume;
        public List<int> drawhighcardconsume
        {
            get
            {
                if (!isInit_drawhighcardconsume) { isInit_drawhighcardconsume = true; _drawhighcardconsume = GetIntList("drawhighcardconsume"); }
                return _drawhighcardconsume;
            }
        }

        /// <summary> 高级抽卡固定品质权重  </summary>
        private bool isInit_highcardqualityweight;
        private List<List<int>> _highcardqualityweight;
        public List<List<int>> highcardqualityweight
        {
            get
            {
                if (!isInit_highcardqualityweight) { isInit_highcardqualityweight = true; _highcardqualityweight = GetIntList2("highcardqualityweight"); }
                return _highcardqualityweight;
            }
        }

        /// <summary> 展示资源  </summary>
        private bool isInit_showres;
        private List<List<int>> _showres;
        public List<List<int>> showres
        {
            get
            {
                if (!isInit_showres) { isInit_showres = true; _showres = GetIntList2("showres"); }
                return _showres;
            }
        }

        /// <summary> 友情抽卡概率（客户端显示）  </summary>
        private bool isInit_friendview;
        private List<List<int>> _friendview;
        public List<List<int>> friendview
        {
            get
            {
                if (!isInit_friendview) { isInit_friendview = true; _friendview = GetIntList2("friendview"); }
                return _friendview;
            }
        }

        /// <summary> 普通抽卡概率（客户端显示）  </summary>
        private bool isInit_commonview;
        private List<List<int>> _commonview;
        public List<List<int>> commonview
        {
            get
            {
                if (!isInit_commonview) { isInit_commonview = true; _commonview = GetIntList2("commonview"); }
                return _commonview;
            }
        }

        /// <summary> 高级抽卡概率（客户端显示）  </summary>
        private bool isInit_highview;
        private List<List<int>> _highview;
        public List<List<int>> highview
        {
            get
            {
                if (!isInit_highview) { isInit_highview = true; _highview = GetIntList2("highview"); }
                return _highview;
            }
        }

        /// <summary> 高级抽卡图片引导  </summary>
        private bool isInit_superguideimgs;
        private List<string> _superguideimgs;
        public List<string> superguideimgs
        {
            get
            {
                if (!isInit_superguideimgs) { isInit_superguideimgs = true; _superguideimgs = GetStringList("superguideimgs"); }
                return _superguideimgs;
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
