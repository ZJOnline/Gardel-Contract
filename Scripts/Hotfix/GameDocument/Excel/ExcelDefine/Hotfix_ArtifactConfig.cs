using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArtifactConfig : HotfixConfigBase
    {
        /// <summary> 神器ID * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 关联玩家技能ID  </summary>
        private bool isInit_playerskillid;
        private int _playerskillid;
        public int playerskillid
        {
            get
            {
                if (!isInit_playerskillid) { isInit_playerskillid = true; _playerskillid = GetInt("playerskillid"); }
                return _playerskillid;
            }
        }

        /// <summary> 强化点位配置ID  </summary>
        private bool isInit_enhancepointid;
        private List<int> _enhancepointid;
        public List<int> enhancepointid
        {
            get
            {
                if (!isInit_enhancepointid) { isInit_enhancepointid = true; _enhancepointid = GetIntList("enhancepointid"); }
                return _enhancepointid;
            }
        }

        /// <summary> 神器升星配置ID  </summary>
        private bool isInit_starconfgid;
        private List<int> _starconfgid;
        public List<int> starconfgid
        {
            get
            {
                if (!isInit_starconfgid) { isInit_starconfgid = true; _starconfgid = GetIntList("starconfgid"); }
                return _starconfgid;
            }
        }

        /// <summary> 神器美术效果预制件名称  </summary>
        private bool isInit_artprefabname;
        private string _artprefabname;
        public string artprefabname
        {
            get
            {
                if (!isInit_artprefabname) { isInit_artprefabname = true; _artprefabname = GetString("artprefabname"); }
                return _artprefabname;
            }
        }

        /// <summary> 神器名称  </summary>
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

        /// <summary> 神器图标资源(选中)  </summary>
        private bool isInit_iconres_selected;
        private string _iconres_selected;
        public string iconres_selected
        {
            get
            {
                if (!isInit_iconres_selected) { isInit_iconres_selected = true; _iconres_selected = GetString("iconres_selected"); }
                return _iconres_selected;
            }
        }

        /// <summary> 神器图标资源(未选中)  </summary>
        private bool isInit_iconres_unselected;
        private string _iconres_unselected;
        public string iconres_unselected
        {
            get
            {
                if (!isInit_iconres_unselected) { isInit_iconres_unselected = true; _iconres_unselected = GetString("iconres_unselected"); }
                return _iconres_unselected;
            }
        }

        /// <summary> 神器天赋  </summary>
        private bool isInit_talent;
        private List<List<int>> _talent;
        public List<List<int>> talent
        {
            get
            {
                if (!isInit_talent) { isInit_talent = true; _talent = GetIntList2("talent"); }
                return _talent;
            }
        }

        /// <summary> 神器icon  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 神器图鉴icon  </summary>
        private bool isInit_mapicon;
        private string _mapicon;
        public string mapicon
        {
            get
            {
                if (!isInit_mapicon) { isInit_mapicon = true; _mapicon = GetString("mapicon"); }
                return _mapicon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
