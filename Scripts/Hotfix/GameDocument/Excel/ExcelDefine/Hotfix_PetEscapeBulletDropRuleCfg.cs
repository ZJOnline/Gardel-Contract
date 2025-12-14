using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetEscapeBulletDropRuleCfg : HotfixConfigBase
    {
        /// <summary> 点位id * </summary>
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

        /// <summary> 权重  </summary>
        private bool isInit_dropweight;
        private List<List<int>> _dropweight;
        public List<List<int>> dropweight
        {
            get
            {
                if (!isInit_dropweight) { isInit_dropweight = true; _dropweight = GetIntList2("dropweight"); }
                return _dropweight;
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
