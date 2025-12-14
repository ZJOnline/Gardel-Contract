using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FarmMineConfig : HotfixConfigBase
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

        /// <summary> 出价门票破道具  </summary>
        private bool isInit_offerpriceconsume;
        private List<int> _offerpriceconsume;
        public List<int> offerpriceconsume
        {
            get
            {
                if (!isInit_offerpriceconsume) { isInit_offerpriceconsume = true; _offerpriceconsume = GetIntList("offerpriceconsume"); }
                return _offerpriceconsume;
            }
        }

        /// <summary> 竞价代币消耗  </summary>
        private bool isInit_offerpricitem;
        private List<int> _offerpricitem;
        public List<int> offerpricitem
        {
            get
            {
                if (!isInit_offerpricitem) { isInit_offerpricitem = true; _offerpricitem = GetIntList("offerpricitem"); }
                return _offerpricitem;
            }
        }

        /// <summary> 加价百分比  </summary>
        private bool isInit_addpricepre;
        private int _addpricepre;
        public int addpricepre
        {
            get
            {
                if (!isInit_addpricepre) { isInit_addpricepre = true; _addpricepre = GetInt("addpricepre"); }
                return _addpricepre;
            }
        }

        /// <summary> 额外奖励时间节点  </summary>
        private bool isInit_extawardtime;
        private List<List<int>> _extawardtime;
        public List<List<int>> extawardtime
        {
            get
            {
                if (!isInit_extawardtime) { isInit_extawardtime = true; _extawardtime = GetIntList2("extawardtime"); }
                return _extawardtime;
            }
        }

        /// <summary> 偷取次数  </summary>
        private bool isInit_stealsnum;
        private int _stealsnum;
        public int stealsnum
        {
            get
            {
                if (!isInit_stealsnum) { isInit_stealsnum = true; _stealsnum = GetInt("stealsnum"); }
                return _stealsnum;
            }
        }

        /// <summary> 加速  </summary>
        private bool isInit_speedadd;
        private List<List<int>> _speedadd;
        public List<List<int>> speedadd
        {
            get
            {
                if (!isInit_speedadd) { isInit_speedadd = true; _speedadd = GetIntList2("speedadd"); }
                return _speedadd;
            }
        }

        /// <summary> 最大收益时间  </summary>
        private bool isInit_harvesttimemax;
        private int _harvesttimemax;
        public int harvesttimemax
        {
            get
            {
                if (!isInit_harvesttimemax) { isInit_harvesttimemax = true; _harvesttimemax = GetInt("harvesttimemax"); }
                return _harvesttimemax;
            }
        }

        /// <summary> hot标志  </summary>
        private bool isInit_hot;
        private int _hot;
        public int hot
        {
            get
            {
                if (!isInit_hot) { isInit_hot = true; _hot = GetInt("hot"); }
                return _hot;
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
