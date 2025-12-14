using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BraveChallengeConfig : HotfixConfigBase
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

        /// <summary> 点的显示位置  </summary>
        private bool isInit_pos;
        private List<List<float>> _pos;
        public List<List<float>> pos
        {
            get
            {
                if (!isInit_pos) { isInit_pos = true; _pos = GetFloatList2("pos"); }
                return _pos;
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
