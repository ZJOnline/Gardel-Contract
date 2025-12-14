using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaLvCfg : ConfigBase
    {
        /// <summary> 荣耀等级 * </summary>
        public int lv;
        /// <summary> 商店折扣  </summary>
        public List<List<int>> goodsdiscount;
        /// <summary> 到下一级的经验  </summary>
        public int nextlvlexp;
        /// <summary> 当前级加成  </summary>
        public List<int> addbuff;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 图标  </summary>
        public string icon;
        /// <summary> 称号背景图  </summary>
        public string bgframeres;
        /// <summary> 组队玩法免费复活次数  </summary>
        public int cprevivetimes;
        /// <summary> 组队玩法每周可购买的次数  </summary>
        public int cpweeklybuycount;
        /// <summary> 周结算奖励  </summary>
        public int week_reward;
        /// <summary> 每周宝箱图标  </summary>
        public string week_box_icon;
        /// <summary> 每周宝箱提示  </summary>
        public int week_box_tips;
        /// <summary> 迷雾森林召唤boss消耗减免数量  </summary>
        public int mist_callbossreduction;
        /// <summary> 迷雾森林召唤boss消耗减免数量提示  </summary>
        public int mist_callbossreductiontip;
        /// <summary> 迷雾森林召唤boss额外召唤概率千分比  </summary>
        public int mistsummonbossodds;
        /// <summary> 迷雾森林召唤boss额外召唤配置列表  </summary>
        public List<int> mistsummonbossextidlist;
        /// <summary> 迷雾森林点金石消耗降低千分比  </summary>
        public int mist_pointgoldstonereduction;
        /// <summary> 迷雾森林点金石消耗降低提示  </summary>
        public int mist_pointgoldstonetip;
        /// <summary> 迷雾森林购买体力消耗减免千分比  </summary>
        public int mist_buystaminaconsume;
        /// <summary> 迷雾森林购买体力消耗减免Tip  </summary>
        public int mist_buystaminatip;
        /// <summary> 疯狂对决每周可刷新次数  </summary>
        public int crazyduelcanrefresh;
        /// <summary> 连胜保护次数  </summary>
        public int serialwinprotect;
        /// <summary> 每日免费上擂次数  </summary>
        public int freeltatt;
        /// <summary> 商店等级  </summary>
        public int shop_lvl;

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
