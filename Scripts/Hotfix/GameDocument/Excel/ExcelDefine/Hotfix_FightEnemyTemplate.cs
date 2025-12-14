using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightEnemyTemplate : HotfixConfigBase
    {
        /// <summary> 模板Id * </summary>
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

        /// <summary> 时间  </summary>
        private bool isInit_time;
        private List<float> _time;
        public List<float> time
        {
            get
            {
                if (!isInit_time) { isInit_time = true; _time = GetFloatList("time"); }
                return _time;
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
