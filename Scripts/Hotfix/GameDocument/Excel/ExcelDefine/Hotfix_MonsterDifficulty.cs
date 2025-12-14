using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MonsterDifficulty : HotfixConfigBase
    {
        /// <summary> 主线关卡id * </summary>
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

        /// <summary> 秘境探索扫荡奖励  </summary>
        private bool isInit_patrolsweepreward;
        private List<List<int>> _patrolsweepreward;
        public List<List<int>> patrolsweepreward
        {
            get
            {
                if (!isInit_patrolsweepreward) { isInit_patrolsweepreward = true; _patrolsweepreward = GetIntList2("patrolsweepreward"); }
                return _patrolsweepreward;
            }
        }

        /// <summary> 秘境探索战斗事件固定奖励  </summary>
        private bool isInit_patrolfixedbastardreward;
        private List<List<int>> _patrolfixedbastardreward;
        public List<List<int>> patrolfixedbastardreward
        {
            get
            {
                if (!isInit_patrolfixedbastardreward) { isInit_patrolfixedbastardreward = true; _patrolfixedbastardreward = GetIntList2("patrolfixedbastardreward"); }
                return _patrolfixedbastardreward;
            }
        }

        /// <summary> 秘境探索BOSS固定奖励  </summary>
        private bool isInit_patrolfixedbossreward;
        private List<List<int>> _patrolfixedbossreward;
        public List<List<int>> patrolfixedbossreward
        {
            get
            {
                if (!isInit_patrolfixedbossreward) { isInit_patrolfixedbossreward = true; _patrolfixedbossreward = GetIntList2("patrolfixedbossreward"); }
                return _patrolfixedbossreward;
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
