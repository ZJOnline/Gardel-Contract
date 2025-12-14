using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ActivityBossGrowth : HotfixConfigBase
    {
        /// <summary> buff层数 * </summary>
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

        /// <summary> 当前层增加属性  </summary>
        private bool isInit_addattribute;
        private List<List<float>> _addattribute;
        public List<List<float>> addattribute
        {
            get
            {
                if (!isInit_addattribute) { isInit_addattribute = true; _addattribute = GetFloatList2("addattribute"); }
                return _addattribute;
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
