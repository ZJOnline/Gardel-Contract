using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistWordMapInfoConfig : HotfixConfigBase
    {
        /// <summary> 地图ID * </summary>
        private bool isInit_mapid;
        private int _mapid;
        public int mapid
        {
            get
            {
                if (!isInit_mapid) { isInit_mapid = true; _mapid = GetInt("mapid"); }
                return _mapid;
            }
        }

        /// <summary> 地图名称  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 显示的图片  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
            }
        }

        /// <summary> 解锁时显示的图片  </summary>
        private bool isInit_unlockicon;
        private string _unlockicon;
        public string unlockicon
        {
            get
            {
                if (!isInit_unlockicon) { isInit_unlockicon = true; _unlockicon = GetString("unlockicon"); }
                return _unlockicon;
            }
        }

        /// <summary> 每层目标任务  </summary>
        private bool isInit_targetmission;
        private List<int> _targetmission;
        public List<int> targetmission
        {
            get
            {
                if (!isInit_targetmission) { isInit_targetmission = true; _targetmission = GetIntList("targetmission"); }
                return _targetmission;
            }
        }

        /// <summary> 地图产出  </summary>
        private bool isInit_showreward;
        private List<List<int>> _showreward;
        public List<List<int>> showreward
        {
            get
            {
                if (!isInit_showreward) { isInit_showreward = true; _showreward = GetIntList2("showreward"); }
                return _showreward;
            }
        }

        /// <summary> 解锁条件  </summary>
        private bool isInit_unlockcondition;
        private List<int> _unlockcondition;
        public List<int> unlockcondition
        {
            get
            {
                if (!isInit_unlockcondition) { isInit_unlockcondition = true; _unlockcondition = GetIntList("unlockcondition"); }
                return _unlockcondition;
            }
        }

        /// <summary> 地图要素  </summary>
        private bool isInit_mapelements;
        private List<int> _mapelements;
        public List<int> mapelements
        {
            get
            {
                if (!isInit_mapelements) { isInit_mapelements = true; _mapelements = GetIntList("mapelements"); }
                return _mapelements;
            }
        }

        /// <summary> 完成奖励  </summary>
        private bool isInit_finishreward;
        private List<List<int>> _finishreward;
        public List<List<int>> finishreward
        {
            get
            {
                if (!isInit_finishreward) { isInit_finishreward = true; _finishreward = GetIntList2("finishreward"); }
                return _finishreward;
            }
        }

        /// <summary> 扫荡奖励  </summary>
        private bool isInit_sweepreward;
        private List<List<int>> _sweepreward;
        public List<List<int>> sweepreward
        {
            get
            {
                if (!isInit_sweepreward) { isInit_sweepreward = true; _sweepreward = GetIntList2("sweepreward"); }
                return _sweepreward;
            }
        }

        /// <summary> 扫荡消耗  </summary>
        private bool isInit_sweepconsume;
        private List<List<int>> _sweepconsume;
        public List<List<int>> sweepconsume
        {
            get
            {
                if (!isInit_sweepconsume) { isInit_sweepconsume = true; _sweepconsume = GetIntList2("sweepconsume"); }
                return _sweepconsume;
            }
        }

        /// <summary> 开启的玩法活动  </summary>
        private bool isInit_openactivit;
        private List<int> _openactivit;
        public List<int> openactivit
        {
            get
            {
                if (!isInit_openactivit) { isInit_openactivit = true; _openactivit = GetIntList("openactivit"); }
                return _openactivit;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				default:
					return null;
			}
		}
    }
}
