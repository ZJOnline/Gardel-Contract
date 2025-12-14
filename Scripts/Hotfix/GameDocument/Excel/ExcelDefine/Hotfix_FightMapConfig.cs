using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightMapConfig : HotfixConfigBase
    {
        /// <summary> 战斗地图Id * </summary>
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

        /// <summary> 己方基地Id  </summary>
        private bool isInit_selfbasementid;
        private int _selfbasementid;
        public int selfbasementid
        {
            get
            {
                if (!isInit_selfbasementid) { isInit_selfbasementid = true; _selfbasementid = GetInt("selfbasementid"); }
                return _selfbasementid;
            }
        }

        /// <summary> 敌方基地Id  </summary>
        private bool isInit_enemybasementid;
        private int _enemybasementid;
        public int enemybasementid
        {
            get
            {
                if (!isInit_enemybasementid) { isInit_enemybasementid = true; _enemybasementid = GetInt("enemybasementid"); }
                return _enemybasementid;
            }
        }

        /// <summary> 背景音乐  </summary>
        private bool isInit_audioid;
        private int _audioid;
        public int audioid
        {
            get
            {
                if (!isInit_audioid) { isInit_audioid = true; _audioid = GetInt("audioid"); }
                return _audioid;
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
