using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarMapConfig : HotfixConfigBase
    {
        /// <summary> 地图名字 * </summary>
        private bool isInit_mapname;
        private string _mapname;
        public string mapname
        {
            get
            {
                if (!isInit_mapname) { isInit_mapname = true; _mapname = GetString("mapname"); }
                return _mapname;
            }
        }

        /// <summary> 地图宠物校正等级  </summary>
        private bool isInit_petverifylevel;
        private int _petverifylevel;
        public int petverifylevel
        {
            get
            {
                if (!isInit_petverifylevel) { isInit_petverifylevel = true; _petverifylevel = GetInt("petverifylevel"); }
                return _petverifylevel;
            }
        }

        /// <summary> 体力最大上限  </summary>
        private bool isInit_maxenergy;
        private int _maxenergy;
        public int maxenergy
        {
            get
            {
                if (!isInit_maxenergy) { isInit_maxenergy = true; _maxenergy = GetInt("maxenergy"); }
                return _maxenergy;
            }
        }

        /// <summary> 地图常驻特效Prefab  </summary>
        private bool isInit_effectlist;
        private List<string> _effectlist;
        public List<string> effectlist
        {
            get
            {
                if (!isInit_effectlist) { isInit_effectlist = true; _effectlist = GetStringList("effectlist"); }
                return _effectlist;
            }
        }

        /// <summary> 地图选择效果Z轴  </summary>
        private bool isInit_selectz;
        private float _selectz;
        public float selectz
        {
            get
            {
                if (!isInit_selectz) { isInit_selectz = true; _selectz = GetFloat("selectz"); }
                return _selectz;
            }
        }

        /// <summary> 是否显示Boss格子圣水加成UI  </summary>
        private bool isInit_showholywaterbossplusui;
        private bool _showholywaterbossplusui;
        public bool showholywaterbossplusui
        {
            get
            {
                if (!isInit_showholywaterbossplusui) { isInit_showholywaterbossplusui = true; _showholywaterbossplusui = GetBool("showholywaterbossplusui"); }
                return _showholywaterbossplusui;
            }
        }

        /// <summary> 是否显示Boss格子远征币加成UI  </summary>
        private bool isInit_showwargoldbossplusui;
        private bool _showwargoldbossplusui;
        public bool showwargoldbossplusui
        {
            get
            {
                if (!isInit_showwargoldbossplusui) { isInit_showwargoldbossplusui = true; _showwargoldbossplusui = GetBool("showwargoldbossplusui"); }
                return _showwargoldbossplusui;
            }
        }

        /// <summary> 是否显示Boss格子开门资源加成UI  </summary>
        private bool isInit_shodoorpointbossplusui;
        private bool _shodoorpointbossplusui;
        public bool shodoorpointbossplusui
        {
            get
            {
                if (!isInit_shodoorpointbossplusui) { isInit_shodoorpointbossplusui = true; _shodoorpointbossplusui = GetBool("shodoorpointbossplusui"); }
                return _shodoorpointbossplusui;
            }
        }

        /// <summary> 是否显示开门资源条UI  </summary>
        private bool isInit_showdoorpointbar;
        private bool _showdoorpointbar;
        public bool showdoorpointbar
        {
            get
            {
                if (!isInit_showdoorpointbar) { isInit_showdoorpointbar = true; _showdoorpointbar = GetBool("showdoorpointbar"); }
                return _showdoorpointbar;
            }
        }

        /// <summary> 玩法名称  </summary>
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

        /// <summary> 显示的奖励  </summary>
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

        /// <summary> 显示的背景图  </summary>
        private bool isInit_backimage;
        private string _backimage;
        public string backimage
        {
            get
            {
                if (!isInit_backimage) { isInit_backimage = true; _backimage = GetString("backimage"); }
                return _backimage;
            }
        }

        /// <summary> 背景上的图片  </summary>
        private bool isInit_titleimage;
        private string _titleimage;
        public string titleimage
        {
            get
            {
                if (!isInit_titleimage) { isInit_titleimage = true; _titleimage = GetString("titleimage"); }
                return _titleimage;
            }
        }

        /// <summary> 规则说明  </summary>
        private bool isInit_ruledesc;
        private int _ruledesc;
        public int ruledesc
        {
            get
            {
                if (!isInit_ruledesc) { isInit_ruledesc = true; _ruledesc = GetInt("ruledesc"); }
                return _ruledesc;
            }
        }

        /// <summary> 规则说明图片  </summary>
        private bool isInit_ruleimage;
        private List<string> _ruleimage;
        public List<string> ruleimage
        {
            get
            {
                if (!isInit_ruleimage) { isInit_ruleimage = true; _ruleimage = GetStringList("ruleimage"); }
                return _ruleimage;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapname":
					return mapname;
				default:
					return null;
			}
		}
    }
}
