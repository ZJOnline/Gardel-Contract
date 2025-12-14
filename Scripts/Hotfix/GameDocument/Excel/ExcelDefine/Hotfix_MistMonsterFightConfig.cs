using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistMonsterFightConfig : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 怪物fightMakeId  </summary>
        private bool isInit_fightmakeid;
        private List<int> _fightmakeid;
        public List<int> fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetIntList("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 怪物战斗奖励  </summary>
        private bool isInit_battlereward;
        private List<List<int>> _battlereward;
        public List<List<int>> battlereward
        {
            get
            {
                if (!isInit_battlereward) { isInit_battlereward = true; _battlereward = GetIntList2("battlereward"); }
                return _battlereward;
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
