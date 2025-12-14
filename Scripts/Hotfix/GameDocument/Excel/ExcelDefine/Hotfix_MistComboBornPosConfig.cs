using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistComboBornPosConfig : HotfixConfigBase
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

        /// <summary> 中心点坐标  </summary>
        private bool isInit_centerpos;
        private List<int> _centerpos;
        public List<int> centerpos
        {
            get
            {
                if (!isInit_centerpos) { isInit_centerpos = true; _centerpos = GetIntList("centerpos"); }
                return _centerpos;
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
