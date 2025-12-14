using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GameConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary>
        ///通关主线关
        ///卡开启下一关
        /// </summary>
        private bool isInit_openmainlinenextbattle;
        private int _openmainlinenextbattle;
        public int openmainlinenextbattle
        {
            get
            {
                if (!isInit_openmainlinenextbattle) { isInit_openmainlinenextbattle = true; _openmainlinenextbattle = GetInt("openmainlinenextbattle"); }
                return _openmainlinenextbattle;
            }
        }

        /// <summary> 邮件最大容量  </summary>
        private bool isInit_maxmailboxcapacity;
        private int _maxmailboxcapacity;
        public int maxmailboxcapacity
        {
            get
            {
                if (!isInit_maxmailboxcapacity) { isInit_maxmailboxcapacity = true; _maxmailboxcapacity = GetInt("maxmailboxcapacity"); }
                return _maxmailboxcapacity;
            }
        }

        /// <summary> 邮件数量达到多少时示  </summary>
        private bool isInit_mailtipnum;
        private int _mailtipnum;
        public int mailtipnum
        {
            get
            {
                if (!isInit_mailtipnum) { isInit_mailtipnum = true; _mailtipnum = GetInt("mailtipnum"); }
                return _mailtipnum;
            }
        }

        /// <summary> 默认玩家技能ID(组队技能)  </summary>
        private bool isInit_defaultskillcfgid;
        private int _defaultskillcfgid;
        public int defaultskillcfgid
        {
            get
            {
                if (!isInit_defaultskillcfgid) { isInit_defaultskillcfgid = true; _defaultskillcfgid = GetInt("defaultskillcfgid"); }
                return _defaultskillcfgid;
            }
        }

        /// <summary> 登录后是否播放cg  </summary>
        private bool isInit_loginautoplayercg;
        private bool _loginautoplayercg;
        public bool loginautoplayercg
        {
            get
            {
                if (!isInit_loginautoplayercg) { isInit_loginautoplayercg = true; _loginautoplayercg = GetBool("loginautoplayercg"); }
                return _loginautoplayercg;
            }
        }

        /// <summary> 是否使用聊天SDK  </summary>
        private bool isInit_usechatsdk;
        private bool _usechatsdk;
        public bool usechatsdk
        {
            get
            {
                if (!isInit_usechatsdk) { isInit_usechatsdk = true; _usechatsdk = GetBool("usechatsdk"); }
                return _usechatsdk;
            }
        }

        /// <summary> 购买的小队消耗  </summary>
        private bool isInit_buyteamcost;
        private List<int> _buyteamcost;
        public List<int> buyteamcost
        {
            get
            {
                if (!isInit_buyteamcost) { isInit_buyteamcost = true; _buyteamcost = GetIntList("buyteamcost"); }
                return _buyteamcost;
            }
        }

        /// <summary> 个人信息展示宠物限制  </summary>
        private bool isInit_displayerpetlimit;
        private int _displayerpetlimit;
        public int displayerpetlimit
        {
            get
            {
                if (!isInit_displayerpetlimit) { isInit_displayerpetlimit = true; _displayerpetlimit = GetInt("displayerpetlimit"); }
                return _displayerpetlimit;
            }
        }

        /// <summary> 初始等级  </summary>
        private bool isInit_defaultlv;
        private int _defaultlv;
        public int defaultlv
        {
            get
            {
                if (!isInit_defaultlv) { isInit_defaultlv = true; _defaultlv = GetInt("defaultlv"); }
                return _defaultlv;
            }
        }

        /// <summary> 默认头像ID  </summary>
        private bool isInit_defaultavatarid;
        private int _defaultavatarid;
        public int defaultavatarid
        {
            get
            {
                if (!isInit_defaultavatarid) { isInit_defaultavatarid = true; _defaultavatarid = GetInt("defaultavatarid"); }
                return _defaultavatarid;
            }
        }

        /// <summary> 改名花费  </summary>
        private bool isInit_renameexpend;
        private int _renameexpend;
        public int renameexpend
        {
            get
            {
                if (!isInit_renameexpend) { isInit_renameexpend = true; _renameexpend = GetInt("renameexpend"); }
                return _renameexpend;
            }
        }

        /// <summary> 改名限制时间  </summary>
        private bool isInit_renamelimittime;
        private int _renamelimittime;
        public int renamelimittime
        {
            get
            {
                if (!isInit_renamelimittime) { isInit_renamelimittime = true; _renamelimittime = GetInt("renamelimittime"); }
                return _renamelimittime;
            }
        }

        /// <summary> 迷雾森林迷雾范围  </summary>
        private bool isInit_mistlightrange;
        private float _mistlightrange;
        public float mistlightrange
        {
            get
            {
                if (!isInit_mistlightrange) { isInit_mistlightrange = true; _mistlightrange = GetFloat("mistlightrange"); }
                return _mistlightrange;
            }
        }

        /// <summary> 宠物委托刷新  </summary>
        private bool isInit_petmissionrefreshconsume;
        private int _petmissionrefreshconsume;
        public int petmissionrefreshconsume
        {
            get
            {
                if (!isInit_petmissionrefreshconsume) { isInit_petmissionrefreshconsume = true; _petmissionrefreshconsume = GetInt("petmissionrefreshconsume"); }
                return _petmissionrefreshconsume;
            }
        }

        /// <summary> 宠物委托快速完成  </summary>
        private bool isInit_petmissionfinishconsume;
        private int _petmissionfinishconsume;
        public int petmissionfinishconsume
        {
            get
            {
                if (!isInit_petmissionfinishconsume) { isInit_petmissionfinishconsume = true; _petmissionfinishconsume = GetInt("petmissionfinishconsume"); }
                return _petmissionfinishconsume;
            }
        }

        /// <summary> 宠物委托最大数量  </summary>
        private bool isInit_petmissionmaxnumber;
        private int _petmissionmaxnumber;
        public int petmissionmaxnumber
        {
            get
            {
                if (!isInit_petmissionmaxnumber) { isInit_petmissionmaxnumber = true; _petmissionmaxnumber = GetInt("petmissionmaxnumber"); }
                return _petmissionmaxnumber;
            }
        }

        /// <summary> 宠物委托新增任务消耗  </summary>
        private bool isInit_petmissionaddconsume;
        private List<int> _petmissionaddconsume;
        public List<int> petmissionaddconsume
        {
            get
            {
                if (!isInit_petmissionaddconsume) { isInit_petmissionaddconsume = true; _petmissionaddconsume = GetIntList("petmissionaddconsume"); }
                return _petmissionaddconsume;
            }
        }

        /// <summary> 宠物委托货币条展示  </summary>
        private bool isInit_petmissionshowcurrecybar;
        private List<List<int>> _petmissionshowcurrecybar;
        public List<List<int>> petmissionshowcurrecybar
        {
            get
            {
                if (!isInit_petmissionshowcurrecybar) { isInit_petmissionshowcurrecybar = true; _petmissionshowcurrecybar = GetIntList2("petmissionshowcurrecybar"); }
                return _petmissionshowcurrecybar;
            }
        }

        /// <summary> 迷雾森林每一个队友提供属性加成千分比  </summary>
        private bool isInit_mistattincrease;
        private int _mistattincrease;
        public int mistattincrease
        {
            get
            {
                if (!isInit_mistattincrease) { isInit_mistattincrease = true; _mistattincrease = GetInt("mistattincrease"); }
                return _mistattincrease;
            }
        }

        /// <summary> 统一重置时间(0时区）  </summary>
        private bool isInit_resettime;
        private int _resettime;
        public int resettime
        {
            get
            {
                if (!isInit_resettime) { isInit_resettime = true; _resettime = GetInt("resettime"); }
                return _resettime;
            }
        }

        /// <summary> Pvp基地血量  </summary>
        private bool isInit_pvpbasementhp;
        private int _pvpbasementhp;
        public int pvpbasementhp
        {
            get
            {
                if (!isInit_pvpbasementhp) { isInit_pvpbasementhp = true; _pvpbasementhp = GetInt("pvpbasementhp"); }
                return _pvpbasementhp;
            }
        }

        /// <summary> 不同品质宠物对基地伤害  </summary>
        private bool isInit_dmgtobasement;
        private List<int> _dmgtobasement;
        public List<int> dmgtobasement
        {
            get
            {
                if (!isInit_dmgtobasement) { isInit_dmgtobasement = true; _dmgtobasement = GetIntList("dmgtobasement"); }
                return _dmgtobasement;
            }
        }

        /// <summary> 主线闯关挂机收益刷新时间  </summary>
        private bool isInit_mainlineonhookrefreash;
        private int _mainlineonhookrefreash;
        public int mainlineonhookrefreash
        {
            get
            {
                if (!isInit_mainlineonhookrefreash) { isInit_mainlineonhookrefreash = true; _mainlineonhookrefreash = GetInt("mainlineonhookrefreash"); }
                return _mainlineonhookrefreash;
            }
        }

        /// <summary> 主线闯关最长挂机时间  </summary>
        private bool isInit_mainlinemaxonhooktime;
        private int _mainlinemaxonhooktime;
        public int mainlinemaxonhooktime
        {
            get
            {
                if (!isInit_mainlinemaxonhooktime) { isInit_mainlinemaxonhooktime = true; _mainlinemaxonhooktime = GetInt("mainlinemaxonhooktime"); }
                return _mainlinemaxonhooktime;
            }
        }

        /// <summary> 主界面显示挂机奖励提示的时间  </summary>
        private bool isInit_mainshowhooktime;
        private int _mainshowhooktime;
        public int mainshowhooktime
        {
            get
            {
                if (!isInit_mainshowhooktime) { isInit_mainshowhooktime = true; _mainshowhooktime = GetInt("mainshowhooktime"); }
                return _mainshowhooktime;
            }
        }

        /// <summary> 主线显示挂机奖励不同特效时间  </summary>
        private bool isInit_mainlineshowhooktime;
        private List<int> _mainlineshowhooktime;
        public List<int> mainlineshowhooktime
        {
            get
            {
                if (!isInit_mainlineshowhooktime) { isInit_mainlineshowhooktime = true; _mainlineshowhooktime = GetIntList("mainlineshowhooktime"); }
                return _mainlineshowhooktime;
            }
        }

        /// <summary> 主线显示挂机奖励不同特效名称  </summary>
        private bool isInit_mainlineshoweffects;
        private List<string> _mainlineshoweffects;
        public List<string> mainlineshoweffects
        {
            get
            {
                if (!isInit_mainlineshoweffects) { isInit_mainlineshoweffects = true; _mainlineshoweffects = GetStringList("mainlineshoweffects"); }
                return _mainlineshoweffects;
            }
        }

        /// <summary> 符文最大等级  </summary>
        private bool isInit_petrunemaxlvl;
        private int _petrunemaxlvl;
        public int petrunemaxlvl
        {
            get
            {
                if (!isInit_petrunemaxlvl) { isInit_petrunemaxlvl = true; _petrunemaxlvl = GetInt("petrunemaxlvl"); }
                return _petrunemaxlvl;
            }
        }

        /// <summary> 符文强化阶段的最大等级  </summary>
        private bool isInit_petiintensifyrunemaxllvl;
        private int _petiintensifyrunemaxllvl;
        public int petiintensifyrunemaxllvl
        {
            get
            {
                if (!isInit_petiintensifyrunemaxllvl) { isInit_petiintensifyrunemaxllvl = true; _petiintensifyrunemaxllvl = GetInt("petiintensifyrunemaxllvl"); }
                return _petiintensifyrunemaxllvl;
            }
        }

        /// <summary> 吃符文时，符文的累积经验增加比例（千分比）  </summary>
        private bool isInit_runeexpaddproportion;
        private int _runeexpaddproportion;
        public int runeexpaddproportion
        {
            get
            {
                if (!isInit_runeexpaddproportion) { isInit_runeexpaddproportion = true; _runeexpaddproportion = GetInt("runeexpaddproportion"); }
                return _runeexpaddproportion;
            }
        }

        /// <summary> 自动战斗召唤时间间隔  </summary>
        private bool isInit_autofighttimeinterval;
        private Fix64 _autofighttimeinterval;
        public Fix64 autofighttimeinterval
        {
            get
            {
                if (!isInit_autofighttimeinterval) { isInit_autofighttimeinterval = true; _autofighttimeinterval = GetFix64("autofighttimeinterval"); }
                return _autofighttimeinterval;
            }
        }

        /// <summary> 自动战斗召唤空白宽度  </summary>
        private bool isInit_autofightspacewidth;
        private Fix64 _autofightspacewidth;
        public Fix64 autofightspacewidth
        {
            get
            {
                if (!isInit_autofightspacewidth) { isInit_autofightspacewidth = true; _autofightspacewidth = GetFix64("autofightspacewidth"); }
                return _autofightspacewidth;
            }
        }

        /// <summary> 自动战斗召唤近战区宽度  </summary>
        private bool isInit_autofightshortrangewidth;
        private Fix64 _autofightshortrangewidth;
        public Fix64 autofightshortrangewidth
        {
            get
            {
                if (!isInit_autofightshortrangewidth) { isInit_autofightshortrangewidth = true; _autofightshortrangewidth = GetFix64("autofightshortrangewidth"); }
                return _autofightshortrangewidth;
            }
        }

        /// <summary> 战斗准备时间  </summary>
        private bool isInit_battlereadytime;
        private Fix64 _battlereadytime;
        public Fix64 battlereadytime
        {
            get
            {
                if (!isInit_battlereadytime) { isInit_battlereadytime = true; _battlereadytime = GetFix64("battlereadytime"); }
                return _battlereadytime;
            }
        }

        /// <summary> 拖拽宠物卡牌CD  </summary>
        private bool isInit_dragpetcd;
        private Fix64 _dragpetcd;
        public Fix64 dragpetcd
        {
            get
            {
                if (!isInit_dragpetcd) { isInit_dragpetcd = true; _dragpetcd = GetFix64("dragpetcd"); }
                return _dragpetcd;
            }
        }

        /// <summary> 符文背包初始数量  </summary>
        private bool isInit_petrunebaginit;
        private int _petrunebaginit;
        public int petrunebaginit
        {
            get
            {
                if (!isInit_petrunebaginit) { isInit_petrunebaginit = true; _petrunebaginit = GetInt("petrunebaginit"); }
                return _petrunebaginit;
            }
        }

        /// <summary> 矿区每日刷新开采劵  </summary>
        private bool isInit_mineexploitscroll;
        private int _mineexploitscroll;
        public int mineexploitscroll
        {
            get
            {
                if (!isInit_mineexploitscroll) { isInit_mineexploitscroll = true; _mineexploitscroll = GetInt("mineexploitscroll"); }
                return _mineexploitscroll;
            }
        }

        /// <summary>
        ///宠物转化允许的
        ///品质及消耗
        /// </summary>
        private bool isInit_pettransferconsume;
        private List<List<int>> _pettransferconsume;
        public List<List<int>> pettransferconsume
        {
            get
            {
                if (!isInit_pettransferconsume) { isInit_pettransferconsume = true; _pettransferconsume = GetIntList2("pettransferconsume"); }
                return _pettransferconsume;
            }
        }

        /// <summary> 矿区选择奖励时间(秒)  </summary>
        private bool isInit_chooseminerewardtime;
        private int _chooseminerewardtime;
        public int chooseminerewardtime
        {
            get
            {
                if (!isInit_chooseminerewardtime) { isInit_chooseminerewardtime = true; _chooseminerewardtime = GetInt("chooseminerewardtime"); }
                return _chooseminerewardtime;
            }
        }

        /// <summary> 矿区接受Pvp战斗时间(秒)  </summary>
        private bool isInit_waitminebattletime;
        private int _waitminebattletime;
        public int waitminebattletime
        {
            get
            {
                if (!isInit_waitminebattletime) { isInit_waitminebattletime = true; _waitminebattletime = GetInt("waitminebattletime"); }
                return _waitminebattletime;
            }
        }

        /// <summary> 矿区开采劵价格  </summary>
        private bool isInit_mineexploitscrollprice;
        private List<int> _mineexploitscrollprice;
        public List<int> mineexploitscrollprice
        {
            get
            {
                if (!isInit_mineexploitscrollprice) { isInit_mineexploitscrollprice = true; _mineexploitscrollprice = GetIntList("mineexploitscrollprice"); }
                return _mineexploitscrollprice;
            }
        }

        /// <summary> 矿区限制等级  </summary>
        private bool isInit_minelimitlevel;
        private int _minelimitlevel;
        public int minelimitlevel
        {
            get
            {
                if (!isInit_minelimitlevel) { isInit_minelimitlevel = true; _minelimitlevel = GetInt("minelimitlevel"); }
                return _minelimitlevel;
            }
        }

        /// <summary> 矿区交互奖励位置个数  </summary>
        private bool isInit_minegiftposnum;
        private int _minegiftposnum;
        public int minegiftposnum
        {
            get
            {
                if (!isInit_minegiftposnum) { isInit_minegiftposnum = true; _minegiftposnum = GetInt("minegiftposnum"); }
                return _minegiftposnum;
            }
        }

        /// <summary> 宠物战斗中基础移动速度  </summary>
        private bool isInit_basespeed;
        private float _basespeed;
        public float basespeed
        {
            get
            {
                if (!isInit_basespeed) { isInit_basespeed = true; _basespeed = GetFloat("basespeed"); }
                return _basespeed;
            }
        }

        /// <summary> 种族克制顺序  </summary>
        private bool isInit_petrestraint;
        private List<int> _petrestraint;
        public List<int> petrestraint
        {
            get
            {
                if (!isInit_petrestraint) { isInit_petrestraint = true; _petrestraint = GetIntList("petrestraint"); }
                return _petrestraint;
            }
        }

        /// <summary> 新手引导三选一  </summary>
        private bool isInit_newbeechoicepet;
        private List<int> _newbeechoicepet;
        public List<int> newbeechoicepet
        {
            get
            {
                if (!isInit_newbeechoicepet) { isInit_newbeechoicepet = true; _newbeechoicepet = GetIntList("newbeechoicepet"); }
                return _newbeechoicepet;
            }
        }

        /// <summary> 新手引导三选一字体颜色  </summary>
        private bool isInit_newbeechoicepetcolor;
        private string _newbeechoicepetcolor;
        public string newbeechoicepetcolor
        {
            get
            {
                if (!isInit_newbeechoicepetcolor) { isInit_newbeechoicepetcolor = true; _newbeechoicepetcolor = GetString("newbeechoicepetcolor"); }
                return _newbeechoicepetcolor;
            }
        }

        /// <summary> 关卡战力显示修正  </summary>
        private bool isInit_fightshowparameter;
        private int _fightshowparameter;
        public int fightshowparameter
        {
            get
            {
                if (!isInit_fightshowparameter) { isInit_fightshowparameter = true; _fightshowparameter = GetInt("fightshowparameter"); }
                return _fightshowparameter;
            }
        }

        /// <summary> 自动战斗解锁所需通关主线关卡数量  </summary>
        private bool isInit_unlockautofight;
        private int _unlockautofight;
        public int unlockautofight
        {
            get
            {
                if (!isInit_unlockautofight) { isInit_unlockautofight = true; _unlockautofight = GetInt("unlockautofight"); }
                return _unlockautofight;
            }
        }

        /// <summary> 是否屏蔽付费功能  </summary>
        private bool isInit_islockpayment;
        private bool _islockpayment;
        public bool islockpayment
        {
            get
            {
                if (!isInit_islockpayment) { isInit_islockpayment = true; _islockpayment = GetBool("islockpayment"); }
                return _islockpayment;
            }
        }

        /// <summary> 是否屏蔽vip  </summary>
        private bool isInit_islockvip;
        private bool _islockvip;
        public bool islockvip
        {
            get
            {
                if (!isInit_islockvip) { isInit_islockvip = true; _islockvip = GetBool("islockvip"); }
                return _islockvip;
            }
        }

        /// <summary> 新手战斗地图  </summary>
        private bool isInit_newbeefightmakeid;
        private List<int> _newbeefightmakeid;
        public List<int> newbeefightmakeid
        {
            get
            {
                if (!isInit_newbeefightmakeid) { isInit_newbeefightmakeid = true; _newbeefightmakeid = GetIntList("newbeefightmakeid"); }
                return _newbeefightmakeid;
            }
        }

        /// <summary> 羁绊等阶触发数量  </summary>
        private bool isInit_bondlevel;
        private List<int> _bondlevel;
        public List<int> bondlevel
        {
            get
            {
                if (!isInit_bondlevel) { isInit_bondlevel = true; _bondlevel = GetIntList("bondlevel"); }
                return _bondlevel;
            }
        }

        /// <summary> 技能cd最低百分比  </summary>
        private bool isInit_minskillcdpersent;
        private float _minskillcdpersent;
        public float minskillcdpersent
        {
            get
            {
                if (!isInit_minskillcdpersent) { isInit_minskillcdpersent = true; _minskillcdpersent = GetFloat("minskillcdpersent"); }
                return _minskillcdpersent;
            }
        }

        /// <summary> 活动BOSS血条公式参数X  </summary>
        private bool isInit_bosscalcx;
        private int _bosscalcx;
        public int bosscalcx
        {
            get
            {
                if (!isInit_bosscalcx) { isInit_bosscalcx = true; _bosscalcx = GetInt("bosscalcx"); }
                return _bosscalcx;
            }
        }

        /// <summary> 活动BOSS血条公式参数N  </summary>
        private bool isInit_bosscalcn;
        private int _bosscalcn;
        public int bosscalcn
        {
            get
            {
                if (!isInit_bosscalcn) { isInit_bosscalcn = true; _bosscalcn = GetInt("bosscalcn"); }
                return _bosscalcn;
            }
        }

        /// <summary> 跑马灯最小持续时间  </summary>
        private bool isInit_broadcastmin;
        private int _broadcastmin;
        public int broadcastmin
        {
            get
            {
                if (!isInit_broadcastmin) { isInit_broadcastmin = true; _broadcastmin = GetInt("broadcastmin"); }
                return _broadcastmin;
            }
        }

        /// <summary> 跑马灯一个字持续时间  </summary>
        private bool isInit_broadcastduration;
        private float _broadcastduration;
        public float broadcastduration
        {
            get
            {
                if (!isInit_broadcastduration) { isInit_broadcastduration = true; _broadcastduration = GetFloat("broadcastduration"); }
                return _broadcastduration;
            }
        }

        /// <summary> 跑马灯最小持续时间  </summary>
        private bool isInit_broadcastmax;
        private int _broadcastmax;
        public int broadcastmax
        {
            get
            {
                if (!isInit_broadcastmax) { isInit_broadcastmax = true; _broadcastmax = GetInt("broadcastmax"); }
                return _broadcastmax;
            }
        }

        /// <summary>
        ///待机时受击CD
        ///（纯受击表现）
        /// </summary>
        private bool isInit_idlehitcd;
        private float _idlehitcd;
        public float idlehitcd
        {
            get
            {
                if (!isInit_idlehitcd) { isInit_idlehitcd = true; _idlehitcd = GetFloat("idlehitcd"); }
                return _idlehitcd;
            }
        }

        /// <summary> 战斗飘血每个队列间隔时间  </summary>
        private bool isInit_fighthudinterval;
        private List<float> _fighthudinterval;
        public List<float> fighthudinterval
        {
            get
            {
                if (!isInit_fighthudinterval) { isInit_fighthudinterval = true; _fighthudinterval = GetFloatList("fighthudinterval"); }
                return _fighthudinterval;
            }
        }

        /// <summary> 战斗飘血每个队列最大缓存数量  </summary>
        private bool isInit_fighthudmaxcache;
        private List<int> _fighthudmaxcache;
        public List<int> fighthudmaxcache
        {
            get
            {
                if (!isInit_fighthudmaxcache) { isInit_fighthudmaxcache = true; _fighthudmaxcache = GetIntList("fighthudmaxcache"); }
                return _fighthudmaxcache;
            }
        }

        /// <summary> 战斗飘字最大数量  </summary>
        private bool isInit_fighthudmaxnum;
        private int _fighthudmaxnum;
        public int fighthudmaxnum
        {
            get
            {
                if (!isInit_fighthudmaxnum) { isInit_fighthudmaxnum = true; _fighthudmaxnum = GetInt("fighthudmaxnum"); }
                return _fighthudmaxnum;
            }
        }

        /// <summary> boss比例  </summary>
        private bool isInit_bossscale;
        private float _bossscale;
        public float bossscale
        {
            get
            {
                if (!isInit_bossscale) { isInit_bossscale = true; _bossscale = GetFloat("bossscale"); }
                return _bossscale;
            }
        }

        /// <summary> 寻路时索敌间隔  </summary>
        private bool isInit_paththinkspan;
        private float _paththinkspan;
        public float paththinkspan
        {
            get
            {
                if (!isInit_paththinkspan) { isInit_paththinkspan = true; _paththinkspan = GetFloat("paththinkspan"); }
                return _paththinkspan;
            }
        }

        /// <summary> 重订契约消耗开始计算等级(>=)  </summary>
        private bool isInit_rebornpetlv;
        private int _rebornpetlv;
        public int rebornpetlv
        {
            get
            {
                if (!isInit_rebornpetlv) { isInit_rebornpetlv = true; _rebornpetlv = GetInt("rebornpetlv"); }
                return _rebornpetlv;
            }
        }

        /// <summary> 重订契约消耗  </summary>
        private bool isInit_rebornpet;
        private List<int> _rebornpet;
        public List<int> rebornpet
        {
            get
            {
                if (!isInit_rebornpet) { isInit_rebornpet = true; _rebornpet = GetIntList("rebornpet"); }
                return _rebornpet;
            }
        }

        /// <summary> UI缓存数量默认限制  </summary>
        private bool isInit_uiinstancecachelimitdefault;
        private int _uiinstancecachelimitdefault;
        public int uiinstancecachelimitdefault
        {
            get
            {
                if (!isInit_uiinstancecachelimitdefault) { isInit_uiinstancecachelimitdefault = true; _uiinstancecachelimitdefault = GetInt("uiinstancecachelimitdefault"); }
                return _uiinstancecachelimitdefault;
            }
        }

        /// <summary> UI缓存数量战斗限制限制  </summary>
        private bool isInit_uiinstancecachelimitfight;
        private int _uiinstancecachelimitfight;
        public int uiinstancecachelimitfight
        {
            get
            {
                if (!isInit_uiinstancecachelimitfight) { isInit_uiinstancecachelimitfight = true; _uiinstancecachelimitfight = GetInt("uiinstancecachelimitfight"); }
                return _uiinstancecachelimitfight;
            }
        }

        /// <summary> 累积充值达成条件(魔晶)  </summary>
        private bool isInit_cumupaymaxstep;
        private int _cumupaymaxstep;
        public int cumupaymaxstep
        {
            get
            {
                if (!isInit_cumupaymaxstep) { isInit_cumupaymaxstep = true; _cumupaymaxstep = GetInt("cumupaymaxstep"); }
                return _cumupaymaxstep;
            }
        }

        /// <summary> 符文经验兑换升级经验比例(1符文经验兑换多少经验)  </summary>
        private bool isInit_runeexpexchangerate;
        private List<List<int>> _runeexpexchangerate;
        public List<List<int>> runeexpexchangerate
        {
            get
            {
                if (!isInit_runeexpexchangerate) { isInit_runeexpexchangerate = true; _runeexpexchangerate = GetIntList2("runeexpexchangerate"); }
                return _runeexpexchangerate;
            }
        }

        /// <summary> 迷雾森林入场券购买价格(钻石)  </summary>
        private bool isInit_mistentryticketprice;
        private List<int> _mistentryticketprice;
        public List<int> mistentryticketprice
        {
            get
            {
                if (!isInit_mistentryticketprice) { isInit_mistentryticketprice = true; _mistentryticketprice = GetIntList("mistentryticketprice"); }
                return _mistentryticketprice;
            }
        }

        /// <summary> 高级功勋价格(魔晶)  </summary>
        private bool isInit_advancedfeatsprice;
        private List<int> _advancedfeatsprice;
        public List<int> advancedfeatsprice
        {
            get
            {
                if (!isInit_advancedfeatsprice) { isInit_advancedfeatsprice = true; _advancedfeatsprice = GetIntList("advancedfeatsprice"); }
                return _advancedfeatsprice;
            }
        }

        /// <summary> 高级功勋价格(品项Id)  </summary>
        private bool isInit_featspricerechargeproductid;
        private List<int> _featspricerechargeproductid;
        public List<int> featspricerechargeproductid
        {
            get
            {
                if (!isInit_featspricerechargeproductid) { isInit_featspricerechargeproductid = true; _featspricerechargeproductid = GetIntList("featspricerechargeproductid"); }
                return _featspricerechargeproductid;
            }
        }

        /// <summary> 勇气试炼复活价格(钻石)  </summary>
        private bool isInit_bravechallengerebornprice;
        private List<int> _bravechallengerebornprice;
        public List<int> bravechallengerebornprice
        {
            get
            {
                if (!isInit_bravechallengerebornprice) { isInit_bravechallengerebornprice = true; _bravechallengerebornprice = GetIntList("bravechallengerebornprice"); }
                return _bravechallengerebornprice;
            }
        }

        /// <summary> 高级许愿池价格(魔晶)  </summary>
        private bool isInit_advancedwishingwellprice;
        private List<int> _advancedwishingwellprice;
        public List<int> advancedwishingwellprice
        {
            get
            {
                if (!isInit_advancedwishingwellprice) { isInit_advancedwishingwellprice = true; _advancedwishingwellprice = GetIntList("advancedwishingwellprice"); }
                return _advancedwishingwellprice;
            }
        }

        /// <summary> 成长基金价格(魔晶)  </summary>
        private bool isInit_growthfundprice;
        private List<int> _growthfundprice;
        public List<int> growthfundprice
        {
            get
            {
                if (!isInit_growthfundprice) { isInit_growthfundprice = true; _growthfundprice = GetIntList("growthfundprice"); }
                return _growthfundprice;
            }
        }

        /// <summary> 点券兑换钻石,点券需求数量  </summary>
        private bool isInit_price_dianquan;
        private int _price_dianquan;
        public int price_dianquan
        {
            get
            {
                if (!isInit_price_dianquan) { isInit_price_dianquan = true; _price_dianquan = GetInt("price_dianquan"); }
                return _price_dianquan;
            }
        }

        /// <summary> 点券兑换钻石,钻石获得数量  </summary>
        private bool isInit_price_diamond;
        private int _price_diamond;
        public int price_diamond
        {
            get
            {
                if (!isInit_price_diamond) { isInit_price_diamond = true; _price_diamond = GetInt("price_diamond"); }
                return _price_diamond;
            }
        }

        /// <summary> 活动显示物品特效的最低品质  </summary>
        private bool isInit_activityshoweffectminquality;
        private int _activityshoweffectminquality;
        public int activityshoweffectminquality
        {
            get
            {
                if (!isInit_activityshoweffectminquality) { isInit_activityshoweffectminquality = true; _activityshoweffectminquality = GetInt("activityshoweffectminquality"); }
                return _activityshoweffectminquality;
            }
        }

        /// <summary> 竞技场跳过所需Vip等级  </summary>
        private bool isInit_arenaskipviplv;
        private int _arenaskipviplv;
        public int arenaskipviplv
        {
            get
            {
                if (!isInit_arenaskipviplv) { isInit_arenaskipviplv = true; _arenaskipviplv = GetInt("arenaskipviplv"); }
                return _arenaskipviplv;
            }
        }

        /// <summary> 竞技场跳过所需时间  </summary>
        private bool isInit_arenaskiptime;
        private int _arenaskiptime;
        public int arenaskiptime
        {
            get
            {
                if (!isInit_arenaskiptime) { isInit_arenaskiptime = true; _arenaskiptime = GetInt("arenaskiptime"); }
                return _arenaskiptime;
            }
        }

        /// <summary> 通关指定主线关卡后，弹出首充界面  </summary>
        private bool isInit_showfirstpaywhenmainlinestageclear;
        private int _showfirstpaywhenmainlinestageclear;
        public int showfirstpaywhenmainlinestageclear
        {
            get
            {
                if (!isInit_showfirstpaywhenmainlinestageclear) { isInit_showfirstpaywhenmainlinestageclear = true; _showfirstpaywhenmainlinestageclear = GetInt("showfirstpaywhenmainlinestageclear"); }
                return _showfirstpaywhenmainlinestageclear;
            }
        }

        /// <summary> 不能给Boss添加的buff  </summary>
        private bool isInit_bossfreebuff;
        private List<int> _bossfreebuff;
        public List<int> bossfreebuff
        {
            get
            {
                if (!isInit_bossfreebuff) { isInit_bossfreebuff = true; _bossfreebuff = GetIntList("bossfreebuff"); }
                return _bossfreebuff;
            }
        }

        /// <summary> 开启战斗倍速需要通关的主线关卡  </summary>
        private bool isInit_battlespeedupunlocknode;
        private int _battlespeedupunlocknode;
        public int battlespeedupunlocknode
        {
            get
            {
                if (!isInit_battlespeedupunlocknode) { isInit_battlespeedupunlocknode = true; _battlespeedupunlocknode = GetInt("battlespeedupunlocknode"); }
                return _battlespeedupunlocknode;
            }
        }

        /// <summary> 碎片一键合成的最大宠物数量  </summary>
        private bool isInit_maxonekeycomposepetcount;
        private int _maxonekeycomposepetcount;
        public int maxonekeycomposepetcount
        {
            get
            {
                if (!isInit_maxonekeycomposepetcount) { isInit_maxonekeycomposepetcount = true; _maxonekeycomposepetcount = GetInt("maxonekeycomposepetcount"); }
                return _maxonekeycomposepetcount;
            }
        }

        /// <summary> 战线离最前面一只怪的距离  </summary>
        private bool isInit_battlelinegap;
        private float _battlelinegap;
        public float battlelinegap
        {
            get
            {
                if (!isInit_battlelinegap) { isInit_battlelinegap = true; _battlelinegap = GetFloat("battlelinegap"); }
                return _battlelinegap;
            }
        }

        /// <summary> 主界面自动弹出界面功能等级限制  </summary>
        private bool isInit_loginpoplevellimit;
        private int _loginpoplevellimit;
        public int loginpoplevellimit
        {
            get
            {
                if (!isInit_loginpoplevellimit) { isInit_loginpoplevellimit = true; _loginpoplevellimit = GetInt("loginpoplevellimit"); }
                return _loginpoplevellimit;
            }
        }

        /// <summary> 一键升阶的最大品质  </summary>
        private bool isInit_onekeyadvancemaxrarity;
        private int _onekeyadvancemaxrarity;
        public int onekeyadvancemaxrarity
        {
            get
            {
                if (!isInit_onekeyadvancemaxrarity) { isInit_onekeyadvancemaxrarity = true; _onekeyadvancemaxrarity = GetInt("onekeyadvancemaxrarity"); }
                return _onekeyadvancemaxrarity;
            }
        }

        /// <summary> 动态品质时多少级前读宠物初始品质  </summary>
        private bool isInit_dynamicraritylvl;
        private int _dynamicraritylvl;
        public int dynamicraritylvl
        {
            get
            {
                if (!isInit_dynamicraritylvl) { isInit_dynamicraritylvl = true; _dynamicraritylvl = GetInt("dynamicraritylvl"); }
                return _dynamicraritylvl;
            }
        }

        /// <summary> 宝石解锁等级（宠物的等级）  </summary>
        private bool isInit_voidstoneunlocklvl;
        private int _voidstoneunlocklvl;
        public int voidstoneunlocklvl
        {
            get
            {
                if (!isInit_voidstoneunlocklvl) { isInit_voidstoneunlocklvl = true; _voidstoneunlocklvl = GetInt("voidstoneunlocklvl"); }
                return _voidstoneunlocklvl;
            }
        }

        /// <summary> 进阶品质范围  </summary>
        private bool isInit_petadvancerarity;
        private List<int> _petadvancerarity;
        public List<int> petadvancerarity
        {
            get
            {
                if (!isInit_petadvancerarity) { isInit_petadvancerarity = true; _petadvancerarity = GetIntList("petadvancerarity"); }
                return _petadvancerarity;
            }
        }

        /// <summary> 虚空秘境扫荡消耗  </summary>
        private bool isInit_patrolsweepconsume;
        private List<int> _patrolsweepconsume;
        public List<int> patrolsweepconsume
        {
            get
            {
                if (!isInit_patrolsweepconsume) { isInit_patrolsweepconsume = true; _patrolsweepconsume = GetIntList("patrolsweepconsume"); }
                return _patrolsweepconsume;
            }
        }

        /// <summary> 虚空秘境打卡宝箱需要的贪婪值  </summary>
        private bool isInit_treasuregreedconfig;
        private List<List<int>> _treasuregreedconfig;
        public List<List<int>> treasuregreedconfig
        {
            get
            {
                if (!isInit_treasuregreedconfig) { isInit_treasuregreedconfig = true; _treasuregreedconfig = GetIntList2("treasuregreedconfig"); }
                return _treasuregreedconfig;
            }
        }

        /// <summary> 虚空秘境打开宝箱需要的消耗  </summary>
        private bool isInit_resopeningtreasure;
        private List<int> _resopeningtreasure;
        public List<int> resopeningtreasure
        {
            get
            {
                if (!isInit_resopeningtreasure) { isInit_resopeningtreasure = true; _resopeningtreasure = GetIntList("resopeningtreasure"); }
                return _resopeningtreasure;
            }
        }

        /// <summary> PVP战斗等待超时时间(秒)  </summary>
        private bool isInit_fightwaittimeout;
        private int _fightwaittimeout;
        public int fightwaittimeout
        {
            get
            {
                if (!isInit_fightwaittimeout) { isInit_fightwaittimeout = true; _fightwaittimeout = GetInt("fightwaittimeout"); }
                return _fightwaittimeout;
            }
        }

        /// <summary> Vip经验购买获得的道具  </summary>
        private bool isInit_buyvipexpgetitem;
        private List<int> _buyvipexpgetitem;
        public List<int> buyvipexpgetitem
        {
            get
            {
                if (!isInit_buyvipexpgetitem) { isInit_buyvipexpgetitem = true; _buyvipexpgetitem = GetIntList("buyvipexpgetitem"); }
                return _buyvipexpgetitem;
            }
        }

        /// <summary> 购买Vip经验需要的消耗  </summary>
        private bool isInit_buyvipexpcost;
        private List<int> _buyvipexpcost;
        public List<int> buyvipexpcost
        {
            get
            {
                if (!isInit_buyvipexpcost) { isInit_buyvipexpcost = true; _buyvipexpcost = GetIntList("buyvipexpcost"); }
                return _buyvipexpcost;
            }
        }

        /// <summary> vip经验卡每天限购次数  </summary>
        private bool isInit_vipexpdailybuylimit;
        private int _vipexpdailybuylimit;
        public int vipexpdailybuylimit
        {
            get
            {
                if (!isInit_vipexpdailybuylimit) { isInit_vipexpdailybuylimit = true; _vipexpdailybuylimit = GetInt("vipexpdailybuylimit"); }
                return _vipexpdailybuylimit;
            }
        }

        /// <summary> 许愿池开放需要的玩家等级  </summary>
        private bool isInit_wishwellneedlv;
        private int _wishwellneedlv;
        public int wishwellneedlv
        {
            get
            {
                if (!isInit_wishwellneedlv) { isInit_wishwellneedlv = true; _wishwellneedlv = GetInt("wishwellneedlv"); }
                return _wishwellneedlv;
            }
        }

        /// <summary> 迷雾森林PVP解锁层数  </summary>
        private bool isInit_mistunlockpvplevel;
        private int _mistunlockpvplevel;
        public int mistunlockpvplevel
        {
            get
            {
                if (!isInit_mistunlockpvplevel) { isInit_mistunlockpvplevel = true; _mistunlockpvplevel = GetInt("mistunlockpvplevel"); }
                return _mistunlockpvplevel;
            }
        }

        /// <summary> 迷雾森林强制pvp每日时间段  </summary>
        private bool isInit_mistforcepvpstarttime;
        private List<List<int>> _mistforcepvpstarttime;
        public List<List<int>> mistforcepvpstarttime
        {
            get
            {
                if (!isInit_mistforcepvpstarttime) { isInit_mistforcepvpstarttime = true; _mistforcepvpstarttime = GetIntList2("mistforcepvpstarttime"); }
                return _mistforcepvpstarttime;
            }
        }

        /// <summary> 作为材料魔灵大于多少级，需要提示  </summary>
        private bool isInit_petasawakereslvlgettip;
        private int _petasawakereslvlgettip;
        public int petasawakereslvlgettip
        {
            get
            {
                if (!isInit_petasawakereslvlgettip) { isInit_petasawakereslvlgettip = true; _petasawakereslvlgettip = GetInt("petasawakereslvlgettip"); }
                return _petasawakereslvlgettip;
            }
        }

        /// <summary> 宠物突破资源id  </summary>
        private bool isInit_petbreakresid;
        private int _petbreakresid;
        public int petbreakresid
        {
            get
            {
                if (!isInit_petbreakresid) { isInit_petbreakresid = true; _petbreakresid = GetInt("petbreakresid"); }
                return _petbreakresid;
            }
        }

        /// <summary> 宠物简要属性展示  </summary>
        private bool isInit_showbriefpropertys;
        private List<int> _showbriefpropertys;
        public List<int> showbriefpropertys
        {
            get
            {
                if (!isInit_showbriefpropertys) { isInit_showbriefpropertys = true; _showbriefpropertys = GetIntList("showbriefpropertys"); }
                return _showbriefpropertys;
            }
        }

        /// <summary> 宠物属性展示  </summary>
        private bool isInit_showoderpropertys;
        private List<int> _showoderpropertys;
        public List<int> showoderpropertys
        {
            get
            {
                if (!isInit_showoderpropertys) { isInit_showoderpropertys = true; _showoderpropertys = GetIntList("showoderpropertys"); }
                return _showoderpropertys;
            }
        }

        /// <summary> 符文加的属性  </summary>
        private bool isInit_runeallproperies;
        private List<int> _runeallproperies;
        public List<int> runeallproperies
        {
            get
            {
                if (!isInit_runeallproperies) { isInit_runeallproperies = true; _runeallproperies = GetIntList("runeallproperies"); }
                return _runeallproperies;
            }
        }

        /// <summary> 宠物进阶加的属性  </summary>
        private bool isInit_petadvanceproperies;
        private List<int> _petadvanceproperies;
        public List<int> petadvanceproperies
        {
            get
            {
                if (!isInit_petadvanceproperies) { isInit_petadvanceproperies = true; _petadvanceproperies = GetIntList("petadvanceproperies"); }
                return _petadvanceproperies;
            }
        }

        /// <summary> 宠物突破加的属性  </summary>
        private bool isInit_petevolutionproperies;
        private List<int> _petevolutionproperies;
        public List<int> petevolutionproperies
        {
            get
            {
                if (!isInit_petevolutionproperies) { isInit_petevolutionproperies = true; _petevolutionproperies = GetIntList("petevolutionproperies"); }
                return _petevolutionproperies;
            }
        }

        /// <summary> 宠物宝石背包初始容量  </summary>
        private bool isInit_petgembaginit;
        private int _petgembaginit;
        public int petgembaginit
        {
            get
            {
                if (!isInit_petgembaginit) { isInit_petgembaginit = true; _petgembaginit = GetInt("petgembaginit"); }
                return _petgembaginit;
            }
        }

        /// <summary> 战斗拖放卡牌Y轴阈值  </summary>
        private bool isInit_fightdragthreshold;
        private float _fightdragthreshold;
        public float fightdragthreshold
        {
            get
            {
                if (!isInit_fightdragthreshold) { isInit_fightdragthreshold = true; _fightdragthreshold = GetFloat("fightdragthreshold"); }
                return _fightdragthreshold;
            }
        }

        /// <summary> 战斗拖放技能Y轴阈值  </summary>
        private bool isInit_fightskilldragthreshold;
        private float _fightskilldragthreshold;
        public float fightskilldragthreshold
        {
            get
            {
                if (!isInit_fightskilldragthreshold) { isInit_fightskilldragthreshold = true; _fightskilldragthreshold = GetFloat("fightskilldragthreshold"); }
                return _fightskilldragthreshold;
            }
        }

        /// <summary> 许愿池Banner界面弹出等级限制  </summary>
        private bool isInit_wishwellbannerpoplevel;
        private int _wishwellbannerpoplevel;
        public int wishwellbannerpoplevel
        {
            get
            {
                if (!isInit_wishwellbannerpoplevel) { isInit_wishwellbannerpoplevel = true; _wishwellbannerpoplevel = GetInt("wishwellbannerpoplevel"); }
                return _wishwellbannerpoplevel;
            }
        }

        /// <summary> 恐惧乱跑半径  </summary>
        private bool isInit_fearrunradius;
        private Fix64 _fearrunradius;
        public Fix64 fearrunradius
        {
            get
            {
                if (!isInit_fearrunradius) { isInit_fearrunradius = true; _fearrunradius = GetFix64("fearrunradius"); }
                return _fearrunradius;
            }
        }

        /// <summary> 恐惧增加速度  </summary>
        private bool isInit_fearaddspeed;
        private Fix64 _fearaddspeed;
        public Fix64 fearaddspeed
        {
            get
            {
                if (!isInit_fearaddspeed) { isInit_fearaddspeed = true; _fearaddspeed = GetFix64("fearaddspeed"); }
                return _fearaddspeed;
            }
        }

        /// <summary> 迷雾森林pk模式切换间隔（秒）  </summary>
        private bool isInit_mistpkchangeinterval;
        private int _mistpkchangeinterval;
        public int mistpkchangeinterval
        {
            get
            {
                if (!isInit_mistpkchangeinterval) { isInit_mistpkchangeinterval = true; _mistpkchangeinterval = GetInt("mistpkchangeinterval"); }
                return _mistpkchangeinterval;
            }
        }

        /// <summary> 迷雾森林排行榜名字  </summary>
        private bool isInit_mistrankingname;
        private List<int> _mistrankingname;
        public List<int> mistrankingname
        {
            get
            {
                if (!isInit_mistrankingname) { isInit_mistrankingname = true; _mistrankingname = GetIntList("mistrankingname"); }
                return _mistrankingname;
            }
        }

        /// <summary>
        ///第一场战斗宠物消失特效
        ///FightEffect
        /// </summary>
        private bool isInit_petdisappeareffect;
        private int _petdisappeareffect;
        public int petdisappeareffect
        {
            get
            {
                if (!isInit_petdisappeareffect) { isInit_petdisappeareffect = true; _petdisappeareffect = GetInt("petdisappeareffect"); }
                return _petdisappeareffect;
            }
        }

        /// <summary>
        ///战斗驱动最大帧数
        ///（避免报错while死循环）
        /// </summary>
        private bool isInit_maxbattledriverframe;
        private int _maxbattledriverframe;
        public int maxbattledriverframe
        {
            get
            {
                if (!isInit_maxbattledriverframe) { isInit_maxbattledriverframe = true; _maxbattledriverframe = GetInt("maxbattledriverframe"); }
                return _maxbattledriverframe;
            }
        }

        /// <summary>
        ///取消战斗时停的帧数
        ///（10帧1秒）
        /// </summary>
        private bool isInit_cancelskillfreezeframe;
        private int _cancelskillfreezeframe;
        public int cancelskillfreezeframe
        {
            get
            {
                if (!isInit_cancelskillfreezeframe) { isInit_cancelskillfreezeframe = true; _cancelskillfreezeframe = GetInt("cancelskillfreezeframe"); }
                return _cancelskillfreezeframe;
            }
        }

        /// <summary> 两场战斗之间的最小CD (秒)  </summary>
        private bool isInit_battlecooldown;
        private int _battlecooldown;
        public int battlecooldown
        {
            get
            {
                if (!isInit_battlecooldown) { isInit_battlecooldown = true; _battlecooldown = GetInt("battlecooldown"); }
                return _battlecooldown;
            }
        }

        /// <summary> 屏蔽语言切换  </summary>
        private bool isInit_lockmultilingual;
        private bool _lockmultilingual;
        public bool lockmultilingual
        {
            get
            {
                if (!isInit_lockmultilingual) { isInit_lockmultilingual = true; _lockmultilingual = GetBool("lockmultilingual"); }
                return _lockmultilingual;
            }
        }

        /// <summary> 需要能升多少级，出现宠物一键升级  </summary>
        private bool isInit_petminlvlshowonekeylvlup;
        private int _petminlvlshowonekeylvlup;
        public int petminlvlshowonekeylvlup
        {
            get
            {
                if (!isInit_petminlvlshowonekeylvlup) { isInit_petminlvlshowonekeylvlup = true; _petminlvlshowonekeylvlup = GetInt("petminlvlshowonekeylvlup"); }
                return _petminlvlshowonekeylvlup;
            }
        }

        /// <summary> 宝石一键进阶最大数量  </summary>
        private bool isInit_petgemonekeymaxnum;
        private int _petgemonekeymaxnum;
        public int petgemonekeymaxnum
        {
            get
            {
                if (!isInit_petgemonekeymaxnum) { isInit_petgemonekeymaxnum = true; _petgemonekeymaxnum = GetInt("petgemonekeymaxnum"); }
                return _petgemonekeymaxnum;
            }
        }

        /// <summary> 虚拟战斗新手引导Id  </summary>
        private bool isInit_virtualfightnewbeeid;
        private int _virtualfightnewbeeid;
        public int virtualfightnewbeeid
        {
            get
            {
                if (!isInit_virtualfightnewbeeid) { isInit_virtualfightnewbeeid = true; _virtualfightnewbeeid = GetInt("virtualfightnewbeeid"); }
                return _virtualfightnewbeeid;
            }
        }

        /// <summary> 战斗加速倍率  </summary>
        private bool isInit_fightspeeduprate;
        private float _fightspeeduprate;
        public float fightspeeduprate
        {
            get
            {
                if (!isInit_fightspeeduprate) { isInit_fightspeeduprate = true; _fightspeeduprate = GetFloat("fightspeeduprate"); }
                return _fightspeeduprate;
            }
        }

        /// <summary>
        ///战斗基础速度
        ///（修改此字段，请通知服务端同步修改pvp帧率）
        /// </summary>
        private bool isInit_fightbasespeed;
        private float _fightbasespeed;
        public float fightbasespeed
        {
            get
            {
                if (!isInit_fightbasespeed) { isInit_fightbasespeed = true; _fightbasespeed = GetFloat("fightbasespeed"); }
                return _fightbasespeed;
            }
        }

        /// <summary> 远古祭坛保底  </summary>
        private bool isInit_ancientguaranteed;
        private bool _ancientguaranteed;
        public bool ancientguaranteed
        {
            get
            {
                if (!isInit_ancientguaranteed) { isInit_ancientguaranteed = true; _ancientguaranteed = GetBool("ancientguaranteed"); }
                return _ancientguaranteed;
            }
        }

        /// <summary> 抽卡保底  </summary>
        private bool isInit_drawcardguaranteed;
        private bool _drawcardguaranteed;
        public bool drawcardguaranteed
        {
            get
            {
                if (!isInit_drawcardguaranteed) { isInit_drawcardguaranteed = true; _drawcardguaranteed = GetBool("drawcardguaranteed"); }
                return _drawcardguaranteed;
            }
        }

        /// <summary> 盲盒1,2,3品质的中奖权重  </summary>
        private bool isInit_blindboxreardweight;
        private List<int> _blindboxreardweight;
        public List<int> blindboxreardweight
        {
            get
            {
                if (!isInit_blindboxreardweight) { isInit_blindboxreardweight = true; _blindboxreardweight = GetIntList("blindboxreardweight"); }
                return _blindboxreardweight;
            }
        }

        /// <summary> 大富翁随机骰子消耗  </summary>
        private bool isInit_richmanrandomdicecost;
        private List<int> _richmanrandomdicecost;
        public List<int> richmanrandomdicecost
        {
            get
            {
                if (!isInit_richmanrandomdicecost) { isInit_richmanrandomdicecost = true; _richmanrandomdicecost = GetIntList("richmanrandomdicecost"); }
                return _richmanrandomdicecost;
            }
        }

        /// <summary> 大富翁自选骰子消耗  </summary>
        private bool isInit_richmanoptionaldicecost;
        private List<int> _richmanoptionaldicecost;
        public List<int> richmanoptionaldicecost
        {
            get
            {
                if (!isInit_richmanoptionaldicecost) { isInit_richmanoptionaldicecost = true; _richmanoptionaldicecost = GetIntList("richmanoptionaldicecost"); }
                return _richmanoptionaldicecost;
            }
        }

        /// <summary> 战斗回放版本号  </summary>
        private bool isInit_fightplaybackversion;
        private string _fightplaybackversion;
        public string fightplaybackversion
        {
            get
            {
                if (!isInit_fightplaybackversion) { isInit_fightplaybackversion = true; _fightplaybackversion = GetString("fightplaybackversion"); }
                return _fightplaybackversion;
            }
        }

        /// <summary> 虚空秘境失败资源获得量（千分比）  </summary>
        private bool isInit_patrolfailrewardrate;
        private int _patrolfailrewardrate;
        public int patrolfailrewardrate
        {
            get
            {
                if (!isInit_patrolfailrewardrate) { isInit_patrolfailrewardrate = true; _patrolfailrewardrate = GetInt("patrolfailrewardrate"); }
                return _patrolfailrewardrate;
            }
        }

        /// <summary> 迷宫赛季任务列表  </summary>
        private bool isInit_mistmazeseasonmission;
        private List<int> _mistmazeseasonmission;
        public List<int> mistmazeseasonmission
        {
            get
            {
                if (!isInit_mistmazeseasonmission) { isInit_mistmazeseasonmission = true; _mistmazeseasonmission = GetIntList("mistmazeseasonmission"); }
                return _mistmazeseasonmission;
            }
        }

        /// <summary> 宝石铭文孔开放等级  </summary>
        private bool isInit_inscriptionopenlv;
        private List<int> _inscriptionopenlv;
        public List<int> inscriptionopenlv
        {
            get
            {
                if (!isInit_inscriptionopenlv) { isInit_inscriptionopenlv = true; _inscriptionopenlv = GetIntList("inscriptionopenlv"); }
                return _inscriptionopenlv;
            }
        }

        /// <summary> 宠物进化需要品质  </summary>
        private bool isInit_evolveneedrarity;
        private List<int> _evolveneedrarity;
        public List<int> evolveneedrarity
        {
            get
            {
                if (!isInit_evolveneedrarity) { isInit_evolveneedrarity = true; _evolveneedrarity = GetIntList("evolveneedrarity"); }
                return _evolveneedrarity;
            }
        }

        /// <summary> 迷雾森林宝珠Id  </summary>
        private bool isInit_mistorb;
        private List<int> _mistorb;
        public List<int> mistorb
        {
            get
            {
                if (!isInit_mistorb) { isInit_mistorb = true; _mistorb = GetIntList("mistorb"); }
                return _mistorb;
            }
        }

        /// <summary> 购买迷雾森林体力的消耗  </summary>
        private bool isInit_buymiststaminaconsume;
        private List<int> _buymiststaminaconsume;
        public List<int> buymiststaminaconsume
        {
            get
            {
                if (!isInit_buymiststaminaconsume) { isInit_buymiststaminaconsume = true; _buymiststaminaconsume = GetIntList("buymiststaminaconsume"); }
                return _buymiststaminaconsume;
            }
        }

        /// <summary> 购买迷雾森林体力的数量  </summary>
        private bool isInit_buymiststaminanum;
        private int _buymiststaminanum;
        public int buymiststaminanum
        {
            get
            {
                if (!isInit_buymiststaminanum) { isInit_buymiststaminanum = true; _buymiststaminanum = GetInt("buymiststaminanum"); }
                return _buymiststaminanum;
            }
        }

        /// <summary> 每日购买迷雾森林体力的最大次数  </summary>
        private bool isInit_buymiststaminamaxtimes;
        private int _buymiststaminamaxtimes;
        public int buymiststaminamaxtimes
        {
            get
            {
                if (!isInit_buymiststaminamaxtimes) { isInit_buymiststaminamaxtimes = true; _buymiststaminamaxtimes = GetInt("buymiststaminamaxtimes"); }
                return _buymiststaminamaxtimes;
            }
        }

        /// <summary> 迷雾森林体力的最大值  </summary>
        private bool isInit_miststaminamaxnum;
        private int _miststaminamaxnum;
        public int miststaminamaxnum
        {
            get
            {
                if (!isInit_miststaminamaxnum) { isInit_miststaminamaxnum = true; _miststaminamaxnum = GetInt("miststaminamaxnum"); }
                return _miststaminamaxnum;
            }
        }

        /// <summary> 迷雾森林体力回复值  </summary>
        private bool isInit_mistrecoverstamina;
        private int _mistrecoverstamina;
        public int mistrecoverstamina
        {
            get
            {
                if (!isInit_mistrecoverstamina) { isInit_mistrecoverstamina = true; _mistrecoverstamina = GetInt("mistrecoverstamina"); }
                return _mistrecoverstamina;
            }
        }

        /// <summary> 迷雾森林召唤隐藏boss消耗  </summary>
        private bool isInit_mistsummonnum;
        private int _mistsummonnum;
        public int mistsummonnum
        {
            get
            {
                if (!isInit_mistsummonnum) { isInit_mistsummonnum = true; _mistsummonnum = GetInt("mistsummonnum"); }
                return _mistsummonnum;
            }
        }

        /// <summary> 迷雾森林体力回复时间间隔(分钟数)  </summary>
        private bool isInit_mistrecoverstaminainterval;
        private int _mistrecoverstaminainterval;
        public int mistrecoverstaminainterval
        {
            get
            {
                if (!isInit_mistrecoverstaminainterval) { isInit_mistrecoverstaminainterval = true; _mistrecoverstaminainterval = GetInt("mistrecoverstaminainterval"); }
                return _mistrecoverstaminainterval;
            }
        }

        /// <summary> 魔晶编队限制宠物等级差的起始等级  </summary>
        private bool isInit_coupteamminlv;
        private int _coupteamminlv;
        public int coupteamminlv
        {
            get
            {
                if (!isInit_coupteamminlv) { isInit_coupteamminlv = true; _coupteamminlv = GetInt("coupteamminlv"); }
                return _coupteamminlv;
            }
        }

        /// <summary> 魔晶编队中宠物最大等级差  </summary>
        private bool isInit_coupteampetlvdif;
        private int _coupteampetlvdif;
        public int coupteampetlvdif
        {
            get
            {
                if (!isInit_coupteampetlvdif) { isInit_coupteampetlvdif = true; _coupteampetlvdif = GetInt("coupteampetlvdif"); }
                return _coupteampetlvdif;
            }
        }

        /// <summary> 最优核心魔灵  </summary>
        private bool isInit_bestpetcoretype;
        private int _bestpetcoretype;
        public int bestpetcoretype
        {
            get
            {
                if (!isInit_bestpetcoretype) { isInit_bestpetcoretype = true; _bestpetcoretype = GetInt("bestpetcoretype"); }
                return _bestpetcoretype;
            }
        }

        /// <summary> 训练营刷新消耗  </summary>
        private bool isInit_trainfresh;
        private List<int> _trainfresh;
        public List<int> trainfresh
        {
            get
            {
                if (!isInit_trainfresh) { isInit_trainfresh = true; _trainfresh = GetIntList("trainfresh"); }
                return _trainfresh;
            }
        }

        /// <summary> 击杀减少大招冷却  </summary>
        private bool isInit_killreduceskillcd;
        private Fix64 _killreduceskillcd;
        public Fix64 killreduceskillcd
        {
            get
            {
                if (!isInit_killreduceskillcd) { isInit_killreduceskillcd = true; _killreduceskillcd = GetFix64("killreduceskillcd"); }
                return _killreduceskillcd;
            }
        }

        /// <summary> 训练营刷新消耗  </summary>
        private bool isInit_trainconsume;
        private List<int> _trainconsume;
        public List<int> trainconsume
        {
            get
            {
                if (!isInit_trainconsume) { isInit_trainconsume = true; _trainconsume = GetIntList("trainconsume"); }
                return _trainconsume;
            }
        }

        /// <summary> 训练营刷新消耗基数  </summary>
        private bool isInit_trainconsumebase;
        private int _trainconsumebase;
        public int trainconsumebase
        {
            get
            {
                if (!isInit_trainconsumebase) { isInit_trainconsumebase = true; _trainconsumebase = GetInt("trainconsumebase"); }
                return _trainconsumebase;
            }
        }

        /// <summary> 训练营刷新免费次数  </summary>
        private bool isInit_trainfree;
        private int _trainfree;
        public int trainfree
        {
            get
            {
                if (!isInit_trainfree) { isInit_trainfree = true; _trainfree = GetInt("trainfree"); }
                return _trainfree;
            }
        }

        /// <summary> 训练营助阵魔灵次数  </summary>
        private bool isInit_trainhelpcount;
        private int _trainhelpcount;
        public int trainhelpcount
        {
            get
            {
                if (!isInit_trainhelpcount) { isInit_trainhelpcount = true; _trainhelpcount = GetInt("trainhelpcount"); }
                return _trainhelpcount;
            }
        }

        /// <summary> 战斗弹幕  </summary>
        private bool isInit_fightbarrage;
        private List<int> _fightbarrage;
        public List<int> fightbarrage
        {
            get
            {
                if (!isInit_fightbarrage) { isInit_fightbarrage = true; _fightbarrage = GetIntList("fightbarrage"); }
                return _fightbarrage;
            }
        }

        /// <summary> 训练营同一buff叠加上限  </summary>
        private bool isInit_trainbufflimit;
        private int _trainbufflimit;
        public int trainbufflimit
        {
            get
            {
                if (!isInit_trainbufflimit) { isInit_trainbufflimit = true; _trainbufflimit = GetInt("trainbufflimit"); }
                return _trainbufflimit;
            }
        }

        /// <summary> pvp技能时停开关  </summary>
        private bool isInit_pvpskillfrozentimeswitch;
        private bool _pvpskillfrozentimeswitch;
        public bool pvpskillfrozentimeswitch
        {
            get
            {
                if (!isInit_pvpskillfrozentimeswitch) { isInit_pvpskillfrozentimeswitch = true; _pvpskillfrozentimeswitch = GetBool("pvpskillfrozentimeswitch"); }
                return _pvpskillfrozentimeswitch;
            }
        }

        /// <summary> 魔法王座每日挑战位次数  </summary>
        private bool isInit_magictime;
        private int _magictime;
        public int magictime
        {
            get
            {
                if (!isInit_magictime) { isInit_magictime = true; _magictime = GetInt("magictime"); }
                return _magictime;
            }
        }

        /// <summary> 魔法王座每日BOSS次数  </summary>
        private bool isInit_magicbosstime;
        private int _magicbosstime;
        public int magicbosstime
        {
            get
            {
                if (!isInit_magicbosstime) { isInit_magicbosstime = true; _magicbosstime = GetInt("magicbosstime"); }
                return _magicbosstime;
            }
        }

        /// <summary> 魔法王座种族BUFF集合  </summary>
        private bool isInit_magicbuff;
        private List<int> _magicbuff;
        public List<int> magicbuff
        {
            get
            {
                if (!isInit_magicbuff) { isInit_magicbuff = true; _magicbuff = GetIntList("magicbuff"); }
                return _magicbuff;
            }
        }

        /// <summary> 悬赏任务每页推送数据量  </summary>
        private bool isInit_offerreward_eachpage;
        private int _offerreward_eachpage;
        public int offerreward_eachpage
        {
            get
            {
                if (!isInit_offerreward_eachpage) { isInit_offerreward_eachpage = true; _offerreward_eachpage = GetInt("offerreward_eachpage"); }
                return _offerreward_eachpage;
            }
        }

        /// <summary> 契约者试炼重置道具  </summary>
        private bool isInit_bravechallengereset;
        private List<int> _bravechallengereset;
        public List<int> bravechallengereset
        {
            get
            {
                if (!isInit_bravechallengereset) { isInit_bravechallengereset = true; _bravechallengereset = GetIntList("bravechallengereset"); }
                return _bravechallengereset;
            }
        }

        /// <summary> 功勋道具ID用  </summary>
        private bool isInit_featidlist;
        private List<int> _featidlist;
        public List<int> featidlist
        {
            get
            {
                if (!isInit_featidlist) { isInit_featidlist = true; _featidlist = GetIntList("featidlist"); }
                return _featidlist;
            }
        }

        /// <summary> 虚空幻境参与功勋  </summary>
        private bool isInit_patrol_join;
        private int _patrol_join;
        public int patrol_join
        {
            get
            {
                if (!isInit_patrol_join) { isInit_patrol_join = true; _patrol_join = GetInt("patrol_join"); }
                return _patrol_join;
            }
        }

        /// <summary> 虚空幻境扫荡功勋  </summary>
        private bool isInit_patrol_sweep;
        private int _patrol_sweep;
        public int patrol_sweep
        {
            get
            {
                if (!isInit_patrol_sweep) { isInit_patrol_sweep = true; _patrol_sweep = GetInt("patrol_sweep"); }
                return _patrol_sweep;
            }
        }

        /// <summary> 魔灵受击后的怒气回复上限时间段  </summary>
        private bool isInit_reduceskillcdperhitedduration;
        private Fix64 _reduceskillcdperhitedduration;
        public Fix64 reduceskillcdperhitedduration
        {
            get
            {
                if (!isInit_reduceskillcdperhitedduration) { isInit_reduceskillcdperhitedduration = true; _reduceskillcdperhitedduration = GetFix64("reduceskillcdperhitedduration"); }
                return _reduceskillcdperhitedduration;
            }
        }

        /// <summary>
        ///迷雾森林封闭区域传送道具Id
        ///MistLootPackCarryConfig配置Id
        /// </summary>
        private bool isInit_mistclosedareacarryid;
        private int _mistclosedareacarryid;
        public int mistclosedareacarryid
        {
            get
            {
                if (!isInit_mistclosedareacarryid) { isInit_mistclosedareacarryid = true; _mistclosedareacarryid = GetInt("mistclosedareacarryid"); }
                return _mistclosedareacarryid;
            }
        }

        /// <summary> 风暴之塔VIP购买消耗  </summary>
        private bool isInit_bosstower_buy;
        private List<int> _bosstower_buy;
        public List<int> bosstower_buy
        {
            get
            {
                if (!isInit_bosstower_buy) { isInit_bosstower_buy = true; _bosstower_buy = GetIntList("bosstower_buy"); }
                return _bosstower_buy;
            }
        }

        /// <summary> 悬赏每日挑战次数上限  </summary>
        private bool isInit_offerreward_daylimit;
        private int _offerreward_daylimit;
        public int offerreward_daylimit
        {
            get
            {
                if (!isInit_offerreward_daylimit) { isInit_offerreward_daylimit = true; _offerreward_daylimit = GetInt("offerreward_daylimit"); }
                return _offerreward_daylimit;
            }
        }

        /// <summary> 矿区不同等级名字前缀  </summary>
        private bool isInit_stone_levelname;
        private List<int> _stone_levelname;
        public List<int> stone_levelname
        {
            get
            {
                if (!isInit_stone_levelname) { isInit_stone_levelname = true; _stone_levelname = GetIntList("stone_levelname"); }
                return _stone_levelname;
            }
        }

        /// <summary> 潘神迷宫开门道具  </summary>
        private bool isInit_mistmazeitems;
        private List<int> _mistmazeitems;
        public List<int> mistmazeitems
        {
            get
            {
                if (!isInit_mistmazeitems) { isInit_mistmazeitems = true; _mistmazeitems = GetIntList("mistmazeitems"); }
                return _mistmazeitems;
            }
        }

        /// <summary> 迷雾森林鬼图标  </summary>
        private bool isInit_mistghosticon;
        private List<string> _mistghosticon;
        public List<string> mistghosticon
        {
            get
            {
                if (!isInit_mistghosticon) { isInit_mistghosticon = true; _mistghosticon = GetStringList("mistghosticon"); }
                return _mistghosticon;
            }
        }

        /// <summary> 战线是否常态显示  </summary>
        private bool isInit_isalwaysshowbattleline;
        private bool _isalwaysshowbattleline;
        public bool isalwaysshowbattleline
        {
            get
            {
                if (!isInit_isalwaysshowbattleline) { isInit_isalwaysshowbattleline = true; _isalwaysshowbattleline = GetBool("isalwaysshowbattleline"); }
                return _isalwaysshowbattleline;
            }
        }

        /// <summary> 显示资源不足的等级限制  </summary>
        private bool isInit_showinsufficientplayerlvl;
        private int _showinsufficientplayerlvl;
        public int showinsufficientplayerlvl
        {
            get
            {
                if (!isInit_showinsufficientplayerlvl) { isInit_showinsufficientplayerlvl = true; _showinsufficientplayerlvl = GetInt("showinsufficientplayerlvl"); }
                return _showinsufficientplayerlvl;
            }
        }

        /// <summary> 魔法王座排名奖励分区  </summary>
        private bool isInit_magicrankawardzone;
        private List<int> _magicrankawardzone;
        public List<int> magicrankawardzone
        {
            get
            {
                if (!isInit_magicrankawardzone) { isInit_magicrankawardzone = true; _magicrankawardzone = GetIntList("magicrankawardzone"); }
                return _magicrankawardzone;
            }
        }

        /// <summary> 一键进阶最大数量  </summary>
        private bool isInit_maxpetadvancenum;
        private int _maxpetadvancenum;
        public int maxpetadvancenum
        {
            get
            {
                if (!isInit_maxpetadvancenum) { isInit_maxpetadvancenum = true; _maxpetadvancenum = GetInt("maxpetadvancenum"); }
                return _maxpetadvancenum;
            }
        }

        /// <summary> 擂台十连胜和奇遇展示奖励  </summary>
        private bool isInit_contestarenaeventshowreward;
        private List<int> _contestarenaeventshowreward;
        public List<int> contestarenaeventshowreward
        {
            get
            {
                if (!isInit_contestarenaeventshowreward) { isInit_contestarenaeventshowreward = true; _contestarenaeventshowreward = GetIntList("contestarenaeventshowreward"); }
                return _contestarenaeventshowreward;
            }
        }

        /// <summary> 战斗全局buff  </summary>
        private bool isInit_battlegloblebuff;
        private List<List<int>> _battlegloblebuff;
        public List<List<int>> battlegloblebuff
        {
            get
            {
                if (!isInit_battlegloblebuff) { isInit_battlegloblebuff = true; _battlegloblebuff = GetIntList2("battlegloblebuff"); }
                return _battlegloblebuff;
            }
        }

        /// <summary> 品质重订最低宠物品质  </summary>
        private bool isInit_rarityresetminrarity;
        private int _rarityresetminrarity;
        public int rarityresetminrarity
        {
            get
            {
                if (!isInit_rarityresetminrarity) { isInit_rarityresetminrarity = true; _rarityresetminrarity = GetInt("rarityresetminrarity"); }
                return _rarityresetminrarity;
            }
        }

        /// <summary> 品质重订后宠物品质  </summary>
        private bool isInit_afterrarityresetrarity;
        private int _afterrarityresetrarity;
        public int afterrarityresetrarity
        {
            get
            {
                if (!isInit_afterrarityresetrarity) { isInit_afterrarityresetrarity = true; _afterrarityresetrarity = GetInt("afterrarityresetrarity"); }
                return _afterrarityresetrarity;
            }
        }

        /// <summary> 训练营道具最大使用数量  </summary>
        private bool isInit_maxtrainuseitemnum;
        private int _maxtrainuseitemnum;
        public int maxtrainuseitemnum
        {
            get
            {
                if (!isInit_maxtrainuseitemnum) { isInit_maxtrainuseitemnum = true; _maxtrainuseitemnum = GetInt("maxtrainuseitemnum"); }
                return _maxtrainuseitemnum;
            }
        }

        /// <summary> 许愿池banner奖励展示索引配置(目前只有两个展示)  </summary>
        private bool isInit_wishbannerin;
        private List<int> _wishbannerin;
        public List<int> wishbannerin
        {
            get
            {
                if (!isInit_wishbannerin) { isInit_wishbannerin = true; _wishbannerin = GetIntList("wishbannerin"); }
                return _wishbannerin;
            }
        }

        /// <summary> 需要上报的主线剧情埋点（Plot Id)  </summary>
        private bool isInit_reportmainlinedialogue;
        private List<int> _reportmainlinedialogue;
        public List<int> reportmainlinedialogue
        {
            get
            {
                if (!isInit_reportmainlinedialogue) { isInit_reportmainlinedialogue = true; _reportmainlinedialogue = GetIntList("reportmainlinedialogue"); }
                return _reportmainlinedialogue;
            }
        }

        /// <summary> 需要上报的新手引导剧情埋点（StringRes Id)  </summary>
        private bool isInit_reportnewbeadialogue;
        private List<int> _reportnewbeadialogue;
        public List<int> reportnewbeadialogue
        {
            get
            {
                if (!isInit_reportnewbeadialogue) { isInit_reportnewbeadialogue = true; _reportnewbeadialogue = GetIntList("reportnewbeadialogue"); }
                return _reportnewbeadialogue;
            }
        }

        /// <summary> 迷雾森林已配置好的最大层数  </summary>
        private bool isInit_maxavaiablemistmapid;
        private int _maxavaiablemistmapid;
        public int maxavaiablemistmapid
        {
            get
            {
                if (!isInit_maxavaiablemistmapid) { isInit_maxavaiablemistmapid = true; _maxavaiablemistmapid = GetInt("maxavaiablemistmapid"); }
                return _maxavaiablemistmapid;
            }
        }

        /// <summary> 最大一键打造符文数量  </summary>
        private bool isInit_maxmakerunenumber;
        private int _maxmakerunenumber;
        public int maxmakerunenumber
        {
            get
            {
                if (!isInit_maxmakerunenumber) { isInit_maxmakerunenumber = true; _maxmakerunenumber = GetInt("maxmakerunenumber"); }
                return _maxmakerunenumber;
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
