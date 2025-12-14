using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PatrolConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 开启巡逻队消耗  </summary>
        public List<int> patrolconsume;
        /// <summary> 激怒增加贪婪值  </summary>
        public int irritategreed;
        /// <summary> 探索事件1贪婪值变化  </summary>
        public int explore1greed;
        /// <summary> 探索事件2贪婪值变化  </summary>
        public int explore2greed;
        /// <summary> 探索事件3贪婪值变化  </summary>
        public int explore3greed;
        /// <summary> 失败重新挑战消耗时光卷轴  </summary>
        public List<int> challengeagain;
        /// <summary> 时光卷轴价格（钻石）  </summary>
        public List<int> timeroll;
        /// <summary> 探索事件1  </summary>
        public List<List<int>> expolre1;
        /// <summary> 探索事件2  </summary>
        public List<List<int>> expolre2;
        /// <summary> 探索事件3  </summary>
        public List<List<int>> expolre3;
        /// <summary> 每日最大重生次数  </summary>
        public int reborntime;
        /// <summary> 探索事件标题  </summary>
        public List<int> titles;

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
