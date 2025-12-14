using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBaseProperties : HotfixConfigBase
    {
        /// <summary> ID * </summary>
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

        /// <summary> 宠物核心  </summary>
        private bool isInit_petcore;
        private int _petcore;
        public int petcore
        {
            get
            {
                if (!isInit_petcore) { isInit_petcore = true; _petcore = GetInt("petcore"); }
                return _petcore;
            }
        }

        /// <summary> 中文名  </summary>
        private bool isInit_petname;
        private int _petname;
        public int petname
        {
            get
            {
                if (!isInit_petname) { isInit_petname = true; _petname = GetInt("petname"); }
                return _petname;
            }
        }

        /// <summary> 显示资源  </summary>
        private bool isInit_petres;
        private string _petres;
        public string petres
        {
            get
            {
                if (!isInit_petres) { isInit_petres = true; _petres = GetString("petres"); }
                return _petres;
            }
        }

        /// <summary> 图鉴显示  </summary>
        private bool isInit_showmap;
        private int _showmap;
        public int showmap
        {
            get
            {
                if (!isInit_showmap) { isInit_showmap = true; _showmap = GetInt("showmap"); }
                return _showmap;
            }
        }

        /// <summary> 初始品质  </summary>
        private bool isInit_startrarity;
        private int _startrarity;
        public int startrarity
        {
            get
            {
                if (!isInit_startrarity) { isInit_startrarity = true; _startrarity = GetInt("startrarity"); }
                return _startrarity;
            }
        }

        /// <summary> 最大品质  </summary>
        private bool isInit_maxrarity;
        private int _maxrarity;
        public int maxrarity
        {
            get
            {
                if (!isInit_maxrarity) { isInit_maxrarity = true; _maxrarity = GetInt("maxrarity"); }
                return _maxrarity;
            }
        }

        /// <summary> 类型  </summary>
        private bool isInit_attacktype;
        private int _attacktype;
        public int attacktype
        {
            get
            {
                if (!isInit_attacktype) { isInit_attacktype = true; _attacktype = GetInt("attacktype"); }
                return _attacktype;
            }
        }

        /// <summary> 职业  </summary>
        private bool isInit_petclass;
        private int _petclass;
        public int petclass
        {
            get
            {
                if (!isInit_petclass) { isInit_petclass = true; _petclass = GetInt("petclass"); }
                return _petclass;
            }
        }

        /// <summary> 种族  </summary>
        private bool isInit_pettype;
        private int _pettype;
        public int pettype
        {
            get
            {
                if (!isInit_pettype) { isInit_pettype = true; _pettype = GetInt("pettype"); }
                return _pettype;
            }
        }

        /// <summary> 标签  </summary>
        private bool isInit_pettag;
        private List<int> _pettag;
        public List<int> pettag
        {
            get
            {
                if (!isInit_pettag) { isInit_pettag = true; _pettag = GetIntList("pettag"); }
                return _pettag;
            }
        }

        /// <summary> 进化动作展示  </summary>
        private bool isInit_petawakeaction;
        private string _petawakeaction;
        public string petawakeaction
        {
            get
            {
                if (!isInit_petawakeaction) { isInit_petawakeaction = true; _petawakeaction = GetString("petawakeaction"); }
                return _petawakeaction;
            }
        }

        /// <summary> 觉醒最高等级  </summary>
        private bool isInit_maxuplvl;
        private int _maxuplvl;
        public int maxuplvl
        {
            get
            {
                if (!isInit_maxuplvl) { isInit_maxuplvl = true; _maxuplvl = GetInt("maxuplvl"); }
                return _maxuplvl;
            }
        }

        /// <summary> 宠物属性*10000  </summary>
        private bool isInit_petproperties;
        private List<List<int>> _petproperties;
        public List<List<int>> petproperties
        {
            get
            {
                if (!isInit_petproperties) { isInit_petproperties = true; _petproperties = GetIntList2("petproperties"); }
                return _petproperties;
            }
        }

        /// <summary> 射程修正系数*1000  </summary>
        private bool isInit_petextraproperties;
        private int _petextraproperties;
        public int petextraproperties
        {
            get
            {
                if (!isInit_petextraproperties) { isInit_petextraproperties = true; _petextraproperties = GetInt("petextraproperties"); }
                return _petextraproperties;
            }
        }

        /// <summary> 射程  </summary>
        private bool isInit_shootrange;
        private int _shootrange;
        public int shootrange
        {
            get
            {
                if (!isInit_shootrange) { isInit_shootrange = true; _shootrange = GetInt("shootrange"); }
                return _shootrange;
            }
        }

        /// <summary> 目标  </summary>
        private bool isInit_shoottarget;
        private int _shoottarget;
        public int shoottarget
        {
            get
            {
                if (!isInit_shoottarget) { isInit_shoottarget = true; _shoottarget = GetInt("shoottarget"); }
                return _shoottarget;
            }
        }

        /// <summary> 技能{技能1,技能2,技能3,技能4}  </summary>
        private bool isInit_skill;
        private List<int> _skill;
        public List<int> skill
        {
            get
            {
                if (!isInit_skill) { isInit_skill = true; _skill = GetIntList("skill"); }
                return _skill;
            }
        }

        /// <summary> 碎片编号 * </summary>
        private bool isInit_petdebrisid;
        private int _petdebrisid;
        public int petdebrisid
        {
            get
            {
                if (!isInit_petdebrisid) { isInit_petdebrisid = true; _petdebrisid = GetInt("petdebrisid"); }
                return _petdebrisid;
            }
        }

        /// <summary> 出生配置Id  </summary>
        private bool isInit_bornid;
        private int _bornid;
        public int bornid
        {
            get
            {
                if (!isInit_bornid) { isInit_bornid = true; _bornid = GetInt("bornid"); }
                return _bornid;
            }
        }

        /// <summary> 死亡配置Id  </summary>
        private bool isInit_deathid;
        private int _deathid;
        public int deathid
        {
            get
            {
                if (!isInit_deathid) { isInit_deathid = true; _deathid = GetInt("deathid"); }
                return _deathid;
            }
        }

        /// <summary> 宠物描述  </summary>
        private bool isInit_story;
        private int _story;
        public int story
        {
            get
            {
                if (!isInit_story) { isInit_story = true; _story = GetInt("story"); }
                return _story;
            }
        }

        /// <summary> 已完成宠物  </summary>
        private bool isInit_petfinished;
        private int _petfinished;
        public int petfinished
        {
            get
            {
                if (!isInit_petfinished) { isInit_petfinished = true; _petfinished = GetInt("petfinished"); }
                return _petfinished;
            }
        }

        /// <summary> 三选一展示  </summary>
        private bool isInit_threetooneres;
        private string _threetooneres;
        public string threetooneres
        {
            get
            {
                if (!isInit_threetooneres) { isInit_threetooneres = true; _threetooneres = GetString("threetooneres"); }
                return _threetooneres;
            }
        }

        /// <summary>
        ///UI点击音效
        ///{{Id2,权重1}|{Id2,权重2}}
        /// </summary>
        private bool isInit_uiaudioidlist;
        private List<List<int>> _uiaudioidlist;
        public List<List<int>> uiaudioidlist
        {
            get
            {
                if (!isInit_uiaudioidlist) { isInit_uiaudioidlist = true; _uiaudioidlist = GetIntList2("uiaudioidlist"); }
                return _uiaudioidlist;
            }
        }

        /// <summary>
        ///出场音效
        ///{{Id2,权重1}|{Id2,权重2}}
        /// </summary>
        private bool isInit_bornaudioidlist;
        private List<List<int>> _bornaudioidlist;
        public List<List<int>> bornaudioidlist
        {
            get
            {
                if (!isInit_bornaudioidlist) { isInit_bornaudioidlist = true; _bornaudioidlist = GetIntList2("bornaudioidlist"); }
                return _bornaudioidlist;
            }
        }

        /// <summary> 胜利动作1特效  </summary>
        private bool isInit_wineffects1;
        private List<int> _wineffects1;
        public List<int> wineffects1
        {
            get
            {
                if (!isInit_wineffects1) { isInit_wineffects1 = true; _wineffects1 = GetIntList("wineffects1"); }
                return _wineffects1;
            }
        }

        /// <summary> 胜利动作2特效  </summary>
        private bool isInit_wineffects2;
        private List<int> _wineffects2;
        public List<int> wineffects2
        {
            get
            {
                if (!isInit_wineffects2) { isInit_wineffects2 = true; _wineffects2 = GetIntList("wineffects2"); }
                return _wineffects2;
            }
        }

        /// <summary> UI中播放的技能  </summary>
        private bool isInit_uiskills;
        private List<int> _uiskills;
        public List<int> uiskills
        {
            get
            {
                if (!isInit_uiskills) { isInit_uiskills = true; _uiskills = GetIntList("uiskills"); }
                return _uiskills;
            }
        }

        /// <summary> 简短定位描述  </summary>
        private bool isInit_sortdes;
        private int _sortdes;
        public int sortdes
        {
            get
            {
                if (!isInit_sortdes) { isInit_sortdes = true; _sortdes = GetInt("sortdes"); }
                return _sortdes;
            }
        }

        /// <summary> 基础介绍  </summary>
        private bool isInit_basedesc;
        private int _basedesc;
        public int basedesc
        {
            get
            {
                if (!isInit_basedesc) { isInit_basedesc = true; _basedesc = GetInt("basedesc"); }
                return _basedesc;
            }
        }

        /// <summary> 自选魔灵是否显示  </summary>
        private bool isInit_isoptional;
        private bool _isoptional;
        public bool isoptional
        {
            get
            {
                if (!isInit_isoptional) { isInit_isoptional = true; _isoptional = GetBool("isoptional"); }
                return _isoptional;
            }
        }

        /// <summary> 属性模板  </summary>
        private bool isInit_propertymodel;
        private int _propertymodel;
        public int propertymodel
        {
            get
            {
                if (!isInit_propertymodel) { isInit_propertymodel = true; _propertymodel = GetInt("propertymodel"); }
                return _propertymodel;
            }
        }

        /// <summary> 每次受击减少必杀技cd（秒）  </summary>
        private bool isInit_reduceskillcdperhited;
        private Fix64 _reduceskillcdperhited;
        public Fix64 reduceskillcdperhited
        {
            get
            {
                if (!isInit_reduceskillcdperhited) { isInit_reduceskillcdperhited = true; _reduceskillcdperhited = GetFix64("reduceskillcdperhited"); }
                return _reduceskillcdperhited;
            }
        }

        /// <summary>
        ///一定时间内受击减少必杀技cd上限
        ///一定时间配在GameConfig.ReduceSkillCdPerHitedDuration
        /// </summary>
        private bool isInit_reduceskillcdperhitedlmt;
        private Fix64 _reduceskillcdperhitedlmt;
        public Fix64 reduceskillcdperhitedlmt
        {
            get
            {
                if (!isInit_reduceskillcdperhitedlmt) { isInit_reduceskillcdperhitedlmt = true; _reduceskillcdperhitedlmt = GetFix64("reduceskillcdperhitedlmt"); }
                return _reduceskillcdperhitedlmt;
            }
        }

        /// <summary> 半身像  </summary>
        private bool isInit_half_drawicon;
        private string _half_drawicon;
        public string half_drawicon
        {
            get
            {
                if (!isInit_half_drawicon) { isInit_half_drawicon = true; _half_drawicon = GetString("half_drawicon"); }
                return _half_drawicon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "petid":
					return petid;
				case "petdebrisid":
					return petdebrisid;
				default:
					return null;
			}
		}
    }
}
