using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class OfferReward : ConfigBase
    {
        /// <summary> 品质3蓝 5紫 7橙 9红 * </summary>
        public int id;
        /// <summary> 可选boss组(Boss组ID,权重)  </summary>
        public List<List<int>> boss;
        /// <summary> 推荐阵容  </summary>
        public List<List<int>> recommendsquad;
        /// <summary> 持续时间(分)  </summary>
        public int time;
        /// <summary> 碎片可选奖励  </summary>
        public List<List<int>> petreward;
        /// <summary> 符文可选奖励  </summary>
        public List<List<int>> runereward;
        /// <summary> 宝石可选奖励  </summary>
        public List<List<int>> gemreward;
        /// <summary> 其他可选奖励  </summary>
        public List<List<int>> otherreward;
        /// <summary> 发布消耗  </summary>
        public List<int> consume;
        /// <summary> 接受消耗  </summary>
        public List<int> acceptconsume;
        /// <summary> 挑战者奖励(只有两个)  </summary>
        public List<List<int>> acceptreward;
        /// <summary> 发布者奖励选择（悬赏界面预览，6个）  </summary>
        public List<List<int>> reward;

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
