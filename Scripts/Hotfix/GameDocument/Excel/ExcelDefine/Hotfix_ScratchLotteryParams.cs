using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ScratchLotteryParams : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 长度  </summary>
        private bool isInit_length;
        private int _length;
        public int length
        {
            get
            {
                if (!isInit_length) { isInit_length = true; _length = GetInt("length"); }
                return _length;
            }
        }

        /// <summary> 宽度  </summary>
        private bool isInit_width;
        private int _width;
        public int width
        {
            get
            {
                if (!isInit_width) { isInit_width = true; _width = GetInt("width"); }
                return _width;
            }
        }

        /// <summary> 刮奖消耗  </summary>
        private bool isInit_consume;
        private List<int> _consume;
        public List<int> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList("consume"); }
                return _consume;
            }
        }

        /// <summary> 阶段性奖励  </summary>
        private bool isInit_progressreward;
        private List<List<int>> _progressreward;
        public List<List<int>> progressreward
        {
            get
            {
                if (!isInit_progressreward) { isInit_progressreward = true; _progressreward = GetIntList2("progressreward"); }
                return _progressreward;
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
