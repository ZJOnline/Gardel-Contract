using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightEnemyFix : HotfixConfigBase
    {
        /// <summary> FightMakeId * </summary>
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

        /// <summary> 敌方阵容  </summary>
        private bool isInit_enemy;
        private List<List<float>> _enemy;
        public List<List<float>> enemy
        {
            get
            {
                if (!isInit_enemy) { isInit_enemy = true; _enemy = GetFloatList2("enemy"); }
                return _enemy;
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
