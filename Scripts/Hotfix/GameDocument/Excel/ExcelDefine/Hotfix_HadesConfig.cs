using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HadesConfig : HotfixConfigBase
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

        /// <summary> 每日任务列表  </summary>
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
