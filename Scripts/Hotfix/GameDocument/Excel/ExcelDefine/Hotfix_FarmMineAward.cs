using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FarmMineAward : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 矿类型  </summary>
        private bool isInit_minetype;
        private int _minetype;
        public int minetype
        {
            get
            {
                if (!isInit_minetype) { isInit_minetype = true; _minetype = GetInt("minetype"); }
                return _minetype;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 产出道具  </summary>
        private bool isInit_reward;
        private List<int> _reward;
        public List<int> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList("reward"); }
                return _reward;
            }
        }

        /// <summary> 产量/每小时  </summary>
        private bool isInit_rewardvue;
        private float _rewardvue;
        public float rewardvue
        {
            get
            {
                if (!isInit_rewardvue) { isInit_rewardvue = true; _rewardvue = GetFloat("rewardvue"); }
                return _rewardvue;
            }
        }

        /// <summary> 宠物ID  </summary>
        private bool isInit_petid;
        private int _petid;
        public int petid
        {
            get
            {
                if (!isInit_petid) { isInit_petid = true; _petid = GetInt("petid"); }
                return _petid;
            }
        }

        /// <summary> 宠物加成万分比  </summary>
        private bool isInit_petadd;
        private int _petadd;
        public int petadd
        {
            get
            {
                if (!isInit_petadd) { isInit_petadd = true; _petadd = GetInt("petadd"); }
                return _petadd;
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
