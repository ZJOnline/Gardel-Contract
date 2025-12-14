using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GameClass;
using Google.Protobuf.Collections;
using GPPlatform;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public enum MoneyType
    {
        Null,
        Gold = 1, //金币
        Diamond,//钻石        
        Item,
        Coupon = 11,//点券
        HolyWater = 17,//圣水
    }

    public partial class PlayerManager : GameDocManagerBase
    {
        public static bool isHighService = true;
        public static bool isMainLineShow = true;
        public static float MainLinePosX = 0;
        public static Vector3 EndRotatoin = Vector3.zero;
        public static string zhujueStr = "zhujue";
        public bool HasPlayerBaseInfo => sC_PlayerBaseInfo != null;
        /// <summary> 玩家ID </summary>
        public string PlayerId { get => sC_PlayerBaseInfo?.PlayerId; }
        /// <summary> 玩家ID </summary>
        public int PlayerShortId { get => sC_PlayerBaseInfo.ShortId; }

        /// <summary> 玩家ID long类型 </summary>
        public long PlayerIdInLong { get => PlayerId == null ? default : long.Parse(PlayerId); }

        /// <summary> 玩家名称</summary>
        public string PlayerName { get => sC_PlayerBaseInfo?.PlayerName; set => sC_PlayerBaseInfo.PlayerName = value; }

        /// <summary> 修改名字的时间 </summary>
        public long NextRenameTime { get => sC_PlayerBaseInfo.NextRenameTime; set => sC_PlayerBaseInfo.NextRenameTime = value; }
        /// <summary> 玩家等级 </summary>
        public int PlayerLv { get => sC_PlayerBaseInfo?.Level ?? 0; set => sC_PlayerBaseInfo.Level = value; }

        /// <summary> 玩家当前总经验 </summary>
        //public int PlayerTotalExp { get => sC_PlayerBaseInfo?.Exp ?? 0; set => sC_PlayerBaseInfo.Exp = value; }
        /// <summary> 金币 </summary>
        public long Gold { get => (sC_PlayerBaseInfo?.Gold ?? 0); set => sC_PlayerBaseInfo.Gold = value; }

        /// <summary> 钻石 </summary>
        public int Diamond { get => sC_PlayerBaseInfo?.Diamond ?? 0; set => sC_PlayerBaseInfo.Diamond = value; }

        public int VipLevel { get => sC_PlayerBaseInfo?.VipLv ?? 0; set => sC_PlayerBaseInfo.VipLv = value; }

        public int vipExp { get => sC_PlayerBaseInfo?.VipExp ?? 0; set => sC_PlayerBaseInfo.VipExp = value; }

        /// <summary>
        /// 是否关闭主线剧情
        /// </summary>
        public bool CloseMainlinePlot
        {
            get => sC_PlayerBaseInfo.ClosePlot; 
            set
            {
                closePlot();
                sC_PlayerBaseInfo.ClosePlot = value;
            }
        }
        public int HolyWater { get => sC_PlayerBaseInfo?.HolyWater ?? 0; set => sC_PlayerBaseInfo.HolyWater = value; }
        public long LastCollectTime { get => sC_PlayerBaseInfo?.LastSettleWarTime ?? 0; set => sC_PlayerBaseInfo.LastSettleWarTime = value; }

        /// <summary> 卷轴</summary>
        private long reel;
        public long Reel { get => reel; set => reel = value; }


        public int DefaultBorderId { get; set; }
        /// <summary> 头像ID </summary>
        public int AvatarId { get => sC_PlayerBaseInfo != null ? sC_PlayerBaseInfo.Avatar : default; set => sC_PlayerBaseInfo.Avatar = value; }
        /// <summary> 头像框ID </summary>
        public int AvatarBorderId
        {
            get => sC_PlayerBaseInfo.CurAvatarBorder <= 0 ? DefaultBorderId : sC_PlayerBaseInfo.CurAvatarBorder;
            set => sC_PlayerBaseInfo.CurAvatarBorder = value;
        }

        public IList<int> OwnAvatarList => sC_PlayerBaseInfo.OwnedAvatar;

        public AvatarBorderInfo IsSelfOwnedBorder(int borderId)
        {
            return sC_PlayerBaseInfo.AvatarBorders.FirstOrDefault(s => s.AvatarBorderId == borderId);
        }

        /// <summary> 所有头像框 </summary>
        public List<int> AllBorderList { get; private set; }

        private SC_PlayerBaseInfo sC_PlayerBaseInfo;
        public int NextLevelExp
        {
            //get { return FindExpByLevel(sC_PlayerBaseInfo.Level + 1) - FindExpByLevel(sC_PlayerBaseInfo.Level); }
            get { return FindExpByLevel(sC_PlayerBaseInfo.Level); }
        }

        public int NextNeedVipExp
        {
            get { return FindVipExpByVipLevel(sC_PlayerBaseInfo.VipLv + 1); }
        }
        public int CurVipConfigExp
        {
            get { return FindVipExpByVipLevel(sC_PlayerBaseInfo.VipLv); }
        }

        public int CurVipExp
        {
            get
            {
                var exp = sC_PlayerBaseInfo.VipExp;
                return exp > 0 ? exp : 0;
            }
        }

        public int CurExp
        {
            get
            {
                //var exp = sC_PlayerBaseInfo.Exp - FindExpByLevel(sC_PlayerBaseInfo.Level);
                var exp = sC_PlayerBaseInfo.Exp;
                return exp > 0 ? exp : 0;
            }
        }

        public List<DisplayPet> PetZone
        {
            get => sC_PlayerBaseInfo.DisplayPet.ToList();
        }

        public GoldEx ExchangeGold
        {
            get => sC_PlayerBaseInfo.GoldExchange;
            set
            {
                if (sC_PlayerBaseInfo != null)
                    sC_PlayerBaseInfo.GoldExchange = value;
            }
        }
        public PetTransferInfo PetTransferInfo
        {
            get
            {
                return sC_PlayerBaseInfo.TransferInfo;
            }
        }

        public List<int> FunctionUnlockAnimation
        {
            get
            {
                return sC_PlayerBaseInfo.FunctionUnlockAnimation.ToList();
            }
        }

        public long TotalAbility
        {
            get
            {
                return sC_PlayerBaseInfo.TotalAbility;
            }
        }

        public int BuyVipExpTimes
        {
            get
            {
                return sC_PlayerBaseInfo.VipExpBuyTime;
            }
        }

        //特权卡对应次数
        public int GetPrivilegeTimes(PrivilegedCardFunction type)
        {
            for (int i = 0; i < sC_PlayerBaseInfo.PrivilegedCards.Count; i++)
            {
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<PrivilegedCardCfg>()["id"][sC_PlayerBaseInfo.PrivilegedCards[i]];
                if (config != null)
                {
                    for (int j = 0; j < config.addcount.Count; j++)
                    {
                        if (config.addcount[j].Count < 2)
                        {
                            continue;
                        }
                        if (config.addcount[j][0] == (int)type)
                        {
                            return config.addcount[j][1];
                        }
                    }
                }
            }
            return 0;
        }

        //购买特权卡之后更新数据
        public void AddPrivilegeTimes(int id)
        {
            if (!sC_PlayerBaseInfo.PrivilegedCards.Contains(id))
            {
                sC_PlayerBaseInfo.PrivilegedCards.Add(id);
            }
        }

        public bool AutoFreePet { get { return sC_PlayerBaseInfo.AutoFreePet; } set { sC_PlayerBaseInfo.AutoFreePet = value; } }

        public List<int> UnLockFunctions = new List<int>();

        public List<int> VipGift { get => sC_PlayerBaseInfo.ClaimedVipGift.ToList(); }
        public List<VIPConfig> VipList;
        VIPConfig lastVip;
        VIPConfig firstVip;

        public List<BuyVipConfig> BuyVips;
        public VIPConfig VipAddition
        {
            get { return FindVipConfigById(VipLevel); }
        }
        public VIPConfig MaxVipConfig
        {
            get
            {
                if (GameDoc.GameConfig.islockvip)
                {
                    return firstVip;
                }
                return lastVip;
            }
        }
        public bool VipLimited => VipAddition == MaxVipConfig;

        /// <summary>
        /// 点券
        /// </summary>
        public int Coupon
        {
            get => sC_PlayerBaseInfo?.Coupon ?? 0;
        }

        public int Sex
        {
            get => sC_PlayerBaseInfo != null ? sC_PlayerBaseInfo.Sex : 1;
        }

        public List<PlayerSkill> Playerskills
        {
            get => sC_PlayerBaseInfo.SkillList.ToList();
        }
        /// <summary> 玩家称号</summary>
        public int PlayerTitle { get => sC_PlayerBaseInfo.TitleId; set => sC_PlayerBaseInfo.TitleId = value; }
        public int CrossAreaScienceId { get => sC_PlayerBaseInfo.CrossAreaScienceId; set => sC_PlayerBaseInfo.CrossAreaScienceId = value; }

        #region 法律规定的放假日期(2020年)，平台数据有问题的时候用来处理提示用
        private List<String> lawHolidays = new List<string>(){"2020-01-01", "2020-01-24", "2020-01-25", "2020-01-26",
        "2020-01-27", "2020-01-28", "2020-01-29", "2020-01-30", "2020-04-04", "2020-04-05", "2020-04-06",
        "2020-05-01", "2020-05-02", "2020-05-03", "2020-05-04", "2020-05-05", "2020-06-01", "2020-06-25",
        "2020-06-26", "2020-06-27", "2020-10-01", "2020-10-02", "2020-10-03", "2020-10-04", "2020-10-05",
        "2020-10-06", "2020-10-07", "2020-10-08"};
        private bool isHoliday()
        {
            string str = CommonTools.ServerTime.ToString("yyyy-MM-dd");
            if (lawHolidays.Contains(str))
            {
                return true;
            }
            //    return isWeekends(calendar);
            return false;
        }
        #endregion


        public List<int> LevelUpList;

        public delegate void OnMoneyUpdateHandle(MoneyType moneyType, long num, long oldNum);
        public event OnMoneyUpdateHandle OnMoneyUpdate;

        public delegate void OnPetZoneUpdateHandle();
        public event OnPetZoneUpdateHandle OnPetZoneUpdate;

        public delegate void OnAvatarUpdateHandle();
        public event OnAvatarUpdateHandle OnAvatarUpdate;
        public event OnAvatarUpdateHandle OnBorderUpdate;

        public delegate void OnAddAvatarHandle();
        public event OnAddAvatarHandle OnAddAvatar;
        public event OnAddAvatarHandle OnAddAvatarBorder;

        public delegate void OnRemovAvatarHandle();
        public event OnRemovAvatarHandle OnRemoveAvatarBorder;

        public delegate void OnNameUpdateHandle();
        public event OnNameUpdateHandle OnNameUpdate;

        public delegate void OnLevelUpdateHandle();
        public event OnLevelUpdateHandle OnLevelUpdate;

        public delegate void OnVipLevelUpdateHandle();
        public event OnVipLevelUpdateHandle OnVipLevelUpdate;

        public delegate void OnTotalAbilityUpdateHandle();
        public event OnTotalAbilityUpdateHandle OnOnTotalAbilityUpdate;

        public delegate void OnClaimViplvGiftUpdateHandle();
        public event OnClaimViplvGiftUpdateHandle OnClaimViplvGiftUpdate;

        public delegate void OnFunctionAnimUpdateHandle();
        public event OnFunctionAnimUpdateHandle OnFunctionAnimUpdate;

        public delegate void OnUpdateDailyDataHandle();
        public event OnUpdateDailyDataHandle OnUpdateDailyData;

        public Action<EnumFunction> FunctionOpenAction;


        public event System.Action<int, int> PlayerSkillLvlUpdate;

        private MultiKeyDictionary<PlayerLevelConfig> playerLevelConfig => GameDoc.ExcelLoader.GetExcelData<PlayerLevelConfig>();
        private MultiKeyDictionary<HeadBorder> headBorderConfig => GameDoc.ExcelLoader.GetExcelData<HeadBorder>();
        private MultiKeyDictionary<Head> playerHeadConfig => GameDoc.ExcelLoader.GetExcelData<Head>();
        private MultiKeyDictionary<VIPConfig> vipConfig => GameDoc.ExcelLoader.GetExcelData<VIPConfig>();
        public MultiKeyDictionary<FunctionOpenLvConfig> OpenLvConfig => GameDocument.Instance.ExcelLoader.GetExcelData<FunctionOpenLvConfig>();
        public MultiKeyDictionary<RandomName> RandomNameConfig => GameDocument.Instance.ExcelLoader.GetExcelData<RandomName>();
        public MultiKeyDictionary<ServerStringRes> ServerStringResConfig => GameDocument.Instance.ExcelLoader.GetExcelData<ServerStringRes>();
        public MultiKeyDictionary<PlayerSkillConfig> PlayerSkillConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<PlayerSkillConfig>();
        public MultiKeyDictionary<GrowthTrack> GrowthTrackConfig => GameDocument.Instance.ExcelLoader.GetExcelData<GrowthTrack>();
        public MultiKeyDictionary<TitleSytemConfig> TitleSytemConfig => GameDocument.Instance.ExcelLoader.GetExcelData<TitleSytemConfig>();


        public MultiKeyDictionary<PetBattleWikiCfg> PetBattleWikiCfg => GameDoc.ExcelLoader.GetExcelData<PetBattleWikiCfg>();
        public MultiKeyDictionary<PetPowerWikiCfg> PetPowerWikiCfg => GameDoc.ExcelLoader.GetExcelData<PetPowerWikiCfg>();


        Dictionary<int, List<PlayerSkillConfig>> SkillLvlsDic = new Dictionary<int, List<PlayerSkillConfig>>();

        private MultiKeyDictionary<BuyVipConfig> BuyvipConfig => GameDoc.ExcelLoader.GetExcelData<BuyVipConfig>();

        public event Action PlayerInitAction;
        protected override void OnInit()
        {
            LevelUpList = new List<int>();
            VipList = vipConfig.ToList();
            firstVip = vipConfig.First();
            lastVip = vipConfig.Last();
            BuyVips = BuyvipConfig.ToList();
            AllBorderList = new List<int>();
            foreach (HeadBorder conf in GameDoc.ExcelLoader.GetExcelData<Excel.HeadBorder>())
            {
                if (conf.isdefault)
                    DefaultBorderId = conf.id;

                AllBorderList.Add(conf.id);
            }
            InitPlayerSkillConfig();
        }

        public int FindExpByLevel(int level)
        {
            var config = playerLevelConfig["Level"][level];
            return config != null ? config.experience : 999999999;
        }

        public FunctionOpenLvConfig FindFuctionConfigById(EnumFunction id)
        {
            var config = OpenLvConfig["id"][(int)id];
            return config;
        }

        public string RandomName()
        {
            return RandomNameStr(0) + RandomNameStr(1) + RandomNameStr(2);
        }

        private string RandomNameStr(int pos)
        {
            var config = RandomNameConfig["Pos"][pos];
            int posIndex = UnityEngine.Random.Range(0, config.clientnamestrid.Count);
            var strId = config.clientnamestrid[posIndex];
            switch (GameDoc.StrLib.Language)
            {
                case EnumGameLanguage.English:
                    return ServerStringResConfig["ID"][strId].content_en;
                case EnumGameLanguage.SChinese:
                    return ServerStringResConfig["ID"][strId].content_cn;
                case EnumGameLanguage.TChinese:
                    return ServerStringResConfig["ID"][strId].content_tw;
                default:
                    return ServerStringResConfig["ID"][strId].content_cn;
            }
        }

        public string FindAvatarById(int id)
        {
            var config = playerHeadConfig["Id"][id];
            return config != null ? config.icon : string.Empty;
        }
        public string FindAvatarMainById(int id)
        {
            var config = playerHeadConfig["Id"][id];
            return config != null ? config.iconres : string.Empty;
        }

        public HeadBorder FindheadBorderConfig(int id)
        {
            var config = headBorderConfig["Id"][id];
            return config;
        }

        public VIPConfig FindVipConfigById(int id)
        {
            var config = vipConfig["Id"][id];
            return config;
        }

        public int FindVipExpByVipLevel(int level)
        {
            var config = vipConfig["ID"][level];
            return config != null ? config.needtotalexp : vipConfig["ID"][vipConfig.Count() - 1].needtotalexp;
        }




        public Head FindAvatarConfigById(int id)
        {
            var config = playerHeadConfig["Id"][id];
            return config;
        }

        /// <summary>
        /// 功能是否开启
        /// </summary>
        /// <param name="functionType"></param>
        /// <returns></returns>
        public bool FunctionLockStatus(EnumFunction functionType)
        {
            if (sC_PlayerBaseInfo != null)
                return !sC_PlayerBaseInfo.UnlockFunctions.Contains(functionType);
            else return true;
            //return  !CommonTools.FunctionLockStatus(functionType,PlayerLv);
        }


        public async void Altername(string name, Action action)
        {
            var response = await MessageSendHelper.CsAltername(new CS_AlterName() { NewName = name });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.PlayerName = name;
                OnNameUpdate?.Invoke();
                sC_PlayerBaseInfo.NextRenameTime = response.NextRenameTime;
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        private async void closePlot( )
        {
            var response = await MessageSendHelper.CsUpdatemainlinesetting(new CS_UpdateMainlineSetting() {  ClosePlot= !sC_PlayerBaseInfo.ClosePlot },SessionType.GameServer,true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
               
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }



        public async void ClaimedVipGift(int level)
        {
            var response = await MessageSendHelper.CsClaimviplvgift(new CS_ClaimVipLvGift() { VipLv = level });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.ClaimedVipGift.Add(level);
                OnClaimViplvGiftUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void QueryPlayerInfo(string idx, Action<RecentPassed> action)
        {
            var response = await MessageSendHelper.CsQueryplayerinfo(new CS_QueryPlayerInfo() { QueryPlayerIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke(response.PlayerInfo);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async ETTask<CrossArenaPlyViewAll> QueryCrossArenaPlayerInfo(string idx)
        {
            var response = await MessageSendHelper.CsCrossarenaplayerbyid(new CS_CrossArenaPlayerById() { PlayerIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return response.Info;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return null;
        }


        public async ETTask<bool> QueryFunction(EnumFunction enumFunction)
        {
            var response = await MessageSendHelper.CsQueryfunctionswitch(new CS_QueryFunctionSwitch() { Function = enumFunction });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {

                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
            return false;
        }

        public async void ChangeBorder(int borderId)
        {
            var response = await MessageSendHelper.CsChangeavatarborder(new CS_ChangeAvatarBorder() { NewAvatarBorder = borderId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.CurAvatarBorder = borderId;

                OnBorderUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void UpdateFunctionUnlockAnimation(int functionId)
        {
            var response = await MessageSendHelper.CsUpdatefunctionunlockanimation(new CS_UpdateFunctionUnlockAnimation() { NewFunction = functionId }, 1, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.FunctionUnlockAnimation.Add(functionId);
                UnLockFunctions.Remove(functionId);
                OnFunctionAnimUpdate?.Invoke();
            }
        }

        public async void ChangeAvatar(int avatarId)
        {
            var response = await MessageSendHelper.CsChangeavatar(new CS_ChangeAvatar() { NewAvatarId = avatarId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.Avatar = avatarId;

                OnAvatarUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async void SetPetZone(List<string> petIdx, Action action)
        {
            var petList = new Google.Protobuf.Collections.RepeatedField<string>();
            petList.AddRange(petIdx);
            var response = await MessageSendHelper.CsSetdisplaypet(new CS_SetDisplayPet() { LinkPetIdx = petList });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.DisplayPet = response.DisplayPet;
                action.Invoke();
                OnPetZoneUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void SetPetZonePos(int pos1, int pos2)
        {
            var response = await MessageSendHelper.CsExdispetposition(new CS_ExDisPetPosition() { Position1 = pos1, Position2 = pos2 });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.DisplayPet = response.DisplayPet;
                OnPetZoneUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ExchangeCode(string cdkey)
        {
            var response = await MessageSendHelper.CsClaimcdk(new CS_ClaimCDK() { CDKStr = cdkey });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000708]);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void PushSetting(bool flag, Action action)
        {
            var response = await MessageSendHelper.CsUpdatepushsetting(new CS_UpdatePushSetting() { OpenPush = flag });
            if (response != null)
            {
                PlayerPrefsTool.PushSetting.SetValue(response.OpenPush == true ? 1 : 0);
                action?.Invoke();
            }
        }


        public async void CreateName(string name, int sex, Action action)
        {
            var response = await MessageSendHelper.CsNewbeename(new CS_NewBeeName() { Name = name, Sex = sex });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.PlayerName = name;
                sC_PlayerBaseInfo.Sex = sex;
                OnNameUpdate?.Invoke();
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void BuyVipExp(Action action)
        {
            var response = await MessageSendHelper.CsBuyvipexpcard(new CS_BuyVipExpCard());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                sC_PlayerBaseInfo.VipExpBuyTime = response.AlreadyBuyTime;
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async void ClaimRecentPassed(string idx, EnumRankingType type, Action<RecentPassed> action)
        {
            var response = await MessageSendHelper.CsClaimplayerrecentpassteam(new CS_ClaimPlayerRecentPassTeam() { PlayerIdx = idx, RankingType = type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke(response.RecentPassed);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ThreePetToOnePet(int petId, Action action)
        {
            var response = await MessageSendHelper.CsNewbeepetchoice(new CS_NewBeePetChoice() { PetBookId = petId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }


        public async void RechargeWatch(int type, string name, int num)
        {
            var response = await MessageSendHelper.CsRechargewatch(new CS_RechargeWatch() { Type = type, Name = name, Num = num });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                Debug.Log(response.RetCode.RetCode_);
            }

        }


        [MessageHandler(MessageId.SC_RefreshDisplayPet)]
        private void scRefreshDisplayPet(SC_RefreshDisplayPet response)
        {
            if (response != null)
            {
                sC_PlayerBaseInfo.DisplayPet = response.DisplayPet;
                OnPetZoneUpdate?.Invoke();
            }

        }

        [MessageHandler(MessageId.SC_RefreshTotalAbility)]
        void scRefreshTotalAbility(SC_RefreshTotalAbility response)
        {
            if (response != null)
            {
                sC_PlayerBaseInfo.TotalAbility = response.TotalAbility;
                OnOnTotalAbilityUpdate?.Invoke();
            }
        }


        //服务推错误提示
        [MessageHandler(MessageId.SC_RetCode)]
        void scRetCode(SC_RetCode response)
        {
            TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        }


        [MessageHandler(MessageId.SC_PlayerBaseInfo)]
        void ScPlayerBaseInfo(SC_PlayerBaseInfo response)
        {
            if (response != null)
            {
                ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.Login);
                UnLockFunctions.Clear();
                BuglyAgent.SetUserId(response.PlayerId);
                if (sC_PlayerBaseInfo != null && sC_PlayerBaseInfo.PlayerId.Equals(response.PlayerId))
                {
                    if (sC_PlayerBaseInfo.Level < response.Level)
                    {
                        scRefreshPlayerLv(new SC_RefreshPlayerLv() { NewExp = response.Exp, NewLevel = response.Level });
                    }

                }
                sC_PlayerBaseInfo = response;
                GameDoc.ContestArenaManager.LvGrade = response.HonorLv;
                foreach (Playerskill it in GameDoc.PrepareWarManager.AllSkillConfig)
                {
                    var item = sC_PlayerBaseInfo.SkillList.FirstOrDefault((s) => s.SkillCfgId == it.id);
                    if (item == null)
                    {
                        sC_PlayerBaseInfo.SkillList.Add(new PlayerSkill() { SkillCfgId = it.id, SkillLv = 1 });
                    }
                }

                //for (int i = 1; i <= sC_PlayerBaseInfo.Level; i++)
                //{
                //    foreach (var item in GameDocument.Instance.PlayerManager.OpenLvConfig.ToList())
                //    {
                //        if (item.unlocktype == 1 && item.unlockneed == i)
                //        {
                //            if (!sC_PlayerBaseInfo.FunctionUnlockAnimation.Contains(item.id) && item.iseffect)
                //            {
                //                UnLockFunctions.Add(item.id);
                //            }
                //        }
                //    }
                //}

                foreach (var item in sC_PlayerBaseInfo.UnlockFunctions)
                {
                    var Config = FindFuctionConfigById(item);
                    if (Config != null && !sC_PlayerBaseInfo.FunctionUnlockAnimation.Contains(Config.id) && Config.iseffect)
                    {
                        UnLockFunctions.Add(Config.id);
                    }
                }


                PlayerInitAction?.Invoke();
                SDKManager.SubmitSDKData(new CommonSDKSubmitData()
                {
                    PlayerCreateTimestampInMilli = CommonTools.DateTimeToTimestamp(CommonTools.ServerTime),
                    PlayerLevel = sC_PlayerBaseInfo.Level,
                    PlayerName = sC_PlayerBaseInfo.PlayerName,
                    ServerId = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverIndex : "0",
                    ServerName = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverName : "",
                    UserId = GameDoc.LoginManager.accountInfo.UserId
                });
                GameDoc.ChatManager.IMSDKLogin(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token);
                SetZoneInfo();
                //填充神器数据
                GameDoc.ArtifactManager.UpdateArtifactData(response.Artifact);
                GameDoc.TitleManager.InitTitle(response.NewTitle);
            }

        }

        private NotifyZoneInfo notifyZoneInfo;
        private void SetZoneInfo()
        {
            if (notifyZoneInfo == null || notifyZoneInfo != null && notifyZoneInfo.role_id != sC_PlayerBaseInfo.PlayerId
                || notifyZoneInfo != null && !notifyZoneInfo.server_id.Equals(LoginManager.CurServInfo.serverIndex))
            {
                notifyZoneInfo = new NotifyZoneInfo()
                { role_id = sC_PlayerBaseInfo.PlayerId, role_name = sC_PlayerBaseInfo.PlayerName, server_name = LoginManager.CurServInfo.serverName, server_id = LoginManager.CurServInfo.serverIndex };
                SDKManager.NotifyZoneInfo(notifyZoneInfo);
            }
            if (sC_PlayerBaseInfo.NewPlayer)
            {
                SDKManager.CreateRole(new CommonSDKSubmitData()
                {
                    PlayerCreateTimestampInMilli = CommonTools.DateTimeToTimestamp(CommonTools.ServerTime),
                    PlayerLevel = sC_PlayerBaseInfo.Level,
                    PlayerName = sC_PlayerBaseInfo.PlayerName,
                    ServerId = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverIndex : "0",
                    ServerName = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverName : "",
                    UserId = GameDoc.LoginManager.accountInfo.UserId
                });
            }
        }


        [MessageHandler(MessageId.SC_AddAvatar)]
        void scAddAvatar(SC_AddAvatar response)
        {
            if (response != null)
            {
                if (sC_PlayerBaseInfo != null && sC_PlayerBaseInfo.OwnedAvatar != null)
                {
                    sC_PlayerBaseInfo.OwnedAvatar.Add(response.AvatarId);
                    OnAddAvatar?.Invoke();
                }
            }
        }

        [MessageHandler(MessageId.SC_AddAvatarBorder)]
        void scAddAvatarBorder(SC_AddAvatarBorder response)
        {
            if (response != null)
            {
                if (sC_PlayerBaseInfo != null && sC_PlayerBaseInfo.AvatarBorders != null)
                {
                    sC_PlayerBaseInfo.AvatarBorders.AddRange(response.AvatarBorders);
                    OnAddAvatarBorder?.Invoke();
                }
            }
        }

        [MessageHandler(MessageId.SC_RemoveAvatarBorder)]
        void scRemoveAvatarBorder(SC_RemoveAvatarBorder response)
        {
            if (response != null)
            {
                if (sC_PlayerBaseInfo != null && sC_PlayerBaseInfo.AvatarBorders != null)
                {
                    foreach (var item in response.AvatarBorders)
                    {
                        var borders = sC_PlayerBaseInfo.AvatarBorders.FirstOrDefault(s => s.AvatarBorderId == item);
                        if (borders != null)
                        {
                            sC_PlayerBaseInfo.AvatarBorders.Remove(borders);
                        }
                    }
                    sC_PlayerBaseInfo.CurAvatarBorder = response.CurAvatarBorder;
                    OnBorderUpdate?.Invoke();
                    OnRemoveAvatarBorder?.Invoke();
                }
            }
        }

        [MessageHandler(MessageId.SC_RefreashCurrency)]
        void scRefreashGold(SC_RefreashCurrency response)
        {
            if (response != null)
            {
                if (sC_PlayerBaseInfo == null)//有异常，还没有登录完成，却有货币推送协议
                    return;
                switch (response.Type)
                {
                    case RewardTypeEnum.RteGold:
                        sC_PlayerBaseInfo.Gold = response.NewCount;
                        OnMoneyUpdate?.Invoke(MoneyType.Gold, sC_PlayerBaseInfo.Gold, 0);
                        break;
                    case RewardTypeEnum.RteDiamond:
                        sC_PlayerBaseInfo.Diamond = (int)response.NewCount;
                        OnMoneyUpdate?.Invoke(MoneyType.Diamond, sC_PlayerBaseInfo.Diamond, 0);
                        break;
                    case RewardTypeEnum.RteCoupon:
                        sC_PlayerBaseInfo.Coupon = (int)response.NewCount;
                        OnMoneyUpdate?.Invoke(MoneyType.Coupon, sC_PlayerBaseInfo.Coupon, 0);
                        break;
                    case RewardTypeEnum.RteHolyWater:
                        sC_PlayerBaseInfo.HolyWater = (int)response.NewCount;
                        OnMoneyUpdate?.Invoke(MoneyType.HolyWater, sC_PlayerBaseInfo.HolyWater, 0);
                        break;
                }
            }
        }

        //[MessageHandler(MessageId.SC_RefreashDiamod)]
        //void scRefreashDiamod(SC_RefreashDiamod response)
        //{
        //    if (response != null)
        //    {
        //        sC_PlayerBaseInfo.Diamond = response.NewDiamondCount;
        //        OnMoneyUpdate?.Invoke(MoneyType.Diamond, sC_PlayerBaseInfo.Diamond, response.NewDiamondCount);
        //    }
        //}

        [MessageHandler(MessageId.SC_DisplayRewards)]
        public async void DisplayRewards(SC_DisplayRewards response)
        {
            var list = response.RewardList.ToList();
            var titleReward = list.FirstOrDefault((s) => s.RewardType == RewardTypeEnum.RteNewTitleSystem);

            List<RewardView> rewards = new List<RewardView>();
            foreach (var it in list)
            {
                rewards.Add(new RewardView(it));
            }
            switch (response.RewardSource)
            {
                case RewardSourceEnum.RsePatrol:
                    if (GameDoc.UIManager.GetUIViewModel<ThePatrolMapView>() == null || (GameDoc.UIManager.GetUIViewModel<ThePatrolMapView>().UIState == UIObject.EnumViewState.Hidden))//特殊处理表示战斗界面
                    {
                        if (GameDoc.UIManager.GetUIViewModel<ThePatroSweepView>() != null && (GameDoc.UIManager.GetUIViewModel<ThePatroSweepView>().UIState == UIObject.EnumViewState.Shown))
                        {
                            //新增的界面，这个界面显示表示扫荡
                            CommGetView.Invoke(list);
                        }
                    }
                    else
                    {
                        CommGetView.Invoke(list);
                    }
                    GameDocument.Instance.PatrolManager.SetNewRewards(list);
                    return;
                case RewardSourceEnum.RseMainLineCheckPoint:
                    { GameDocument.Instance.MainLineManager.PassCheckReward = list; }
                    break;
                case RewardSourceEnum.RseCumuSignIn:
                    { GameDocument.Instance.CumuSignInManager.SignInReward = list; }
                    break;
                case RewardSourceEnum.RseMail:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RsePetMission:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RsePetStore:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseBlackMarket:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseDailyMission:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RsePetCollection:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseMainLineOnHook:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseBraveChallengeStore:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RsePetDischarge:
                case RewardSourceEnum.RsePetReBorn:
                    CommGetView.Invoke(PetUtils.PetTools.OrderPetLeaveList(rewards));
                    break;

                case RewardSourceEnum.RseVagrant:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseLimitGift:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseFriend:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseAchievement:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseGoldExchange:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseSellRune:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseNovice:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseWipeResCopy:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseMistForest:
                    //GetResEffectView.Invok(list);
                    CommGetView.Invoke(list);
                    break;
                case RewardSourceEnum.RseMistForestTeamReward:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RseHadesTreasure:
                    if (GameDocument.Instance.ActivityManager.PetTreasureActivity != null)
                    {
                        GameDocument.Instance.ActivityManager.PetTreasureActivity.SetRewarList(list);
                    }
                    break;
                case RewardSourceEnum.RseMistTimeLimitMission:
                    var battleUI = GameDoc.UIManager.GetUIViewModel<MistForestBattleUI>();
                    if (battleUI == null || battleUI.UIState != UIObject.EnumViewState.Shown)
                        GameDoc.MistBattleManager.RuleLoader.CommonRule.MistEventManager.MissionRewardCache = list;
                    else
                        CommGetView.Invoke(list);
                    break;
                case RewardSourceEnum.RseRedBag:
                    var view = CommGetView.Invoke(list);
                    var tips = string.Format(GameDoc.StrLib[9252], GameDocument.Instance.GloryRoadManager.RedPacketCount);
                    view.ShowTipContent(tips);
                    break;
                case RewardSourceEnum.RseRichMan:
                    GameDoc.LuckRichManManager.OnDisplayRewards(list);
                    break;
                case RewardSourceEnum.RseMainLinePlot:
                    GameDoc.MainLineManager.PlotReward = list;
                    break;
                case RewardSourceEnum.RseTrainbuyshop:
                case RewardSourceEnum.RseTrainPoint:
                    GameDoc.TrainingManager.OnDisplayRewards(list);
                    break;
                case RewardSourceEnum.RseCrossarenaWorship:
                    GetResEffectView.Invok(list);
                    break;
                case RewardSourceEnum.RsePetAutoFree:
                    CommGetView.Invoke(PetUtils.PetTools.OrderPetLeaveList(rewards)).ShowTipContent(GameDoc.StrLib[9714]);
                    break;
                case RewardSourceEnum.RseEpisodePlot:
                    var Nodeview = GameDoc.UIManager.GetUIViewModel<MainLineEpisodeNodeView>();
                    if (Nodeview != null && Nodeview.UIState == UIObject.EnumViewState.Shown)
                    {
                        CommGetView.Invoke(list);
                    }
                    else
                    {
                        GameDoc.MainLineEpisodeManager.ShowRewardList = list;
                    }
                    break;
                case RewardSourceEnum.RseStarTreasure:
                    GameDoc.StarrySkyTreasureManager.OnDisplayRewards(list);
                    break;
                default:
                    CommGetView.Invoke(list);
                    break;
            }
            if (titleReward != null)
            {
                await CommonTools.AwaitViewHide<CommGetView>();
                GameDoc.UIManager.ShowUI<GetTitleMessageBox>().SetInfo(titleReward.Id);
            }
            if (response.RewardSource == RewardSourceEnum.RseMainLineKeyNode)
            {
                foreach (var item in list)
                {
                    if (item.Id == (int)ItemIDEnum.Artifact1 && item.Count > 0 ||
                                            item.Id == (int)ItemIDEnum.Artifact2 && item.Count > 0 ||
                                            item.Id == (int)ItemIDEnum.Artifact3 && item.Count > 0 ||
                                            item.Id == (int)ItemIDEnum.Artifact4 && item.Count > 0 ||
                                            item.Id == (int)ItemIDEnum.Artifact5 && item.Count > 0 ||
                                            item.Id == (int)ItemIDEnum.Artifact6 && item.Count > 0)
                    {
                        EventManager.Dispatch(HotfixEventId.GetArtifactFragments);
                        break;
                    }
                }
            }
        }
        [MessageHandler(MessageId.SC_DisplayMultiRewards)]
        public void scDisplayMultiRewards(SC_DisplayMultiRewards response)
        {
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var it in response.RewardList)
            {
                var item = new RewardView(it);
                rewardViews.Add(new RewardView(it));
            }
            foreach (var it in response.RuneReward)
            {
                var item = new RewardView(RewardTypeEnum.RteRune, it.CfgId, 1);
                item.ExtraParameter = new LevelData() { Level = it.Level };
                rewardViews.Add(item);
            }
            switch (response.RewardSource)
            {
                case RewardSourceEnum.RsePetAutoFree:
                    CommGetView.Invoke(PetUtils.PetTools.OrderPetLeaveList(rewardViews)).ShowTipContent(GameDoc.StrLib[9714]);
                    break;
                default:
                    CommGetView.Invoke(PetUtils.PetTools.OrderPetLeaveList(rewardViews));
                    break;
            }
        }


        /// <summary>
        /// 每日更新数据通用消息
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_UpdateDailyData)]
        private void scUpdateDailyData(SC_UpdateDailyData response)
        {

            //重置友情点发送状态
            GameDoc.FriendManager.RestPoint();
            ///重置哈迪斯、魔灵降临任务状态
            if (GameDoc.ActivityManager.PetTreasureActivity != null)
            {
                GameDoc.ActivityManager.PetTreasureActivity.RestMissInfo();
            }
            GameDoc.PetTurntableManager.RestMissInfo();
            //重置任务状态
            GameDoc.MissionManager.RestMissInfo();
            //重置挑战次数
            GameDoc.BossBattleManager.ResetTimes();
            //重置竞技场任务
            GameDoc.ArenaManager.RestToNewDayData();
            //重置七日目标
            GameDoc.NoviceCreditManager.RestToNewDayData();
            GameDoc.DailyRechargeManager.RestToNewDayData();
            GameDoc.PetViewManager.RestToNewDayData();
            GameDoc.PatrolManager.RestToNewDayData();
            //重置主线挂机次数
            GameDoc.MainLineManager.RestOnHookTimeQuick();
            //重置商店
            GameDoc.ShopManager.ResetToNewDayData();
            GameDoc.GodOfWarListManager.Reset2NewDayData();
            if (FestivalBossManager.IsOpen)
            {
                GameDoc.FestivalBossManager.RestToNewDay();
            }
            //所有更新逻辑在这之前处理
            OnUpdateDailyData?.Invoke();
        }


        [MessageHandler(MessageId.SC_RefreshVipLv)]
        async void scRefreshVipLv(SC_RefreshVipLv response)
        {
            await Awaiters.Seconds(0.1f);
            if (null == response)
            {
                return;
            }
            int oldLvl = sC_PlayerBaseInfo.VipLv;

            sC_PlayerBaseInfo.VipExp = response.NewVipExp;
            sC_PlayerBaseInfo.VipLv = response.NewVipLv;
            OnVipLevelUpdate?.Invoke();
            int newLvl = sC_PlayerBaseInfo.VipLv;
            if (newLvl > oldLvl)
            {
                await CommonTools.AwaitViewHide<CommGetView>();
                GameDocument.Instance.UIManager.ShowWindowWithSequence<VIPLvlUpView>((view) =>
                {
                    if (view is VIPLvlUpView lvlUpView)
                    {
                        lvlUpView.SetLvl(newLvl);
                    }
                });
            }
        }

        [MessageHandler(MessageId.SC_KickOut)]
        async void scKickOut(SC_KickOut response)
        {//Todo StrRes 
            GameDocument.Instance.LoginManager.DisconnectGameServer();
            if (AntiAddictController.Enabled && response.RetCode.RetCode_ == RetCodeEnum.RceKickOutAntiLimit)
            {
                var str = string.Empty;
                var b = await AntiAddictController.Refresh();
                if (b != null)
                {
                    str = b.RetDesc;
                    //switch (b.retCode)
                    //{
                    //    case 901:
                    //        //游客体验不能超过一小时
                    //        str = GameDoc.StrLib[287];
                    //        break;
                    //    case 902:
                    //        //	未成年人每日22时至次日8时不提供服务
                    //        //str = b.retDes;
                    //        str = GameDoc.StrLib[277];
                    //        break;
                    //    case 903:
                    //        //未成年人法定节假日每日累积3个小时
                    //        //str = b.retDes;
                    //        str = GameDoc.StrLib[278];
                    //        break;
                    //    case 904:
                    //        //未成年人每日累积1.5个小时
                    //        str = GameDoc.StrLib[287];
                    //        break;
                    //    default:
                    //        {
                    //            Debug.LogError("这里只应该返回错误码，不能返回成功。(目前平台还会存在这种情况，所以客户端添加登出处理)");
                    //            if (!AntiAddictController.HasBindIdCard())
                    //            {
                    //                //身份为游客
                    //                str = GameDoc.StrLib[287];
                    //            }
                    //            else if (isHoliday())
                    //            {
                    //                //身份为未成年 节日
                    //                //str = " 未成年人法定节假日每日累积3个小时";
                    //                str = GameDoc.StrLib[278];
                    //            }
                    //            else
                    //            {
                    //                //身份为未成年,这里就不用处理法定节日的提示
                    //                str = GameDoc.StrLib[286];// str = "您当前的身份为未成年，每日只能游戏1.5小时，请注意休息";
                    //            }
                    //        }
                    //        break;
                    //}
                    SystemMessageBox.Invoke(GameDoc.StrLib[333], str, SystemMessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                    { GameDocument.Instance.ResetToLoginview(); });
                }
            }
            else
            {
                SystemMessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[(int)response.RetCode.RetCode_ + CommonTools.RetCodeBase], SystemMessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                { GameDocument.Instance.ResetToLoginview(); });
            }
        }

        [MessageHandler(MessageId.SC_Tips)]
        void scTips(SC_Tips response)
        {
            TipsView.ShowTipsView(response.Msg);
        }




        [MessageHandler(MessageId.SC_RefreshPlayerLv)]
        void scRefreshPlayerLv(SC_RefreshPlayerLv response)
        {
            if (null != response)
            {
                var oldLevel = sC_PlayerBaseInfo.Level;
                if (response.NewLevel > oldLevel)
                {
                    LevelUpList.Add(oldLevel);
                    LevelUpList.Add(response.NewLevel);
                }
                foreach (var item in response.AddFunctions)
                {
                    var Config = FindFuctionConfigById(item);
                    if (Config != null && Config.iseffect)
                    {
                        UnLockFunctions.Add(Config.id);
                    }
                    FunctionOpenAction?.Invoke(item);
                    if (GameDoc.FunctionUnLockHashs.Contains(item))
                    {
                        var it = GameDoc.GetFunctionUnLock(item);
                        if (it.Type == item)
                            it.OnUnLockFunction();
                    }
                    sC_PlayerBaseInfo.UnlockFunctions.Add(item);
                }
                //for (int i = sC_PlayerBaseInfo.Level; i <= response.NewLevel; i++)
                //{
                //    if (i > sC_PlayerBaseInfo.Level)
                //    {
                //        foreach (var item in GameDocument.Instance.PlayerManager.OpenLvConfig.ToList())
                //        {
                //            if (item.unlocktype==1 && item.unlockneed == i)
                //            {
                //                if (item.iseffect)
                //                {
                //                    UnLockFunctions.Add(item.id);
                //                }
                //                var functionType = (EnumFunction)item.id;
                //                FunctionOpenAction?.Invoke(functionType);
                //                if (GameDoc.FunctionUnLockHashs.Contains(functionType))
                //                {
                //                    var it = GameDoc.GetFunctionUnLock(functionType);
                //                    if (it.Type == functionType)
                //                        it.OnUnLockFunction();
                //                }
                //            }
                //        }
                //    }
                //}
                ShowLevelUpView(response.AddFunctions);
                SDKManager.SubmitSDKData(new CommonSDKSubmitData()
                {
                    PlayerCreateTimestampInMilli = CommonTools.DateTimeToTimestamp(CommonTools.ServerTime),
                    PlayerLevel = sC_PlayerBaseInfo.Level,
                    PlayerName = sC_PlayerBaseInfo.PlayerName,
                    ServerId = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverIndex : "0",
                    ServerName = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverName : "",
                    UserId = GameDoc.LoginManager.accountInfo.UserId
                });
                sC_PlayerBaseInfo.Exp = response.NewExp;
                sC_PlayerBaseInfo.Level = response.NewLevel;

                OnLevelUpdate?.Invoke();
                GameDoc.BossTowerManager.NewUnLock(oldLevel);
            }
        }
        public async void CSPlayerSkillLvUp(int id, bool isLvUpMax)
        {
            var response = await MessageSendHelper.CsPlayerskilllvup(new CS_PlayerSkillLvUp() { LvUpMax = isLvUpMax, SkillId = id });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async ETTask<PlayerTeamInfo> ClaimPlayerTeamInfo(string idx)
        {
            var response = await MessageSendHelper.CsClaimplayerteaminfo(new CS_ClaimPlayerTeamInfo() { PlayerIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return response.TeamInfo;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return null;
            }
        }

        [MessageHandler(MessageId.SC_UpdateSkill)]
        public void SC_UpdateSkill(SC_UpdateSkill respones)
        {
            var skillItem = FindSkillByID(respones.SkillId);
            if (skillItem != null)
            {
                skillItem.SkillLv = respones.SkillLv;
            }
            else
            {
                sC_PlayerBaseInfo.SkillList.Add(new PlayerSkill() { SkillCfgId = respones.SkillId, SkillLv = respones.SkillLv });
            }
            PlayerSkillLvlUpdate?.Invoke(respones.SkillId, respones.SkillLv);
        }
        const string playerSkillFromatKey = "{0},{1}";
        public PlayerSkillConfig GetPlayerSkillConfig(int id, int lvl)
        {
            var playerSkillConfigs = PlayerSkillConfigs["key"][string.Format(playerSkillFromatKey, id, lvl)];
            if (playerSkillConfigs == null)
            {
                Debug.LogError($"not find id: {id} lvl:{lvl} in PlayerSkillConfig");
                playerSkillConfigs = new PlayerSkillConfig();
            }
            return playerSkillConfigs;
        }
        public List<PlayerSkillConfig> GetPlayerSkillConfigs(int id)
        {
            return SkillLvlsDic[id];
        }
        public PlayerSkill FindSkillByID(int cfgId)
        {
            return sC_PlayerBaseInfo.SkillList.FirstOrDefault((it) => it.SkillCfgId == cfgId);
        }
        public int GetSkillLvl(int cfgId)
        {
            var skillItem = FindSkillByID(cfgId);
            return skillItem == null ? 1 : skillItem.SkillLv;
        }

        private void InitPlayerSkillConfig()
        {
            foreach (PlayerSkillConfig it in PlayerSkillConfigs)
            {
                if (!SkillLvlsDic.ContainsKey(it.skillid))
                {
                    SkillLvlsDic.Add(it.skillid, new List<PlayerSkillConfig>());
                }
                SkillLvlsDic[it.skillid].Add(it);
            }
        }

        public string GetStringMasterRes(string res)
        {
            if (string.IsNullOrEmpty(res))
                return res;
            if (res.EndsWith(CommonTools.sexExt0) ||
                res.EndsWith(CommonTools.sexExt1))
            {
                res = res.Replace(CommonTools.sexExt0, string.Empty).Replace(CommonTools.sexExt1, string.Empty);
                res = $"{res}Sex_{Sex}";
            }
            return res;
        }
        /// <summary>
        /// 任务技能是否解锁
        /// </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public bool IsPlayerSkillUnLock(int skillId)
        {
            var lockCfg = GameDocument.Instance.PlayerManager.GetPlayerSkillConfig(skillId, 1);
            bool isLock = lockCfg.playerlv > GameDocument.Instance.PlayerManager.PlayerLv;
            return !isLock;
        }

        public async void ShowLevelUpView(RepeatedField<EnumFunction> EnumFunction)
        {
            var fightView = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
            var isHide = fightView == null || fightView != null && fightView.UIState == UIObject.EnumViewState.Hidden;
            {
                List<ShowFunctionInfo> openinfoList = new List<ShowFunctionInfo>();
                List<FunctionOpenLvConfig> openFunction = new List<FunctionOpenLvConfig>();
                foreach (var item in EnumFunction)
                {
                    var Config = FindFuctionConfigById(item);
                    if (Config != null && !string.IsNullOrEmpty(Config.res))
                    {
                        openFunction.Add(Config);
                        openinfoList.Add(new ShowFunctionInfo() { Name = Config.functionname, Desc = GameDoc.StrLib[Config.desc], Icon = Config.res });
                    }
                }
                if (LevelUpList.Count == 2)
                {
                    var oldlevel = LevelUpList[0];
                    var newlevel = LevelUpList[1];

                    var OpenLvConfig = GameDocument.Instance.ExcelLoader.GetExcelData<FunctionOpenLvConfig>();

                    if (isHide)
                    {
                        GameDoc.UIManager.ShowWindowWithSequence<LevelUpView>((obj) => { (obj as LevelUpView).SetLevel(newlevel); });
                    }
                    else
                    {
                        GameDoc.MainLineManager.AddFunctionToShowUISequence(() =>
                        {
                            var view = GameDoc.UIManager.ShowUI<LevelUpView>();
                            view.SetLevel(newlevel);
                            return view;
                        });
                    }

                    if (GameDoc.GameConfig.loginpoplevellimit > oldlevel && GameDoc.GameConfig.loginpoplevellimit <= newlevel)
                    {
                        if (GameDoc.CumuSignInManager.CanSign)
                        {
                            GameDoc.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.CumuSignInActivity);
                        }
                    }
                    LevelUpList.Clear();
                }
                #region openFunction
                foreach (var item in openFunction)
                {
                    if (isHide)
                    {
                        GameDocument.Instance.UIManager.ShowWindowWithSequence<FunctionOpenView>((obj) => { (obj as FunctionOpenView).SetData(item); });
                    }
                    else
                    {
                        GameDoc.MainLineManager.AddFunctionToShowUISequence(() =>
                        {
                            var view = GameDoc.UIManager.ShowUI<FunctionOpenView>();
                            view.SetData(item);
                            return view;
                        });
                    }
                }
                #endregion
            }
        }
        /// <summary>
        /// 额外战力加成
        /// </summary>
        public long ExtraBonusFight { get; private set; }
        /// <summary>
        /// 额外属性加成
        /// </summary>
        public Dictionary<int, double> ExtraBonusProperties { get; private set; } = new Dictionary<int, double>();
        [MessageHandler(MessageId.SC_GlobalAddition)]
        void OnGlobalAddition(SC_GlobalAddition notify)
        {
            ExtraBonusFight = notify.PetAbility;
            for (int i = 0; i < notify.PropertyKey.count; i++)
            {
                int key = notify.PropertyKey[i];
                if (!ExtraBonusProperties.ContainsKey(key))
                {
                    ExtraBonusProperties.Add(key, 0);
                }
                ExtraBonusProperties[key] = notify.PropertyValue[i];
            }
        }
        public event System.Action TitleUpdateAction;
        [MessageHandler(MessageId.SC_UpdateTitle)]
        void OnUpdateTitle(SC_UpdateTitle notify)
        {
            sC_PlayerBaseInfo.TitleId = notify.NewTitleId;
            TitleUpdateAction?.Invoke();
        }
        public event System.Action ArenaLvUpdateAction;
        [MessageHandler(MessageId.SC_CrossArenaLvUpdate)]
        public void OnSC_CrossArenaLvUpdate(SC_CrossArenaLvUpdate msg)
        {
            int last = GameDoc.ContestArenaManager.LvGrade;
            GameDoc.ContestArenaManager.LvGrade = msg.HonorLv;
            if (last < GameDoc.ContestArenaManager.LvGrade)
            {
                GameDoc.UIManager.ShowUI<ContestArenaHonorLvlUpView>();
            }
            ArenaLvUpdateAction?.Invoke();
        }
        public override void Reset()
        {
            isMainLineShow = true;
            MainLinePosX = 0;
            EndRotatoin = Vector3.zero;
            UnLockFunctions.Clear();
            LevelUpList.Clear();
            ExtraBonusFight = 0;
            ExtraBonusProperties.Clear();

        }

    }
    public class ShowFunctionInfo
    {
        public int Level;
        public int Name;
        public string Desc;
        public string Icon;
    }
    public class ChallengData
    {
        private string playerIdx_ = string.Empty;
        private int shortId_;
        private string playerName_ = string.Empty;
        private int playerLv_;
        private int avatarId_;
        private int vipLv_;
        private long fightingCapacity_;
        private List<IPetDisplay> pets;
        private int avatarBorder_;
        private int avatarBorderRank_;
        private int titleId_;
        private long ability_;
        private PlayerTeamInfo teamInfo;
        private bool isSelf;

        public string PlayerIdx { get => playerIdx_; }
        public int ShortId { get => shortId_; }
        public string PlayerName { get => playerName_; }
        public int PlayerLv { get => playerLv_; }
        public int AvatarId { get => avatarId_; }
        public int VipLv { get => vipLv_; }
        public long FightingCapacity { get => fightingCapacity_; }
        public int AvatarBorder { get => avatarBorder_; }
        public int AvatarBorderRank { get => avatarBorderRank_; }
        public int TitleId { get => titleId_; }
        public List<IPetDisplay> Pets { get => pets; }
        public long Ability { get => ability_; }
        public bool IsSelf { get => isSelf; }

        public ChallengData(PlayerManager player, int avatarBorderRank)
        {
            isSelf = true;
            teamInfo = null;
            pets = new List<IPetDisplay>();
            playerIdx_ = player.PlayerId;
            shortId_ = player.PlayerShortId;
            playerName_ = player.PlayerName;
            playerLv_ = player.PlayerLv;
            avatarId_ = player.AvatarId;
            vipLv_ = player.VipLevel;
            fightingCapacity_ = player.TotalAbility;
            avatarBorder_ = player.AvatarBorderId;
            avatarBorderRank_ = avatarBorderRank;
            titleId_ = player.PlayerTitle;
        }

        public ChallengData(RecentPassed queryPlayerInfo, PlayerTeamInfo mTeamInfo)
        {
            isSelf = false;
            pets = new List<IPetDisplay>();
            teamInfo = mTeamInfo;
            foreach (var item in teamInfo.Pets)
            {
                pets.Add(new PetDisplay(item.PetCfgId, item.PetLevel, item.PetRarity, item.Awake, item.EvolveLv, item.PetId, item.Ability));
                ability_ += item.Ability;
            }
            playerIdx_ = queryPlayerInfo.PlayerIdx;
            shortId_ = queryPlayerInfo.ShortId;
            playerName_ = queryPlayerInfo.PlayerName;
            playerLv_ = queryPlayerInfo.PlayerLv;
            avatarId_ = queryPlayerInfo.AvatarId;
            vipLv_ = queryPlayerInfo.VipLv;
            fightingCapacity_ = queryPlayerInfo.TotalAbility;
            avatarBorder_ = queryPlayerInfo.AvatarBorder;
            avatarBorderRank_ = queryPlayerInfo.AvatarBorderRank;
            titleId_ = queryPlayerInfo.TitleId;
        }
    }
}

