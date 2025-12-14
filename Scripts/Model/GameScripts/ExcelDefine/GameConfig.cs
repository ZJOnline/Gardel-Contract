using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GameConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary>
        ///通关主线关
        ///卡开启下一关
        /// </summary>
        public int openmainlinenextbattle;
        /// <summary> 邮件最大容量  </summary>
        public int maxmailboxcapacity;
        /// <summary> 邮件数量达到多少时示  </summary>
        public int mailtipnum;
        /// <summary> 默认玩家技能ID(组队技能)  </summary>
        public int defaultskillcfgid;
        /// <summary> 登录后是否播放cg  </summary>
        public bool loginautoplayercg;
        /// <summary> 是否使用聊天SDK  </summary>
        public bool usechatsdk;
        /// <summary> 购买的小队消耗  </summary>
        public List<int> buyteamcost;
        /// <summary> 个人信息展示宠物限制  </summary>
        public int displayerpetlimit;
        /// <summary> 初始等级  </summary>
        public int defaultlv;
        /// <summary> 默认头像ID  </summary>
        public int defaultavatarid;
        /// <summary> 改名花费  </summary>
        public int renameexpend;
        /// <summary> 改名限制时间  </summary>
        public int renamelimittime;
        /// <summary> 迷雾森林迷雾范围  </summary>
        public float mistlightrange;
        /// <summary> 宠物委托刷新  </summary>
        public int petmissionrefreshconsume;
        /// <summary> 宠物委托快速完成  </summary>
        public int petmissionfinishconsume;
        /// <summary> 宠物委托最大数量  </summary>
        public int petmissionmaxnumber;
        /// <summary> 宠物委托新增任务消耗  </summary>
        public List<int> petmissionaddconsume;
        /// <summary> 宠物委托货币条展示  </summary>
        public List<List<int>> petmissionshowcurrecybar;
        /// <summary> 迷雾森林每一个队友提供属性加成千分比  </summary>
        public int mistattincrease;
        /// <summary> 统一重置时间(0时区）  </summary>
        public int resettime;
        /// <summary> Pvp基地血量  </summary>
        public int pvpbasementhp;
        /// <summary> 不同品质宠物对基地伤害  </summary>
        public List<int> dmgtobasement;
        /// <summary> 主线闯关挂机收益刷新时间  </summary>
        public int mainlineonhookrefreash;
        /// <summary> 主线闯关最长挂机时间  </summary>
        public int mainlinemaxonhooktime;
        /// <summary> 主界面显示挂机奖励提示的时间  </summary>
        public int mainshowhooktime;
        /// <summary> 主线显示挂机奖励不同特效时间  </summary>
        public List<int> mainlineshowhooktime;
        /// <summary> 主线显示挂机奖励不同特效名称  </summary>
        public List<string> mainlineshoweffects;
        /// <summary> 符文最大等级  </summary>
        public int petrunemaxlvl;
        /// <summary> 符文强化阶段的最大等级  </summary>
        public int petiintensifyrunemaxllvl;
        /// <summary> 吃符文时，符文的累积经验增加比例（千分比）  </summary>
        public int runeexpaddproportion;
        /// <summary> 自动战斗召唤时间间隔  </summary>
        public Fix64 autofighttimeinterval;
        /// <summary> 自动战斗召唤空白宽度  </summary>
        public Fix64 autofightspacewidth;
        /// <summary> 自动战斗召唤近战区宽度  </summary>
        public Fix64 autofightshortrangewidth;
        /// <summary> 战斗准备时间  </summary>
        public Fix64 battlereadytime;
        /// <summary> 拖拽宠物卡牌CD  </summary>
        public Fix64 dragpetcd;
        /// <summary> 符文背包初始数量  </summary>
        public int petrunebaginit;
        /// <summary> 矿区每日刷新开采劵  </summary>
        public int mineexploitscroll;
        /// <summary>
        ///宠物转化允许的
        ///品质及消耗
        /// </summary>
        public List<List<int>> pettransferconsume;
        /// <summary> 矿区选择奖励时间(秒)  </summary>
        public int chooseminerewardtime;
        /// <summary> 矿区接受Pvp战斗时间(秒)  </summary>
        public int waitminebattletime;
        /// <summary> 矿区开采劵价格  </summary>
        public List<int> mineexploitscrollprice;
        /// <summary> 矿区限制等级  </summary>
        public int minelimitlevel;
        /// <summary> 矿区交互奖励位置个数  </summary>
        public int minegiftposnum;
        /// <summary> 宠物战斗中基础移动速度  </summary>
        public float basespeed;
        /// <summary> 种族克制顺序  </summary>
        public List<int> petrestraint;
        /// <summary> 新手引导三选一  </summary>
        public List<int> newbeechoicepet;
        /// <summary> 新手引导三选一字体颜色  </summary>
        public string newbeechoicepetcolor;
        /// <summary> 关卡战力显示修正  </summary>
        public int fightshowparameter;
        /// <summary> 自动战斗解锁所需通关主线关卡数量  </summary>
        public int unlockautofight;
        /// <summary> 是否屏蔽付费功能  </summary>
        public bool islockpayment;
        /// <summary> 是否屏蔽vip  </summary>
        public bool islockvip;
        /// <summary> 新手战斗地图  </summary>
        public List<int> newbeefightmakeid;
        /// <summary> 羁绊等阶触发数量  </summary>
        public List<int> bondlevel;
        /// <summary> 技能cd最低百分比  </summary>
        public float minskillcdpersent;
        /// <summary> 活动BOSS血条公式参数X  </summary>
        public int bosscalcx;
        /// <summary> 活动BOSS血条公式参数N  </summary>
        public int bosscalcn;
        /// <summary> 跑马灯最小持续时间  </summary>
        public int broadcastmin;
        /// <summary> 跑马灯一个字持续时间  </summary>
        public float broadcastduration;
        /// <summary> 跑马灯最小持续时间  </summary>
        public int broadcastmax;
        /// <summary>
        ///待机时受击CD
        ///（纯受击表现）
        /// </summary>
        public float idlehitcd;
        /// <summary> 战斗飘血每个队列间隔时间  </summary>
        public List<float> fighthudinterval;
        /// <summary> 战斗飘血每个队列最大缓存数量  </summary>
        public List<int> fighthudmaxcache;
        /// <summary> 战斗飘字最大数量  </summary>
        public int fighthudmaxnum;
        /// <summary> boss比例  </summary>
        public float bossscale;
        /// <summary> 寻路时索敌间隔  </summary>
        public float paththinkspan;
        /// <summary> 重订契约消耗开始计算等级(>=)  </summary>
        public int rebornpetlv;
        /// <summary> 重订契约消耗  </summary>
        public List<int> rebornpet;
        /// <summary> UI缓存数量默认限制  </summary>
        public int uiinstancecachelimitdefault;
        /// <summary> UI缓存数量战斗限制限制  </summary>
        public int uiinstancecachelimitfight;
        /// <summary> 累积充值达成条件(魔晶)  </summary>
        public int cumupaymaxstep;
        /// <summary> 符文经验兑换升级经验比例(1符文经验兑换多少经验)  </summary>
        public List<List<int>> runeexpexchangerate;
        /// <summary> 迷雾森林入场券购买价格(钻石)  </summary>
        public List<int> mistentryticketprice;
        /// <summary> 高级功勋价格(魔晶)  </summary>
        public List<int> advancedfeatsprice;
        /// <summary> 高级功勋价格(品项Id)  </summary>
        public List<int> featspricerechargeproductid;
        /// <summary> 勇气试炼复活价格(钻石)  </summary>
        public List<int> bravechallengerebornprice;
        /// <summary> 高级许愿池价格(魔晶)  </summary>
        public List<int> advancedwishingwellprice;
        /// <summary> 成长基金价格(魔晶)  </summary>
        public List<int> growthfundprice;
        /// <summary> 点券兑换钻石,点券需求数量  </summary>
        public int price_dianquan;
        /// <summary> 点券兑换钻石,钻石获得数量  </summary>
        public int price_diamond;
        /// <summary> 活动显示物品特效的最低品质  </summary>
        public int activityshoweffectminquality;
        /// <summary> 竞技场跳过所需Vip等级  </summary>
        public int arenaskipviplv;
        /// <summary> 竞技场跳过所需时间  </summary>
        public int arenaskiptime;
        /// <summary> 通关指定主线关卡后，弹出首充界面  </summary>
        public int showfirstpaywhenmainlinestageclear;
        /// <summary> 不能给Boss添加的buff  </summary>
        public List<int> bossfreebuff;
        /// <summary> 开启战斗倍速需要通关的主线关卡  </summary>
        public int battlespeedupunlocknode;
        /// <summary> 碎片一键合成的最大宠物数量  </summary>
        public int maxonekeycomposepetcount;
        /// <summary> 战线离最前面一只怪的距离  </summary>
        public float battlelinegap;
        /// <summary> 主界面自动弹出界面功能等级限制  </summary>
        public int loginpoplevellimit;
        /// <summary> 一键升阶的最大品质  </summary>
        public int onekeyadvancemaxrarity;
        /// <summary> 动态品质时多少级前读宠物初始品质  </summary>
        public int dynamicraritylvl;
        /// <summary> 宝石解锁等级（宠物的等级）  </summary>
        public int voidstoneunlocklvl;
        /// <summary> 进阶品质范围  </summary>
        public List<int> petadvancerarity;
        /// <summary> 虚空秘境扫荡消耗  </summary>
        public List<int> patrolsweepconsume;
        /// <summary> 虚空秘境打卡宝箱需要的贪婪值  </summary>
        public List<List<int>> treasuregreedconfig;
        /// <summary> 虚空秘境打开宝箱需要的消耗  </summary>
        public List<int> resopeningtreasure;
        /// <summary> PVP战斗等待超时时间(秒)  </summary>
        public int fightwaittimeout;
        /// <summary> Vip经验购买获得的道具  </summary>
        public List<int> buyvipexpgetitem;
        /// <summary> 购买Vip经验需要的消耗  </summary>
        public List<int> buyvipexpcost;
        /// <summary> vip经验卡每天限购次数  </summary>
        public int vipexpdailybuylimit;
        /// <summary> 许愿池开放需要的玩家等级  </summary>
        public int wishwellneedlv;
        /// <summary> 迷雾森林PVP解锁层数  </summary>
        public int mistunlockpvplevel;
        /// <summary> 迷雾森林强制pvp每日时间段  </summary>
        public List<List<int>> mistforcepvpstarttime;
        /// <summary> 作为材料魔灵大于多少级，需要提示  </summary>
        public int petasawakereslvlgettip;
        /// <summary> 宠物突破资源id  </summary>
        public int petbreakresid;
        /// <summary> 宠物简要属性展示  </summary>
        public List<int> showbriefpropertys;
        /// <summary> 宠物属性展示  </summary>
        public List<int> showoderpropertys;
        /// <summary> 符文加的属性  </summary>
        public List<int> runeallproperies;
        /// <summary> 宠物进阶加的属性  </summary>
        public List<int> petadvanceproperies;
        /// <summary> 宠物突破加的属性  </summary>
        public List<int> petevolutionproperies;
        /// <summary> 宠物宝石背包初始容量  </summary>
        public int petgembaginit;
        /// <summary> 战斗拖放卡牌Y轴阈值  </summary>
        public float fightdragthreshold;
        /// <summary> 战斗拖放技能Y轴阈值  </summary>
        public float fightskilldragthreshold;
        /// <summary> 许愿池Banner界面弹出等级限制  </summary>
        public int wishwellbannerpoplevel;
        /// <summary> 恐惧乱跑半径  </summary>
        public Fix64 fearrunradius;
        /// <summary> 恐惧增加速度  </summary>
        public Fix64 fearaddspeed;
        /// <summary> 迷雾森林pk模式切换间隔（秒）  </summary>
        public int mistpkchangeinterval;
        /// <summary> 迷雾森林排行榜名字  </summary>
        public List<int> mistrankingname;
        /// <summary>
        ///第一场战斗宠物消失特效
        ///FightEffect
        /// </summary>
        public int petdisappeareffect;
        /// <summary>
        ///战斗驱动最大帧数
        ///（避免报错while死循环）
        /// </summary>
        public int maxbattledriverframe;
        /// <summary>
        ///取消战斗时停的帧数
        ///（10帧1秒）
        /// </summary>
        public int cancelskillfreezeframe;
        /// <summary> 两场战斗之间的最小CD (秒)  </summary>
        public int battlecooldown;
        /// <summary> 屏蔽语言切换  </summary>
        public bool lockmultilingual;
        /// <summary> 需要能升多少级，出现宠物一键升级  </summary>
        public int petminlvlshowonekeylvlup;
        /// <summary> 宝石一键进阶最大数量  </summary>
        public int petgemonekeymaxnum;
        /// <summary> 虚拟战斗新手引导Id  </summary>
        public int virtualfightnewbeeid;
        /// <summary> 战斗加速倍率  </summary>
        public float fightspeeduprate;
        /// <summary>
        ///战斗基础速度
        ///（修改此字段，请通知服务端同步修改pvp帧率）
        /// </summary>
        public float fightbasespeed;
        /// <summary> 远古祭坛保底  </summary>
        public bool ancientguaranteed;
        /// <summary> 抽卡保底  </summary>
        public bool drawcardguaranteed;
        /// <summary> 盲盒1,2,3品质的中奖权重  </summary>
        public List<int> blindboxreardweight;
        /// <summary> 大富翁随机骰子消耗  </summary>
        public List<int> richmanrandomdicecost;
        /// <summary> 大富翁自选骰子消耗  </summary>
        public List<int> richmanoptionaldicecost;
        /// <summary> 战斗回放版本号  </summary>
        public string fightplaybackversion;
        /// <summary> 虚空秘境失败资源获得量（千分比）  </summary>
        public int patrolfailrewardrate;
        /// <summary> 迷宫赛季任务列表  </summary>
        public List<int> mistmazeseasonmission;
        /// <summary> 宝石铭文孔开放等级  </summary>
        public List<int> inscriptionopenlv;
        /// <summary> 宠物进化需要品质  </summary>
        public List<int> evolveneedrarity;
        /// <summary> 迷雾森林宝珠Id  </summary>
        public List<int> mistorb;
        /// <summary> 购买迷雾森林体力的消耗  </summary>
        public List<int> buymiststaminaconsume;
        /// <summary> 购买迷雾森林体力的数量  </summary>
        public int buymiststaminanum;
        /// <summary> 每日购买迷雾森林体力的最大次数  </summary>
        public int buymiststaminamaxtimes;
        /// <summary> 迷雾森林体力的最大值  </summary>
        public int miststaminamaxnum;
        /// <summary> 迷雾森林体力回复值  </summary>
        public int mistrecoverstamina;
        /// <summary> 迷雾森林召唤隐藏boss消耗  </summary>
        public int mistsummonnum;
        /// <summary> 迷雾森林体力回复时间间隔(分钟数)  </summary>
        public int mistrecoverstaminainterval;
        /// <summary> 魔晶编队限制宠物等级差的起始等级  </summary>
        public int coupteamminlv;
        /// <summary> 魔晶编队中宠物最大等级差  </summary>
        public int coupteampetlvdif;
        /// <summary> 最优核心魔灵  </summary>
        public int bestpetcoretype;
        /// <summary> 训练营刷新消耗  </summary>
        public List<int> trainfresh;
        /// <summary> 击杀减少大招冷却  </summary>
        public Fix64 killreduceskillcd;
        /// <summary> 训练营刷新消耗  </summary>
        public List<int> trainconsume;
        /// <summary> 训练营刷新消耗基数  </summary>
        public int trainconsumebase;
        /// <summary> 训练营刷新免费次数  </summary>
        public int trainfree;
        /// <summary> 训练营助阵魔灵次数  </summary>
        public int trainhelpcount;
        /// <summary> 战斗弹幕  </summary>
        public List<int> fightbarrage;
        /// <summary> 训练营同一buff叠加上限  </summary>
        public int trainbufflimit;
        /// <summary> pvp技能时停开关  </summary>
        public bool pvpskillfrozentimeswitch;
        /// <summary> 魔法王座每日挑战位次数  </summary>
        public int magictime;
        /// <summary> 魔法王座每日BOSS次数  </summary>
        public int magicbosstime;
        /// <summary> 魔法王座种族BUFF集合  </summary>
        public List<int> magicbuff;
        /// <summary> 悬赏任务每页推送数据量  </summary>
        public int offerreward_eachpage;
        /// <summary> 契约者试炼重置道具  </summary>
        public List<int> bravechallengereset;
        /// <summary> 功勋道具ID用  </summary>
        public List<int> featidlist;
        /// <summary> 虚空幻境参与功勋  </summary>
        public int patrol_join;
        /// <summary> 虚空幻境扫荡功勋  </summary>
        public int patrol_sweep;
        /// <summary> 魔灵受击后的怒气回复上限时间段  </summary>
        public Fix64 reduceskillcdperhitedduration;
        /// <summary>
        ///迷雾森林封闭区域传送道具Id
        ///MistLootPackCarryConfig配置Id
        /// </summary>
        public int mistclosedareacarryid;
        /// <summary> 风暴之塔VIP购买消耗  </summary>
        public List<int> bosstower_buy;
        /// <summary> 悬赏每日挑战次数上限  </summary>
        public int offerreward_daylimit;
        /// <summary> 矿区不同等级名字前缀  </summary>
        public List<int> stone_levelname;
        /// <summary> 潘神迷宫开门道具  </summary>
        public List<int> mistmazeitems;
        /// <summary> 迷雾森林鬼图标  </summary>
        public List<string> mistghosticon;
        /// <summary> 战线是否常态显示  </summary>
        public bool isalwaysshowbattleline;
        /// <summary> 显示资源不足的等级限制  </summary>
        public int showinsufficientplayerlvl;
        /// <summary> 魔法王座排名奖励分区  </summary>
        public List<int> magicrankawardzone;
        /// <summary> 一键进阶最大数量  </summary>
        public int maxpetadvancenum;
        /// <summary> 擂台十连胜和奇遇展示奖励  </summary>
        public List<int> contestarenaeventshowreward;
        /// <summary> 战斗全局buff  </summary>
        public List<List<int>> battlegloblebuff;
        /// <summary> 品质重订最低宠物品质  </summary>
        public int rarityresetminrarity;
        /// <summary> 品质重订后宠物品质  </summary>
        public int afterrarityresetrarity;
        /// <summary> 训练营道具最大使用数量  </summary>
        public int maxtrainuseitemnum;
        /// <summary> 许愿池banner奖励展示索引配置(目前只有两个展示)  </summary>
        public List<int> wishbannerin;
        /// <summary> 需要上报的主线剧情埋点（Plot Id)  </summary>
        public List<int> reportmainlinedialogue;
        /// <summary> 需要上报的新手引导剧情埋点（StringRes Id)  </summary>
        public List<int> reportnewbeadialogue;
        /// <summary> 迷雾森林已配置好的最大层数  </summary>
        public int maxavaiablemistmapid;
        /// <summary> 最大一键打造符文数量  </summary>
        public int maxmakerunenumber;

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
