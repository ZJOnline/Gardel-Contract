using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaLvCfg : HotfixConfigBase
    {
        /// <summary> 荣耀等级 * </summary>
        private bool isInit_lv;
        private int _lv;
        public int lv
        {
            get
            {
                if (!isInit_lv) { isInit_lv = true; _lv = GetInt("lv"); }
                return _lv;
            }
        }

        /// <summary> 商店折扣  </summary>
        private bool isInit_goodsdiscount;
        private List<List<int>> _goodsdiscount;
        public List<List<int>> goodsdiscount
        {
            get
            {
                if (!isInit_goodsdiscount) { isInit_goodsdiscount = true; _goodsdiscount = GetIntList2("goodsdiscount"); }
                return _goodsdiscount;
            }
        }

        /// <summary> 到下一级的经验  </summary>
        private bool isInit_nextlvlexp;
        private int _nextlvlexp;
        public int nextlvlexp
        {
            get
            {
                if (!isInit_nextlvlexp) { isInit_nextlvlexp = true; _nextlvlexp = GetInt("nextlvlexp"); }
                return _nextlvlexp;
            }
        }

        /// <summary> 当前级加成  </summary>
        private bool isInit_addbuff;
        private List<int> _addbuff;
        public List<int> addbuff
        {
            get
            {
                if (!isInit_addbuff) { isInit_addbuff = true; _addbuff = GetIntList("addbuff"); }
                return _addbuff;
            }
        }

        /// <summary> 名称  </summary>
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

        /// <summary> 图标  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 称号背景图  </summary>
        private bool isInit_bgframeres;
        private string _bgframeres;
        public string bgframeres
        {
            get
            {
                if (!isInit_bgframeres) { isInit_bgframeres = true; _bgframeres = GetString("bgframeres"); }
                return _bgframeres;
            }
        }

        /// <summary> 组队玩法免费复活次数  </summary>
        private bool isInit_cprevivetimes;
        private int _cprevivetimes;
        public int cprevivetimes
        {
            get
            {
                if (!isInit_cprevivetimes) { isInit_cprevivetimes = true; _cprevivetimes = GetInt("cprevivetimes"); }
                return _cprevivetimes;
            }
        }

        /// <summary> 组队玩法每周可购买的次数  </summary>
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

        /// <summary> 周结算奖励  </summary>
        private bool isInit_week_reward;
        private int _week_reward;
        public int week_reward
        {
            get
            {
                if (!isInit_week_reward) { isInit_week_reward = true; _week_reward = GetInt("week_reward"); }
                return _week_reward;
            }
        }

        /// <summary> 每周宝箱图标  </summary>
        private bool isInit_week_box_icon;
        private string _week_box_icon;
        public string week_box_icon
        {
            get
            {
                if (!isInit_week_box_icon) { isInit_week_box_icon = true; _week_box_icon = GetString("week_box_icon"); }
                return _week_box_icon;
            }
        }

        /// <summary> 每周宝箱提示  </summary>
        private bool isInit_week_box_tips;
        private int _week_box_tips;
        public int week_box_tips
        {
            get
            {
                if (!isInit_week_box_tips) { isInit_week_box_tips = true; _week_box_tips = GetInt("week_box_tips"); }
                return _week_box_tips;
            }
        }

        /// <summary> 迷雾森林召唤boss消耗减免数量  </summary>
        private bool isInit_mist_callbossreduction;
        private int _mist_callbossreduction;
        public int mist_callbossreduction
        {
            get
            {
                if (!isInit_mist_callbossreduction) { isInit_mist_callbossreduction = true; _mist_callbossreduction = GetInt("mist_callbossreduction"); }
                return _mist_callbossreduction;
            }
        }

        /// <summary> 迷雾森林召唤boss消耗减免数量提示  </summary>
        private bool isInit_mist_callbossreductiontip;
        private int _mist_callbossreductiontip;
        public int mist_callbossreductiontip
        {
            get
            {
                if (!isInit_mist_callbossreductiontip) { isInit_mist_callbossreductiontip = true; _mist_callbossreductiontip = GetInt("mist_callbossreductiontip"); }
                return _mist_callbossreductiontip;
            }
        }

        /// <summary> 迷雾森林召唤boss额外召唤概率千分比  </summary>
        private bool isInit_mistsummonbossodds;
        private int _mistsummonbossodds;
        public int mistsummonbossodds
        {
            get
            {
                if (!isInit_mistsummonbossodds) { isInit_mistsummonbossodds = true; _mistsummonbossodds = GetInt("mistsummonbossodds"); }
                return _mistsummonbossodds;
            }
        }

        /// <summary> 迷雾森林召唤boss额外召唤配置列表  </summary>
        private bool isInit_mistsummonbossextidlist;
        private List<int> _mistsummonbossextidlist;
        public List<int> mistsummonbossextidlist
        {
            get
            {
                if (!isInit_mistsummonbossextidlist) { isInit_mistsummonbossextidlist = true; _mistsummonbossextidlist = GetIntList("mistsummonbossextidlist"); }
                return _mistsummonbossextidlist;
            }
        }

        /// <summary> 迷雾森林点金石消耗降低千分比  </summary>
        private bool isInit_mist_pointgoldstonereduction;
        private int _mist_pointgoldstonereduction;
        public int mist_pointgoldstonereduction
        {
            get
            {
                if (!isInit_mist_pointgoldstonereduction) { isInit_mist_pointgoldstonereduction = true; _mist_pointgoldstonereduction = GetInt("mist_pointgoldstonereduction"); }
                return _mist_pointgoldstonereduction;
            }
        }

        /// <summary> 迷雾森林点金石消耗降低提示  </summary>
        private bool isInit_mist_pointgoldstonetip;
        private int _mist_pointgoldstonetip;
        public int mist_pointgoldstonetip
        {
            get
            {
                if (!isInit_mist_pointgoldstonetip) { isInit_mist_pointgoldstonetip = true; _mist_pointgoldstonetip = GetInt("mist_pointgoldstonetip"); }
                return _mist_pointgoldstonetip;
            }
        }

        /// <summary> 迷雾森林购买体力消耗减免千分比  </summary>
        private bool isInit_mist_buystaminaconsume;
        private int _mist_buystaminaconsume;
        public int mist_buystaminaconsume
        {
            get
            {
                if (!isInit_mist_buystaminaconsume) { isInit_mist_buystaminaconsume = true; _mist_buystaminaconsume = GetInt("mist_buystaminaconsume"); }
                return _mist_buystaminaconsume;
            }
        }

        /// <summary> 迷雾森林购买体力消耗减免Tip  </summary>
        private bool isInit_mist_buystaminatip;
        private int _mist_buystaminatip;
        public int mist_buystaminatip
        {
            get
            {
                if (!isInit_mist_buystaminatip) { isInit_mist_buystaminatip = true; _mist_buystaminatip = GetInt("mist_buystaminatip"); }
                return _mist_buystaminatip;
            }
        }

        /// <summary> 疯狂对决每周可刷新次数  </summary>
        private bool isInit_crazyduelcanrefresh;
        private int _crazyduelcanrefresh;
        public int crazyduelcanrefresh
        {
            get
            {
                if (!isInit_crazyduelcanrefresh) { isInit_crazyduelcanrefresh = true; _crazyduelcanrefresh = GetInt("crazyduelcanrefresh"); }
                return _crazyduelcanrefresh;
            }
        }

        /// <summary> 连胜保护次数  </summary>
        private bool isInit_serialwinprotect;
        private int _serialwinprotect;
        public int serialwinprotect
        {
            get
            {
                if (!isInit_serialwinprotect) { isInit_serialwinprotect = true; _serialwinprotect = GetInt("serialwinprotect"); }
                return _serialwinprotect;
            }
        }

        /// <summary> 每日免费上擂次数  </summary>
        private bool isInit_freeltatt;
        private int _freeltatt;
        public int freeltatt
        {
            get
            {
                if (!isInit_freeltatt) { isInit_freeltatt = true; _freeltatt = GetInt("freeltatt"); }
                return _freeltatt;
            }
        }

        /// <summary> 商店等级  </summary>
        private bool isInit_shop_lvl;
        private int _shop_lvl;
        public int shop_lvl
        {
            get
            {
                if (!isInit_shop_lvl) { isInit_shop_lvl = true; _shop_lvl = GetInt("shop_lvl"); }
                return _shop_lvl;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lv":
					return lv;
				default:
					return null;
			}
		}
    }
}
