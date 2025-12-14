using ETHotfix.Proto;
using ETModel;
using Excel;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class RewardView
    {
        /// <summary>
        /// 有品质的宠物解析 除以该数即为品质，余数即为宠物id
        /// </summary>
        public const int PetRarityIdAnalyticNumber = 100000;
        #region BaseData
        public RewardTypeEnum Type { get; private set; }
        public int Id { get; set; }
        public long Num { get; set; }
        #endregion

        #region DetailData
        DetailData m_detail;
        private string overrideName = null;
        public string Icon { get => m_detail.Icon; set => m_detail.Icon = value; }
        public int NameId
        {
            get { return m_detail.NameId; }
            set { m_detail.NameId = value; }
        }
        /// <summary> 如果调用了OverrideName,这里返回OverrideName时传入的字符串，否则返回NameId对应的字符串 </summary>
        public string Name
        {
            get
            {
                if (string.IsNullOrEmpty(overrideName)) return GameDocument.Instance.StrLib[NameId];
                else return overrideName;
            }
        }
        public string Desc { get => m_detail.Desc; set => m_detail.Desc = value; }
        public int TipId => m_detail.TipId;
        public int TipTitleId => m_detail.TipTitleId;
        public int Quality { get => m_detail.Quality; set => m_detail.Quality = value; }
        public bool IsMistTreasureBox => m_detail.IsMistTreasureBox;
        public bool IsShowTreasure => m_detail.IsShowTreasure;
        #endregion

        /// <summary> 部分RewardType需要补充额外的信息 </summary>
        public object ExtraParameter;

        public IdentityDefine Identity => new IdentityDefine { RewardId = Id, Type = Type };

        public void OverrideName(string name)
        {
            overrideName = name;
        }

        private int AnalyticId(int id)
        {
            if (Type == RewardTypeEnum.RtePet)
            {
                if (id > PetRarityIdAnalyticNumber)
                {
                    Id = id % PetRarityIdAnalyticNumber;//重置宠物id
                    return id / PetRarityIdAnalyticNumber;//宠物品质
                }
            }
            return 0;
        }

        public void SetView(RewardTypeEnum type, int id, long number)
        {
            Type = type;
            Id = id;
            Num = number;
            var parameter = AnalyticId(id);

            m_detail = GetDetailData(type, id, parameter);
        }
        public void SetView(List<int> cfg)
        {
            SetView((RewardTypeEnum)cfg[0], cfg[1], cfg[2]);
        }
        public void SetView(List<long> cfg)
        {
            SetView((RewardTypeEnum)cfg[0], (int)cfg[1], cfg[2]);
        }

        public void SetView(int type, int id, int number)
        {
            SetView((RewardTypeEnum)type, id, number);
        }

        public RewardView(RewardTypeEnum type, int id, long number)
        {
            SetView(type, id, number);
        }

        public RewardView(List<int> cfg) : this((RewardTypeEnum)cfg[0], cfg[1], cfg[2]) { }

        public RewardView(int type, int id, int number) : this((RewardTypeEnum)type, id, number) { }

        public RewardView(Vector2Int vector, int number) : this((RewardTypeEnum)vector.x, vector.y, number) { }
        public RewardView(Reward data)
            : this(
                  data != null ? data.RewardType : 0,
                  data != null ? data.Id : 0,
                  data != null ? data.Count : 0
                  )
        { }

        public RewardView(Consume data)
          : this(
                data != null ? data.RewardType : 0,
                data != null ? data.Id : 0,
                data != null ? data.Count : 0
                )
        { }


        public RewardView(TheWarItem data)
           : this(
                RewardTypeEnum.RteTheWarItem,
                data != null ? data.CfgId : 0,
                0
                )
        { }

        public RewardView(WarReward rawData)
        {
            Type = rawData.RewardType == ETModel.Proto.TheWarResourceType.TwrtWarItem ? RewardTypeEnum.RteTheWarItem : RewardTypeEnum.RteNull;
            Id = rawData.RewardId;
            Num = rawData.RewardCount;
            m_detail = GetDetailDataByWarReward(rawData);
        }

        public RewardView(RewardTypeEnum type, int id, long number, object oExtraParameter)
        {
            Type = type;
            Id = id;
            Num = number;
            ExtraParameter = oExtraParameter;
            m_detail = GetDetailDataByGem(Id, ExtraParameter);
        }
        public RewardView(int theWarStamia)
        {
            Type = RewardTypeEnum.RteNull;
            Id = 0;
            Num = theWarStamia;
            m_detail = GetDetailDataByWarStamia();
        }
        public RewardView(IPetDisplay petInfo)
        {
            Type = RewardTypeEnum.RtePet;
            Id = petInfo.Id;
            ExtraParameter = petInfo;
            m_detail = GetDetailData(Type, Id);
        }
        /// <summary>
        /// 返回的数据不能直接用于函数传参 如：Func(GetDetailData(x,y)),这样ilruntiem 会报错
        /// </summary>
        /// <param name="type"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static DetailData GetDetailData(RewardTypeEnum type, int Id, int parameter = 0)
        {
            DetailData res = new DetailData();
            switch (type)
            {
                case RewardTypeEnum.RteNull:
                    break;
                case RewardTypeEnum.RteGold:
                    {
                        res.Icon = UISpriteLoader.Item._icon_moshi;
                        res.NameId = ResUtil.GetResNameId(type);
                        var tip = TipUtil.GetTip(TipConfigName.jinbi);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[res.TipId];
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteCoupon:
                    {
                        res.Icon = UISpriteLoader.Item._icon_dianjuan;
                        res.NameId = ResUtil.GetResNameId(type);
                        var tip = TipUtil.GetTip(TipConfigName.mojing);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[res.TipId];
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteDiamond:
                    {
                        res.Icon = UISpriteLoader.Item._common_huobi_zuanshi;
                        res.NameId = ResUtil.GetResNameId(type);
                        var tip = TipUtil.GetTip(TipConfigName.moshi);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[res.TipId];
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteItem:
                case RewardTypeEnum.RteTrain:
                    {
                        var config = GameDocument.Instance.BagManager.GetBagItemConfigById(Id);
                        if (config != null)
                        {
                            res.Icon = config.icon;
                            res.NameId = config.name;
                            res.TipTitleId = config.name;
                            res.TipId = config.tips;
                            res.Quality = config.quality;
                            res.IsMistTreasureBox = BagItem.CheckMistTreasureBox(config);
                            res.IsShowTreasure = config.isshowtreasurechest;
                            res.Desc = GameDocument.Instance.StrLib[config.desc_tips];
                        }
                    }
                    break;
                case RewardTypeEnum.RtePetFragment:
                    {
                        var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(Id);
                        if (config != null)
                        {
                            res.Icon = config.icon1;
                            res.NameId = config.name;
                            res.TipTitleId = config.name;
                            res.TipId = config.desc_tips;
                            res.Quality = config.debrisrarity;
                            res.Desc = GameDocument.Instance.StrLib[config.desc_tips];
                        }
                    }
                    break;
                case RewardTypeEnum.RteRune:
                    {
                        var config = GameDocument.Instance.RuneManager.PetRuneBaseFindId(Id);
                        if (config != null)
                        {
                            res.Icon = config.runeicon;
                            res.NameId = config.runename;
                            res.Quality = config.runerarity;
                            res.TipTitleId = config.runename;
                            res.TipId = config.desc;
                            res.Desc = GameDocument.Instance.StrLib[config.desc];
                        }
                    }
                    break;
                case RewardTypeEnum.RtePet:
                    {
                        int petId = Id;
                        int rairty = parameter;
                        if (Id > PetRarityIdAnalyticNumber)
                        {
                            petId = Id % PetRarityIdAnalyticNumber;
                            rairty = Id / PetRarityIdAnalyticNumber;
                        }
                        var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(petId);
                        if (config != null)
                        {
                            res.Icon = config.petres;
                            res.NameId = config.petname;
                            if (rairty > 0)
                            {
                                res.Quality = rairty;
                            }
                            else
                            {
                                res.Quality = config.startrarity;
                            }
                        }
                    }
                    break;
                case RewardTypeEnum.RteAvatar:
                    {
                        var config = GameDocument.Instance.PlayerManager.FindAvatarConfigById(Id);
                        if (config != null)
                        {
                            res.Icon = config.icon;
                            res.NameId = config.id;
                            res.Quality = GetCustomQuality((int)type);
                        }
                    }
                    break;
                case RewardTypeEnum.RteExp:
                    {
                        res.Icon = UISpriteLoader.Item._common_icon_exp;
                        res.NameId = 912;
                        var tip = TipUtil.GetTip(TipConfigName.wanjiajingyan);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[tip.tip];
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteVipexp:
                    {
                        res.Icon = UISpriteLoader.Item._common_icon_exp;
                        res.NameId = 1183;
                        var tip = TipUtil.GetTip(TipConfigName.VIPJjingyan);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteAvatarBorder:
                    {
                        var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][Id];
                        if (config != null)
                        {
                            res.Icon = config.borderres;
                            res.NameId = config.title;
                            res.Quality = config.rarity;
                            res.TipTitleId = config.title;
                            res.TipId = config.desc;
                        }
                    }
                    break;
                case RewardTypeEnum.RteVoidStone:
                    {
                        //var config = GameDocument.Instance.PetViewManager.FindVoidStoneConfig(Id);
                        //if (config != null)
                        //{
                        //    res.Icon = config.icon;
                        //    res.NameId = config.name;
                        //    res.Quality = config.rarity;
                        //    res.TipTitleId = config.name;
                        //    res.TipId = config.desc;
                        //}
                    }
                    break;
                case RewardTypeEnum.RteTheWarItem:
                    {
                        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<TheWarItemConfig>()["itemid"][Id];
                        if (conf != null)
                        {
                            res.Icon = conf.icon;
                            res.NameId = conf.name;
                            res.Quality = conf.quality;
                            res.TipId = conf.name;
                        }
                    }
                    break;
                case RewardTypeEnum.RteGem:
                    {
                        var config = GameDocument.Instance.PetGemManager.FindPetGemConfigById(Id);
                        if (config != null)
                        {
                            var nameConfig = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{config.rarity}{config.gemtype}");
                            res.Icon = nameConfig != null ? nameConfig.icon : string.Empty;
                            res.NameId = nameConfig != null ? nameConfig.name : 0;
                            res.Quality = config.rarity_hight;
                            res.Desc = nameConfig != null ? GameDocument.Instance.StrLib[nameConfig.desc] : string.Empty;
                            res.TipTitleId = nameConfig != null ? nameConfig.name : 0;
                            res.TipId = nameConfig != null ? nameConfig.desc : 0;
                        }
                    }
                    break;
                case RewardTypeEnum.RteHolyWater:
                    {
                        res.Icon = TheWarUtils.GetIcon(SupportIncomingTypeEnum.HolyWater);
                        res.NameId = ResUtil.GetResNameId(type);
                        var tip = TipUtil.GetTip(TipConfigName.shengshui);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[res.TipId];
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteApocalypseBlessing:
                    {
                        res.NameId = ResUtil.GetResNameId(type);
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteMineExp:
                    {
                        res.Icon = UISpriteLoader.MinecraftTipView._icon_kuangqujingyan;
                        var tip = TipUtil.GetTip(TipConfigName.kuangqujingyan);
                        if (tip != null)
                        {
                            res.NameId = tip.title;
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RtePointInstance:
                    {
                        res.Icon = UISpriteLoader.Activity._common_icon_jifen;
                        var tip = TipUtil.GetTip(TipConfigName.jifen);
                        if (tip != null)
                        {
                            res.NameId = tip.title;
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                        }
                        res.Quality = GetCustomQuality((int)type);
                    }
                    break;
                case RewardTypeEnum.RteMonthCard:
                    {
                        var config = GameDocument.Instance.MonthlyCardManager.GetMothlyCardCfg(Id);
                        if (config != null)
                        {
                            res.Icon = config.icon;
                            res.NameId = config.name;
                            res.TipTitleId = config.name;
                            res.TipId = config.tips;
                            res.Quality = config.quality;
                            res.Desc = GameDocument.Instance.StrLib[config.desc_tips];
                        }
                    }
                    break;
                case RewardTypeEnum.RteAdvancedFeats:
                    {
                        //var config = GameDocument.Instance.MonthlyCardManager.GetMothlyCardCfg(Id);
                        //if (config != null)
                        //{
                        //    res.Icon = config.icon;
                        //    res.NameId = config.name;
                        //    res.TipTitleId = config.name;
                        //    res.TipId = config.tips;
                        //    res.Quality = config.quality;
                        //    res.Desc = GameDocument.Instance.StrLib[config.desc_tips];
                        //}
                        var config = GameDocument.Instance.BagManager.GetBagItemConfigById((int)ItemIDEnum.AdvancedFeats);
                        if (config != null)
                        {
                            res.Icon = config.icon;
                            res.NameId = config.name;
                            res.TipTitleId = config.name;
                            res.TipId = config.tips;
                            res.Quality = config.quality;
                            res.IsMistTreasureBox = BagItem.CheckMistTreasureBox(config);
                            res.IsShowTreasure = config.isshowtreasurechest;
                            res.Desc = GameDocument.Instance.StrLib[config.desc_tips];
                        }
                    }
                    break;
                case RewardTypeEnum.RteNewTitleSystem:
                    {
                        var config = GameDocument.Instance.TitleManager.GetTitleCfg(Id);
                        if (config != null)
                        {
                            res.Icon = config.itemicon;
                            res.NameId = config.name;
                            res.TipTitleId = config.name;
                            res.TipId = config.tip;
                            res.Quality = config.quality;
                            res.Desc = GameDocument.Instance.StrLib[config.tip];
                        }
                    }
                    break;
                case RewardTypeEnum.RteInscription:
                    {
                        var config = GameDocument.Instance.PetGemInscriptionManager.FindPetGemInscriptionCfgById(Id);
                        if (config != null)
                        {
                            res.Icon = config.icon;
                            res.NameId = config.name;
                            res.Quality = config.rarity;
                            res.Desc = GameDocument.Instance.StrLib[config.desc];
                            res.TipTitleId = config.name;
                            res.TipId = config.desc;
                        }
                    }
                    break;
                case RewardTypeEnum.RteMistMoveEffect:
                    {
                        var config = GameDocument.Instance.MistMoveEffectManager.GetEffectById(Id);
                        if (config != null)
                        {
                            res.NameId = config.name;
                            res.Desc = GameDocument.Instance.StrLib[config.description];
                        }
                    }
                    break;
                default:
                    var cfg = GetRewardTypeConfig((int)type);
                    if (cfg == null)
                    {
                        Debug.LogError($"{type} 未在RewardTypeConfig里配置");
                    }
                    else
                    {
                        res.Icon = cfg.icon;
                        res.NameId = cfg.name;
                        var tip = TipUtil.GetTip(cfg.tipid);
                        if (tip != null)
                        {
                            res.TipTitleId = tip.title;
                            res.TipId = tip.tip;
                            res.Desc = GameDocument.Instance.StrLib[res.TipId];
                        }
                        res.Quality = GetCustomQuality((int)type); ;
                    }
                    break;
            }
            return res;
        }

        public static int GetRewardQuality(RewardTypeEnum typeEnum, int id)
        {
            int type = (int)typeEnum;
            switch (typeEnum)
            {
                case RewardTypeEnum.RteItem:
                case RewardTypeEnum.RteTrain:
                    {
                        var config = GameDocument.Instance.BagManager.GetBagItemConfigById(id);
                        if (config != null)
                        {
                            return config.quality;
                        }
                    }
                    break;
                case RewardTypeEnum.RtePetFragment:
                    {
                        var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(id);
                        if (config != null)
                        {
                            return config.debrisrarity;
                        }
                    }
                    break;
                case RewardTypeEnum.RteRune:
                    {
                        var config = GameDocument.Instance.RuneManager.PetRuneBaseFindId(id);
                        if (config != null)
                        {
                            return config.runerarity;
                        }
                    }
                    break;
                case RewardTypeEnum.RtePet:
                    {
                        var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(id);
                        if (config != null)
                        {
                            return config.startrarity;
                        }
                    }
                    break;
                case RewardTypeEnum.RteAvatarBorder:
                    {
                        var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][id];
                        if (config != null)
                        {
                            return config.rarity;
                        }
                    }
                    break;
                case RewardTypeEnum.RteVoidStone:
                    //{
                    //    var config = GameDocument.Instance.PetViewManager.FindVoidStoneConfig(id);
                    //    if (config != null)
                    //    {
                    //        return config.rarity;
                    //    }
                    //}
                    break;
                case RewardTypeEnum.RteTheWarItem:
                    {
                        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<TheWarItemConfig>()["itemid"][id];
                        if (conf != null)
                        {
                            return conf.quality;
                        }
                    }
                    break;
                case RewardTypeEnum.RteGem:
                    {
                        var config = GameDocument.Instance.PetGemManager.FindPetGemConfigById(id);
                        if (config != null)
                        {
                            return config.rarity_hight;
                        }
                    }
                    break;
            }
            return GetCustomQuality(type);
        }

        static DetailData GetDetailDataByWarStamia()
        {
            DetailData res = new DetailData();
            res.Icon = UISpriteLoader.UIBase2._yz_icon_tili;
            res.NameId = 3960;
            res.Quality = 1;
            res.TipTitleId = 3960;
            res.TipId = 3961;
            return res;
        }


        static DetailData GetDetailDataByGem(int Id, object extraParameter)
        {
            DetailData res = new DetailData();
            var config = GameDocument.Instance.PetGemManager.FindPetGemConfigById(Id);
            if (config != null)
            {
                var nameConfig = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{config.rarity}{config.gemtype}");
                if (extraParameter is PetGemInfoExtraParameter extraparameter && extraparameter.isTemp)
                {
                    res.Icon = nameConfig != null ? nameConfig.universalicon : string.Empty;
                    res.NameId = nameConfig != null ? nameConfig.universalname : 0;
                    res.Quality = config.rarity_hight;
                    res.Desc = nameConfig != null ? GameDocument.Instance.StrLib[nameConfig.universaldesc] : string.Empty;
                    res.TipTitleId = nameConfig != null ? nameConfig.universalname : 0;
                    res.TipId = nameConfig != null ? nameConfig.universaldesc : 0;
                }
                else
                {
                    res.Icon = nameConfig != null ? nameConfig.icon : string.Empty;
                    res.NameId = nameConfig != null ? nameConfig.name : 0;
                    res.Quality = config.rarity_hight;
                    res.Desc = nameConfig != null ? GameDocument.Instance.StrLib[nameConfig.desc] : string.Empty;
                    res.TipTitleId = nameConfig != null ? nameConfig.name : 0;
                    res.TipId = nameConfig != null ? nameConfig.desc : 0;
                }

            }
            return res;
        }

        public static DetailData GetDetailDataByWarReward(WarReward warReward)
        {
            DetailData res = new DetailData();
            switch (warReward.RewardType)
            {
                case ETModel.Proto.TheWarResourceType.TwrtWarGold:
                    res.Icon = UISpriteLoader.TheWarView._yz_icon_huobi;
                    res.NameId = 3964;
                    res.Quality = 3;
                    res.TipTitleId = 3964;
                    res.TipId = 3965;
                    break;
                case ETModel.Proto.TheWarResourceType.TwrtWarDoorPoint:
                    res.Icon = UISpriteLoader.TheWarView._yz_icon_shuijing;
                    res.NameId = 3476;
                    res.Quality = 5;
                    res.TipTitleId = 3476;
                    res.TipId = 3981;
                    break;
                case ETModel.Proto.TheWarResourceType.TwrtWarItem:
                    res = GetDetailData(RewardTypeEnum.RteTheWarItem, warReward.RewardId);
                    break;
                case ETModel.Proto.TheWarResourceType.TwrtWarHolyWater:
                    res = GetDetailData(RewardTypeEnum.RteHolyWater, 0);
                    break;
            }

            return res;
        }

        public static int GetCustomQuality(int rewardType)
        {
            if (OtherRarityConfig.TryGetValue(rewardType, out var cfg))
            {
                return cfg.rarity;
            }
            return 1;
        }

        /// <summary>
        /// 根据指定type,获得玩家拥有的资源
        /// <para>
        /// (宠物类型返回PetInfo,符文类型返回PetRuneInfo,其余返回RewardView)
        /// </para>
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static List<object> GetPlayerOwnerReward(RewardTypeEnum type)
        {
            List<object> res = new List<object>();
            switch (type)
            {
                case RewardTypeEnum.RteDiamond:
                    res.Add(new RewardView(type, 0, GameDocument.Instance.PlayerManager.Diamond));
                    break;
                case RewardTypeEnum.RteGold:
                    res.Add(new RewardView(type, 0, GameDocument.Instance.PlayerManager.Gold));
                    break;
                case RewardTypeEnum.RteItem:
                case RewardTypeEnum.RteTrain:
                    foreach (var item in GameDocument.Instance.BagManager.BagItems)
                    {
                        res.Add(new RewardView(type, item.ConfigItem.id, item.Num));
                    }
                    break;
                case RewardTypeEnum.RtePet:
                    foreach (var pet in GameDocument.Instance.PetViewManager.PetDataInfoDic)
                    {
                        res.Add(pet);
                    }
                    break;
                case RewardTypeEnum.RtePetFragment:
                    foreach (var fragment in GameDocument.Instance.PetViewManager.PetDebrisInfoDic)
                    {
                        res.Add(new RewardView(type, fragment.Value.petDebrisConfig.id, fragment.Value.petDebrisProto.Number));
                    }
                    break;
                case RewardTypeEnum.RteRune:
                    foreach (var rune in GameDocument.Instance.RuneManager.PetRuneInfo)
                    {
                        res.Add(rune);
                    }
                    break;
            }

            return res;
        }

        public struct DetailData
        {
            public string Icon;
            public int NameId;
            public string Desc;
            public int TipId;
            public int TipTitleId;
            public int Quality;
            public bool IsMistTreasureBox;
            public bool IsShowTreasure;
        }

        public struct IdentityDefine
        {
            private static readonly string FORMAT = "{0}:{1}";

            public RewardTypeEnum Type;
            public int RewardId;

            public override int GetHashCode()
            {
                return ToString().GetHashCode();
            }

            public override bool Equals(object obj)
            {
                if (obj is IdentityDefine iden)
                {
                    return Type == iden.Type && RewardId == iden.RewardId;
                }

                return false;
            }

            public override string ToString()
            {
                return string.Format(FORMAT, Type, RewardId);
            }
        }
        static Dictionary<int, RewardTypeConfig> rewardTypeCfg;
        static public Dictionary<int, RewardTypeConfig> RewardTypeCfg
        {
            get
            {
                if (rewardTypeCfg == null)
                {
                    rewardTypeCfg = new Dictionary<int, RewardTypeConfig>();
                    var list = GameDocument.Instance.ExcelLoader.GetExcelData<RewardTypeConfig>();
                    foreach (RewardTypeConfig item in list)
                    {
                        rewardTypeCfg.Add(item.id, item);
                    }
                }
                return rewardTypeCfg;
            }
        }
        public static RewardTypeConfig GetRewardTypeConfig(int rewardType)
        {
            if (RewardTypeCfg.TryGetValue(rewardType, out var value))
            {
                return value;
            }
            return null;
        }

        static Dictionary<int, OtherRarityConfig> otherRarityConfig;
        static public Dictionary<int, OtherRarityConfig> OtherRarityConfig
        {
            get
            {
                if (otherRarityConfig == null)
                {
                    otherRarityConfig = new Dictionary<int, OtherRarityConfig>();
                    var list = GameDocument.Instance.ExcelLoader.GetExcelData<OtherRarityConfig>();
                    foreach (OtherRarityConfig item in list)
                    {
                        otherRarityConfig.Add(item.id, item);
                    }
                }
                return otherRarityConfig;
            }
        }
    }
    public struct RewardDetailData
    {

    }
}
