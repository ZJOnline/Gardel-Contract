using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RuneTreasure : HotfixConfigBase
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

        /// <summary> 钥匙价格  </summary>
        private bool isInit_keyprice;
        private List<int> _keyprice;
        public List<int> keyprice
        {
            get
            {
                if (!isInit_keyprice) { isInit_keyprice = true; _keyprice = GetIntList("keyprice"); }
                return _keyprice;
            }
        }

        /// <summary> 每日任务  </summary>
        private bool isInit_dailymission;
        private List<int> _dailymission;
        public List<int> dailymission
        {
            get
            {
                if (!isInit_dailymission) { isInit_dailymission = true; _dailymission = GetIntList("dailymission"); }
                return _dailymission;
            }
        }

        /// <summary> 单次抽奖消耗  </summary>
        private bool isInit_drawprice;
        private List<int> _drawprice;
        public List<int> drawprice
        {
            get
            {
                if (!isInit_drawprice) { isInit_drawprice = true; _drawprice = GetIntList("drawprice"); }
                return _drawprice;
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
