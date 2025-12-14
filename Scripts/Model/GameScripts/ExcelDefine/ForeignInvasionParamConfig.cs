using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ForeignInvasionParamConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 小怪切换状态  </summary>
        public float statusswitch;
        /// <summary> 请求时间（秒）  </summary>
        public List<int> delaytime;
        /// <summary> 第一阶段小怪刷新时间  </summary>
        public int firststagerefeashtime;
        /// <summary> 过渡阶段随机奖池  </summary>
        public List<List<int>> transitionrandompool;
        /// <summary> 过渡阶段随机奖池显示图片  </summary>
        public string transitionrandompoolimage;
        /// <summary> 过渡阶段奖励刷新时间  </summary>
        public int transitionrepeattime;
        /// <summary> 过渡阶段奖励最大数量  </summary>
        public int transitionrewardmaxnum;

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
