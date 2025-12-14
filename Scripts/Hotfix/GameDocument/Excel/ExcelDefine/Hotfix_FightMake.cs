using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightMake : HotfixConfigBase
    {
        /// <summary> 副本id * </summary>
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

        /// <summary> 名字  </summary>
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

        /// <summary> 名字参数  </summary>
        private bool isInit_nameargs;
        private List<string> _nameargs;
        public List<string> nameargs
        {
            get
            {
                if (!isInit_nameargs) { isInit_nameargs = true; _nameargs = GetStringList("nameargs"); }
                return _nameargs;
            }
        }

        /// <summary> 副本地图Id  </summary>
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

        /// <summary> 副本时间（单位秒）  </summary>
        private bool isInit_duration;
        private int _duration;
        public int duration
        {
            get
            {
                if (!isInit_duration) { isInit_duration = true; _duration = GetInt("duration"); }
                return _duration;
            }
        }

        /// <summary> 通关奖励  </summary>
        private bool isInit_rewardid;
        private int _rewardid;
        public int rewardid
        {
            get
            {
                if (!isInit_rewardid) { isInit_rewardid = true; _rewardid = GetInt("rewardid"); }
                return _rewardid;
            }
        }

        /// <summary>
        ///所需战斗力阈值
        ///(动态战力填-1)
        /// </summary>
        private bool isInit_needfightpower;
        private int _needfightpower;
        public int needfightpower
        {
            get
            {
                if (!isInit_needfightpower) { isInit_needfightpower = true; _needfightpower = GetInt("needfightpower"); }
                return _needfightpower;
            }
        }

        /// <summary> Boss属性千分比修正  </summary>
        private bool isInit_bosspropertyext;
        private List<List<int>> _bosspropertyext;
        public List<List<int>> bosspropertyext
        {
            get
            {
                if (!isInit_bosspropertyext) { isInit_bosspropertyext = true; _bosspropertyext = GetIntList2("bosspropertyext"); }
                return _bosspropertyext;
            }
        }

        /// <summary> 怪物属性千分比修正（包括Boss)  </summary>
        private bool isInit_monsterpropertyext;
        private List<List<int>> _monsterpropertyext;
        public List<List<int>> monsterpropertyext
        {
            get
            {
                if (!isInit_monsterpropertyext) { isInit_monsterpropertyext = true; _monsterpropertyext = GetIntList2("monsterpropertyext"); }
                return _monsterpropertyext;
            }
        }

        /// <summary> PVE基地血量  </summary>
        private bool isInit_basementhp;
        private int _basementhp;
        public int basementhp
        {
            get
            {
                if (!isInit_basementhp) { isInit_basementhp = true; _basementhp = GetInt("basementhp"); }
                return _basementhp;
            }
        }

        /// <summary> 胜利条件  </summary>
        private bool isInit_winconditions;
        private List<int> _winconditions;
        public List<int> winconditions
        {
            get
            {
                if (!isInit_winconditions) { isInit_winconditions = true; _winconditions = GetIntList("winconditions"); }
                return _winconditions;
            }
        }

        /// <summary> 时间到处理类型  </summary>
        private bool isInit_timeouttype;
        private int _timeouttype;
        public int timeouttype
        {
            get
            {
                if (!isInit_timeouttype) { isInit_timeouttype = true; _timeouttype = GetInt("timeouttype"); }
                return _timeouttype;
            }
        }

        /// <summary> 胜利条件描述  </summary>
        private bool isInit_winconditiondes;
        private int _winconditiondes;
        public int winconditiondes
        {
            get
            {
                if (!isInit_winconditiondes) { isInit_winconditiondes = true; _winconditiondes = GetInt("winconditiondes"); }
                return _winconditiondes;
            }
        }

        /// <summary> 随机Loading界面背景图(从LoadingBgRandom读取)  </summary>
        private bool isInit_loadingbgid;
        private int _loadingbgid;
        public int loadingbgid
        {
            get
            {
                if (!isInit_loadingbgid) { isInit_loadingbgid = true; _loadingbgid = GetInt("loadingbgid"); }
                return _loadingbgid;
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
