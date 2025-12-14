using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GrowthTrack : HotfixConfigBase
    {
        /// <summary> 任务组序号 * </summary>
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

        /// <summary> 任务列表  </summary>
        private bool isInit_missionlist;
        private List<int> _missionlist;
        public List<int> missionlist
        {
            get
            {
                if (!isInit_missionlist) { isInit_missionlist = true; _missionlist = GetIntList("missionlist"); }
                return _missionlist;
            }
        }

        /// <summary> 任务类型  </summary>
        private bool isInit_growthtracktype;
        private int _growthtracktype;
        public int growthtracktype
        {
            get
            {
                if (!isInit_growthtracktype) { isInit_growthtracktype = true; _growthtracktype = GetInt("growthtracktype"); }
                return _growthtracktype;
            }
        }

        /// <summary> 分组数量  </summary>
        private bool isInit_groupnum;
        private int _groupnum;
        public int groupnum
        {
            get
            {
                if (!isInit_groupnum) { isInit_groupnum = true; _groupnum = GetInt("groupnum"); }
                return _groupnum;
            }
        }

        /// <summary> 大奖的图片宣传图片（大奖默认为最后一个）  </summary>
        private bool isInit_bigrewardicon;
        private string _bigrewardicon;
        public string bigrewardicon
        {
            get
            {
                if (!isInit_bigrewardicon) { isInit_bigrewardicon = true; _bigrewardicon = GetString("bigrewardicon"); }
                return _bigrewardicon;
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
