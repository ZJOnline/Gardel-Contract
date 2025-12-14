using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Item : HotfixConfigBase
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

        /// <summary> 物品名称  </summary>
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

        /// <summary> 物品品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 资源名称  </summary>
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

        /// <summary> 道具提示  </summary>
        private bool isInit_tips;
        private int _tips;
        public int tips
        {
            get
            {
                if (!isInit_tips) { isInit_tips = true; _tips = GetInt("tips"); }
                return _tips;
            }
        }

        /// <summary> 物品描述  </summary>
        private bool isInit_desc_tips;
        private int _desc_tips;
        public int desc_tips
        {
            get
            {
                if (!isInit_desc_tips) { isInit_desc_tips = true; _desc_tips = GetInt("desc_tips"); }
                return _desc_tips;
            }
        }

        /// <summary> 快速道具时间标签  </summary>
        private bool isInit_desc_time;
        private int _desc_time;
        public int desc_time
        {
            get
            {
                if (!isInit_desc_time) { isInit_desc_time = true; _desc_time = GetInt("desc_time"); }
                return _desc_time;
            }
        }

        /// <summary> 是否可使用  </summary>
        private bool isInit_usable;
        private bool _usable;
        public bool usable
        {
            get
            {
                if (!isInit_usable) { isInit_usable = true; _usable = GetBool("usable"); }
                return _usable;
            }
        }

        /// <summary> 必得奖励  </summary>
        private bool isInit_mustreward;
        private List<List<int>> _mustreward;
        public List<List<int>> mustreward
        {
            get
            {
                if (!isInit_mustreward) { isInit_mustreward = true; _mustreward = GetIntList2("mustreward"); }
                return _mustreward;
            }
        }

        /// <summary> 参数名  </summary>
        private bool isInit_paramname;
        private string _paramname;
        public string paramname
        {
            get
            {
                if (!isInit_paramname) { isInit_paramname = true; _paramname = GetString("paramname"); }
                return _paramname;
            }
        }

        /// <summary> 详细参数  </summary>
        private bool isInit_paramstr;
        private List<List<int>> _paramstr;
        public List<List<int>> paramstr
        {
            get
            {
                if (!isInit_paramstr) { isInit_paramstr = true; _paramstr = GetIntList2("paramstr"); }
                return _paramstr;
            }
        }

        /// <summary> 随机奖励  </summary>
        private bool isInit_randomrewards;
        private List<List<int>> _randomrewards;
        public List<List<int>> randomrewards
        {
            get
            {
                if (!isInit_randomrewards) { isInit_randomrewards = true; _randomrewards = GetIntList2("randomrewards"); }
                return _randomrewards;
            }
        }

        /// <summary> 是否可贩卖  </summary>
        private bool isInit_salable;
        private bool _salable;
        public bool salable
        {
            get
            {
                if (!isInit_salable) { isInit_salable = true; _salable = GetBool("salable"); }
                return _salable;
            }
        }

        /// <summary> 贩卖可获得  </summary>
        private bool isInit_gainaftersell;
        private List<List<int>> _gainaftersell;
        public List<List<int>> gainaftersell
        {
            get
            {
                if (!isInit_gainaftersell) { isInit_gainaftersell = true; _gainaftersell = GetIntList2("gainaftersell"); }
                return _gainaftersell;
            }
        }

        /// <summary> 特殊类型  </summary>
        private bool isInit_specialtype;
        private int _specialtype;
        public int specialtype
        {
            get
            {
                if (!isInit_specialtype) { isInit_specialtype = true; _specialtype = GetInt("specialtype"); }
                return _specialtype;
            }
        }

        /// <summary> 道具使用等级  </summary>
        private bool isInit_useneedlv;
        private int _useneedlv;
        public int useneedlv
        {
            get
            {
                if (!isInit_useneedlv) { isInit_useneedlv = true; _useneedlv = GetInt("useneedlv"); }
                return _useneedlv;
            }
        }

        /// <summary> 是否带高级角标  </summary>
        private bool isInit_isusecorner;
        private bool _isusecorner;
        public bool isusecorner
        {
            get
            {
                if (!isInit_isusecorner) { isInit_isusecorner = true; _isusecorner = GetBool("isusecorner"); }
                return _isusecorner;
            }
        }

        /// <summary> 是否显示宝箱内容  </summary>
        private bool isInit_isshowtreasurechest;
        private bool _isshowtreasurechest;
        public bool isshowtreasurechest
        {
            get
            {
                if (!isInit_isshowtreasurechest) { isInit_isshowtreasurechest = true; _isshowtreasurechest = GetBool("isshowtreasurechest"); }
                return _isshowtreasurechest;
            }
        }

        /// <summary> 使用消耗道具(优先消耗前面的道具)  </summary>
        private bool isInit_usecostitem;
        private List<List<int>> _usecostitem;
        public List<List<int>> usecostitem
        {
            get
            {
                if (!isInit_usecostitem) { isInit_usecostitem = true; _usecostitem = GetIntList2("usecostitem"); }
                return _usecostitem;
            }
        }

        /// <summary> 道具每日使用次数限制  </summary>
        private bool isInit_dailyusetimeslimit;
        private int _dailyusetimeslimit;
        public int dailyusetimeslimit
        {
            get
            {
                if (!isInit_dailyusetimeslimit) { isInit_dailyusetimeslimit = true; _dailyusetimeslimit = GetInt("dailyusetimeslimit"); }
                return _dailyusetimeslimit;
            }
        }

        /// <summary> 盲盒标题图  </summary>
        private bool isInit_blindtitleimg;
        private string _blindtitleimg;
        public string blindtitleimg
        {
            get
            {
                if (!isInit_blindtitleimg) { isInit_blindtitleimg = true; _blindtitleimg = GetString("blindtitleimg"); }
                return _blindtitleimg;
            }
        }

        /// <summary> 宝箱层数  </summary>
        private bool isInit_layer;
        private int _layer;
        public int layer
        {
            get
            {
                if (!isInit_layer) { isInit_layer = true; _layer = GetInt("layer"); }
                return _layer;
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
