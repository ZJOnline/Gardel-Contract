using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistRuleUIConfig : HotfixConfigBase
    {
        /// <summary> ID * </summary>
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

        /// <summary> 地图规则UI  </summary>
        private bool isInit_prefablist;
        private List<string> _prefablist;
        public List<string> prefablist
        {
            get
            {
                if (!isInit_prefablist) { isInit_prefablist = true; _prefablist = GetStringList("prefablist"); }
                return _prefablist;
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
