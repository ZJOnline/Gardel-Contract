using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FarmMineConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 出价门票破道具  </summary>
        public List<int> offerpriceconsume;
        /// <summary> 竞价代币消耗  </summary>
        public List<int> offerpricitem;
        /// <summary> 加价百分比  </summary>
        public int addpricepre;
        /// <summary> 额外奖励时间节点  </summary>
        public List<List<int>> extawardtime;
        /// <summary> 偷取次数  </summary>
        public int stealsnum;
        /// <summary> 加速  </summary>
        public List<List<int>> speedadd;
        /// <summary> 最大收益时间  </summary>
        public int harvesttimemax;
        /// <summary> hot标志  </summary>
        public int hot;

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
