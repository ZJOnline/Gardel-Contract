
using Excel;
using ExcelModelBase;

namespace FightLogic_Hotfix.Scripts.Core.Config
{
    public partial class LogicConfigManager
    {
        private static readonly object _lock = new object();

        private bool _isInit_Achievement_id;
        private DictionGetter<Achievement> _Achievement_id;
        public DictionGetter<Achievement> Achievement_id
        {
            get
            {
                if (!_isInit_Achievement_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Achievement_id)
                        {
                            _Achievement_id = GetExcelData<Achievement>()["id"];
                            _isInit_Achievement_id = true;
                        }
                    }
                }
                return _Achievement_id;
            }
        }


        private bool _isInit_ActivityBossConfig_id;
        private DictionGetter<ActivityBossConfig> _ActivityBossConfig_id;
        public DictionGetter<ActivityBossConfig> ActivityBossConfig_id
        {
            get
            {
                if (!_isInit_ActivityBossConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ActivityBossConfig_id)
                        {
                            _ActivityBossConfig_id = GetExcelData<ActivityBossConfig>()["id"];
                            _isInit_ActivityBossConfig_id = true;
                        }
                    }
                }
                return _ActivityBossConfig_id;
            }
        }


        private bool _isInit_ActivityBossGrowth_id;
        private DictionGetter<ActivityBossGrowth> _ActivityBossGrowth_id;
        public DictionGetter<ActivityBossGrowth> ActivityBossGrowth_id
        {
            get
            {
                if (!_isInit_ActivityBossGrowth_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ActivityBossGrowth_id)
                        {
                            _ActivityBossGrowth_id = GetExcelData<ActivityBossGrowth>()["id"];
                            _isInit_ActivityBossGrowth_id = true;
                        }
                    }
                }
                return _ActivityBossGrowth_id;
            }
        }


        private bool _isInit_ActivityBossRankingReward_id;
        private DictionGetter<ActivityBossRankingReward> _ActivityBossRankingReward_id;
        public DictionGetter<ActivityBossRankingReward> ActivityBossRankingReward_id
        {
            get
            {
                if (!_isInit_ActivityBossRankingReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ActivityBossRankingReward_id)
                        {
                            _ActivityBossRankingReward_id = GetExcelData<ActivityBossRankingReward>()["id"];
                            _isInit_ActivityBossRankingReward_id = true;
                        }
                    }
                }
                return _ActivityBossRankingReward_id;
            }
        }


        private bool _isInit_ActivityExtraConfig_id;
        private DictionGetter<ActivityExtraConfig> _ActivityExtraConfig_id;
        public DictionGetter<ActivityExtraConfig> ActivityExtraConfig_id
        {
            get
            {
                if (!_isInit_ActivityExtraConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ActivityExtraConfig_id)
                        {
                            _ActivityExtraConfig_id = GetExcelData<ActivityExtraConfig>()["id"];
                            _isInit_ActivityExtraConfig_id = true;
                        }
                    }
                }
                return _ActivityExtraConfig_id;
            }
        }


        private bool _isInit_AdsConfig_id;
        private DictionGetter<AdsConfig> _AdsConfig_id;
        public DictionGetter<AdsConfig> AdsConfig_id
        {
            get
            {
                if (!_isInit_AdsConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_AdsConfig_id)
                        {
                            _AdsConfig_id = GetExcelData<AdsConfig>()["id"];
                            _isInit_AdsConfig_id = true;
                        }
                    }
                }
                return _AdsConfig_id;
            }
        }


        private bool _isInit_AdvancedSoulConfig_itemid;
        private DictionGetter<AdvancedSoulConfig> _AdvancedSoulConfig_itemid;
        public DictionGetter<AdvancedSoulConfig> AdvancedSoulConfig_itemid
        {
            get
            {
                if (!_isInit_AdvancedSoulConfig_itemid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_AdvancedSoulConfig_itemid)
                        {
                            _AdvancedSoulConfig_itemid = GetExcelData<AdvancedSoulConfig>()["itemid"];
                            _isInit_AdvancedSoulConfig_itemid = true;
                        }
                    }
                }
                return _AdvancedSoulConfig_itemid;
            }
        }


        private bool _isInit_AllTeamConfig_teamtype;
        private DictionGetter<AllTeamConfig> _AllTeamConfig_teamtype;
        public DictionGetter<AllTeamConfig> AllTeamConfig_teamtype
        {
            get
            {
                if (!_isInit_AllTeamConfig_teamtype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_AllTeamConfig_teamtype)
                        {
                            _AllTeamConfig_teamtype = GetExcelData<AllTeamConfig>()["teamtype"];
                            _isInit_AllTeamConfig_teamtype = true;
                        }
                    }
                }
                return _AllTeamConfig_teamtype;
            }
        }


        private bool _isInit_AltarConfig_id;
        private DictionGetter<AltarConfig> _AltarConfig_id;
        public DictionGetter<AltarConfig> AltarConfig_id
        {
            get
            {
                if (!_isInit_AltarConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_AltarConfig_id)
                        {
                            _AltarConfig_id = GetExcelData<AltarConfig>()["id"];
                            _isInit_AltarConfig_id = true;
                        }
                    }
                }
                return _AltarConfig_id;
            }
        }


        private bool _isInit_ArenaConfig_id;
        private DictionGetter<ArenaConfig> _ArenaConfig_id;
        public DictionGetter<ArenaConfig> ArenaConfig_id
        {
            get
            {
                if (!_isInit_ArenaConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArenaConfig_id)
                        {
                            _ArenaConfig_id = GetExcelData<ArenaConfig>()["id"];
                            _isInit_ArenaConfig_id = true;
                        }
                    }
                }
                return _ArenaConfig_id;
            }
        }


        private bool _isInit_ArenaDan_id;
        private DictionGetter<ArenaDan> _ArenaDan_id;
        public DictionGetter<ArenaDan> ArenaDan_id
        {
            get
            {
                if (!_isInit_ArenaDan_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArenaDan_id)
                        {
                            _ArenaDan_id = GetExcelData<ArenaDan>()["id"];
                            _isInit_ArenaDan_id = true;
                        }
                    }
                }
                return _ArenaDan_id;
            }
        }


        private bool _isInit_ArenaLeague_id;
        private DictionGetter<ArenaLeague> _ArenaLeague_id;
        public DictionGetter<ArenaLeague> ArenaLeague_id
        {
            get
            {
                if (!_isInit_ArenaLeague_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArenaLeague_id)
                        {
                            _ArenaLeague_id = GetExcelData<ArenaLeague>()["id"];
                            _isInit_ArenaLeague_id = true;
                        }
                    }
                }
                return _ArenaLeague_id;
            }
        }


        private bool _isInit_ArenaRankingReward_id;
        private DictionGetter<ArenaRankingReward> _ArenaRankingReward_id;
        public DictionGetter<ArenaRankingReward> ArenaRankingReward_id
        {
            get
            {
                if (!_isInit_ArenaRankingReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArenaRankingReward_id)
                        {
                            _ArenaRankingReward_id = GetExcelData<ArenaRankingReward>()["id"];
                            _isInit_ArenaRankingReward_id = true;
                        }
                    }
                }
                return _ArenaRankingReward_id;
            }
        }


        private bool _isInit_ArtifactConfig_key;
        private DictionGetter<ArtifactConfig> _ArtifactConfig_key;
        public DictionGetter<ArtifactConfig> ArtifactConfig_key
        {
            get
            {
                if (!_isInit_ArtifactConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArtifactConfig_key)
                        {
                            _ArtifactConfig_key = GetExcelData<ArtifactConfig>()["key"];
                            _isInit_ArtifactConfig_key = true;
                        }
                    }
                }
                return _ArtifactConfig_key;
            }
        }


        private bool _isInit_ArtifactEnhancePointConfig_key;
        private DictionGetter<ArtifactEnhancePointConfig> _ArtifactEnhancePointConfig_key;
        public DictionGetter<ArtifactEnhancePointConfig> ArtifactEnhancePointConfig_key
        {
            get
            {
                if (!_isInit_ArtifactEnhancePointConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArtifactEnhancePointConfig_key)
                        {
                            _ArtifactEnhancePointConfig_key = GetExcelData<ArtifactEnhancePointConfig>()["key"];
                            _isInit_ArtifactEnhancePointConfig_key = true;
                        }
                    }
                }
                return _ArtifactEnhancePointConfig_key;
            }
        }


        private bool _isInit_ArtifactStarConfig_key;
        private DictionGetter<ArtifactStarConfig> _ArtifactStarConfig_key;
        public DictionGetter<ArtifactStarConfig> ArtifactStarConfig_key
        {
            get
            {
                if (!_isInit_ArtifactStarConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ArtifactStarConfig_key)
                        {
                            _ArtifactStarConfig_key = GetExcelData<ArtifactStarConfig>()["key"];
                            _isInit_ArtifactStarConfig_key = true;
                        }
                    }
                }
                return _ArtifactStarConfig_key;
            }
        }


        private bool _isInit_AudioRes_id;
        private DictionGetter<AudioRes> _AudioRes_id;
        public DictionGetter<AudioRes> AudioRes_id
        {
            get
            {
                if (!_isInit_AudioRes_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_AudioRes_id)
                        {
                            _AudioRes_id = GetExcelData<AudioRes>()["id"];
                            _isInit_AudioRes_id = true;
                        }
                    }
                }
                return _AudioRes_id;
            }
        }


        private bool _isInit_BangsDevicesConfig_devicemodel;
        private DictionGetter<BangsDevicesConfig> _BangsDevicesConfig_devicemodel;
        public DictionGetter<BangsDevicesConfig> BangsDevicesConfig_devicemodel
        {
            get
            {
                if (!_isInit_BangsDevicesConfig_devicemodel)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BangsDevicesConfig_devicemodel)
                        {
                            _BangsDevicesConfig_devicemodel = GetExcelData<BangsDevicesConfig>()["devicemodel"];
                            _isInit_BangsDevicesConfig_devicemodel = true;
                        }
                    }
                }
                return _BangsDevicesConfig_devicemodel;
            }
        }


        private bool _isInit_Basement_id;
        private DictionGetter<Basement> _Basement_id;
        public DictionGetter<Basement> Basement_id
        {
            get
            {
                if (!_isInit_Basement_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Basement_id)
                        {
                            _Basement_id = GetExcelData<Basement>()["id"];
                            _isInit_Basement_id = true;
                        }
                    }
                }
                return _Basement_id;
            }
        }


        private bool _isInit_BattleSubTypeConfig_id;
        private DictionGetter<BattleSubTypeConfig> _BattleSubTypeConfig_id;
        public DictionGetter<BattleSubTypeConfig> BattleSubTypeConfig_id
        {
            get
            {
                if (!_isInit_BattleSubTypeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BattleSubTypeConfig_id)
                        {
                            _BattleSubTypeConfig_id = GetExcelData<BattleSubTypeConfig>()["id"];
                            _isInit_BattleSubTypeConfig_id = true;
                        }
                    }
                }
                return _BattleSubTypeConfig_id;
            }
        }


        private bool _isInit_BossTowerBossBuffConfig_id;
        private DictionGetter<BossTowerBossBuffConfig> _BossTowerBossBuffConfig_id;
        public DictionGetter<BossTowerBossBuffConfig> BossTowerBossBuffConfig_id
        {
            get
            {
                if (!_isInit_BossTowerBossBuffConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BossTowerBossBuffConfig_id)
                        {
                            _BossTowerBossBuffConfig_id = GetExcelData<BossTowerBossBuffConfig>()["id"];
                            _isInit_BossTowerBossBuffConfig_id = true;
                        }
                    }
                }
                return _BossTowerBossBuffConfig_id;
            }
        }


        private bool _isInit_BossTowerBuyTimeConsume_id;
        private DictionGetter<BossTowerBuyTimeConsume> _BossTowerBuyTimeConsume_id;
        public DictionGetter<BossTowerBuyTimeConsume> BossTowerBuyTimeConsume_id
        {
            get
            {
                if (!_isInit_BossTowerBuyTimeConsume_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BossTowerBuyTimeConsume_id)
                        {
                            _BossTowerBuyTimeConsume_id = GetExcelData<BossTowerBuyTimeConsume>()["id"];
                            _isInit_BossTowerBuyTimeConsume_id = true;
                        }
                    }
                }
                return _BossTowerBuyTimeConsume_id;
            }
        }


        private bool _isInit_BossTowerConfig_id;
        private DictionGetter<BossTowerConfig> _BossTowerConfig_id;
        public DictionGetter<BossTowerConfig> BossTowerConfig_id
        {
            get
            {
                if (!_isInit_BossTowerConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BossTowerConfig_id)
                        {
                            _BossTowerConfig_id = GetExcelData<BossTowerConfig>()["id"];
                            _isInit_BossTowerConfig_id = true;
                        }
                    }
                }
                return _BossTowerConfig_id;
            }
        }


        private bool _isInit_BraveChallengeConfig_id;
        private DictionGetter<BraveChallengeConfig> _BraveChallengeConfig_id;
        public DictionGetter<BraveChallengeConfig> BraveChallengeConfig_id
        {
            get
            {
                if (!_isInit_BraveChallengeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BraveChallengeConfig_id)
                        {
                            _BraveChallengeConfig_id = GetExcelData<BraveChallengeConfig>()["id"];
                            _isInit_BraveChallengeConfig_id = true;
                        }
                    }
                }
                return _BraveChallengeConfig_id;
            }
        }


        private bool _isInit_BraveChallengePoint_id;
        private DictionGetter<BraveChallengePoint> _BraveChallengePoint_id;
        public DictionGetter<BraveChallengePoint> BraveChallengePoint_id
        {
            get
            {
                if (!_isInit_BraveChallengePoint_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BraveChallengePoint_id)
                        {
                            _BraveChallengePoint_id = GetExcelData<BraveChallengePoint>()["id"];
                            _isInit_BraveChallengePoint_id = true;
                        }
                    }
                }
                return _BraveChallengePoint_id;
            }
        }


        private bool _isInit_BuffCondition_id;
        private DictionGetter<BuffCondition> _BuffCondition_id;
        public DictionGetter<BuffCondition> BuffCondition_id
        {
            get
            {
                if (!_isInit_BuffCondition_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffCondition_id)
                        {
                            _BuffCondition_id = GetExcelData<BuffCondition>()["id"];
                            _isInit_BuffCondition_id = true;
                        }
                    }
                }
                return _BuffCondition_id;
            }
        }


        private bool _isInit_BuffConfig_id;
        private DictionGetter<BuffConfig> _BuffConfig_id;
        public DictionGetter<BuffConfig> BuffConfig_id
        {
            get
            {
                if (!_isInit_BuffConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffConfig_id)
                        {
                            _BuffConfig_id = GetExcelData<BuffConfig>()["id"];
                            _isInit_BuffConfig_id = true;
                        }
                    }
                }
                return _BuffConfig_id;
            }
        }


        private bool _isInit_BuffDisplayCfg_id;
        private DictionGetter<BuffDisplayCfg> _BuffDisplayCfg_id;
        public DictionGetter<BuffDisplayCfg> BuffDisplayCfg_id
        {
            get
            {
                if (!_isInit_BuffDisplayCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffDisplayCfg_id)
                        {
                            _BuffDisplayCfg_id = GetExcelData<BuffDisplayCfg>()["id"];
                            _isInit_BuffDisplayCfg_id = true;
                        }
                    }
                }
                return _BuffDisplayCfg_id;
            }
        }


        private bool _isInit_BuffEffectGroup_id;
        private DictionGetter<BuffEffectGroup> _BuffEffectGroup_id;
        public DictionGetter<BuffEffectGroup> BuffEffectGroup_id
        {
            get
            {
                if (!_isInit_BuffEffectGroup_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffEffectGroup_id)
                        {
                            _BuffEffectGroup_id = GetExcelData<BuffEffectGroup>()["id"];
                            _isInit_BuffEffectGroup_id = true;
                        }
                    }
                }
                return _BuffEffectGroup_id;
            }
        }


        private bool _isInit_BuffFightUIEffect_id;
        private DictionGetter<BuffFightUIEffect> _BuffFightUIEffect_id;
        public DictionGetter<BuffFightUIEffect> BuffFightUIEffect_id
        {
            get
            {
                if (!_isInit_BuffFightUIEffect_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffFightUIEffect_id)
                        {
                            _BuffFightUIEffect_id = GetExcelData<BuffFightUIEffect>()["id"];
                            _isInit_BuffFightUIEffect_id = true;
                        }
                    }
                }
                return _BuffFightUIEffect_id;
            }
        }


        private bool _isInit_BuffTriggerConfig_triggerid;
        private DictionGetter<BuffTriggerConfig> _BuffTriggerConfig_triggerid;
        public DictionGetter<BuffTriggerConfig> BuffTriggerConfig_triggerid
        {
            get
            {
                if (!_isInit_BuffTriggerConfig_triggerid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffTriggerConfig_triggerid)
                        {
                            _BuffTriggerConfig_triggerid = GetExcelData<BuffTriggerConfig>()["triggerid"];
                            _isInit_BuffTriggerConfig_triggerid = true;
                        }
                    }
                }
                return _BuffTriggerConfig_triggerid;
            }
        }


        private bool _isInit_BuffTriggerTarget_id;
        private DictionGetter<BuffTriggerTarget> _BuffTriggerTarget_id;
        public DictionGetter<BuffTriggerTarget> BuffTriggerTarget_id
        {
            get
            {
                if (!_isInit_BuffTriggerTarget_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuffTriggerTarget_id)
                        {
                            _BuffTriggerTarget_id = GetExcelData<BuffTriggerTarget>()["id"];
                            _isInit_BuffTriggerTarget_id = true;
                        }
                    }
                }
                return _BuffTriggerTarget_id;
            }
        }


        private bool _isInit_BuyVipConfig_id;
        private DictionGetter<BuyVipConfig> _BuyVipConfig_id;
        public DictionGetter<BuyVipConfig> BuyVipConfig_id
        {
            get
            {
                if (!_isInit_BuyVipConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_BuyVipConfig_id)
                        {
                            _BuyVipConfig_id = GetExcelData<BuyVipConfig>()["id"];
                            _isInit_BuyVipConfig_id = true;
                        }
                    }
                }
                return _BuyVipConfig_id;
            }
        }


        private bool _isInit_Collectingrewards_id;
        private DictionGetter<Collectingrewards> _Collectingrewards_id;
        public DictionGetter<Collectingrewards> Collectingrewards_id
        {
            get
            {
                if (!_isInit_Collectingrewards_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Collectingrewards_id)
                        {
                            _Collectingrewards_id = GetExcelData<Collectingrewards>()["id"];
                            _isInit_Collectingrewards_id = true;
                        }
                    }
                }
                return _Collectingrewards_id;
            }
        }


        private bool _isInit_CpTeamCfg_id;
        private DictionGetter<CpTeamCfg> _CpTeamCfg_id;
        public DictionGetter<CpTeamCfg> CpTeamCfg_id
        {
            get
            {
                if (!_isInit_CpTeamCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CpTeamCfg_id)
                        {
                            _CpTeamCfg_id = GetExcelData<CpTeamCfg>()["id"];
                            _isInit_CpTeamCfg_id = true;
                        }
                    }
                }
                return _CpTeamCfg_id;
            }
        }


        private bool _isInit_CpTeamLvCfg_id;
        private DictionGetter<CpTeamLvCfg> _CpTeamLvCfg_id;
        public DictionGetter<CpTeamLvCfg> CpTeamLvCfg_id
        {
            get
            {
                if (!_isInit_CpTeamLvCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CpTeamLvCfg_id)
                        {
                            _CpTeamLvCfg_id = GetExcelData<CpTeamLvCfg>()["id"];
                            _isInit_CpTeamLvCfg_id = true;
                        }
                    }
                }
                return _CpTeamLvCfg_id;
            }
        }


        private bool _isInit_CpTeamRewardCfg_id;
        private DictionGetter<CpTeamRewardCfg> _CpTeamRewardCfg_id;
        public DictionGetter<CpTeamRewardCfg> CpTeamRewardCfg_id
        {
            get
            {
                if (!_isInit_CpTeamRewardCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CpTeamRewardCfg_id)
                        {
                            _CpTeamRewardCfg_id = GetExcelData<CpTeamRewardCfg>()["id"];
                            _isInit_CpTeamRewardCfg_id = true;
                        }
                    }
                }
                return _CpTeamRewardCfg_id;
            }
        }


        private bool _isInit_CrazyDuelCfg_id;
        private DictionGetter<CrazyDuelCfg> _CrazyDuelCfg_id;
        public DictionGetter<CrazyDuelCfg> CrazyDuelCfg_id
        {
            get
            {
                if (!_isInit_CrazyDuelCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrazyDuelCfg_id)
                        {
                            _CrazyDuelCfg_id = GetExcelData<CrazyDuelCfg>()["id"];
                            _isInit_CrazyDuelCfg_id = true;
                        }
                    }
                }
                return _CrazyDuelCfg_id;
            }
        }


        private bool _isInit_CrazyDuelDan_dan;
        private DictionGetter<CrazyDuelDan> _CrazyDuelDan_dan;
        public DictionGetter<CrazyDuelDan> CrazyDuelDan_dan
        {
            get
            {
                if (!_isInit_CrazyDuelDan_dan)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrazyDuelDan_dan)
                        {
                            _CrazyDuelDan_dan = GetExcelData<CrazyDuelDan>()["dan"];
                            _isInit_CrazyDuelDan_dan = true;
                        }
                    }
                }
                return _CrazyDuelDan_dan;
            }
        }


        private bool _isInit_CrazyDuelFloor_floor;
        private DictionGetter<CrazyDuelFloor> _CrazyDuelFloor_floor;
        public DictionGetter<CrazyDuelFloor> CrazyDuelFloor_floor
        {
            get
            {
                if (!_isInit_CrazyDuelFloor_floor)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrazyDuelFloor_floor)
                        {
                            _CrazyDuelFloor_floor = GetExcelData<CrazyDuelFloor>()["floor"];
                            _isInit_CrazyDuelFloor_floor = true;
                        }
                    }
                }
                return _CrazyDuelFloor_floor;
            }
        }


        private bool _isInit_CrazyDuelReward_id;
        private DictionGetter<CrazyDuelReward> _CrazyDuelReward_id;
        public DictionGetter<CrazyDuelReward> CrazyDuelReward_id
        {
            get
            {
                if (!_isInit_CrazyDuelReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrazyDuelReward_id)
                        {
                            _CrazyDuelReward_id = GetExcelData<CrazyDuelReward>()["id"];
                            _isInit_CrazyDuelReward_id = true;
                        }
                    }
                }
                return _CrazyDuelReward_id;
            }
        }


        private bool _isInit_CrossArenaCfg_id;
        private DictionGetter<CrossArenaCfg> _CrossArenaCfg_id;
        public DictionGetter<CrossArenaCfg> CrossArenaCfg_id
        {
            get
            {
                if (!_isInit_CrossArenaCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaCfg_id)
                        {
                            _CrossArenaCfg_id = GetExcelData<CrossArenaCfg>()["id"];
                            _isInit_CrossArenaCfg_id = true;
                        }
                    }
                }
                return _CrossArenaCfg_id;
            }
        }


        private bool _isInit_CrossArenaClientRobot_id;
        private DictionGetter<CrossArenaClientRobot> _CrossArenaClientRobot_id;
        public DictionGetter<CrossArenaClientRobot> CrossArenaClientRobot_id
        {
            get
            {
                if (!_isInit_CrossArenaClientRobot_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaClientRobot_id)
                        {
                            _CrossArenaClientRobot_id = GetExcelData<CrossArenaClientRobot>()["id"];
                            _isInit_CrossArenaClientRobot_id = true;
                        }
                    }
                }
                return _CrossArenaClientRobot_id;
            }
        }


        private bool _isInit_CrossArenaCpDifficultyConfig_lvl;
        private DictionGetter<CrossArenaCpDifficultyConfig> _CrossArenaCpDifficultyConfig_lvl;
        public DictionGetter<CrossArenaCpDifficultyConfig> CrossArenaCpDifficultyConfig_lvl
        {
            get
            {
                if (!_isInit_CrossArenaCpDifficultyConfig_lvl)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaCpDifficultyConfig_lvl)
                        {
                            _CrossArenaCpDifficultyConfig_lvl = GetExcelData<CrossArenaCpDifficultyConfig>()["lvl"];
                            _isInit_CrossArenaCpDifficultyConfig_lvl = true;
                        }
                    }
                }
                return _CrossArenaCpDifficultyConfig_lvl;
            }
        }


        private bool _isInit_CrossArenaCpEventConfig_id;
        private DictionGetter<CrossArenaCpEventConfig> _CrossArenaCpEventConfig_id;
        public DictionGetter<CrossArenaCpEventConfig> CrossArenaCpEventConfig_id
        {
            get
            {
                if (!_isInit_CrossArenaCpEventConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaCpEventConfig_id)
                        {
                            _CrossArenaCpEventConfig_id = GetExcelData<CrossArenaCpEventConfig>()["id"];
                            _isInit_CrossArenaCpEventConfig_id = true;
                        }
                    }
                }
                return _CrossArenaCpEventConfig_id;
            }
        }


        private bool _isInit_CrossArenaEvent_id;
        private DictionGetter<CrossArenaEvent> _CrossArenaEvent_id;
        public DictionGetter<CrossArenaEvent> CrossArenaEvent_id
        {
            get
            {
                if (!_isInit_CrossArenaEvent_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaEvent_id)
                        {
                            _CrossArenaEvent_id = GetExcelData<CrossArenaEvent>()["id"];
                            _isInit_CrossArenaEvent_id = true;
                        }
                    }
                }
                return _CrossArenaEvent_id;
            }
        }


        private bool _isInit_CrossArenaHonor_id;
        private DictionGetter<CrossArenaHonor> _CrossArenaHonor_id;
        public DictionGetter<CrossArenaHonor> CrossArenaHonor_id
        {
            get
            {
                if (!_isInit_CrossArenaHonor_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaHonor_id)
                        {
                            _CrossArenaHonor_id = GetExcelData<CrossArenaHonor>()["id"];
                            _isInit_CrossArenaHonor_id = true;
                        }
                    }
                }
                return _CrossArenaHonor_id;
            }
        }


        private bool _isInit_CrossArenaHonorBigTypeCfg_bigtype;
        private DictionGetter<CrossArenaHonorBigTypeCfg> _CrossArenaHonorBigTypeCfg_bigtype;
        public DictionGetter<CrossArenaHonorBigTypeCfg> CrossArenaHonorBigTypeCfg_bigtype
        {
            get
            {
                if (!_isInit_CrossArenaHonorBigTypeCfg_bigtype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaHonorBigTypeCfg_bigtype)
                        {
                            _CrossArenaHonorBigTypeCfg_bigtype = GetExcelData<CrossArenaHonorBigTypeCfg>()["bigtype"];
                            _isInit_CrossArenaHonorBigTypeCfg_bigtype = true;
                        }
                    }
                }
                return _CrossArenaHonorBigTypeCfg_bigtype;
            }
        }


        private bool _isInit_CrossArenaHonorGroupCfg_group;
        private DictionGetter<CrossArenaHonorGroupCfg> _CrossArenaHonorGroupCfg_group;
        public DictionGetter<CrossArenaHonorGroupCfg> CrossArenaHonorGroupCfg_group
        {
            get
            {
                if (!_isInit_CrossArenaHonorGroupCfg_group)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaHonorGroupCfg_group)
                        {
                            _CrossArenaHonorGroupCfg_group = GetExcelData<CrossArenaHonorGroupCfg>()["group"];
                            _isInit_CrossArenaHonorGroupCfg_group = true;
                        }
                    }
                }
                return _CrossArenaHonorGroupCfg_group;
            }
        }


        private bool _isInit_CrossArenaHonorHisCfg_id;
        private DictionGetter<CrossArenaHonorHisCfg> _CrossArenaHonorHisCfg_id;
        public DictionGetter<CrossArenaHonorHisCfg> CrossArenaHonorHisCfg_id
        {
            get
            {
                if (!_isInit_CrossArenaHonorHisCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaHonorHisCfg_id)
                        {
                            _CrossArenaHonorHisCfg_id = GetExcelData<CrossArenaHonorHisCfg>()["id"];
                            _isInit_CrossArenaHonorHisCfg_id = true;
                        }
                    }
                }
                return _CrossArenaHonorHisCfg_id;
            }
        }


        private bool _isInit_CrossArenaLvCfg_lv;
        private DictionGetter<CrossArenaLvCfg> _CrossArenaLvCfg_lv;
        public DictionGetter<CrossArenaLvCfg> CrossArenaLvCfg_lv
        {
            get
            {
                if (!_isInit_CrossArenaLvCfg_lv)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaLvCfg_lv)
                        {
                            _CrossArenaLvCfg_lv = GetExcelData<CrossArenaLvCfg>()["lv"];
                            _isInit_CrossArenaLvCfg_lv = true;
                        }
                    }
                }
                return _CrossArenaLvCfg_lv;
            }
        }


        private bool _isInit_CrossArenaLvTask_id;
        private DictionGetter<CrossArenaLvTask> _CrossArenaLvTask_id;
        public DictionGetter<CrossArenaLvTask> CrossArenaLvTask_id
        {
            get
            {
                if (!_isInit_CrossArenaLvTask_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaLvTask_id)
                        {
                            _CrossArenaLvTask_id = GetExcelData<CrossArenaLvTask>()["id"];
                            _isInit_CrossArenaLvTask_id = true;
                        }
                    }
                }
                return _CrossArenaLvTask_id;
            }
        }


        private bool _isInit_CrossArenaPvp_id;
        private DictionGetter<CrossArenaPvp> _CrossArenaPvp_id;
        public DictionGetter<CrossArenaPvp> CrossArenaPvp_id
        {
            get
            {
                if (!_isInit_CrossArenaPvp_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaPvp_id)
                        {
                            _CrossArenaPvp_id = GetExcelData<CrossArenaPvp>()["id"];
                            _isInit_CrossArenaPvp_id = true;
                        }
                    }
                }
                return _CrossArenaPvp_id;
            }
        }


        private bool _isInit_CrossArenaScene_id;
        private DictionGetter<CrossArenaScene> _CrossArenaScene_id;
        public DictionGetter<CrossArenaScene> CrossArenaScene_id
        {
            get
            {
                if (!_isInit_CrossArenaScene_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaScene_id)
                        {
                            _CrossArenaScene_id = GetExcelData<CrossArenaScene>()["id"];
                            _isInit_CrossArenaScene_id = true;
                        }
                    }
                }
                return _CrossArenaScene_id;
            }
        }


        private bool _isInit_CrossArenaTaskAward_id;
        private DictionGetter<CrossArenaTaskAward> _CrossArenaTaskAward_id;
        public DictionGetter<CrossArenaTaskAward> CrossArenaTaskAward_id
        {
            get
            {
                if (!_isInit_CrossArenaTaskAward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaTaskAward_id)
                        {
                            _CrossArenaTaskAward_id = GetExcelData<CrossArenaTaskAward>()["id"];
                            _isInit_CrossArenaTaskAward_id = true;
                        }
                    }
                }
                return _CrossArenaTaskAward_id;
            }
        }


        private bool _isInit_CrossArenaWinTask_id;
        private DictionGetter<CrossArenaWinTask> _CrossArenaWinTask_id;
        public DictionGetter<CrossArenaWinTask> CrossArenaWinTask_id
        {
            get
            {
                if (!_isInit_CrossArenaWinTask_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CrossArenaWinTask_id)
                        {
                            _CrossArenaWinTask_id = GetExcelData<CrossArenaWinTask>()["id"];
                            _isInit_CrossArenaWinTask_id = true;
                        }
                    }
                }
                return _CrossArenaWinTask_id;
            }
        }


        private bool _isInit_CumuSignIn_days;
        private DictionGetter<CumuSignIn> _CumuSignIn_days;
        public DictionGetter<CumuSignIn> CumuSignIn_days
        {
            get
            {
                if (!_isInit_CumuSignIn_days)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_CumuSignIn_days)
                        {
                            _CumuSignIn_days = GetExcelData<CumuSignIn>()["days"];
                            _isInit_CumuSignIn_days = true;
                        }
                    }
                }
                return _CumuSignIn_days;
            }
        }


        private bool _isInit_DailyFirstRecharge_id;
        private DictionGetter<DailyFirstRecharge> _DailyFirstRecharge_id;
        public DictionGetter<DailyFirstRecharge> DailyFirstRecharge_id
        {
            get
            {
                if (!_isInit_DailyFirstRecharge_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DailyFirstRecharge_id)
                        {
                            _DailyFirstRecharge_id = GetExcelData<DailyFirstRecharge>()["id"];
                            _isInit_DailyFirstRecharge_id = true;
                        }
                    }
                }
                return _DailyFirstRecharge_id;
            }
        }


        private bool _isInit_DailyMission_id;
        private DictionGetter<DailyMission> _DailyMission_id;
        public DictionGetter<DailyMission> DailyMission_id
        {
            get
            {
                if (!_isInit_DailyMission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DailyMission_id)
                        {
                            _DailyMission_id = GetExcelData<DailyMission>()["id"];
                            _isInit_DailyMission_id = true;
                        }
                    }
                }
                return _DailyMission_id;
            }
        }


        private bool _isInit_DailySignIn_cumusignindays;
        private DictionGetter<DailySignIn> _DailySignIn_cumusignindays;
        public DictionGetter<DailySignIn> DailySignIn_cumusignindays
        {
            get
            {
                if (!_isInit_DailySignIn_cumusignindays)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DailySignIn_cumusignindays)
                        {
                            _DailySignIn_cumusignindays = GetExcelData<DailySignIn>()["cumusignindays"];
                            _isInit_DailySignIn_cumusignindays = true;
                        }
                    }
                }
                return _DailySignIn_cumusignindays;
            }
        }


        private bool _isInit_DemonDescendsConfig_id;
        private DictionGetter<DemonDescendsConfig> _DemonDescendsConfig_id;
        public DictionGetter<DemonDescendsConfig> DemonDescendsConfig_id
        {
            get
            {
                if (!_isInit_DemonDescendsConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DemonDescendsConfig_id)
                        {
                            _DemonDescendsConfig_id = GetExcelData<DemonDescendsConfig>()["id"];
                            _isInit_DemonDescendsConfig_id = true;
                        }
                    }
                }
                return _DemonDescendsConfig_id;
            }
        }


        private bool _isInit_DrawCard_id;
        private DictionGetter<DrawCard> _DrawCard_id;
        public DictionGetter<DrawCard> DrawCard_id
        {
            get
            {
                if (!_isInit_DrawCard_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DrawCard_id)
                        {
                            _DrawCard_id = GetExcelData<DrawCard>()["id"];
                            _isInit_DrawCard_id = true;
                        }
                    }
                }
                return _DrawCard_id;
            }
        }


        private bool _isInit_DrawHighCardConfig_id;
        private DictionGetter<DrawHighCardConfig> _DrawHighCardConfig_id;
        public DictionGetter<DrawHighCardConfig> DrawHighCardConfig_id
        {
            get
            {
                if (!_isInit_DrawHighCardConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_DrawHighCardConfig_id)
                        {
                            _DrawHighCardConfig_id = GetExcelData<DrawHighCardConfig>()["id"];
                            _isInit_DrawHighCardConfig_id = true;
                        }
                    }
                }
                return _DrawHighCardConfig_id;
            }
        }


        private bool _isInit_EmojiConfig_emojires;
        private DictionGetter<EmojiConfig> _EmojiConfig_emojires;
        public DictionGetter<EmojiConfig> EmojiConfig_emojires
        {
            get
            {
                if (!_isInit_EmojiConfig_emojires)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_EmojiConfig_emojires)
                        {
                            _EmojiConfig_emojires = GetExcelData<EmojiConfig>()["emojires"];
                            _isInit_EmojiConfig_emojires = true;
                        }
                    }
                }
                return _EmojiConfig_emojires;
            }
        }


        private bool _isInit_EndlessAchivementConfig_stepid;
        private DictionGetter<EndlessAchivementConfig> _EndlessAchivementConfig_stepid;
        public DictionGetter<EndlessAchivementConfig> EndlessAchivementConfig_stepid
        {
            get
            {
                if (!_isInit_EndlessAchivementConfig_stepid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_EndlessAchivementConfig_stepid)
                        {
                            _EndlessAchivementConfig_stepid = GetExcelData<EndlessAchivementConfig>()["stepid"];
                            _isInit_EndlessAchivementConfig_stepid = true;
                        }
                    }
                }
                return _EndlessAchivementConfig_stepid;
            }
        }


        private bool _isInit_EndlessSpireConfig_spirelv;
        private DictionGetter<EndlessSpireConfig> _EndlessSpireConfig_spirelv;
        public DictionGetter<EndlessSpireConfig> EndlessSpireConfig_spirelv
        {
            get
            {
                if (!_isInit_EndlessSpireConfig_spirelv)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_EndlessSpireConfig_spirelv)
                        {
                            _EndlessSpireConfig_spirelv = GetExcelData<EndlessSpireConfig>()["spirelv"];
                            _isInit_EndlessSpireConfig_spirelv = true;
                        }
                    }
                }
                return _EndlessSpireConfig_spirelv;
            }
        }


        private bool _isInit_FarmMineAward_id;
        private DictionGetter<FarmMineAward> _FarmMineAward_id;
        public DictionGetter<FarmMineAward> FarmMineAward_id
        {
            get
            {
                if (!_isInit_FarmMineAward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FarmMineAward_id)
                        {
                            _FarmMineAward_id = GetExcelData<FarmMineAward>()["id"];
                            _isInit_FarmMineAward_id = true;
                        }
                    }
                }
                return _FarmMineAward_id;
            }
        }


        private bool _isInit_FarmMineConfig_id;
        private DictionGetter<FarmMineConfig> _FarmMineConfig_id;
        public DictionGetter<FarmMineConfig> FarmMineConfig_id
        {
            get
            {
                if (!_isInit_FarmMineConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FarmMineConfig_id)
                        {
                            _FarmMineConfig_id = GetExcelData<FarmMineConfig>()["id"];
                            _isInit_FarmMineConfig_id = true;
                        }
                    }
                }
                return _FarmMineConfig_id;
            }
        }


        private bool _isInit_FeatsRewardConfig_id;
        private DictionGetter<FeatsRewardConfig> _FeatsRewardConfig_id;
        public DictionGetter<FeatsRewardConfig> FeatsRewardConfig_id
        {
            get
            {
                if (!_isInit_FeatsRewardConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FeatsRewardConfig_id)
                        {
                            _FeatsRewardConfig_id = GetExcelData<FeatsRewardConfig>()["id"];
                            _isInit_FeatsRewardConfig_id = true;
                        }
                    }
                }
                return _FeatsRewardConfig_id;
            }
        }


        private bool _isInit_FestivalBossCfg_petid;
        private DictionGetter<FestivalBossCfg> _FestivalBossCfg_petid;
        public DictionGetter<FestivalBossCfg> FestivalBossCfg_petid
        {
            get
            {
                if (!_isInit_FestivalBossCfg_petid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FestivalBossCfg_petid)
                        {
                            _FestivalBossCfg_petid = GetExcelData<FestivalBossCfg>()["petid"];
                            _isInit_FestivalBossCfg_petid = true;
                        }
                    }
                }
                return _FestivalBossCfg_petid;
            }
        }


        private bool _isInit_FightAttribute_id;
        private DictionGetter<FightAttribute> _FightAttribute_id;
        public DictionGetter<FightAttribute> FightAttribute_id
        {
            get
            {
                if (!_isInit_FightAttribute_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightAttribute_id)
                        {
                            _FightAttribute_id = GetExcelData<FightAttribute>()["id"];
                            _isInit_FightAttribute_id = true;
                        }
                    }
                }
                return _FightAttribute_id;
            }
        }


        private bool _isInit_FightEffect_id;
        private DictionGetter<FightEffect> _FightEffect_id;
        public DictionGetter<FightEffect> FightEffect_id
        {
            get
            {
                if (!_isInit_FightEffect_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightEffect_id)
                        {
                            _FightEffect_id = GetExcelData<FightEffect>()["id"];
                            _isInit_FightEffect_id = true;
                        }
                    }
                }
                return _FightEffect_id;
            }
        }


        private bool _isInit_FightEffectSkin_effectname;
        private DictionGetter<FightEffectSkin> _FightEffectSkin_effectname;
        public DictionGetter<FightEffectSkin> FightEffectSkin_effectname
        {
            get
            {
                if (!_isInit_FightEffectSkin_effectname)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightEffectSkin_effectname)
                        {
                            _FightEffectSkin_effectname = GetExcelData<FightEffectSkin>()["effectname"];
                            _isInit_FightEffectSkin_effectname = true;
                        }
                    }
                }
                return _FightEffectSkin_effectname;
            }
        }


        private bool _isInit_FightEnemyFix_id;
        private DictionGetter<FightEnemyFix> _FightEnemyFix_id;
        public DictionGetter<FightEnemyFix> FightEnemyFix_id
        {
            get
            {
                if (!_isInit_FightEnemyFix_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightEnemyFix_id)
                        {
                            _FightEnemyFix_id = GetExcelData<FightEnemyFix>()["id"];
                            _isInit_FightEnemyFix_id = true;
                        }
                    }
                }
                return _FightEnemyFix_id;
            }
        }


        private bool _isInit_FightEnemyRandom_id;
        private DictionGetter<FightEnemyRandom> _FightEnemyRandom_id;
        public DictionGetter<FightEnemyRandom> FightEnemyRandom_id
        {
            get
            {
                if (!_isInit_FightEnemyRandom_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightEnemyRandom_id)
                        {
                            _FightEnemyRandom_id = GetExcelData<FightEnemyRandom>()["id"];
                            _isInit_FightEnemyRandom_id = true;
                        }
                    }
                }
                return _FightEnemyRandom_id;
            }
        }


        private bool _isInit_FightEnemyTemplate_id;
        private DictionGetter<FightEnemyTemplate> _FightEnemyTemplate_id;
        public DictionGetter<FightEnemyTemplate> FightEnemyTemplate_id
        {
            get
            {
                if (!_isInit_FightEnemyTemplate_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightEnemyTemplate_id)
                        {
                            _FightEnemyTemplate_id = GetExcelData<FightEnemyTemplate>()["id"];
                            _isInit_FightEnemyTemplate_id = true;
                        }
                    }
                }
                return _FightEnemyTemplate_id;
            }
        }


        private bool _isInit_FightFormulaFactor_id;
        private DictionGetter<FightFormulaFactor> _FightFormulaFactor_id;
        public DictionGetter<FightFormulaFactor> FightFormulaFactor_id
        {
            get
            {
                if (!_isInit_FightFormulaFactor_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightFormulaFactor_id)
                        {
                            _FightFormulaFactor_id = GetExcelData<FightFormulaFactor>()["id"];
                            _isInit_FightFormulaFactor_id = true;
                        }
                    }
                }
                return _FightFormulaFactor_id;
            }
        }


        private bool _isInit_FightHud_type;
        private DictionGetter<FightHud> _FightHud_type;
        public DictionGetter<FightHud> FightHud_type
        {
            get
            {
                if (!_isInit_FightHud_type)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightHud_type)
                        {
                            _FightHud_type = GetExcelData<FightHud>()["type"];
                            _isInit_FightHud_type = true;
                        }
                    }
                }
                return _FightHud_type;
            }
        }


        private bool _isInit_FightHudFont_pic;
        private DictionGetter<FightHudFont> _FightHudFont_pic;
        public DictionGetter<FightHudFont> FightHudFont_pic
        {
            get
            {
                if (!_isInit_FightHudFont_pic)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightHudFont_pic)
                        {
                            _FightHudFont_pic = GetExcelData<FightHudFont>()["pic"];
                            _isInit_FightHudFont_pic = true;
                        }
                    }
                }
                return _FightHudFont_pic;
            }
        }


        private bool _isInit_FightMake_id;
        private DictionGetter<FightMake> _FightMake_id;
        public DictionGetter<FightMake> FightMake_id
        {
            get
            {
                if (!_isInit_FightMake_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMake_id)
                        {
                            _FightMake_id = GetExcelData<FightMake>()["id"];
                            _isInit_FightMake_id = true;
                        }
                    }
                }
                return _FightMake_id;
            }
        }


        private bool _isInit_FightMakeBuff_id;
        private DictionGetter<FightMakeBuff> _FightMakeBuff_id;
        public DictionGetter<FightMakeBuff> FightMakeBuff_id
        {
            get
            {
                if (!_isInit_FightMakeBuff_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMakeBuff_id)
                        {
                            _FightMakeBuff_id = GetExcelData<FightMakeBuff>()["id"];
                            _isInit_FightMakeBuff_id = true;
                        }
                    }
                }
                return _FightMakeBuff_id;
            }
        }


        private bool _isInit_FightMakeRes_id;
        private DictionGetter<FightMakeRes> _FightMakeRes_id;
        public DictionGetter<FightMakeRes> FightMakeRes_id
        {
            get
            {
                if (!_isInit_FightMakeRes_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMakeRes_id)
                        {
                            _FightMakeRes_id = GetExcelData<FightMakeRes>()["id"];
                            _isInit_FightMakeRes_id = true;
                        }
                    }
                }
                return _FightMakeRes_id;
            }
        }


        private bool _isInit_FightMakeStar_id;
        private DictionGetter<FightMakeStar> _FightMakeStar_id;
        public DictionGetter<FightMakeStar> FightMakeStar_id
        {
            get
            {
                if (!_isInit_FightMakeStar_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMakeStar_id)
                        {
                            _FightMakeStar_id = GetExcelData<FightMakeStar>()["id"];
                            _isInit_FightMakeStar_id = true;
                        }
                    }
                }
                return _FightMakeStar_id;
            }
        }


        private bool _isInit_FightMakeStarType_id;
        private DictionGetter<FightMakeStarType> _FightMakeStarType_id;
        public DictionGetter<FightMakeStarType> FightMakeStarType_id
        {
            get
            {
                if (!_isInit_FightMakeStarType_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMakeStarType_id)
                        {
                            _FightMakeStarType_id = GetExcelData<FightMakeStarType>()["id"];
                            _isInit_FightMakeStarType_id = true;
                        }
                    }
                }
                return _FightMakeStarType_id;
            }
        }


        private bool _isInit_FightMapConfig_id;
        private DictionGetter<FightMapConfig> _FightMapConfig_id;
        public DictionGetter<FightMapConfig> FightMapConfig_id
        {
            get
            {
                if (!_isInit_FightMapConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightMapConfig_id)
                        {
                            _FightMapConfig_id = GetExcelData<FightMapConfig>()["id"];
                            _isInit_FightMapConfig_id = true;
                        }
                    }
                }
                return _FightMapConfig_id;
            }
        }


        private bool _isInit_FightSpecialState_id;
        private DictionGetter<FightSpecialState> _FightSpecialState_id;
        public DictionGetter<FightSpecialState> FightSpecialState_id
        {
            get
            {
                if (!_isInit_FightSpecialState_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FightSpecialState_id)
                        {
                            _FightSpecialState_id = GetExcelData<FightSpecialState>()["id"];
                            _isInit_FightSpecialState_id = true;
                        }
                    }
                }
                return _FightSpecialState_id;
            }
        }


        private bool _isInit_ForeignInvasionConfig_id;
        private DictionGetter<ForeignInvasionConfig> _ForeignInvasionConfig_id;
        public DictionGetter<ForeignInvasionConfig> ForeignInvasionConfig_id
        {
            get
            {
                if (!_isInit_ForeignInvasionConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ForeignInvasionConfig_id)
                        {
                            _ForeignInvasionConfig_id = GetExcelData<ForeignInvasionConfig>()["id"];
                            _isInit_ForeignInvasionConfig_id = true;
                        }
                    }
                }
                return _ForeignInvasionConfig_id;
            }
        }


        private bool _isInit_ForeignInvasionParamConfig_id;
        private DictionGetter<ForeignInvasionParamConfig> _ForeignInvasionParamConfig_id;
        public DictionGetter<ForeignInvasionParamConfig> ForeignInvasionParamConfig_id
        {
            get
            {
                if (!_isInit_ForeignInvasionParamConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ForeignInvasionParamConfig_id)
                        {
                            _ForeignInvasionParamConfig_id = GetExcelData<ForeignInvasionParamConfig>()["id"];
                            _isInit_ForeignInvasionParamConfig_id = true;
                        }
                    }
                }
                return _ForeignInvasionParamConfig_id;
            }
        }


        private bool _isInit_ForeignInvasionRankingReward_id;
        private DictionGetter<ForeignInvasionRankingReward> _ForeignInvasionRankingReward_id;
        public DictionGetter<ForeignInvasionRankingReward> ForeignInvasionRankingReward_id
        {
            get
            {
                if (!_isInit_ForeignInvasionRankingReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ForeignInvasionRankingReward_id)
                        {
                            _ForeignInvasionRankingReward_id = GetExcelData<ForeignInvasionRankingReward>()["id"];
                            _isInit_ForeignInvasionRankingReward_id = true;
                        }
                    }
                }
                return _ForeignInvasionRankingReward_id;
            }
        }


        private bool _isInit_ForInvBossCloneCfg_id;
        private DictionGetter<ForInvBossCloneCfg> _ForInvBossCloneCfg_id;
        public DictionGetter<ForInvBossCloneCfg> ForInvBossCloneCfg_id
        {
            get
            {
                if (!_isInit_ForInvBossCloneCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ForInvBossCloneCfg_id)
                        {
                            _ForInvBossCloneCfg_id = GetExcelData<ForInvBossCloneCfg>()["id"];
                            _isInit_ForInvBossCloneCfg_id = true;
                        }
                    }
                }
                return _ForInvBossCloneCfg_id;
            }
        }


        private bool _isInit_FunctionOpenLvConfig_id;
        private DictionGetter<FunctionOpenLvConfig> _FunctionOpenLvConfig_id;
        public DictionGetter<FunctionOpenLvConfig> FunctionOpenLvConfig_id
        {
            get
            {
                if (!_isInit_FunctionOpenLvConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_FunctionOpenLvConfig_id)
                        {
                            _FunctionOpenLvConfig_id = GetExcelData<FunctionOpenLvConfig>()["id"];
                            _isInit_FunctionOpenLvConfig_id = true;
                        }
                    }
                }
                return _FunctionOpenLvConfig_id;
            }
        }


        private bool _isInit_GameConfig_id;
        private DictionGetter<GameConfig> _GameConfig_id;
        public DictionGetter<GameConfig> GameConfig_id
        {
            get
            {
                if (!_isInit_GameConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GameConfig_id)
                        {
                            _GameConfig_id = GetExcelData<GameConfig>()["id"];
                            _isInit_GameConfig_id = true;
                        }
                    }
                }
                return _GameConfig_id;
            }
        }


        private bool _isInit_Gift_id;
        private DictionGetter<Gift> _Gift_id;
        public DictionGetter<Gift> Gift_id
        {
            get
            {
                if (!_isInit_Gift_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Gift_id)
                        {
                            _Gift_id = GetExcelData<Gift>()["id"];
                            _isInit_Gift_id = true;
                        }
                    }
                }
                return _Gift_id;
            }
        }


        private bool _isInit_GiftConfig_id;
        private DictionGetter<GiftConfig> _GiftConfig_id;
        public DictionGetter<GiftConfig> GiftConfig_id
        {
            get
            {
                if (!_isInit_GiftConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GiftConfig_id)
                        {
                            _GiftConfig_id = GetExcelData<GiftConfig>()["id"];
                            _isInit_GiftConfig_id = true;
                        }
                    }
                }
                return _GiftConfig_id;
            }
        }


        private bool _isInit_GloryRoadConfig_id;
        private DictionGetter<GloryRoadConfig> _GloryRoadConfig_id;
        public DictionGetter<GloryRoadConfig> GloryRoadConfig_id
        {
            get
            {
                if (!_isInit_GloryRoadConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GloryRoadConfig_id)
                        {
                            _GloryRoadConfig_id = GetExcelData<GloryRoadConfig>()["id"];
                            _isInit_GloryRoadConfig_id = true;
                        }
                    }
                }
                return _GloryRoadConfig_id;
            }
        }


        private bool _isInit_GloryRoadStageConfig_id;
        private DictionGetter<GloryRoadStageConfig> _GloryRoadStageConfig_id;
        public DictionGetter<GloryRoadStageConfig> GloryRoadStageConfig_id
        {
            get
            {
                if (!_isInit_GloryRoadStageConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GloryRoadStageConfig_id)
                        {
                            _GloryRoadStageConfig_id = GetExcelData<GloryRoadStageConfig>()["id"];
                            _isInit_GloryRoadStageConfig_id = true;
                        }
                    }
                }
                return _GloryRoadStageConfig_id;
            }
        }


        private bool _isInit_GoConfig_id;
        private DictionGetter<GoConfig> _GoConfig_id;
        public DictionGetter<GoConfig> GoConfig_id
        {
            get
            {
                if (!_isInit_GoConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GoConfig_id)
                        {
                            _GoConfig_id = GetExcelData<GoConfig>()["id"];
                            _isInit_GoConfig_id = true;
                        }
                    }
                }
                return _GoConfig_id;
            }
        }


        private bool _isInit_GodOfWarViewConfig_id;
        private DictionGetter<GodOfWarViewConfig> _GodOfWarViewConfig_id;
        public DictionGetter<GodOfWarViewConfig> GodOfWarViewConfig_id
        {
            get
            {
                if (!_isInit_GodOfWarViewConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GodOfWarViewConfig_id)
                        {
                            _GodOfWarViewConfig_id = GetExcelData<GodOfWarViewConfig>()["id"];
                            _isInit_GodOfWarViewConfig_id = true;
                        }
                    }
                }
                return _GodOfWarViewConfig_id;
            }
        }


        private bool _isInit_GoldExchange_exchangetimes;
        private DictionGetter<GoldExchange> _GoldExchange_exchangetimes;
        public DictionGetter<GoldExchange> GoldExchange_exchangetimes
        {
            get
            {
                if (!_isInit_GoldExchange_exchangetimes)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GoldExchange_exchangetimes)
                        {
                            _GoldExchange_exchangetimes = GetExcelData<GoldExchange>()["exchangetimes"];
                            _isInit_GoldExchange_exchangetimes = true;
                        }
                    }
                }
                return _GoldExchange_exchangetimes;
            }
        }


        private bool _isInit_GrowthFundConfig_id;
        private DictionGetter<GrowthFundConfig> _GrowthFundConfig_id;
        public DictionGetter<GrowthFundConfig> GrowthFundConfig_id
        {
            get
            {
                if (!_isInit_GrowthFundConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GrowthFundConfig_id)
                        {
                            _GrowthFundConfig_id = GetExcelData<GrowthFundConfig>()["id"];
                            _isInit_GrowthFundConfig_id = true;
                        }
                    }
                }
                return _GrowthFundConfig_id;
            }
        }


        private bool _isInit_GrowthTrack_id;
        private DictionGetter<GrowthTrack> _GrowthTrack_id;
        public DictionGetter<GrowthTrack> GrowthTrack_id
        {
            get
            {
                if (!_isInit_GrowthTrack_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_GrowthTrack_id)
                        {
                            _GrowthTrack_id = GetExcelData<GrowthTrack>()["id"];
                            _isInit_GrowthTrack_id = true;
                        }
                    }
                }
                return _GrowthTrack_id;
            }
        }


        private bool _isInit_HadesConfig_id;
        private DictionGetter<HadesConfig> _HadesConfig_id;
        public DictionGetter<HadesConfig> HadesConfig_id
        {
            get
            {
                if (!_isInit_HadesConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HadesConfig_id)
                        {
                            _HadesConfig_id = GetExcelData<HadesConfig>()["id"];
                            _isInit_HadesConfig_id = true;
                        }
                    }
                }
                return _HadesConfig_id;
            }
        }


        private bool _isInit_HadesWorshipConfig_id;
        private DictionGetter<HadesWorshipConfig> _HadesWorshipConfig_id;
        public DictionGetter<HadesWorshipConfig> HadesWorshipConfig_id
        {
            get
            {
                if (!_isInit_HadesWorshipConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HadesWorshipConfig_id)
                        {
                            _HadesWorshipConfig_id = GetExcelData<HadesWorshipConfig>()["id"];
                            _isInit_HadesWorshipConfig_id = true;
                        }
                    }
                }
                return _HadesWorshipConfig_id;
            }
        }


        private bool _isInit_Head_id;
        private DictionGetter<Head> _Head_id;
        public DictionGetter<Head> Head_id
        {
            get
            {
                if (!_isInit_Head_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Head_id)
                        {
                            _Head_id = GetExcelData<Head>()["id"];
                            _isInit_Head_id = true;
                        }
                    }
                }
                return _Head_id;
            }
        }


        private bool _isInit_HeadBorder_id;
        private DictionGetter<HeadBorder> _HeadBorder_id;
        public DictionGetter<HeadBorder> HeadBorder_id
        {
            get
            {
                if (!_isInit_HeadBorder_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HeadBorder_id)
                        {
                            _HeadBorder_id = GetExcelData<HeadBorder>()["id"];
                            _isInit_HeadBorder_id = true;
                        }
                    }
                }
                return _HeadBorder_id;
            }
        }


        private bool _isInit_HelpConfig_name;
        private DictionGetter<HelpConfig> _HelpConfig_name;
        public DictionGetter<HelpConfig> HelpConfig_name
        {
            get
            {
                if (!_isInit_HelpConfig_name)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HelpConfig_name)
                        {
                            _HelpConfig_name = GetExcelData<HelpConfig>()["name"];
                            _isInit_HelpConfig_name = true;
                        }
                    }
                }
                return _HelpConfig_name;
            }
        }


        private bool _isInit_HelpPetCfg_id;
        private DictionGetter<HelpPetCfg> _HelpPetCfg_id;
        public DictionGetter<HelpPetCfg> HelpPetCfg_id
        {
            get
            {
                if (!_isInit_HelpPetCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HelpPetCfg_id)
                        {
                            _HelpPetCfg_id = GetExcelData<HelpPetCfg>()["id"];
                            _isInit_HelpPetCfg_id = true;
                        }
                    }
                }
                return _HelpPetCfg_id;
            }
        }


        private bool _isInit_HelpTipContentConfig_id;
        private DictionGetter<HelpTipContentConfig> _HelpTipContentConfig_id;
        public DictionGetter<HelpTipContentConfig> HelpTipContentConfig_id
        {
            get
            {
                if (!_isInit_HelpTipContentConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HelpTipContentConfig_id)
                        {
                            _HelpTipContentConfig_id = GetExcelData<HelpTipContentConfig>()["id"];
                            _isInit_HelpTipContentConfig_id = true;
                        }
                    }
                }
                return _HelpTipContentConfig_id;
            }
        }


        private bool _isInit_HelpTipPageConfig_id;
        private DictionGetter<HelpTipPageConfig> _HelpTipPageConfig_id;
        public DictionGetter<HelpTipPageConfig> HelpTipPageConfig_id
        {
            get
            {
                if (!_isInit_HelpTipPageConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_HelpTipPageConfig_id)
                        {
                            _HelpTipPageConfig_id = GetExcelData<HelpTipPageConfig>()["id"];
                            _isInit_HelpTipPageConfig_id = true;
                        }
                    }
                }
                return _HelpTipPageConfig_id;
            }
        }


        private bool _isInit_InscriptionCfg_id;
        private DictionGetter<InscriptionCfg> _InscriptionCfg_id;
        public DictionGetter<InscriptionCfg> InscriptionCfg_id
        {
            get
            {
                if (!_isInit_InscriptionCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_InscriptionCfg_id)
                        {
                            _InscriptionCfg_id = GetExcelData<InscriptionCfg>()["id"];
                            _isInit_InscriptionCfg_id = true;
                        }
                    }
                }
                return _InscriptionCfg_id;
            }
        }


        private bool _isInit_Item_id;
        private DictionGetter<Item> _Item_id;
        public DictionGetter<Item> Item_id
        {
            get
            {
                if (!_isInit_Item_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Item_id)
                        {
                            _Item_id = GetExcelData<Item>()["id"];
                            _isInit_Item_id = true;
                        }
                    }
                }
                return _Item_id;
            }
        }


        private bool _isInit_ItemCard_id;
        private DictionGetter<ItemCard> _ItemCard_id;
        public DictionGetter<ItemCard> ItemCard_id
        {
            get
            {
                if (!_isInit_ItemCard_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ItemCard_id)
                        {
                            _ItemCard_id = GetExcelData<ItemCard>()["id"];
                            _isInit_ItemCard_id = true;
                        }
                    }
                }
                return _ItemCard_id;
            }
        }


        private bool _isInit_ItemPetAwakeExpConfig_itemid;
        private DictionGetter<ItemPetAwakeExpConfig> _ItemPetAwakeExpConfig_itemid;
        public DictionGetter<ItemPetAwakeExpConfig> ItemPetAwakeExpConfig_itemid
        {
            get
            {
                if (!_isInit_ItemPetAwakeExpConfig_itemid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ItemPetAwakeExpConfig_itemid)
                        {
                            _ItemPetAwakeExpConfig_itemid = GetExcelData<ItemPetAwakeExpConfig>()["itemid"];
                            _isInit_ItemPetAwakeExpConfig_itemid = true;
                        }
                    }
                }
                return _ItemPetAwakeExpConfig_itemid;
            }
        }


        private bool _isInit_KeyNodeConfig_id;
        private DictionGetter<KeyNodeConfig> _KeyNodeConfig_id;
        public DictionGetter<KeyNodeConfig> KeyNodeConfig_id
        {
            get
            {
                if (!_isInit_KeyNodeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_KeyNodeConfig_id)
                        {
                            _KeyNodeConfig_id = GetExcelData<KeyNodeConfig>()["id"];
                            _isInit_KeyNodeConfig_id = true;
                        }
                    }
                }
                return _KeyNodeConfig_id;
            }
        }


        private bool _isInit_LinkConfig_id;
        private DictionGetter<LinkConfig> _LinkConfig_id;
        public DictionGetter<LinkConfig> LinkConfig_id
        {
            get
            {
                if (!_isInit_LinkConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_LinkConfig_id)
                        {
                            _LinkConfig_id = GetExcelData<LinkConfig>()["id"];
                            _isInit_LinkConfig_id = true;
                        }
                    }
                }
                return _LinkConfig_id;
            }
        }


        private bool _isInit_LoadingBgRandom_id;
        private DictionGetter<LoadingBgRandom> _LoadingBgRandom_id;
        public DictionGetter<LoadingBgRandom> LoadingBgRandom_id
        {
            get
            {
                if (!_isInit_LoadingBgRandom_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_LoadingBgRandom_id)
                        {
                            _LoadingBgRandom_id = GetExcelData<LoadingBgRandom>()["id"];
                            _isInit_LoadingBgRandom_id = true;
                        }
                    }
                }
                return _LoadingBgRandom_id;
            }
        }


        private bool _isInit_LoadingBgTipConfig_loadingbg;
        private DictionGetter<LoadingBgTipConfig> _LoadingBgTipConfig_loadingbg;
        public DictionGetter<LoadingBgTipConfig> LoadingBgTipConfig_loadingbg
        {
            get
            {
                if (!_isInit_LoadingBgTipConfig_loadingbg)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_LoadingBgTipConfig_loadingbg)
                        {
                            _LoadingBgTipConfig_loadingbg = GetExcelData<LoadingBgTipConfig>()["loadingbg"];
                            _isInit_LoadingBgTipConfig_loadingbg = true;
                        }
                    }
                }
                return _LoadingBgTipConfig_loadingbg;
            }
        }


        private bool _isInit_LoadingSubStyle_substyle;
        private DictionGetter<LoadingSubStyle> _LoadingSubStyle_substyle;
        public DictionGetter<LoadingSubStyle> LoadingSubStyle_substyle
        {
            get
            {
                if (!_isInit_LoadingSubStyle_substyle)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_LoadingSubStyle_substyle)
                        {
                            _LoadingSubStyle_substyle = GetExcelData<LoadingSubStyle>()["substyle"];
                            _isInit_LoadingSubStyle_substyle = true;
                        }
                    }
                }
                return _LoadingSubStyle_substyle;
            }
        }


        private bool _isInit_MailTemplateConfig_templateid;
        private DictionGetter<MailTemplateConfig> _MailTemplateConfig_templateid;
        public DictionGetter<MailTemplateConfig> MailTemplateConfig_templateid
        {
            get
            {
                if (!_isInit_MailTemplateConfig_templateid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MailTemplateConfig_templateid)
                        {
                            _MailTemplateConfig_templateid = GetExcelData<MailTemplateConfig>()["templateid"];
                            _isInit_MailTemplateConfig_templateid = true;
                        }
                    }
                }
                return _MailTemplateConfig_templateid;
            }
        }


        private bool _isInit_MainLineCheckPoint_id;
        private DictionGetter<MainLineCheckPoint> _MainLineCheckPoint_id;
        public DictionGetter<MainLineCheckPoint> MainLineCheckPoint_id
        {
            get
            {
                if (!_isInit_MainLineCheckPoint_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineCheckPoint_id)
                        {
                            _MainLineCheckPoint_id = GetExcelData<MainLineCheckPoint>()["id"];
                            _isInit_MainLineCheckPoint_id = true;
                        }
                    }
                }
                return _MainLineCheckPoint_id;
            }
        }


        private bool _isInit_MainLineCheckPointDesc_id;
        private DictionGetter<MainLineCheckPointDesc> _MainLineCheckPointDesc_id;
        public DictionGetter<MainLineCheckPointDesc> MainLineCheckPointDesc_id
        {
            get
            {
                if (!_isInit_MainLineCheckPointDesc_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineCheckPointDesc_id)
                        {
                            _MainLineCheckPointDesc_id = GetExcelData<MainLineCheckPointDesc>()["id"];
                            _isInit_MainLineCheckPointDesc_id = true;
                        }
                    }
                }
                return _MainLineCheckPointDesc_id;
            }
        }


        private bool _isInit_MainLineCheckPointEvent_id;
        private DictionGetter<MainLineCheckPointEvent> _MainLineCheckPointEvent_id;
        public DictionGetter<MainLineCheckPointEvent> MainLineCheckPointEvent_id
        {
            get
            {
                if (!_isInit_MainLineCheckPointEvent_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineCheckPointEvent_id)
                        {
                            _MainLineCheckPointEvent_id = GetExcelData<MainLineCheckPointEvent>()["id"];
                            _isInit_MainLineCheckPointEvent_id = true;
                        }
                    }
                }
                return _MainLineCheckPointEvent_id;
            }
        }


        private bool _isInit_MainLineComics_id;
        private DictionGetter<MainLineComics> _MainLineComics_id;
        public DictionGetter<MainLineComics> MainLineComics_id
        {
            get
            {
                if (!_isInit_MainLineComics_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineComics_id)
                        {
                            _MainLineComics_id = GetExcelData<MainLineComics>()["id"];
                            _isInit_MainLineComics_id = true;
                        }
                    }
                }
                return _MainLineComics_id;
            }
        }


        private bool _isInit_MainLineEpisodeConfig_id;
        private DictionGetter<MainLineEpisodeConfig> _MainLineEpisodeConfig_id;
        public DictionGetter<MainLineEpisodeConfig> MainLineEpisodeConfig_id
        {
            get
            {
                if (!_isInit_MainLineEpisodeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineEpisodeConfig_id)
                        {
                            _MainLineEpisodeConfig_id = GetExcelData<MainLineEpisodeConfig>()["id"];
                            _isInit_MainLineEpisodeConfig_id = true;
                        }
                    }
                }
                return _MainLineEpisodeConfig_id;
            }
        }


        private bool _isInit_MainLineEpisodeNodeConfig_id;
        private DictionGetter<MainLineEpisodeNodeConfig> _MainLineEpisodeNodeConfig_id;
        public DictionGetter<MainLineEpisodeNodeConfig> MainLineEpisodeNodeConfig_id
        {
            get
            {
                if (!_isInit_MainLineEpisodeNodeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineEpisodeNodeConfig_id)
                        {
                            _MainLineEpisodeNodeConfig_id = GetExcelData<MainLineEpisodeNodeConfig>()["id"];
                            _isInit_MainLineEpisodeNodeConfig_id = true;
                        }
                    }
                }
                return _MainLineEpisodeNodeConfig_id;
            }
        }


        private bool _isInit_MainLineEpisodePlotReviewConfig_id;
        private DictionGetter<MainLineEpisodePlotReviewConfig> _MainLineEpisodePlotReviewConfig_id;
        public DictionGetter<MainLineEpisodePlotReviewConfig> MainLineEpisodePlotReviewConfig_id
        {
            get
            {
                if (!_isInit_MainLineEpisodePlotReviewConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineEpisodePlotReviewConfig_id)
                        {
                            _MainLineEpisodePlotReviewConfig_id = GetExcelData<MainLineEpisodePlotReviewConfig>()["id"];
                            _isInit_MainLineEpisodePlotReviewConfig_id = true;
                        }
                    }
                }
                return _MainLineEpisodePlotReviewConfig_id;
            }
        }


        private bool _isInit_MainLineMission_id;
        private DictionGetter<MainLineMission> _MainLineMission_id;
        public DictionGetter<MainLineMission> MainLineMission_id
        {
            get
            {
                if (!_isInit_MainLineMission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineMission_id)
                        {
                            _MainLineMission_id = GetExcelData<MainLineMission>()["id"];
                            _isInit_MainLineMission_id = true;
                        }
                    }
                }
                return _MainLineMission_id;
            }
        }


        private bool _isInit_MainLineNode_id;
        private DictionGetter<MainLineNode> _MainLineNode_id;
        public DictionGetter<MainLineNode> MainLineNode_id
        {
            get
            {
                if (!_isInit_MainLineNode_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineNode_id)
                        {
                            _MainLineNode_id = GetExcelData<MainLineNode>()["id"];
                            _isInit_MainLineNode_id = true;
                        }
                    }
                }
                return _MainLineNode_id;
            }
        }


        private bool _isInit_MainLineNodeOpenEpisode_id;
        private DictionGetter<MainLineNodeOpenEpisode> _MainLineNodeOpenEpisode_id;
        public DictionGetter<MainLineNodeOpenEpisode> MainLineNodeOpenEpisode_id
        {
            get
            {
                if (!_isInit_MainLineNodeOpenEpisode_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineNodeOpenEpisode_id)
                        {
                            _MainLineNodeOpenEpisode_id = GetExcelData<MainLineNodeOpenEpisode>()["id"];
                            _isInit_MainLineNodeOpenEpisode_id = true;
                        }
                    }
                }
                return _MainLineNodeOpenEpisode_id;
            }
        }


        private bool _isInit_MainLineNodeShowReward_id;
        private DictionGetter<MainLineNodeShowReward> _MainLineNodeShowReward_id;
        public DictionGetter<MainLineNodeShowReward> MainLineNodeShowReward_id
        {
            get
            {
                if (!_isInit_MainLineNodeShowReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineNodeShowReward_id)
                        {
                            _MainLineNodeShowReward_id = GetExcelData<MainLineNodeShowReward>()["id"];
                            _isInit_MainLineNodeShowReward_id = true;
                        }
                    }
                }
                return _MainLineNodeShowReward_id;
            }
        }


        private bool _isInit_MainLineNodeSpecial_id;
        private DictionGetter<MainLineNodeSpecial> _MainLineNodeSpecial_id;
        public DictionGetter<MainLineNodeSpecial> MainLineNodeSpecial_id
        {
            get
            {
                if (!_isInit_MainLineNodeSpecial_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineNodeSpecial_id)
                        {
                            _MainLineNodeSpecial_id = GetExcelData<MainLineNodeSpecial>()["id"];
                            _isInit_MainLineNodeSpecial_id = true;
                        }
                    }
                }
                return _MainLineNodeSpecial_id;
            }
        }


        private bool _isInit_MainLineQuickOnHook_id;
        private DictionGetter<MainLineQuickOnHook> _MainLineQuickOnHook_id;
        public DictionGetter<MainLineQuickOnHook> MainLineQuickOnHook_id
        {
            get
            {
                if (!_isInit_MainLineQuickOnHook_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MainLineQuickOnHook_id)
                        {
                            _MainLineQuickOnHook_id = GetExcelData<MainLineQuickOnHook>()["id"];
                            _isInit_MainLineQuickOnHook_id = true;
                        }
                    }
                }
                return _MainLineQuickOnHook_id;
            }
        }


        private bool _isInit_MatchArenaConfig_id;
        private DictionGetter<MatchArenaConfig> _MatchArenaConfig_id;
        public DictionGetter<MatchArenaConfig> MatchArenaConfig_id
        {
            get
            {
                if (!_isInit_MatchArenaConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MatchArenaConfig_id)
                        {
                            _MatchArenaConfig_id = GetExcelData<MatchArenaConfig>()["id"];
                            _isInit_MatchArenaConfig_id = true;
                        }
                    }
                }
                return _MatchArenaConfig_id;
            }
        }


        private bool _isInit_MatchArenaDanConfig_id;
        private DictionGetter<MatchArenaDanConfig> _MatchArenaDanConfig_id;
        public DictionGetter<MatchArenaDanConfig> MatchArenaDanConfig_id
        {
            get
            {
                if (!_isInit_MatchArenaDanConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MatchArenaDanConfig_id)
                        {
                            _MatchArenaDanConfig_id = GetExcelData<MatchArenaDanConfig>()["id"];
                            _isInit_MatchArenaDanConfig_id = true;
                        }
                    }
                }
                return _MatchArenaDanConfig_id;
            }
        }


        private bool _isInit_MatchArenaDanInheritanceConfig_curdan;
        private DictionGetter<MatchArenaDanInheritanceConfig> _MatchArenaDanInheritanceConfig_curdan;
        public DictionGetter<MatchArenaDanInheritanceConfig> MatchArenaDanInheritanceConfig_curdan
        {
            get
            {
                if (!_isInit_MatchArenaDanInheritanceConfig_curdan)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MatchArenaDanInheritanceConfig_curdan)
                        {
                            _MatchArenaDanInheritanceConfig_curdan = GetExcelData<MatchArenaDanInheritanceConfig>()["curdan"];
                            _isInit_MatchArenaDanInheritanceConfig_curdan = true;
                        }
                    }
                }
                return _MatchArenaDanInheritanceConfig_curdan;
            }
        }


        private bool _isInit_MatchArenaLT_id;
        private DictionGetter<MatchArenaLT> _MatchArenaLT_id;
        public DictionGetter<MatchArenaLT> MatchArenaLT_id
        {
            get
            {
                if (!_isInit_MatchArenaLT_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MatchArenaLT_id)
                        {
                            _MatchArenaLT_id = GetExcelData<MatchArenaLT>()["id"];
                            _isInit_MatchArenaLT_id = true;
                        }
                    }
                }
                return _MatchArenaLT_id;
            }
        }


        private bool _isInit_MatchArenaSeasonConfig_id;
        private DictionGetter<MatchArenaSeasonConfig> _MatchArenaSeasonConfig_id;
        public DictionGetter<MatchArenaSeasonConfig> MatchArenaSeasonConfig_id
        {
            get
            {
                if (!_isInit_MatchArenaSeasonConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MatchArenaSeasonConfig_id)
                        {
                            _MatchArenaSeasonConfig_id = GetExcelData<MatchArenaSeasonConfig>()["id"];
                            _isInit_MatchArenaSeasonConfig_id = true;
                        }
                    }
                }
                return _MatchArenaSeasonConfig_id;
            }
        }


        private bool _isInit_MaxValueCfg_id;
        private DictionGetter<MaxValueCfg> _MaxValueCfg_id;
        public DictionGetter<MaxValueCfg> MaxValueCfg_id
        {
            get
            {
                if (!_isInit_MaxValueCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MaxValueCfg_id)
                        {
                            _MaxValueCfg_id = GetExcelData<MaxValueCfg>()["id"];
                            _isInit_MaxValueCfg_id = true;
                        }
                    }
                }
                return _MaxValueCfg_id;
            }
        }


        private bool _isInit_MineBaseConfig_type;
        private DictionGetter<MineBaseConfig> _MineBaseConfig_type;
        public DictionGetter<MineBaseConfig> MineBaseConfig_type
        {
            get
            {
                if (!_isInit_MineBaseConfig_type)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineBaseConfig_type)
                        {
                            _MineBaseConfig_type = GetExcelData<MineBaseConfig>()["type"];
                            _isInit_MineBaseConfig_type = true;
                        }
                    }
                }
                return _MineBaseConfig_type;
            }
        }


        private bool _isInit_MineConstructConfig_id;
        private DictionGetter<MineConstructConfig> _MineConstructConfig_id;
        public DictionGetter<MineConstructConfig> MineConstructConfig_id
        {
            get
            {
                if (!_isInit_MineConstructConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineConstructConfig_id)
                        {
                            _MineConstructConfig_id = GetExcelData<MineConstructConfig>()["id"];
                            _isInit_MineConstructConfig_id = true;
                        }
                    }
                }
                return _MineConstructConfig_id;
            }
        }


        private bool _isInit_MineDoubleRewardConfig_id;
        private DictionGetter<MineDoubleRewardConfig> _MineDoubleRewardConfig_id;
        public DictionGetter<MineDoubleRewardConfig> MineDoubleRewardConfig_id
        {
            get
            {
                if (!_isInit_MineDoubleRewardConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineDoubleRewardConfig_id)
                        {
                            _MineDoubleRewardConfig_id = GetExcelData<MineDoubleRewardConfig>()["id"];
                            _isInit_MineDoubleRewardConfig_id = true;
                        }
                    }
                }
                return _MineDoubleRewardConfig_id;
            }
        }


        private bool _isInit_MineGiftBaseCfg_cfgid;
        private DictionGetter<MineGiftBaseCfg> _MineGiftBaseCfg_cfgid;
        public DictionGetter<MineGiftBaseCfg> MineGiftBaseCfg_cfgid
        {
            get
            {
                if (!_isInit_MineGiftBaseCfg_cfgid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineGiftBaseCfg_cfgid)
                        {
                            _MineGiftBaseCfg_cfgid = GetExcelData<MineGiftBaseCfg>()["cfgid"];
                            _isInit_MineGiftBaseCfg_cfgid = true;
                        }
                    }
                }
                return _MineGiftBaseCfg_cfgid;
            }
        }


        private bool _isInit_MineGradeConfig_grade;
        private DictionGetter<MineGradeConfig> _MineGradeConfig_grade;
        public DictionGetter<MineGradeConfig> MineGradeConfig_grade
        {
            get
            {
                if (!_isInit_MineGradeConfig_grade)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineGradeConfig_grade)
                        {
                            _MineGradeConfig_grade = GetExcelData<MineGradeConfig>()["grade"];
                            _isInit_MineGradeConfig_grade = true;
                        }
                    }
                }
                return _MineGradeConfig_grade;
            }
        }


        private bool _isInit_MineRewardConfig_minerewardtype;
        private DictionGetter<MineRewardConfig> _MineRewardConfig_minerewardtype;
        public DictionGetter<MineRewardConfig> MineRewardConfig_minerewardtype
        {
            get
            {
                if (!_isInit_MineRewardConfig_minerewardtype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MineRewardConfig_minerewardtype)
                        {
                            _MineRewardConfig_minerewardtype = GetExcelData<MineRewardConfig>()["minerewardtype"];
                            _isInit_MineRewardConfig_minerewardtype = true;
                        }
                    }
                }
                return _MineRewardConfig_minerewardtype;
            }
        }


        private bool _isInit_Mission_id;
        private DictionGetter<Mission> _Mission_id;
        public DictionGetter<Mission> Mission_id
        {
            get
            {
                if (!_isInit_Mission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Mission_id)
                        {
                            _Mission_id = GetExcelData<Mission>()["id"];
                            _isInit_Mission_id = true;
                        }
                    }
                }
                return _Mission_id;
            }
        }


        private bool _isInit_MistActivityBossType_unittype;
        private DictionGetter<MistActivityBossType> _MistActivityBossType_unittype;
        public DictionGetter<MistActivityBossType> MistActivityBossType_unittype
        {
            get
            {
                if (!_isInit_MistActivityBossType_unittype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistActivityBossType_unittype)
                        {
                            _MistActivityBossType_unittype = GetExcelData<MistActivityBossType>()["unittype"];
                            _isInit_MistActivityBossType_unittype = true;
                        }
                    }
                }
                return _MistActivityBossType_unittype;
            }
        }


        private bool _isInit_MistBagConfig_bagid;
        private DictionGetter<MistBagConfig> _MistBagConfig_bagid;
        public DictionGetter<MistBagConfig> MistBagConfig_bagid
        {
            get
            {
                if (!_isInit_MistBagConfig_bagid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistBagConfig_bagid)
                        {
                            _MistBagConfig_bagid = GetExcelData<MistBagConfig>()["bagid"];
                            _isInit_MistBagConfig_bagid = true;
                        }
                    }
                }
                return _MistBagConfig_bagid;
            }
        }


        private bool _isInit_MistBox_rewardid;
        private DictionGetter<MistBox> _MistBox_rewardid;
        public DictionGetter<MistBox> MistBox_rewardid
        {
            get
            {
                if (!_isInit_MistBox_rewardid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistBox_rewardid)
                        {
                            _MistBox_rewardid = GetExcelData<MistBox>()["rewardid"];
                            _isInit_MistBox_rewardid = true;
                        }
                    }
                }
                return _MistBox_rewardid;
            }
        }


        private bool _isInit_MistBoxQualityIconConfig_quality;
        private DictionGetter<MistBoxQualityIconConfig> _MistBoxQualityIconConfig_quality;
        public DictionGetter<MistBoxQualityIconConfig> MistBoxQualityIconConfig_quality
        {
            get
            {
                if (!_isInit_MistBoxQualityIconConfig_quality)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistBoxQualityIconConfig_quality)
                        {
                            _MistBoxQualityIconConfig_quality = GetExcelData<MistBoxQualityIconConfig>()["quality"];
                            _isInit_MistBoxQualityIconConfig_quality = true;
                        }
                    }
                }
                return _MistBoxQualityIconConfig_quality;
            }
        }


        private bool _isInit_MistBuffConfig_id;
        private DictionGetter<MistBuffConfig> _MistBuffConfig_id;
        public DictionGetter<MistBuffConfig> MistBuffConfig_id
        {
            get
            {
                if (!_isInit_MistBuffConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistBuffConfig_id)
                        {
                            _MistBuffConfig_id = GetExcelData<MistBuffConfig>()["id"];
                            _isInit_MistBuffConfig_id = true;
                        }
                    }
                }
                return _MistBuffConfig_id;
            }
        }


        private bool _isInit_MistBusinessManReward_id;
        private DictionGetter<MistBusinessManReward> _MistBusinessManReward_id;
        public DictionGetter<MistBusinessManReward> MistBusinessManReward_id
        {
            get
            {
                if (!_isInit_MistBusinessManReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistBusinessManReward_id)
                        {
                            _MistBusinessManReward_id = GetExcelData<MistBusinessManReward>()["id"];
                            _isInit_MistBusinessManReward_id = true;
                        }
                    }
                }
                return _MistBusinessManReward_id;
            }
        }


        private bool _isInit_MistComboBornPosConfig_id;
        private DictionGetter<MistComboBornPosConfig> _MistComboBornPosConfig_id;
        public DictionGetter<MistComboBornPosConfig> MistComboBornPosConfig_id
        {
            get
            {
                if (!_isInit_MistComboBornPosConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistComboBornPosConfig_id)
                        {
                            _MistComboBornPosConfig_id = GetExcelData<MistComboBornPosConfig>()["id"];
                            _isInit_MistComboBornPosConfig_id = true;
                        }
                    }
                }
                return _MistComboBornPosConfig_id;
            }
        }


        private bool _isInit_MistCommonBox_id;
        private DictionGetter<MistCommonBox> _MistCommonBox_id;
        public DictionGetter<MistCommonBox> MistCommonBox_id
        {
            get
            {
                if (!_isInit_MistCommonBox_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistCommonBox_id)
                        {
                            _MistCommonBox_id = GetExcelData<MistCommonBox>()["id"];
                            _isInit_MistCommonBox_id = true;
                        }
                    }
                }
                return _MistCommonBox_id;
            }
        }


        private bool _isInit_MistCommonConfig_mistlevel;
        private DictionGetter<MistCommonConfig> _MistCommonConfig_mistlevel;
        public DictionGetter<MistCommonConfig> MistCommonConfig_mistlevel
        {
            get
            {
                if (!_isInit_MistCommonConfig_mistlevel)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistCommonConfig_mistlevel)
                        {
                            _MistCommonConfig_mistlevel = GetExcelData<MistCommonConfig>()["mistlevel"];
                            _isInit_MistCommonConfig_mistlevel = true;
                        }
                    }
                }
                return _MistCommonConfig_mistlevel;
            }
        }


        private bool _isInit_MistDecipheringColumn_id;
        private DictionGetter<MistDecipheringColumn> _MistDecipheringColumn_id;
        public DictionGetter<MistDecipheringColumn> MistDecipheringColumn_id
        {
            get
            {
                if (!_isInit_MistDecipheringColumn_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistDecipheringColumn_id)
                        {
                            _MistDecipheringColumn_id = GetExcelData<MistDecipheringColumn>()["id"];
                            _isInit_MistDecipheringColumn_id = true;
                        }
                    }
                }
                return _MistDecipheringColumn_id;
            }
        }


        private bool _isInit_MistDynamicBtn_id;
        private DictionGetter<MistDynamicBtn> _MistDynamicBtn_id;
        public DictionGetter<MistDynamicBtn> MistDynamicBtn_id
        {
            get
            {
                if (!_isInit_MistDynamicBtn_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistDynamicBtn_id)
                        {
                            _MistDynamicBtn_id = GetExcelData<MistDynamicBtn>()["id"];
                            _isInit_MistDynamicBtn_id = true;
                        }
                    }
                }
                return _MistDynamicBtn_id;
            }
        }


        private bool _isInit_MistEliteMonsterConfig_id;
        private DictionGetter<MistEliteMonsterConfig> _MistEliteMonsterConfig_id;
        public DictionGetter<MistEliteMonsterConfig> MistEliteMonsterConfig_id
        {
            get
            {
                if (!_isInit_MistEliteMonsterConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistEliteMonsterConfig_id)
                        {
                            _MistEliteMonsterConfig_id = GetExcelData<MistEliteMonsterConfig>()["id"];
                            _isInit_MistEliteMonsterConfig_id = true;
                        }
                    }
                }
                return _MistEliteMonsterConfig_id;
            }
        }


        private bool _isInit_MistEmojiConfig_id;
        private DictionGetter<MistEmojiConfig> _MistEmojiConfig_id;
        public DictionGetter<MistEmojiConfig> MistEmojiConfig_id
        {
            get
            {
                if (!_isInit_MistEmojiConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistEmojiConfig_id)
                        {
                            _MistEmojiConfig_id = GetExcelData<MistEmojiConfig>()["id"];
                            _isInit_MistEmojiConfig_id = true;
                        }
                    }
                }
                return _MistEmojiConfig_id;
            }
        }


        private bool _isInit_MistFightBuff_id;
        private DictionGetter<MistFightBuff> _MistFightBuff_id;
        public DictionGetter<MistFightBuff> MistFightBuff_id
        {
            get
            {
                if (!_isInit_MistFightBuff_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistFightBuff_id)
                        {
                            _MistFightBuff_id = GetExcelData<MistFightBuff>()["id"];
                            _isInit_MistFightBuff_id = true;
                        }
                    }
                }
                return _MistFightBuff_id;
            }
        }


        private bool _isInit_MistGhostRankReward_rank;
        private DictionGetter<MistGhostRankReward> _MistGhostRankReward_rank;
        public DictionGetter<MistGhostRankReward> MistGhostRankReward_rank
        {
            get
            {
                if (!_isInit_MistGhostRankReward_rank)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistGhostRankReward_rank)
                        {
                            _MistGhostRankReward_rank = GetExcelData<MistGhostRankReward>()["rank"];
                            _isInit_MistGhostRankReward_rank = true;
                        }
                    }
                }
                return _MistGhostRankReward_rank;
            }
        }


        private bool _isInit_MistGoblinConfig_id;
        private DictionGetter<MistGoblinConfig> _MistGoblinConfig_id;
        public DictionGetter<MistGoblinConfig> MistGoblinConfig_id
        {
            get
            {
                if (!_isInit_MistGoblinConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistGoblinConfig_id)
                        {
                            _MistGoblinConfig_id = GetExcelData<MistGoblinConfig>()["id"];
                            _isInit_MistGoblinConfig_id = true;
                        }
                    }
                }
                return _MistGoblinConfig_id;
            }
        }


        private bool _isInit_MistIntegralReward_index;
        private DictionGetter<MistIntegralReward> _MistIntegralReward_index;
        public DictionGetter<MistIntegralReward> MistIntegralReward_index
        {
            get
            {
                if (!_isInit_MistIntegralReward_index)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistIntegralReward_index)
                        {
                            _MistIntegralReward_index = GetExcelData<MistIntegralReward>()["index"];
                            _isInit_MistIntegralReward_index = true;
                        }
                    }
                }
                return _MistIntegralReward_index;
            }
        }


        private bool _isInit_MistItem_itemid;
        private DictionGetter<MistItem> _MistItem_itemid;
        public DictionGetter<MistItem> MistItem_itemid
        {
            get
            {
                if (!_isInit_MistItem_itemid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistItem_itemid)
                        {
                            _MistItem_itemid = GetExcelData<MistItem>()["itemid"];
                            _isInit_MistItem_itemid = true;
                        }
                    }
                }
                return _MistItem_itemid;
            }
        }


        private bool _isInit_MistJewelryConfig_id;
        private DictionGetter<MistJewelryConfig> _MistJewelryConfig_id;
        public DictionGetter<MistJewelryConfig> MistJewelryConfig_id
        {
            get
            {
                if (!_isInit_MistJewelryConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistJewelryConfig_id)
                        {
                            _MistJewelryConfig_id = GetExcelData<MistJewelryConfig>()["id"];
                            _isInit_MistJewelryConfig_id = true;
                        }
                    }
                }
                return _MistJewelryConfig_id;
            }
        }


        private bool _isInit_MistLootPackCarryConfig_id;
        private DictionGetter<MistLootPackCarryConfig> _MistLootPackCarryConfig_id;
        public DictionGetter<MistLootPackCarryConfig> MistLootPackCarryConfig_id
        {
            get
            {
                if (!_isInit_MistLootPackCarryConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistLootPackCarryConfig_id)
                        {
                            _MistLootPackCarryConfig_id = GetExcelData<MistLootPackCarryConfig>()["id"];
                            _isInit_MistLootPackCarryConfig_id = true;
                        }
                    }
                }
                return _MistLootPackCarryConfig_id;
            }
        }


        private bool _isInit_MistMapConfig_mapid;
        private DictionGetter<MistMapConfig> _MistMapConfig_mapid;
        public DictionGetter<MistMapConfig> MistMapConfig_mapid
        {
            get
            {
                if (!_isInit_MistMapConfig_mapid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistMapConfig_mapid)
                        {
                            _MistMapConfig_mapid = GetExcelData<MistMapConfig>()["mapid"];
                            _isInit_MistMapConfig_mapid = true;
                        }
                    }
                }
                return _MistMapConfig_mapid;
            }
        }


        private bool _isInit_MistMazeExpandConfig_id;
        private DictionGetter<MistMazeExpandConfig> _MistMazeExpandConfig_id;
        public DictionGetter<MistMazeExpandConfig> MistMazeExpandConfig_id
        {
            get
            {
                if (!_isInit_MistMazeExpandConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistMazeExpandConfig_id)
                        {
                            _MistMazeExpandConfig_id = GetExcelData<MistMazeExpandConfig>()["id"];
                            _isInit_MistMazeExpandConfig_id = true;
                        }
                    }
                }
                return _MistMazeExpandConfig_id;
            }
        }


        private bool _isInit_MistMonsterFightConfig_id;
        private DictionGetter<MistMonsterFightConfig> _MistMonsterFightConfig_id;
        public DictionGetter<MistMonsterFightConfig> MistMonsterFightConfig_id
        {
            get
            {
                if (!_isInit_MistMonsterFightConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistMonsterFightConfig_id)
                        {
                            _MistMonsterFightConfig_id = GetExcelData<MistMonsterFightConfig>()["id"];
                            _isInit_MistMonsterFightConfig_id = true;
                        }
                    }
                }
                return _MistMonsterFightConfig_id;
            }
        }


        private bool _isInit_MistMoveEffectConfig_id;
        private DictionGetter<MistMoveEffectConfig> _MistMoveEffectConfig_id;
        public DictionGetter<MistMoveEffectConfig> MistMoveEffectConfig_id
        {
            get
            {
                if (!_isInit_MistMoveEffectConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistMoveEffectConfig_id)
                        {
                            _MistMoveEffectConfig_id = GetExcelData<MistMoveEffectConfig>()["id"];
                            _isInit_MistMoveEffectConfig_id = true;
                        }
                    }
                }
                return _MistMoveEffectConfig_id;
            }
        }


        private bool _isInit_MistNewbieTaskConfig_id;
        private DictionGetter<MistNewbieTaskConfig> _MistNewbieTaskConfig_id;
        public DictionGetter<MistNewbieTaskConfig> MistNewbieTaskConfig_id
        {
            get
            {
                if (!_isInit_MistNewbieTaskConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistNewbieTaskConfig_id)
                        {
                            _MistNewbieTaskConfig_id = GetExcelData<MistNewbieTaskConfig>()["id"];
                            _isInit_MistNewbieTaskConfig_id = true;
                        }
                    }
                }
                return _MistNewbieTaskConfig_id;
            }
        }


        private bool _isInit_MistNpcTaskConfig_id;
        private DictionGetter<MistNpcTaskConfig> _MistNpcTaskConfig_id;
        public DictionGetter<MistNpcTaskConfig> MistNpcTaskConfig_id
        {
            get
            {
                if (!_isInit_MistNpcTaskConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistNpcTaskConfig_id)
                        {
                            _MistNpcTaskConfig_id = GetExcelData<MistNpcTaskConfig>()["id"];
                            _isInit_MistNpcTaskConfig_id = true;
                        }
                    }
                }
                return _MistNpcTaskConfig_id;
            }
        }


        private bool _isInit_MistOptionalBoxConfig_id;
        private DictionGetter<MistOptionalBoxConfig> _MistOptionalBoxConfig_id;
        public DictionGetter<MistOptionalBoxConfig> MistOptionalBoxConfig_id
        {
            get
            {
                if (!_isInit_MistOptionalBoxConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistOptionalBoxConfig_id)
                        {
                            _MistOptionalBoxConfig_id = GetExcelData<MistOptionalBoxConfig>()["id"];
                            _isInit_MistOptionalBoxConfig_id = true;
                        }
                    }
                }
                return _MistOptionalBoxConfig_id;
            }
        }


        private bool _isInit_MistPlayerSkillCfg_id;
        private DictionGetter<MistPlayerSkillCfg> _MistPlayerSkillCfg_id;
        public DictionGetter<MistPlayerSkillCfg> MistPlayerSkillCfg_id
        {
            get
            {
                if (!_isInit_MistPlayerSkillCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistPlayerSkillCfg_id)
                        {
                            _MistPlayerSkillCfg_id = GetExcelData<MistPlayerSkillCfg>()["id"];
                            _isInit_MistPlayerSkillCfg_id = true;
                        }
                    }
                }
                return _MistPlayerSkillCfg_id;
            }
        }


        private bool _isInit_MistRuleUIConfig_id;
        private DictionGetter<MistRuleUIConfig> _MistRuleUIConfig_id;
        public DictionGetter<MistRuleUIConfig> MistRuleUIConfig_id
        {
            get
            {
                if (!_isInit_MistRuleUIConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistRuleUIConfig_id)
                        {
                            _MistRuleUIConfig_id = GetExcelData<MistRuleUIConfig>()["id"];
                            _isInit_MistRuleUIConfig_id = true;
                        }
                    }
                }
                return _MistRuleUIConfig_id;
            }
        }


        private bool _isInit_MistScheduleConfig_id;
        private DictionGetter<MistScheduleConfig> _MistScheduleConfig_id;
        public DictionGetter<MistScheduleConfig> MistScheduleConfig_id
        {
            get
            {
                if (!_isInit_MistScheduleConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistScheduleConfig_id)
                        {
                            _MistScheduleConfig_id = GetExcelData<MistScheduleConfig>()["id"];
                            _isInit_MistScheduleConfig_id = true;
                        }
                    }
                }
                return _MistScheduleConfig_id;
            }
        }


        private bool _isInit_MistSealColumn_id;
        private DictionGetter<MistSealColumn> _MistSealColumn_id;
        public DictionGetter<MistSealColumn> MistSealColumn_id
        {
            get
            {
                if (!_isInit_MistSealColumn_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistSealColumn_id)
                        {
                            _MistSealColumn_id = GetExcelData<MistSealColumn>()["id"];
                            _isInit_MistSealColumn_id = true;
                        }
                    }
                }
                return _MistSealColumn_id;
            }
        }


        private bool _isInit_MistSeasonConfig_id;
        private DictionGetter<MistSeasonConfig> _MistSeasonConfig_id;
        public DictionGetter<MistSeasonConfig> MistSeasonConfig_id
        {
            get
            {
                if (!_isInit_MistSeasonConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistSeasonConfig_id)
                        {
                            _MistSeasonConfig_id = GetExcelData<MistSeasonConfig>()["id"];
                            _isInit_MistSeasonConfig_id = true;
                        }
                    }
                }
                return _MistSeasonConfig_id;
            }
        }


        private bool _isInit_MistSeasonMission_id;
        private DictionGetter<MistSeasonMission> _MistSeasonMission_id;
        public DictionGetter<MistSeasonMission> MistSeasonMission_id
        {
            get
            {
                if (!_isInit_MistSeasonMission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistSeasonMission_id)
                        {
                            _MistSeasonMission_id = GetExcelData<MistSeasonMission>()["id"];
                            _isInit_MistSeasonMission_id = true;
                        }
                    }
                }
                return _MistSeasonMission_id;
            }
        }


        private bool _isInit_MistShop_id;
        private DictionGetter<MistShop> _MistShop_id;
        public DictionGetter<MistShop> MistShop_id
        {
            get
            {
                if (!_isInit_MistShop_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistShop_id)
                        {
                            _MistShop_id = GetExcelData<MistShop>()["id"];
                            _isInit_MistShop_id = true;
                        }
                    }
                }
                return _MistShop_id;
            }
        }


        private bool _isInit_MistSkillConfig_id;
        private DictionGetter<MistSkillConfig> _MistSkillConfig_id;
        public DictionGetter<MistSkillConfig> MistSkillConfig_id
        {
            get
            {
                if (!_isInit_MistSkillConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistSkillConfig_id)
                        {
                            _MistSkillConfig_id = GetExcelData<MistSkillConfig>()["id"];
                            _isInit_MistSkillConfig_id = true;
                        }
                    }
                }
                return _MistSkillConfig_id;
            }
        }


        private bool _isInit_MistTimeLimitActivity_id;
        private DictionGetter<MistTimeLimitActivity> _MistTimeLimitActivity_id;
        public DictionGetter<MistTimeLimitActivity> MistTimeLimitActivity_id
        {
            get
            {
                if (!_isInit_MistTimeLimitActivity_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistTimeLimitActivity_id)
                        {
                            _MistTimeLimitActivity_id = GetExcelData<MistTimeLimitActivity>()["id"];
                            _isInit_MistTimeLimitActivity_id = true;
                        }
                    }
                }
                return _MistTimeLimitActivity_id;
            }
        }


        private bool _isInit_MistTimeLimitMission_id;
        private DictionGetter<MistTimeLimitMission> _MistTimeLimitMission_id;
        public DictionGetter<MistTimeLimitMission> MistTimeLimitMission_id
        {
            get
            {
                if (!_isInit_MistTimeLimitMission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistTimeLimitMission_id)
                        {
                            _MistTimeLimitMission_id = GetExcelData<MistTimeLimitMission>()["id"];
                            _isInit_MistTimeLimitMission_id = true;
                        }
                    }
                }
                return _MistTimeLimitMission_id;
            }
        }


        private bool _isInit_MistTrapConfig_traptype;
        private DictionGetter<MistTrapConfig> _MistTrapConfig_traptype;
        public DictionGetter<MistTrapConfig> MistTrapConfig_traptype
        {
            get
            {
                if (!_isInit_MistTrapConfig_traptype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistTrapConfig_traptype)
                        {
                            _MistTrapConfig_traptype = GetExcelData<MistTrapConfig>()["traptype"];
                            _isInit_MistTrapConfig_traptype = true;
                        }
                    }
                }
                return _MistTrapConfig_traptype;
            }
        }


        private bool _isInit_MistTriggerEffect_effectid;
        private DictionGetter<MistTriggerEffect> _MistTriggerEffect_effectid;
        public DictionGetter<MistTriggerEffect> MistTriggerEffect_effectid
        {
            get
            {
                if (!_isInit_MistTriggerEffect_effectid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistTriggerEffect_effectid)
                        {
                            _MistTriggerEffect_effectid = GetExcelData<MistTriggerEffect>()["effectid"];
                            _isInit_MistTriggerEffect_effectid = true;
                        }
                    }
                }
                return _MistTriggerEffect_effectid;
            }
        }


        private bool _isInit_MistUnitImageConfig_key;
        private DictionGetter<MistUnitImageConfig> _MistUnitImageConfig_key;
        public DictionGetter<MistUnitImageConfig> MistUnitImageConfig_key
        {
            get
            {
                if (!_isInit_MistUnitImageConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistUnitImageConfig_key)
                        {
                            _MistUnitImageConfig_key = GetExcelData<MistUnitImageConfig>()["key"];
                            _isInit_MistUnitImageConfig_key = true;
                        }
                    }
                }
                return _MistUnitImageConfig_key;
            }
        }


        private bool _isInit_MistUnitPerform_id;
        private DictionGetter<MistUnitPerform> _MistUnitPerform_id;
        public DictionGetter<MistUnitPerform> MistUnitPerform_id
        {
            get
            {
                if (!_isInit_MistUnitPerform_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistUnitPerform_id)
                        {
                            _MistUnitPerform_id = GetExcelData<MistUnitPerform>()["id"];
                            _isInit_MistUnitPerform_id = true;
                        }
                    }
                }
                return _MistUnitPerform_id;
            }
        }


        private bool _isInit_MistUnitTypeConfig_unittype;
        private DictionGetter<MistUnitTypeConfig> _MistUnitTypeConfig_unittype;
        public DictionGetter<MistUnitTypeConfig> MistUnitTypeConfig_unittype
        {
            get
            {
                if (!_isInit_MistUnitTypeConfig_unittype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistUnitTypeConfig_unittype)
                        {
                            _MistUnitTypeConfig_unittype = GetExcelData<MistUnitTypeConfig>()["unittype"];
                            _isInit_MistUnitTypeConfig_unittype = true;
                        }
                    }
                }
                return _MistUnitTypeConfig_unittype;
            }
        }


        private bool _isInit_MistUnitWord_id;
        private DictionGetter<MistUnitWord> _MistUnitWord_id;
        public DictionGetter<MistUnitWord> MistUnitWord_id
        {
            get
            {
                if (!_isInit_MistUnitWord_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistUnitWord_id)
                        {
                            _MistUnitWord_id = GetExcelData<MistUnitWord>()["id"];
                            _isInit_MistUnitWord_id = true;
                        }
                    }
                }
                return _MistUnitWord_id;
            }
        }


        private bool _isInit_MistVirtualMapConfig_unitid;
        private DictionGetter<MistVirtualMapConfig> _MistVirtualMapConfig_unitid;
        public DictionGetter<MistVirtualMapConfig> MistVirtualMapConfig_unitid
        {
            get
            {
                if (!_isInit_MistVirtualMapConfig_unitid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistVirtualMapConfig_unitid)
                        {
                            _MistVirtualMapConfig_unitid = GetExcelData<MistVirtualMapConfig>()["unitid"];
                            _isInit_MistVirtualMapConfig_unitid = true;
                        }
                    }
                }
                return _MistVirtualMapConfig_unitid;
            }
        }


        private bool _isInit_MistWordMapElementsConfig_id;
        private DictionGetter<MistWordMapElementsConfig> _MistWordMapElementsConfig_id;
        public DictionGetter<MistWordMapElementsConfig> MistWordMapElementsConfig_id
        {
            get
            {
                if (!_isInit_MistWordMapElementsConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistWordMapElementsConfig_id)
                        {
                            _MistWordMapElementsConfig_id = GetExcelData<MistWordMapElementsConfig>()["id"];
                            _isInit_MistWordMapElementsConfig_id = true;
                        }
                    }
                }
                return _MistWordMapElementsConfig_id;
            }
        }


        private bool _isInit_MistWordMapInfoConfig_mapid;
        private DictionGetter<MistWordMapInfoConfig> _MistWordMapInfoConfig_mapid;
        public DictionGetter<MistWordMapInfoConfig> MistWordMapInfoConfig_mapid
        {
            get
            {
                if (!_isInit_MistWordMapInfoConfig_mapid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistWordMapInfoConfig_mapid)
                        {
                            _MistWordMapInfoConfig_mapid = GetExcelData<MistWordMapInfoConfig>()["mapid"];
                            _isInit_MistWordMapInfoConfig_mapid = true;
                        }
                    }
                }
                return _MistWordMapInfoConfig_mapid;
            }
        }


        private bool _isInit_MistWorldMapConfig_mapid;
        private DictionGetter<MistWorldMapConfig> _MistWorldMapConfig_mapid;
        public DictionGetter<MistWorldMapConfig> MistWorldMapConfig_mapid
        {
            get
            {
                if (!_isInit_MistWorldMapConfig_mapid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistWorldMapConfig_mapid)
                        {
                            _MistWorldMapConfig_mapid = GetExcelData<MistWorldMapConfig>()["mapid"];
                            _isInit_MistWorldMapConfig_mapid = true;
                        }
                    }
                }
                return _MistWorldMapConfig_mapid;
            }
        }


        private bool _isInit_MistWorldMapConfig_maptileprefab;
        private DictionGetter<MistWorldMapConfig> _MistWorldMapConfig_maptileprefab;
        public DictionGetter<MistWorldMapConfig> MistWorldMapConfig_maptileprefab
        {
            get
            {
                if (!_isInit_MistWorldMapConfig_maptileprefab)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MistWorldMapConfig_maptileprefab)
                        {
                            _MistWorldMapConfig_maptileprefab = GetExcelData<MistWorldMapConfig>()["maptileprefab"];
                            _isInit_MistWorldMapConfig_maptileprefab = true;
                        }
                    }
                }
                return _MistWorldMapConfig_maptileprefab;
            }
        }


        private bool _isInit_MonsterConfig_id;
        private DictionGetter<MonsterConfig> _MonsterConfig_id;
        public DictionGetter<MonsterConfig> MonsterConfig_id
        {
            get
            {
                if (!_isInit_MonsterConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MonsterConfig_id)
                        {
                            _MonsterConfig_id = GetExcelData<MonsterConfig>()["id"];
                            _isInit_MonsterConfig_id = true;
                        }
                    }
                }
                return _MonsterConfig_id;
            }
        }


        private bool _isInit_MonsterDifficulty_id;
        private DictionGetter<MonsterDifficulty> _MonsterDifficulty_id;
        public DictionGetter<MonsterDifficulty> MonsterDifficulty_id
        {
            get
            {
                if (!_isInit_MonsterDifficulty_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MonsterDifficulty_id)
                        {
                            _MonsterDifficulty_id = GetExcelData<MonsterDifficulty>()["id"];
                            _isInit_MonsterDifficulty_id = true;
                        }
                    }
                }
                return _MonsterDifficulty_id;
            }
        }


        private bool _isInit_MonthlyCardConfig_id;
        private DictionGetter<MonthlyCardConfig> _MonthlyCardConfig_id;
        public DictionGetter<MonthlyCardConfig> MonthlyCardConfig_id
        {
            get
            {
                if (!_isInit_MonthlyCardConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_MonthlyCardConfig_id)
                        {
                            _MonthlyCardConfig_id = GetExcelData<MonthlyCardConfig>()["id"];
                            _isInit_MonthlyCardConfig_id = true;
                        }
                    }
                }
                return _MonthlyCardConfig_id;
            }
        }


        private bool _isInit_NewbeeConfig_step;
        private DictionGetter<NewbeeConfig> _NewbeeConfig_step;
        public DictionGetter<NewbeeConfig> NewbeeConfig_step
        {
            get
            {
                if (!_isInit_NewbeeConfig_step)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewbeeConfig_step)
                        {
                            _NewbeeConfig_step = GetExcelData<NewbeeConfig>()["step"];
                            _isInit_NewbeeConfig_step = true;
                        }
                    }
                }
                return _NewbeeConfig_step;
            }
        }


        private bool _isInit_NewBeeGiftCfg_id;
        private DictionGetter<NewBeeGiftCfg> _NewBeeGiftCfg_id;
        public DictionGetter<NewBeeGiftCfg> NewBeeGiftCfg_id
        {
            get
            {
                if (!_isInit_NewBeeGiftCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewBeeGiftCfg_id)
                        {
                            _NewBeeGiftCfg_id = GetExcelData<NewBeeGiftCfg>()["id"];
                            _isInit_NewBeeGiftCfg_id = true;
                        }
                    }
                }
                return _NewBeeGiftCfg_id;
            }
        }


        private bool _isInit_NewbeeTag_id;
        private DictionGetter<NewbeeTag> _NewbeeTag_id;
        public DictionGetter<NewbeeTag> NewbeeTag_id
        {
            get
            {
                if (!_isInit_NewbeeTag_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewbeeTag_id)
                        {
                            _NewbeeTag_id = GetExcelData<NewbeeTag>()["id"];
                            _isInit_NewbeeTag_id = true;
                        }
                    }
                }
                return _NewbeeTag_id;
            }
        }


        private bool _isInit_NewForeignInvasionBuildingsConfig_buildingid;
        private DictionGetter<NewForeignInvasionBuildingsConfig> _NewForeignInvasionBuildingsConfig_buildingid;
        public DictionGetter<NewForeignInvasionBuildingsConfig> NewForeignInvasionBuildingsConfig_buildingid
        {
            get
            {
                if (!_isInit_NewForeignInvasionBuildingsConfig_buildingid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewForeignInvasionBuildingsConfig_buildingid)
                        {
                            _NewForeignInvasionBuildingsConfig_buildingid = GetExcelData<NewForeignInvasionBuildingsConfig>()["buildingid"];
                            _isInit_NewForeignInvasionBuildingsConfig_buildingid = true;
                        }
                    }
                }
                return _NewForeignInvasionBuildingsConfig_buildingid;
            }
        }


        private bool _isInit_NewForeignInvasionConfig_id;
        private DictionGetter<NewForeignInvasionConfig> _NewForeignInvasionConfig_id;
        public DictionGetter<NewForeignInvasionConfig> NewForeignInvasionConfig_id
        {
            get
            {
                if (!_isInit_NewForeignInvasionConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewForeignInvasionConfig_id)
                        {
                            _NewForeignInvasionConfig_id = GetExcelData<NewForeignInvasionConfig>()["id"];
                            _isInit_NewForeignInvasionConfig_id = true;
                        }
                    }
                }
                return _NewForeignInvasionConfig_id;
            }
        }


        private bool _isInit_NewForeignInvasionRankingReward_id;
        private DictionGetter<NewForeignInvasionRankingReward> _NewForeignInvasionRankingReward_id;
        public DictionGetter<NewForeignInvasionRankingReward> NewForeignInvasionRankingReward_id
        {
            get
            {
                if (!_isInit_NewForeignInvasionRankingReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewForeignInvasionRankingReward_id)
                        {
                            _NewForeignInvasionRankingReward_id = GetExcelData<NewForeignInvasionRankingReward>()["id"];
                            _isInit_NewForeignInvasionRankingReward_id = true;
                        }
                    }
                }
                return _NewForeignInvasionRankingReward_id;
            }
        }


        private bool _isInit_NewTitleSytemConfig_id;
        private DictionGetter<NewTitleSytemConfig> _NewTitleSytemConfig_id;
        public DictionGetter<NewTitleSytemConfig> NewTitleSytemConfig_id
        {
            get
            {
                if (!_isInit_NewTitleSytemConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NewTitleSytemConfig_id)
                        {
                            _NewTitleSytemConfig_id = GetExcelData<NewTitleSytemConfig>()["id"];
                            _isInit_NewTitleSytemConfig_id = true;
                        }
                    }
                }
                return _NewTitleSytemConfig_id;
            }
        }


        private bool _isInit_NoviceCredit_points;
        private DictionGetter<NoviceCredit> _NoviceCredit_points;
        public DictionGetter<NoviceCredit> NoviceCredit_points
        {
            get
            {
                if (!_isInit_NoviceCredit_points)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NoviceCredit_points)
                        {
                            _NoviceCredit_points = GetExcelData<NoviceCredit>()["points"];
                            _isInit_NoviceCredit_points = true;
                        }
                    }
                }
                return _NoviceCredit_points;
            }
        }


        private bool _isInit_NoviceTask_id;
        private DictionGetter<NoviceTask> _NoviceTask_id;
        public DictionGetter<NoviceTask> NoviceTask_id
        {
            get
            {
                if (!_isInit_NoviceTask_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_NoviceTask_id)
                        {
                            _NoviceTask_id = GetExcelData<NoviceTask>()["id"];
                            _isInit_NoviceTask_id = true;
                        }
                    }
                }
                return _NoviceTask_id;
            }
        }


        private bool _isInit_OfferReward_id;
        private DictionGetter<OfferReward> _OfferReward_id;
        public DictionGetter<OfferReward> OfferReward_id
        {
            get
            {
                if (!_isInit_OfferReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_OfferReward_id)
                        {
                            _OfferReward_id = GetExcelData<OfferReward>()["id"];
                            _isInit_OfferReward_id = true;
                        }
                    }
                }
                return _OfferReward_id;
            }
        }


        private bool _isInit_OtherRarityConfig_id;
        private DictionGetter<OtherRarityConfig> _OtherRarityConfig_id;
        public DictionGetter<OtherRarityConfig> OtherRarityConfig_id
        {
            get
            {
                if (!_isInit_OtherRarityConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_OtherRarityConfig_id)
                        {
                            _OtherRarityConfig_id = GetExcelData<OtherRarityConfig>()["id"];
                            _isInit_OtherRarityConfig_id = true;
                        }
                    }
                }
                return _OtherRarityConfig_id;
            }
        }


        private bool _isInit_PatrolBuffDetail_buffid;
        private DictionGetter<PatrolBuffDetail> _PatrolBuffDetail_buffid;
        public DictionGetter<PatrolBuffDetail> PatrolBuffDetail_buffid
        {
            get
            {
                if (!_isInit_PatrolBuffDetail_buffid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PatrolBuffDetail_buffid)
                        {
                            _PatrolBuffDetail_buffid = GetExcelData<PatrolBuffDetail>()["buffid"];
                            _isInit_PatrolBuffDetail_buffid = true;
                        }
                    }
                }
                return _PatrolBuffDetail_buffid;
            }
        }


        private bool _isInit_PatrolConfig_id;
        private DictionGetter<PatrolConfig> _PatrolConfig_id;
        public DictionGetter<PatrolConfig> PatrolConfig_id
        {
            get
            {
                if (!_isInit_PatrolConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PatrolConfig_id)
                        {
                            _PatrolConfig_id = GetExcelData<PatrolConfig>()["id"];
                            _isInit_PatrolConfig_id = true;
                        }
                    }
                }
                return _PatrolConfig_id;
            }
        }


        private bool _isInit_PatrolGreed_greed;
        private DictionGetter<PatrolGreed> _PatrolGreed_greed;
        public DictionGetter<PatrolGreed> PatrolGreed_greed
        {
            get
            {
                if (!_isInit_PatrolGreed_greed)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PatrolGreed_greed)
                        {
                            _PatrolGreed_greed = GetExcelData<PatrolGreed>()["greed"];
                            _isInit_PatrolGreed_greed = true;
                        }
                    }
                }
                return _PatrolGreed_greed;
            }
        }


        private bool _isInit_PatrolMapTypeResConfig_id;
        private DictionGetter<PatrolMapTypeResConfig> _PatrolMapTypeResConfig_id;
        public DictionGetter<PatrolMapTypeResConfig> PatrolMapTypeResConfig_id
        {
            get
            {
                if (!_isInit_PatrolMapTypeResConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PatrolMapTypeResConfig_id)
                        {
                            _PatrolMapTypeResConfig_id = GetExcelData<PatrolMapTypeResConfig>()["id"];
                            _isInit_PatrolMapTypeResConfig_id = true;
                        }
                    }
                }
                return _PatrolMapTypeResConfig_id;
            }
        }


        private bool _isInit_PatrolMissionConfig_missionid;
        private DictionGetter<PatrolMissionConfig> _PatrolMissionConfig_missionid;
        public DictionGetter<PatrolMissionConfig> PatrolMissionConfig_missionid
        {
            get
            {
                if (!_isInit_PatrolMissionConfig_missionid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PatrolMissionConfig_missionid)
                        {
                            _PatrolMissionConfig_missionid = GetExcelData<PatrolMissionConfig>()["missionid"];
                            _isInit_PatrolMissionConfig_missionid = true;
                        }
                    }
                }
                return _PatrolMissionConfig_missionid;
            }
        }


        private bool _isInit_PayRewardConfig_id;
        private DictionGetter<PayRewardConfig> _PayRewardConfig_id;
        public DictionGetter<PayRewardConfig> PayRewardConfig_id
        {
            get
            {
                if (!_isInit_PayRewardConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PayRewardConfig_id)
                        {
                            _PayRewardConfig_id = GetExcelData<PayRewardConfig>()["id"];
                            _isInit_PayRewardConfig_id = true;
                        }
                    }
                }
                return _PayRewardConfig_id;
            }
        }


        private bool _isInit_PetAwakenConfig_id;
        private DictionGetter<PetAwakenConfig> _PetAwakenConfig_id;
        public DictionGetter<PetAwakenConfig> PetAwakenConfig_id
        {
            get
            {
                if (!_isInit_PetAwakenConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetAwakenConfig_id)
                        {
                            _PetAwakenConfig_id = GetExcelData<PetAwakenConfig>()["id"];
                            _isInit_PetAwakenConfig_id = true;
                        }
                    }
                }
                return _PetAwakenConfig_id;
            }
        }


        private bool _isInit_PetBagConfig_enlargetime;
        private DictionGetter<PetBagConfig> _PetBagConfig_enlargetime;
        public DictionGetter<PetBagConfig> PetBagConfig_enlargetime
        {
            get
            {
                if (!_isInit_PetBagConfig_enlargetime)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBagConfig_enlargetime)
                        {
                            _PetBagConfig_enlargetime = GetExcelData<PetBagConfig>()["enlargetime"];
                            _isInit_PetBagConfig_enlargetime = true;
                        }
                    }
                }
                return _PetBagConfig_enlargetime;
            }
        }


        private bool _isInit_PetBaseProperties_petid;
        private DictionGetter<PetBaseProperties> _PetBaseProperties_petid;
        public DictionGetter<PetBaseProperties> PetBaseProperties_petid
        {
            get
            {
                if (!_isInit_PetBaseProperties_petid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBaseProperties_petid)
                        {
                            _PetBaseProperties_petid = GetExcelData<PetBaseProperties>()["petid"];
                            _isInit_PetBaseProperties_petid = true;
                        }
                    }
                }
                return _PetBaseProperties_petid;
            }
        }


        private bool _isInit_PetBaseProperties_petdebrisid;
        private DictionGetter<PetBaseProperties> _PetBaseProperties_petdebrisid;
        public DictionGetter<PetBaseProperties> PetBaseProperties_petdebrisid
        {
            get
            {
                if (!_isInit_PetBaseProperties_petdebrisid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBaseProperties_petdebrisid)
                        {
                            _PetBaseProperties_petdebrisid = GetExcelData<PetBaseProperties>()["petdebrisid"];
                            _isInit_PetBaseProperties_petdebrisid = true;
                        }
                    }
                }
                return _PetBaseProperties_petdebrisid;
            }
        }


        private bool _isInit_PetBattleWikiCfg_id;
        private DictionGetter<PetBattleWikiCfg> _PetBattleWikiCfg_id;
        public DictionGetter<PetBattleWikiCfg> PetBattleWikiCfg_id
        {
            get
            {
                if (!_isInit_PetBattleWikiCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBattleWikiCfg_id)
                        {
                            _PetBattleWikiCfg_id = GetExcelData<PetBattleWikiCfg>()["id"];
                            _isInit_PetBattleWikiCfg_id = true;
                        }
                    }
                }
                return _PetBattleWikiCfg_id;
            }
        }


        private bool _isInit_PetBondConfig_id;
        private DictionGetter<PetBondConfig> _PetBondConfig_id;
        public DictionGetter<PetBondConfig> PetBondConfig_id
        {
            get
            {
                if (!_isInit_PetBondConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBondConfig_id)
                        {
                            _PetBondConfig_id = GetExcelData<PetBondConfig>()["id"];
                            _isInit_PetBondConfig_id = true;
                        }
                    }
                }
                return _PetBondConfig_id;
            }
        }


        private bool _isInit_PetBornConfig_id;
        private DictionGetter<PetBornConfig> _PetBornConfig_id;
        public DictionGetter<PetBornConfig> PetBornConfig_id
        {
            get
            {
                if (!_isInit_PetBornConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetBornConfig_id)
                        {
                            _PetBornConfig_id = GetExcelData<PetBornConfig>()["id"];
                            _isInit_PetBornConfig_id = true;
                        }
                    }
                }
                return _PetBornConfig_id;
            }
        }


        private bool _isInit_PetClassConfig_petclass;
        private DictionGetter<PetClassConfig> _PetClassConfig_petclass;
        public DictionGetter<PetClassConfig> PetClassConfig_petclass
        {
            get
            {
                if (!_isInit_PetClassConfig_petclass)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetClassConfig_petclass)
                        {
                            _PetClassConfig_petclass = GetExcelData<PetClassConfig>()["petclass"];
                            _isInit_PetClassConfig_petclass = true;
                        }
                    }
                }
                return _PetClassConfig_petclass;
            }
        }


        private bool _isInit_PetCollectLvCfg_lv;
        private DictionGetter<PetCollectLvCfg> _PetCollectLvCfg_lv;
        public DictionGetter<PetCollectLvCfg> PetCollectLvCfg_lv
        {
            get
            {
                if (!_isInit_PetCollectLvCfg_lv)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetCollectLvCfg_lv)
                        {
                            _PetCollectLvCfg_lv = GetExcelData<PetCollectLvCfg>()["lv"];
                            _isInit_PetCollectLvCfg_lv = true;
                        }
                    }
                }
                return _PetCollectLvCfg_lv;
            }
        }


        private bool _isInit_PetCoreConfig_id;
        private DictionGetter<PetCoreConfig> _PetCoreConfig_id;
        public DictionGetter<PetCoreConfig> PetCoreConfig_id
        {
            get
            {
                if (!_isInit_PetCoreConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetCoreConfig_id)
                        {
                            _PetCoreConfig_id = GetExcelData<PetCoreConfig>()["id"];
                            _isInit_PetCoreConfig_id = true;
                        }
                    }
                }
                return _PetCoreConfig_id;
            }
        }


        private bool _isInit_PetDieConfig_id;
        private DictionGetter<PetDieConfig> _PetDieConfig_id;
        public DictionGetter<PetDieConfig> PetDieConfig_id
        {
            get
            {
                if (!_isInit_PetDieConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetDieConfig_id)
                        {
                            _PetDieConfig_id = GetExcelData<PetDieConfig>()["id"];
                            _isInit_PetDieConfig_id = true;
                        }
                    }
                }
                return _PetDieConfig_id;
            }
        }


        private bool _isInit_PetEscapeBulletCfg_id;
        private DictionGetter<PetEscapeBulletCfg> _PetEscapeBulletCfg_id;
        public DictionGetter<PetEscapeBulletCfg> PetEscapeBulletCfg_id
        {
            get
            {
                if (!_isInit_PetEscapeBulletCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetEscapeBulletCfg_id)
                        {
                            _PetEscapeBulletCfg_id = GetExcelData<PetEscapeBulletCfg>()["id"];
                            _isInit_PetEscapeBulletCfg_id = true;
                        }
                    }
                }
                return _PetEscapeBulletCfg_id;
            }
        }


        private bool _isInit_PetEscapeBulletDropRuleCfg_id;
        private DictionGetter<PetEscapeBulletDropRuleCfg> _PetEscapeBulletDropRuleCfg_id;
        public DictionGetter<PetEscapeBulletDropRuleCfg> PetEscapeBulletDropRuleCfg_id
        {
            get
            {
                if (!_isInit_PetEscapeBulletDropRuleCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetEscapeBulletDropRuleCfg_id)
                        {
                            _PetEscapeBulletDropRuleCfg_id = GetExcelData<PetEscapeBulletDropRuleCfg>()["id"];
                            _isInit_PetEscapeBulletDropRuleCfg_id = true;
                        }
                    }
                }
                return _PetEscapeBulletDropRuleCfg_id;
            }
        }


        private bool _isInit_PetEscapeBulletInvokeCfg_id;
        private DictionGetter<PetEscapeBulletInvokeCfg> _PetEscapeBulletInvokeCfg_id;
        public DictionGetter<PetEscapeBulletInvokeCfg> PetEscapeBulletInvokeCfg_id
        {
            get
            {
                if (!_isInit_PetEscapeBulletInvokeCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetEscapeBulletInvokeCfg_id)
                        {
                            _PetEscapeBulletInvokeCfg_id = GetExcelData<PetEscapeBulletInvokeCfg>()["id"];
                            _isInit_PetEscapeBulletInvokeCfg_id = true;
                        }
                    }
                }
                return _PetEscapeBulletInvokeCfg_id;
            }
        }


        private bool _isInit_PetEscapeSettingCfg_id;
        private DictionGetter<PetEscapeSettingCfg> _PetEscapeSettingCfg_id;
        public DictionGetter<PetEscapeSettingCfg> PetEscapeSettingCfg_id
        {
            get
            {
                if (!_isInit_PetEscapeSettingCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetEscapeSettingCfg_id)
                        {
                            _PetEscapeSettingCfg_id = GetExcelData<PetEscapeSettingCfg>()["id"];
                            _isInit_PetEscapeSettingCfg_id = true;
                        }
                    }
                }
                return _PetEscapeSettingCfg_id;
            }
        }


        private bool _isInit_PetEvolveCfg_id;
        private DictionGetter<PetEvolveCfg> _PetEvolveCfg_id;
        public DictionGetter<PetEvolveCfg> PetEvolveCfg_id
        {
            get
            {
                if (!_isInit_PetEvolveCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetEvolveCfg_id)
                        {
                            _PetEvolveCfg_id = GetExcelData<PetEvolveCfg>()["id"];
                            _isInit_PetEvolveCfg_id = true;
                        }
                    }
                }
                return _PetEvolveCfg_id;
            }
        }


        private bool _isInit_PetFragmentConfig_id;
        private DictionGetter<PetFragmentConfig> _PetFragmentConfig_id;
        public DictionGetter<PetFragmentConfig> PetFragmentConfig_id
        {
            get
            {
                if (!_isInit_PetFragmentConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetFragmentConfig_id)
                        {
                            _PetFragmentConfig_id = GetExcelData<PetFragmentConfig>()["id"];
                            _isInit_PetFragmentConfig_id = true;
                        }
                    }
                }
                return _PetFragmentConfig_id;
            }
        }


        private bool _isInit_PetFreeConfig_id;
        private DictionGetter<PetFreeConfig> _PetFreeConfig_id;
        public DictionGetter<PetFreeConfig> PetFreeConfig_id
        {
            get
            {
                if (!_isInit_PetFreeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetFreeConfig_id)
                        {
                            _PetFreeConfig_id = GetExcelData<PetFreeConfig>()["id"];
                            _isInit_PetFreeConfig_id = true;
                        }
                    }
                }
                return _PetFreeConfig_id;
            }
        }


        private bool _isInit_PetGemConfig_id;
        private DictionGetter<PetGemConfig> _PetGemConfig_id;
        public DictionGetter<PetGemConfig> PetGemConfig_id
        {
            get
            {
                if (!_isInit_PetGemConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetGemConfig_id)
                        {
                            _PetGemConfig_id = GetExcelData<PetGemConfig>()["id"];
                            _isInit_PetGemConfig_id = true;
                        }
                    }
                }
                return _PetGemConfig_id;
            }
        }


        private bool _isInit_PetGemConfigAdvance_id;
        private DictionGetter<PetGemConfigAdvance> _PetGemConfigAdvance_id;
        public DictionGetter<PetGemConfigAdvance> PetGemConfigAdvance_id
        {
            get
            {
                if (!_isInit_PetGemConfigAdvance_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetGemConfigAdvance_id)
                        {
                            _PetGemConfigAdvance_id = GetExcelData<PetGemConfigAdvance>()["id"];
                            _isInit_PetGemConfigAdvance_id = true;
                        }
                    }
                }
                return _PetGemConfigAdvance_id;
            }
        }


        private bool _isInit_PetGemConfigLeve_lv;
        private DictionGetter<PetGemConfigLeve> _PetGemConfigLeve_lv;
        public DictionGetter<PetGemConfigLeve> PetGemConfigLeve_lv
        {
            get
            {
                if (!_isInit_PetGemConfigLeve_lv)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetGemConfigLeve_lv)
                        {
                            _PetGemConfigLeve_lv = GetExcelData<PetGemConfigLeve>()["lv"];
                            _isInit_PetGemConfigLeve_lv = true;
                        }
                    }
                }
                return _PetGemConfigLeve_lv;
            }
        }


        private bool _isInit_PetGemNameIconConfig_id;
        private DictionGetter<PetGemNameIconConfig> _PetGemNameIconConfig_id;
        public DictionGetter<PetGemNameIconConfig> PetGemNameIconConfig_id
        {
            get
            {
                if (!_isInit_PetGemNameIconConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetGemNameIconConfig_id)
                        {
                            _PetGemNameIconConfig_id = GetExcelData<PetGemNameIconConfig>()["id"];
                            _isInit_PetGemNameIconConfig_id = true;
                        }
                    }
                }
                return _PetGemNameIconConfig_id;
            }
        }


        private bool _isInit_PetLvlGroupUpConfig_id;
        private DictionGetter<PetLvlGroupUpConfig> _PetLvlGroupUpConfig_id;
        public DictionGetter<PetLvlGroupUpConfig> PetLvlGroupUpConfig_id
        {
            get
            {
                if (!_isInit_PetLvlGroupUpConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetLvlGroupUpConfig_id)
                        {
                            _PetLvlGroupUpConfig_id = GetExcelData<PetLvlGroupUpConfig>()["id"];
                            _isInit_PetLvlGroupUpConfig_id = true;
                        }
                    }
                }
                return _PetLvlGroupUpConfig_id;
            }
        }


        private bool _isInit_PetMissionDescription_id;
        private DictionGetter<PetMissionDescription> _PetMissionDescription_id;
        public DictionGetter<PetMissionDescription> PetMissionDescription_id
        {
            get
            {
                if (!_isInit_PetMissionDescription_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetMissionDescription_id)
                        {
                            _PetMissionDescription_id = GetExcelData<PetMissionDescription>()["id"];
                            _isInit_PetMissionDescription_id = true;
                        }
                    }
                }
                return _PetMissionDescription_id;
            }
        }


        private bool _isInit_PetMissionLevel_missionlv;
        private DictionGetter<PetMissionLevel> _PetMissionLevel_missionlv;
        public DictionGetter<PetMissionLevel> PetMissionLevel_missionlv
        {
            get
            {
                if (!_isInit_PetMissionLevel_missionlv)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetMissionLevel_missionlv)
                        {
                            _PetMissionLevel_missionlv = GetExcelData<PetMissionLevel>()["missionlv"];
                            _isInit_PetMissionLevel_missionlv = true;
                        }
                    }
                }
                return _PetMissionLevel_missionlv;
            }
        }


        private bool _isInit_PetPowerWikiCfg_id;
        private DictionGetter<PetPowerWikiCfg> _PetPowerWikiCfg_id;
        public DictionGetter<PetPowerWikiCfg> PetPowerWikiCfg_id
        {
            get
            {
                if (!_isInit_PetPowerWikiCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetPowerWikiCfg_id)
                        {
                            _PetPowerWikiCfg_id = GetExcelData<PetPowerWikiCfg>()["id"];
                            _isInit_PetPowerWikiCfg_id = true;
                        }
                    }
                }
                return _PetPowerWikiCfg_id;
            }
        }


        private bool _isInit_PetRarityConfig_key;
        private DictionGetter<PetRarityConfig> _PetRarityConfig_key;
        public DictionGetter<PetRarityConfig> PetRarityConfig_key
        {
            get
            {
                if (!_isInit_PetRarityConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRarityConfig_key)
                        {
                            _PetRarityConfig_key = GetExcelData<PetRarityConfig>()["key"];
                            _isInit_PetRarityConfig_key = true;
                        }
                    }
                }
                return _PetRarityConfig_key;
            }
        }


        private bool _isInit_PetResonanceCfg_id;
        private DictionGetter<PetResonanceCfg> _PetResonanceCfg_id;
        public DictionGetter<PetResonanceCfg> PetResonanceCfg_id
        {
            get
            {
                if (!_isInit_PetResonanceCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetResonanceCfg_id)
                        {
                            _PetResonanceCfg_id = GetExcelData<PetResonanceCfg>()["id"];
                            _isInit_PetResonanceCfg_id = true;
                        }
                    }
                }
                return _PetResonanceCfg_id;
            }
        }


        private bool _isInit_PetRuneBlessCfg_lvl;
        private DictionGetter<PetRuneBlessCfg> _PetRuneBlessCfg_lvl;
        public DictionGetter<PetRuneBlessCfg> PetRuneBlessCfg_lvl
        {
            get
            {
                if (!_isInit_PetRuneBlessCfg_lvl)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneBlessCfg_lvl)
                        {
                            _PetRuneBlessCfg_lvl = GetExcelData<PetRuneBlessCfg>()["lvl"];
                            _isInit_PetRuneBlessCfg_lvl = true;
                        }
                    }
                }
                return _PetRuneBlessCfg_lvl;
            }
        }


        private bool _isInit_PetRuneBlessPropertyCfg_runerarity;
        private DictionGetter<PetRuneBlessPropertyCfg> _PetRuneBlessPropertyCfg_runerarity;
        public DictionGetter<PetRuneBlessPropertyCfg> PetRuneBlessPropertyCfg_runerarity
        {
            get
            {
                if (!_isInit_PetRuneBlessPropertyCfg_runerarity)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneBlessPropertyCfg_runerarity)
                        {
                            _PetRuneBlessPropertyCfg_runerarity = GetExcelData<PetRuneBlessPropertyCfg>()["runerarity"];
                            _isInit_PetRuneBlessPropertyCfg_runerarity = true;
                        }
                    }
                }
                return _PetRuneBlessPropertyCfg_runerarity;
            }
        }


        private bool _isInit_PetRuneBlessRateCfg_lvl;
        private DictionGetter<PetRuneBlessRateCfg> _PetRuneBlessRateCfg_lvl;
        public DictionGetter<PetRuneBlessRateCfg> PetRuneBlessRateCfg_lvl
        {
            get
            {
                if (!_isInit_PetRuneBlessRateCfg_lvl)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneBlessRateCfg_lvl)
                        {
                            _PetRuneBlessRateCfg_lvl = GetExcelData<PetRuneBlessRateCfg>()["lvl"];
                            _isInit_PetRuneBlessRateCfg_lvl = true;
                        }
                    }
                }
                return _PetRuneBlessRateCfg_lvl;
            }
        }


        private bool _isInit_PetRuneBlessRatingCfg_id;
        private DictionGetter<PetRuneBlessRatingCfg> _PetRuneBlessRatingCfg_id;
        public DictionGetter<PetRuneBlessRatingCfg> PetRuneBlessRatingCfg_id
        {
            get
            {
                if (!_isInit_PetRuneBlessRatingCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneBlessRatingCfg_id)
                        {
                            _PetRuneBlessRatingCfg_id = GetExcelData<PetRuneBlessRatingCfg>()["id"];
                            _isInit_PetRuneBlessRatingCfg_id = true;
                        }
                    }
                }
                return _PetRuneBlessRatingCfg_id;
            }
        }


        private bool _isInit_PetRuneKindCfg_runekind;
        private DictionGetter<PetRuneKindCfg> _PetRuneKindCfg_runekind;
        public DictionGetter<PetRuneKindCfg> PetRuneKindCfg_runekind
        {
            get
            {
                if (!_isInit_PetRuneKindCfg_runekind)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneKindCfg_runekind)
                        {
                            _PetRuneKindCfg_runekind = GetExcelData<PetRuneKindCfg>()["runekind"];
                            _isInit_PetRuneKindCfg_runekind = true;
                        }
                    }
                }
                return _PetRuneKindCfg_runekind;
            }
        }


        private bool _isInit_PetRuneProperties_runeid;
        private DictionGetter<PetRuneProperties> _PetRuneProperties_runeid;
        public DictionGetter<PetRuneProperties> PetRuneProperties_runeid
        {
            get
            {
                if (!_isInit_PetRuneProperties_runeid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneProperties_runeid)
                        {
                            _PetRuneProperties_runeid = GetExcelData<PetRuneProperties>()["runeid"];
                            _isInit_PetRuneProperties_runeid = true;
                        }
                    }
                }
                return _PetRuneProperties_runeid;
            }
        }


        private bool _isInit_PetRuneRairtyUpCfg_id;
        private DictionGetter<PetRuneRairtyUpCfg> _PetRuneRairtyUpCfg_id;
        public DictionGetter<PetRuneRairtyUpCfg> PetRuneRairtyUpCfg_id
        {
            get
            {
                if (!_isInit_PetRuneRairtyUpCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneRairtyUpCfg_id)
                        {
                            _PetRuneRairtyUpCfg_id = GetExcelData<PetRuneRairtyUpCfg>()["id"];
                            _isInit_PetRuneRairtyUpCfg_id = true;
                        }
                    }
                }
                return _PetRuneRairtyUpCfg_id;
            }
        }


        private bool _isInit_PetRuneSuitProperties_suitid;
        private DictionGetter<PetRuneSuitProperties> _PetRuneSuitProperties_suitid;
        public DictionGetter<PetRuneSuitProperties> PetRuneSuitProperties_suitid
        {
            get
            {
                if (!_isInit_PetRuneSuitProperties_suitid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneSuitProperties_suitid)
                        {
                            _PetRuneSuitProperties_suitid = GetExcelData<PetRuneSuitProperties>()["suitid"];
                            _isInit_PetRuneSuitProperties_suitid = true;
                        }
                    }
                }
                return _PetRuneSuitProperties_suitid;
            }
        }


        private bool _isInit_PetRuneUpConsume_key;
        private DictionGetter<PetRuneUpConsume> _PetRuneUpConsume_key;
        public DictionGetter<PetRuneUpConsume> PetRuneUpConsume_key
        {
            get
            {
                if (!_isInit_PetRuneUpConsume_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneUpConsume_key)
                        {
                            _PetRuneUpConsume_key = GetExcelData<PetRuneUpConsume>()["key"];
                            _isInit_PetRuneUpConsume_key = true;
                        }
                    }
                }
                return _PetRuneUpConsume_key;
            }
        }


        private bool _isInit_PetRuneWorth_id;
        private DictionGetter<PetRuneWorth> _PetRuneWorth_id;
        public DictionGetter<PetRuneWorth> PetRuneWorth_id
        {
            get
            {
                if (!_isInit_PetRuneWorth_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetRuneWorth_id)
                        {
                            _PetRuneWorth_id = GetExcelData<PetRuneWorth>()["id"];
                            _isInit_PetRuneWorth_id = true;
                        }
                    }
                }
                return _PetRuneWorth_id;
            }
        }


        private bool _isInit_PetSkillAroundBullet_id;
        private DictionGetter<PetSkillAroundBullet> _PetSkillAroundBullet_id;
        public DictionGetter<PetSkillAroundBullet> PetSkillAroundBullet_id
        {
            get
            {
                if (!_isInit_PetSkillAroundBullet_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillAroundBullet_id)
                        {
                            _PetSkillAroundBullet_id = GetExcelData<PetSkillAroundBullet>()["id"];
                            _isInit_PetSkillAroundBullet_id = true;
                        }
                    }
                }
                return _PetSkillAroundBullet_id;
            }
        }


        private bool _isInit_PetSkillConfig_skillid;
        private DictionGetter<PetSkillConfig> _PetSkillConfig_skillid;
        public DictionGetter<PetSkillConfig> PetSkillConfig_skillid
        {
            get
            {
                if (!_isInit_PetSkillConfig_skillid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillConfig_skillid)
                        {
                            _PetSkillConfig_skillid = GetExcelData<PetSkillConfig>()["skillid"];
                            _isInit_PetSkillConfig_skillid = true;
                        }
                    }
                }
                return _PetSkillConfig_skillid;
            }
        }


        private bool _isInit_PetSkillExplodeConfig_id;
        private DictionGetter<PetSkillExplodeConfig> _PetSkillExplodeConfig_id;
        public DictionGetter<PetSkillExplodeConfig> PetSkillExplodeConfig_id
        {
            get
            {
                if (!_isInit_PetSkillExplodeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillExplodeConfig_id)
                        {
                            _PetSkillExplodeConfig_id = GetExcelData<PetSkillExplodeConfig>()["id"];
                            _isInit_PetSkillExplodeConfig_id = true;
                        }
                    }
                }
                return _PetSkillExplodeConfig_id;
            }
        }


        private bool _isInit_PetSkillHaloConfig_id;
        private DictionGetter<PetSkillHaloConfig> _PetSkillHaloConfig_id;
        public DictionGetter<PetSkillHaloConfig> PetSkillHaloConfig_id
        {
            get
            {
                if (!_isInit_PetSkillHaloConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillHaloConfig_id)
                        {
                            _PetSkillHaloConfig_id = GetExcelData<PetSkillHaloConfig>()["id"];
                            _isInit_PetSkillHaloConfig_id = true;
                        }
                    }
                }
                return _PetSkillHaloConfig_id;
            }
        }


        private bool _isInit_PetSkillLevelConfig_key;
        private DictionGetter<PetSkillLevelConfig> _PetSkillLevelConfig_key;
        public DictionGetter<PetSkillLevelConfig> PetSkillLevelConfig_key
        {
            get
            {
                if (!_isInit_PetSkillLevelConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillLevelConfig_key)
                        {
                            _PetSkillLevelConfig_key = GetExcelData<PetSkillLevelConfig>()["key"];
                            _isInit_PetSkillLevelConfig_key = true;
                        }
                    }
                }
                return _PetSkillLevelConfig_key;
            }
        }


        private bool _isInit_PetSkillShieldConfig_id;
        private DictionGetter<PetSkillShieldConfig> _PetSkillShieldConfig_id;
        public DictionGetter<PetSkillShieldConfig> PetSkillShieldConfig_id
        {
            get
            {
                if (!_isInit_PetSkillShieldConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillShieldConfig_id)
                        {
                            _PetSkillShieldConfig_id = GetExcelData<PetSkillShieldConfig>()["id"];
                            _isInit_PetSkillShieldConfig_id = true;
                        }
                    }
                }
                return _PetSkillShieldConfig_id;
            }
        }


        private bool _isInit_PetSkillTriggerConfig_id;
        private DictionGetter<PetSkillTriggerConfig> _PetSkillTriggerConfig_id;
        public DictionGetter<PetSkillTriggerConfig> PetSkillTriggerConfig_id
        {
            get
            {
                if (!_isInit_PetSkillTriggerConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkillTriggerConfig_id)
                        {
                            _PetSkillTriggerConfig_id = GetExcelData<PetSkillTriggerConfig>()["id"];
                            _isInit_PetSkillTriggerConfig_id = true;
                        }
                    }
                }
                return _PetSkillTriggerConfig_id;
            }
        }


        private bool _isInit_PetSkin_key;
        private DictionGetter<PetSkin> _PetSkin_key;
        public DictionGetter<PetSkin> PetSkin_key
        {
            get
            {
                if (!_isInit_PetSkin_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSkin_key)
                        {
                            _PetSkin_key = GetExcelData<PetSkin>()["key"];
                            _isInit_PetSkin_key = true;
                        }
                    }
                }
                return _PetSkin_key;
            }
        }


        private bool _isInit_PetSpineConfig_id;
        private DictionGetter<PetSpineConfig> _PetSpineConfig_id;
        public DictionGetter<PetSpineConfig> PetSpineConfig_id
        {
            get
            {
                if (!_isInit_PetSpineConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetSpineConfig_id)
                        {
                            _PetSpineConfig_id = GetExcelData<PetSpineConfig>()["id"];
                            _isInit_PetSpineConfig_id = true;
                        }
                    }
                }
                return _PetSpineConfig_id;
            }
        }


        private bool _isInit_PetTransfer_id;
        private DictionGetter<PetTransfer> _PetTransfer_id;
        public DictionGetter<PetTransfer> PetTransfer_id
        {
            get
            {
                if (!_isInit_PetTransfer_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetTransfer_id)
                        {
                            _PetTransfer_id = GetExcelData<PetTransfer>()["id"];
                            _isInit_PetTransfer_id = true;
                        }
                    }
                }
                return _PetTransfer_id;
            }
        }


        private bool _isInit_PetTypeCfg_pettype;
        private DictionGetter<PetTypeCfg> _PetTypeCfg_pettype;
        public DictionGetter<PetTypeCfg> PetTypeCfg_pettype
        {
            get
            {
                if (!_isInit_PetTypeCfg_pettype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetTypeCfg_pettype)
                        {
                            _PetTypeCfg_pettype = GetExcelData<PetTypeCfg>()["pettype"];
                            _isInit_PetTypeCfg_pettype = true;
                        }
                    }
                }
                return _PetTypeCfg_pettype;
            }
        }


        private bool _isInit_PetUpProperties_id;
        private DictionGetter<PetUpProperties> _PetUpProperties_id;
        public DictionGetter<PetUpProperties> PetUpProperties_id
        {
            get
            {
                if (!_isInit_PetUpProperties_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetUpProperties_id)
                        {
                            _PetUpProperties_id = GetExcelData<PetUpProperties>()["id"];
                            _isInit_PetUpProperties_id = true;
                        }
                    }
                }
                return _PetUpProperties_id;
            }
        }


        private bool _isInit_PetVibrationCfg_id;
        private DictionGetter<PetVibrationCfg> _PetVibrationCfg_id;
        public DictionGetter<PetVibrationCfg> PetVibrationCfg_id
        {
            get
            {
                if (!_isInit_PetVibrationCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetVibrationCfg_id)
                        {
                            _PetVibrationCfg_id = GetExcelData<PetVibrationCfg>()["id"];
                            _isInit_PetVibrationCfg_id = true;
                        }
                    }
                }
                return _PetVibrationCfg_id;
            }
        }


        private bool _isInit_PetWarcryEffectConfig_skillid;
        private DictionGetter<PetWarcryEffectConfig> _PetWarcryEffectConfig_skillid;
        public DictionGetter<PetWarcryEffectConfig> PetWarcryEffectConfig_skillid
        {
            get
            {
                if (!_isInit_PetWarcryEffectConfig_skillid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PetWarcryEffectConfig_skillid)
                        {
                            _PetWarcryEffectConfig_skillid = GetExcelData<PetWarcryEffectConfig>()["skillid"];
                            _isInit_PetWarcryEffectConfig_skillid = true;
                        }
                    }
                }
                return _PetWarcryEffectConfig_skillid;
            }
        }


        private bool _isInit_PlanConfig_id;
        private DictionGetter<PlanConfig> _PlanConfig_id;
        public DictionGetter<PlanConfig> PlanConfig_id
        {
            get
            {
                if (!_isInit_PlanConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PlanConfig_id)
                        {
                            _PlanConfig_id = GetExcelData<PlanConfig>()["id"];
                            _isInit_PlanConfig_id = true;
                        }
                    }
                }
                return _PlanConfig_id;
            }
        }


        private bool _isInit_PlayerLevelConfig_level;
        private DictionGetter<PlayerLevelConfig> _PlayerLevelConfig_level;
        public DictionGetter<PlayerLevelConfig> PlayerLevelConfig_level
        {
            get
            {
                if (!_isInit_PlayerLevelConfig_level)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PlayerLevelConfig_level)
                        {
                            _PlayerLevelConfig_level = GetExcelData<PlayerLevelConfig>()["level"];
                            _isInit_PlayerLevelConfig_level = true;
                        }
                    }
                }
                return _PlayerLevelConfig_level;
            }
        }


        private bool _isInit_Playerskill_id;
        private DictionGetter<Playerskill> _Playerskill_id;
        public DictionGetter<Playerskill> Playerskill_id
        {
            get
            {
                if (!_isInit_Playerskill_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Playerskill_id)
                        {
                            _Playerskill_id = GetExcelData<Playerskill>()["id"];
                            _isInit_Playerskill_id = true;
                        }
                    }
                }
                return _Playerskill_id;
            }
        }


        private bool _isInit_PlayerSkillConfig_key;
        private DictionGetter<PlayerSkillConfig> _PlayerSkillConfig_key;
        public DictionGetter<PlayerSkillConfig> PlayerSkillConfig_key
        {
            get
            {
                if (!_isInit_PlayerSkillConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PlayerSkillConfig_key)
                        {
                            _PlayerSkillConfig_key = GetExcelData<PlayerSkillConfig>()["key"];
                            _isInit_PlayerSkillConfig_key = true;
                        }
                    }
                }
                return _PlayerSkillConfig_key;
            }
        }


        private bool _isInit_Plot_id;
        private DictionGetter<Plot> _Plot_id;
        public DictionGetter<Plot> Plot_id
        {
            get
            {
                if (!_isInit_Plot_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Plot_id)
                        {
                            _Plot_id = GetExcelData<Plot>()["id"];
                            _isInit_Plot_id = true;
                        }
                    }
                }
                return _Plot_id;
            }
        }


        private bool _isInit_PlotAffect_id;
        private DictionGetter<PlotAffect> _PlotAffect_id;
        public DictionGetter<PlotAffect> PlotAffect_id
        {
            get
            {
                if (!_isInit_PlotAffect_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PlotAffect_id)
                        {
                            _PlotAffect_id = GetExcelData<PlotAffect>()["id"];
                            _isInit_PlotAffect_id = true;
                        }
                    }
                }
                return _PlotAffect_id;
            }
        }


        private bool _isInit_PlotReplaceStr_id;
        private DictionGetter<PlotReplaceStr> _PlotReplaceStr_id;
        public DictionGetter<PlotReplaceStr> PlotReplaceStr_id
        {
            get
            {
                if (!_isInit_PlotReplaceStr_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PlotReplaceStr_id)
                        {
                            _PlotReplaceStr_id = GetExcelData<PlotReplaceStr>()["id"];
                            _isInit_PlotReplaceStr_id = true;
                        }
                    }
                }
                return _PlotReplaceStr_id;
            }
        }


        private bool _isInit_PointCopyCfg_id;
        private DictionGetter<PointCopyCfg> _PointCopyCfg_id;
        public DictionGetter<PointCopyCfg> PointCopyCfg_id
        {
            get
            {
                if (!_isInit_PointCopyCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PointCopyCfg_id)
                        {
                            _PointCopyCfg_id = GetExcelData<PointCopyCfg>()["id"];
                            _isInit_PointCopyCfg_id = true;
                        }
                    }
                }
                return _PointCopyCfg_id;
            }
        }


        private bool _isInit_PointCopyOpenTime_id;
        private DictionGetter<PointCopyOpenTime> _PointCopyOpenTime_id;
        public DictionGetter<PointCopyOpenTime> PointCopyOpenTime_id
        {
            get
            {
                if (!_isInit_PointCopyOpenTime_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PointCopyOpenTime_id)
                        {
                            _PointCopyOpenTime_id = GetExcelData<PointCopyOpenTime>()["id"];
                            _isInit_PointCopyOpenTime_id = true;
                        }
                    }
                }
                return _PointCopyOpenTime_id;
            }
        }


        private bool _isInit_PollingActivity_id;
        private DictionGetter<PollingActivity> _PollingActivity_id;
        public DictionGetter<PollingActivity> PollingActivity_id
        {
            get
            {
                if (!_isInit_PollingActivity_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PollingActivity_id)
                        {
                            _PollingActivity_id = GetExcelData<PollingActivity>()["id"];
                            _isInit_PollingActivity_id = true;
                        }
                    }
                }
                return _PollingActivity_id;
            }
        }


        private bool _isInit_PopupMission_id;
        private DictionGetter<PopupMission> _PopupMission_id;
        public DictionGetter<PopupMission> PopupMission_id
        {
            get
            {
                if (!_isInit_PopupMission_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PopupMission_id)
                        {
                            _PopupMission_id = GetExcelData<PopupMission>()["id"];
                            _isInit_PopupMission_id = true;
                        }
                    }
                }
                return _PopupMission_id;
            }
        }


        private bool _isInit_PopupMissionTypeCfg_missiontype;
        private DictionGetter<PopupMissionTypeCfg> _PopupMissionTypeCfg_missiontype;
        public DictionGetter<PopupMissionTypeCfg> PopupMissionTypeCfg_missiontype
        {
            get
            {
                if (!_isInit_PopupMissionTypeCfg_missiontype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PopupMissionTypeCfg_missiontype)
                        {
                            _PopupMissionTypeCfg_missiontype = GetExcelData<PopupMissionTypeCfg>()["missiontype"];
                            _isInit_PopupMissionTypeCfg_missiontype = true;
                        }
                    }
                }
                return _PopupMissionTypeCfg_missiontype;
            }
        }


        private bool _isInit_PrivilegedCardCfg_id;
        private DictionGetter<PrivilegedCardCfg> _PrivilegedCardCfg_id;
        public DictionGetter<PrivilegedCardCfg> PrivilegedCardCfg_id
        {
            get
            {
                if (!_isInit_PrivilegedCardCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_PrivilegedCardCfg_id)
                        {
                            _PrivilegedCardCfg_id = GetExcelData<PrivilegedCardCfg>()["id"];
                            _isInit_PrivilegedCardCfg_id = true;
                        }
                    }
                }
                return _PrivilegedCardCfg_id;
            }
        }


        private bool _isInit_Property_id;
        private DictionGetter<Property> _Property_id;
        public DictionGetter<Property> Property_id
        {
            get
            {
                if (!_isInit_Property_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Property_id)
                        {
                            _Property_id = GetExcelData<Property>()["id"];
                            _isInit_Property_id = true;
                        }
                    }
                }
                return _Property_id;
            }
        }


        private bool _isInit_QuickChat_id;
        private DictionGetter<QuickChat> _QuickChat_id;
        public DictionGetter<QuickChat> QuickChat_id
        {
            get
            {
                if (!_isInit_QuickChat_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_QuickChat_id)
                        {
                            _QuickChat_id = GetExcelData<QuickChat>()["id"];
                            _isInit_QuickChat_id = true;
                        }
                    }
                }
                return _QuickChat_id;
            }
        }


        private bool _isInit_RandomName_pos;
        private DictionGetter<RandomName> _RandomName_pos;
        public DictionGetter<RandomName> RandomName_pos
        {
            get
            {
                if (!_isInit_RandomName_pos)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RandomName_pos)
                        {
                            _RandomName_pos = GetExcelData<RandomName>()["pos"];
                            _isInit_RandomName_pos = true;
                        }
                    }
                }
                return _RandomName_pos;
            }
        }


        private bool _isInit_RankConfig_rankid;
        private DictionGetter<RankConfig> _RankConfig_rankid;
        public DictionGetter<RankConfig> RankConfig_rankid
        {
            get
            {
                if (!_isInit_RankConfig_rankid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RankConfig_rankid)
                        {
                            _RankConfig_rankid = GetExcelData<RankConfig>()["rankid"];
                            _isInit_RankConfig_rankid = true;
                        }
                    }
                }
                return _RankConfig_rankid;
            }
        }


        private bool _isInit_RankRewardRangeConfig_id;
        private DictionGetter<RankRewardRangeConfig> _RankRewardRangeConfig_id;
        public DictionGetter<RankRewardRangeConfig> RankRewardRangeConfig_id
        {
            get
            {
                if (!_isInit_RankRewardRangeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RankRewardRangeConfig_id)
                        {
                            _RankRewardRangeConfig_id = GetExcelData<RankRewardRangeConfig>()["id"];
                            _isInit_RankRewardRangeConfig_id = true;
                        }
                    }
                }
                return _RankRewardRangeConfig_id;
            }
        }


        private bool _isInit_RankRewardTargetConfig_id;
        private DictionGetter<RankRewardTargetConfig> _RankRewardTargetConfig_id;
        public DictionGetter<RankRewardTargetConfig> RankRewardTargetConfig_id
        {
            get
            {
                if (!_isInit_RankRewardTargetConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RankRewardTargetConfig_id)
                        {
                            _RankRewardTargetConfig_id = GetExcelData<RankRewardTargetConfig>()["id"];
                            _isInit_RankRewardTargetConfig_id = true;
                        }
                    }
                }
                return _RankRewardTargetConfig_id;
            }
        }


        private bool _isInit_RarityConfig_key;
        private DictionGetter<RarityConfig> _RarityConfig_key;
        public DictionGetter<RarityConfig> RarityConfig_key
        {
            get
            {
                if (!_isInit_RarityConfig_key)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RarityConfig_key)
                        {
                            _RarityConfig_key = GetExcelData<RarityConfig>()["key"];
                            _isInit_RarityConfig_key = true;
                        }
                    }
                }
                return _RarityConfig_key;
            }
        }


        private bool _isInit_Recharge_id;
        private DictionGetter<Recharge> _Recharge_id;
        public DictionGetter<Recharge> Recharge_id
        {
            get
            {
                if (!_isInit_Recharge_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_Recharge_id)
                        {
                            _Recharge_id = GetExcelData<Recharge>()["id"];
                            _isInit_Recharge_id = true;
                        }
                    }
                }
                return _Recharge_id;
            }
        }


        private bool _isInit_RechargeProduct_id;
        private DictionGetter<RechargeProduct> _RechargeProduct_id;
        public DictionGetter<RechargeProduct> RechargeProduct_id
        {
            get
            {
                if (!_isInit_RechargeProduct_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RechargeProduct_id)
                        {
                            _RechargeProduct_id = GetExcelData<RechargeProduct>()["id"];
                            _isInit_RechargeProduct_id = true;
                        }
                    }
                }
                return _RechargeProduct_id;
            }
        }


        private bool _isInit_ResourceCopy_id;
        private DictionGetter<ResourceCopy> _ResourceCopy_id;
        public DictionGetter<ResourceCopy> ResourceCopy_id
        {
            get
            {
                if (!_isInit_ResourceCopy_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ResourceCopy_id)
                        {
                            _ResourceCopy_id = GetExcelData<ResourceCopy>()["id"];
                            _isInit_ResourceCopy_id = true;
                        }
                    }
                }
                return _ResourceCopy_id;
            }
        }


        private bool _isInit_ResourceCopyConfig_id;
        private DictionGetter<ResourceCopyConfig> _ResourceCopyConfig_id;
        public DictionGetter<ResourceCopyConfig> ResourceCopyConfig_id
        {
            get
            {
                if (!_isInit_ResourceCopyConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ResourceCopyConfig_id)
                        {
                            _ResourceCopyConfig_id = GetExcelData<ResourceCopyConfig>()["id"];
                            _isInit_ResourceCopyConfig_id = true;
                        }
                    }
                }
                return _ResourceCopyConfig_id;
            }
        }


        private bool _isInit_RewardConfig_rewardid;
        private DictionGetter<RewardConfig> _RewardConfig_rewardid;
        public DictionGetter<RewardConfig> RewardConfig_rewardid
        {
            get
            {
                if (!_isInit_RewardConfig_rewardid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RewardConfig_rewardid)
                        {
                            _RewardConfig_rewardid = GetExcelData<RewardConfig>()["rewardid"];
                            _isInit_RewardConfig_rewardid = true;
                        }
                    }
                }
                return _RewardConfig_rewardid;
            }
        }


        private bool _isInit_RewardTypeConfig_id;
        private DictionGetter<RewardTypeConfig> _RewardTypeConfig_id;
        public DictionGetter<RewardTypeConfig> RewardTypeConfig_id
        {
            get
            {
                if (!_isInit_RewardTypeConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RewardTypeConfig_id)
                        {
                            _RewardTypeConfig_id = GetExcelData<RewardTypeConfig>()["id"];
                            _isInit_RewardTypeConfig_id = true;
                        }
                    }
                }
                return _RewardTypeConfig_id;
            }
        }


        private bool _isInit_RollCard_id;
        private DictionGetter<RollCard> _RollCard_id;
        public DictionGetter<RollCard> RollCard_id
        {
            get
            {
                if (!_isInit_RollCard_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RollCard_id)
                        {
                            _RollCard_id = GetExcelData<RollCard>()["id"];
                            _isInit_RollCard_id = true;
                        }
                    }
                }
                return _RollCard_id;
            }
        }


        private bool _isInit_RuneTreasure_id;
        private DictionGetter<RuneTreasure> _RuneTreasure_id;
        public DictionGetter<RuneTreasure> RuneTreasure_id
        {
            get
            {
                if (!_isInit_RuneTreasure_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_RuneTreasure_id)
                        {
                            _RuneTreasure_id = GetExcelData<RuneTreasure>()["id"];
                            _isInit_RuneTreasure_id = true;
                        }
                    }
                }
                return _RuneTreasure_id;
            }
        }


        private bool _isInit_SaleManGoodsCfg_id;
        private DictionGetter<SaleManGoodsCfg> _SaleManGoodsCfg_id;
        public DictionGetter<SaleManGoodsCfg> SaleManGoodsCfg_id
        {
            get
            {
                if (!_isInit_SaleManGoodsCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_SaleManGoodsCfg_id)
                        {
                            _SaleManGoodsCfg_id = GetExcelData<SaleManGoodsCfg>()["id"];
                            _isInit_SaleManGoodsCfg_id = true;
                        }
                    }
                }
                return _SaleManGoodsCfg_id;
            }
        }


        private bool _isInit_ScratchLotteryParams_id;
        private DictionGetter<ScratchLotteryParams> _ScratchLotteryParams_id;
        public DictionGetter<ScratchLotteryParams> ScratchLotteryParams_id
        {
            get
            {
                if (!_isInit_ScratchLotteryParams_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ScratchLotteryParams_id)
                        {
                            _ScratchLotteryParams_id = GetExcelData<ScratchLotteryParams>()["id"];
                            _isInit_ScratchLotteryParams_id = true;
                        }
                    }
                }
                return _ScratchLotteryParams_id;
            }
        }


        private bool _isInit_ServerRedConfig_id;
        private DictionGetter<ServerRedConfig> _ServerRedConfig_id;
        public DictionGetter<ServerRedConfig> ServerRedConfig_id
        {
            get
            {
                if (!_isInit_ServerRedConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ServerRedConfig_id)
                        {
                            _ServerRedConfig_id = GetExcelData<ServerRedConfig>()["id"];
                            _isInit_ServerRedConfig_id = true;
                        }
                    }
                }
                return _ServerRedConfig_id;
            }
        }


        private bool _isInit_ServerStringRes_id;
        private DictionGetter<ServerStringRes> _ServerStringRes_id;
        public DictionGetter<ServerStringRes> ServerStringRes_id
        {
            get
            {
                if (!_isInit_ServerStringRes_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ServerStringRes_id)
                        {
                            _ServerStringRes_id = GetExcelData<ServerStringRes>()["id"];
                            _isInit_ServerStringRes_id = true;
                        }
                    }
                }
                return _ServerStringRes_id;
            }
        }


        private bool _isInit_ShopConfig_id;
        private DictionGetter<ShopConfig> _ShopConfig_id;
        public DictionGetter<ShopConfig> ShopConfig_id
        {
            get
            {
                if (!_isInit_ShopConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ShopConfig_id)
                        {
                            _ShopConfig_id = GetExcelData<ShopConfig>()["id"];
                            _isInit_ShopConfig_id = true;
                        }
                    }
                }
                return _ShopConfig_id;
            }
        }


        private bool _isInit_ShopRefreshSpend_id;
        private DictionGetter<ShopRefreshSpend> _ShopRefreshSpend_id;
        public DictionGetter<ShopRefreshSpend> ShopRefreshSpend_id
        {
            get
            {
                if (!_isInit_ShopRefreshSpend_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ShopRefreshSpend_id)
                        {
                            _ShopRefreshSpend_id = GetExcelData<ShopRefreshSpend>()["id"];
                            _isInit_ShopRefreshSpend_id = true;
                        }
                    }
                }
                return _ShopRefreshSpend_id;
            }
        }


        private bool _isInit_ShopSell_id;
        private DictionGetter<ShopSell> _ShopSell_id;
        public DictionGetter<ShopSell> ShopSell_id
        {
            get
            {
                if (!_isInit_ShopSell_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ShopSell_id)
                        {
                            _ShopSell_id = GetExcelData<ShopSell>()["id"];
                            _isInit_ShopSell_id = true;
                        }
                    }
                }
                return _ShopSell_id;
            }
        }


        private bool _isInit_ShuraArenaBossDamageReward_id;
        private DictionGetter<ShuraArenaBossDamageReward> _ShuraArenaBossDamageReward_id;
        public DictionGetter<ShuraArenaBossDamageReward> ShuraArenaBossDamageReward_id
        {
            get
            {
                if (!_isInit_ShuraArenaBossDamageReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ShuraArenaBossDamageReward_id)
                        {
                            _ShuraArenaBossDamageReward_id = GetExcelData<ShuraArenaBossDamageReward>()["id"];
                            _isInit_ShuraArenaBossDamageReward_id = true;
                        }
                    }
                }
                return _ShuraArenaBossDamageReward_id;
            }
        }


        private bool _isInit_ShuraArenaConfig_id;
        private DictionGetter<ShuraArenaConfig> _ShuraArenaConfig_id;
        public DictionGetter<ShuraArenaConfig> ShuraArenaConfig_id
        {
            get
            {
                if (!_isInit_ShuraArenaConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ShuraArenaConfig_id)
                        {
                            _ShuraArenaConfig_id = GetExcelData<ShuraArenaConfig>()["id"];
                            _isInit_ShuraArenaConfig_id = true;
                        }
                    }
                }
                return _ShuraArenaConfig_id;
            }
        }


        private bool _isInit_StoneMineLevel_level;
        private DictionGetter<StoneMineLevel> _StoneMineLevel_level;
        public DictionGetter<StoneMineLevel> StoneMineLevel_level
        {
            get
            {
                if (!_isInit_StoneMineLevel_level)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneMineLevel_level)
                        {
                            _StoneMineLevel_level = GetExcelData<StoneMineLevel>()["level"];
                            _isInit_StoneMineLevel_level = true;
                        }
                    }
                }
                return _StoneMineLevel_level;
            }
        }


        private bool _isInit_StoneRiftAchievement_id;
        private DictionGetter<StoneRiftAchievement> _StoneRiftAchievement_id;
        public DictionGetter<StoneRiftAchievement> StoneRiftAchievement_id
        {
            get
            {
                if (!_isInit_StoneRiftAchievement_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftAchievement_id)
                        {
                            _StoneRiftAchievement_id = GetExcelData<StoneRiftAchievement>()["id"];
                            _isInit_StoneRiftAchievement_id = true;
                        }
                    }
                }
                return _StoneRiftAchievement_id;
            }
        }


        private bool _isInit_StoneRiftConfig_id;
        private DictionGetter<StoneRiftConfig> _StoneRiftConfig_id;
        public DictionGetter<StoneRiftConfig> StoneRiftConfig_id
        {
            get
            {
                if (!_isInit_StoneRiftConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftConfig_id)
                        {
                            _StoneRiftConfig_id = GetExcelData<StoneRiftConfig>()["id"];
                            _isInit_StoneRiftConfig_id = true;
                        }
                    }
                }
                return _StoneRiftConfig_id;
            }
        }


        private bool _isInit_StoneRiftLevel_level;
        private DictionGetter<StoneRiftLevel> _StoneRiftLevel_level;
        public DictionGetter<StoneRiftLevel> StoneRiftLevel_level
        {
            get
            {
                if (!_isInit_StoneRiftLevel_level)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftLevel_level)
                        {
                            _StoneRiftLevel_level = GetExcelData<StoneRiftLevel>()["level"];
                            _isInit_StoneRiftLevel_level = true;
                        }
                    }
                }
                return _StoneRiftLevel_level;
            }
        }


        private bool _isInit_StoneRiftMap_id;
        private DictionGetter<StoneRiftMap> _StoneRiftMap_id;
        public DictionGetter<StoneRiftMap> StoneRiftMap_id
        {
            get
            {
                if (!_isInit_StoneRiftMap_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftMap_id)
                        {
                            _StoneRiftMap_id = GetExcelData<StoneRiftMap>()["id"];
                            _isInit_StoneRiftMap_id = true;
                        }
                    }
                }
                return _StoneRiftMap_id;
            }
        }


        private bool _isInit_StoneRiftMine_id;
        private DictionGetter<StoneRiftMine> _StoneRiftMine_id;
        public DictionGetter<StoneRiftMine> StoneRiftMine_id
        {
            get
            {
                if (!_isInit_StoneRiftMine_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftMine_id)
                        {
                            _StoneRiftMine_id = GetExcelData<StoneRiftMine>()["id"];
                            _isInit_StoneRiftMine_id = true;
                        }
                    }
                }
                return _StoneRiftMine_id;
            }
        }


        private bool _isInit_StoneRiftPet_pettype;
        private DictionGetter<StoneRiftPet> _StoneRiftPet_pettype;
        public DictionGetter<StoneRiftPet> StoneRiftPet_pettype
        {
            get
            {
                if (!_isInit_StoneRiftPet_pettype)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftPet_pettype)
                        {
                            _StoneRiftPet_pettype = GetExcelData<StoneRiftPet>()["pettype"];
                            _isInit_StoneRiftPet_pettype = true;
                        }
                    }
                }
                return _StoneRiftPet_pettype;
            }
        }


        private bool _isInit_StoneRiftScience_id;
        private DictionGetter<StoneRiftScience> _StoneRiftScience_id;
        public DictionGetter<StoneRiftScience> StoneRiftScience_id
        {
            get
            {
                if (!_isInit_StoneRiftScience_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StoneRiftScience_id)
                        {
                            _StoneRiftScience_id = GetExcelData<StoneRiftScience>()["id"];
                            _isInit_StoneRiftScience_id = true;
                        }
                    }
                }
                return _StoneRiftScience_id;
            }
        }


        private bool _isInit_StringRes_id;
        private DictionGetter<StringRes> _StringRes_id;
        public DictionGetter<StringRes> StringRes_id
        {
            get
            {
                if (!_isInit_StringRes_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StringRes_id)
                        {
                            _StringRes_id = GetExcelData<StringRes>()["id"];
                            _isInit_StringRes_id = true;
                        }
                    }
                }
                return _StringRes_id;
            }
        }


        private bool _isInit_StringResImage_id;
        private DictionGetter<StringResImage> _StringResImage_id;
        public DictionGetter<StringResImage> StringResImage_id
        {
            get
            {
                if (!_isInit_StringResImage_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StringResImage_id)
                        {
                            _StringResImage_id = GetExcelData<StringResImage>()["id"];
                            _isInit_StringResImage_id = true;
                        }
                    }
                }
                return _StringResImage_id;
            }
        }


        private bool _isInit_StringResRandom_groupid;
        private DictionGetter<StringResRandom> _StringResRandom_groupid;
        public DictionGetter<StringResRandom> StringResRandom_groupid
        {
            get
            {
                if (!_isInit_StringResRandom_groupid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_StringResRandom_groupid)
                        {
                            _StringResRandom_groupid = GetExcelData<StringResRandom>()["groupid"];
                            _isInit_StringResRandom_groupid = true;
                        }
                    }
                }
                return _StringResRandom_groupid;
            }
        }


        private bool _isInit_SummonConfig_id;
        private DictionGetter<SummonConfig> _SummonConfig_id;
        public DictionGetter<SummonConfig> SummonConfig_id
        {
            get
            {
                if (!_isInit_SummonConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_SummonConfig_id)
                        {
                            _SummonConfig_id = GetExcelData<SummonConfig>()["id"];
                            _isInit_SummonConfig_id = true;
                        }
                    }
                }
                return _SummonConfig_id;
            }
        }


        private bool _isInit_TargetRes_id;
        private DictionGetter<TargetRes> _TargetRes_id;
        public DictionGetter<TargetRes> TargetRes_id
        {
            get
            {
                if (!_isInit_TargetRes_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TargetRes_id)
                        {
                            _TargetRes_id = GetExcelData<TargetRes>()["id"];
                            _isInit_TargetRes_id = true;
                        }
                    }
                }
                return _TargetRes_id;
            }
        }


        private bool _isInit_TeamNumberConfig_teamnum;
        private DictionGetter<TeamNumberConfig> _TeamNumberConfig_teamnum;
        public DictionGetter<TeamNumberConfig> TeamNumberConfig_teamnum
        {
            get
            {
                if (!_isInit_TeamNumberConfig_teamnum)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TeamNumberConfig_teamnum)
                        {
                            _TeamNumberConfig_teamnum = GetExcelData<TeamNumberConfig>()["teamnum"];
                            _isInit_TeamNumberConfig_teamnum = true;
                        }
                    }
                }
                return _TeamNumberConfig_teamnum;
            }
        }


        private bool _isInit_TeamPosition_positionid;
        private DictionGetter<TeamPosition> _TeamPosition_positionid;
        public DictionGetter<TeamPosition> TeamPosition_positionid
        {
            get
            {
                if (!_isInit_TeamPosition_positionid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TeamPosition_positionid)
                        {
                            _TeamPosition_positionid = GetExcelData<TeamPosition>()["positionid"];
                            _isInit_TeamPosition_positionid = true;
                        }
                    }
                }
                return _TeamPosition_positionid;
            }
        }


        private bool _isInit_TheWarConstConfig_id;
        private DictionGetter<TheWarConstConfig> _TheWarConstConfig_id;
        public DictionGetter<TheWarConstConfig> TheWarConstConfig_id
        {
            get
            {
                if (!_isInit_TheWarConstConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarConstConfig_id)
                        {
                            _TheWarConstConfig_id = GetExcelData<TheWarConstConfig>()["id"];
                            _isInit_TheWarConstConfig_id = true;
                        }
                    }
                }
                return _TheWarConstConfig_id;
            }
        }


        private bool _isInit_TheWarDropItemConfig_id;
        private DictionGetter<TheWarDropItemConfig> _TheWarDropItemConfig_id;
        public DictionGetter<TheWarDropItemConfig> TheWarDropItemConfig_id
        {
            get
            {
                if (!_isInit_TheWarDropItemConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarDropItemConfig_id)
                        {
                            _TheWarDropItemConfig_id = GetExcelData<TheWarDropItemConfig>()["id"];
                            _isInit_TheWarDropItemConfig_id = true;
                        }
                    }
                }
                return _TheWarDropItemConfig_id;
            }
        }


        private bool _isInit_TheWarGridStationConfig_id;
        private DictionGetter<TheWarGridStationConfig> _TheWarGridStationConfig_id;
        public DictionGetter<TheWarGridStationConfig> TheWarGridStationConfig_id
        {
            get
            {
                if (!_isInit_TheWarGridStationConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarGridStationConfig_id)
                        {
                            _TheWarGridStationConfig_id = GetExcelData<TheWarGridStationConfig>()["id"];
                            _isInit_TheWarGridStationConfig_id = true;
                        }
                    }
                }
                return _TheWarGridStationConfig_id;
            }
        }


        private bool _isInit_TheWarGroupConfig_groupid;
        private DictionGetter<TheWarGroupConfig> _TheWarGroupConfig_groupid;
        public DictionGetter<TheWarGroupConfig> TheWarGroupConfig_groupid
        {
            get
            {
                if (!_isInit_TheWarGroupConfig_groupid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarGroupConfig_groupid)
                        {
                            _TheWarGroupConfig_groupid = GetExcelData<TheWarGroupConfig>()["groupid"];
                            _isInit_TheWarGroupConfig_groupid = true;
                        }
                    }
                }
                return _TheWarGroupConfig_groupid;
            }
        }


        private bool _isInit_TheWarItemConfig_itemid;
        private DictionGetter<TheWarItemConfig> _TheWarItemConfig_itemid;
        public DictionGetter<TheWarItemConfig> TheWarItemConfig_itemid
        {
            get
            {
                if (!_isInit_TheWarItemConfig_itemid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarItemConfig_itemid)
                        {
                            _TheWarItemConfig_itemid = GetExcelData<TheWarItemConfig>()["itemid"];
                            _isInit_TheWarItemConfig_itemid = true;
                        }
                    }
                }
                return _TheWarItemConfig_itemid;
            }
        }


        private bool _isInit_TheWarJobTileConfig_id;
        private DictionGetter<TheWarJobTileConfig> _TheWarJobTileConfig_id;
        public DictionGetter<TheWarJobTileConfig> TheWarJobTileConfig_id
        {
            get
            {
                if (!_isInit_TheWarJobTileConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarJobTileConfig_id)
                        {
                            _TheWarJobTileConfig_id = GetExcelData<TheWarJobTileConfig>()["id"];
                            _isInit_TheWarJobTileConfig_id = true;
                        }
                    }
                }
                return _TheWarJobTileConfig_id;
            }
        }


        private bool _isInit_TheWarMapConfig_mapname;
        private DictionGetter<TheWarMapConfig> _TheWarMapConfig_mapname;
        public DictionGetter<TheWarMapConfig> TheWarMapConfig_mapname
        {
            get
            {
                if (!_isInit_TheWarMapConfig_mapname)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarMapConfig_mapname)
                        {
                            _TheWarMapConfig_mapname = GetExcelData<TheWarMapConfig>()["mapname"];
                            _isInit_TheWarMapConfig_mapname = true;
                        }
                    }
                }
                return _TheWarMapConfig_mapname;
            }
        }


        private bool _isInit_TheWarSeasonRankingReward_id;
        private DictionGetter<TheWarSeasonRankingReward> _TheWarSeasonRankingReward_id;
        public DictionGetter<TheWarSeasonRankingReward> TheWarSeasonRankingReward_id
        {
            get
            {
                if (!_isInit_TheWarSeasonRankingReward_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarSeasonRankingReward_id)
                        {
                            _TheWarSeasonRankingReward_id = GetExcelData<TheWarSeasonRankingReward>()["id"];
                            _isInit_TheWarSeasonRankingReward_id = true;
                        }
                    }
                }
                return _TheWarSeasonRankingReward_id;
            }
        }


        private bool _isInit_TheWarSkillConfig_id;
        private DictionGetter<TheWarSkillConfig> _TheWarSkillConfig_id;
        public DictionGetter<TheWarSkillConfig> TheWarSkillConfig_id
        {
            get
            {
                if (!_isInit_TheWarSkillConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarSkillConfig_id)
                        {
                            _TheWarSkillConfig_id = GetExcelData<TheWarSkillConfig>()["id"];
                            _isInit_TheWarSkillConfig_id = true;
                        }
                    }
                }
                return _TheWarSkillConfig_id;
            }
        }


        private bool _isInit_TheWarTargetConfig_id;
        private DictionGetter<TheWarTargetConfig> _TheWarTargetConfig_id;
        public DictionGetter<TheWarTargetConfig> TheWarTargetConfig_id
        {
            get
            {
                if (!_isInit_TheWarTargetConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarTargetConfig_id)
                        {
                            _TheWarTargetConfig_id = GetExcelData<TheWarTargetConfig>()["id"];
                            _isInit_TheWarTargetConfig_id = true;
                        }
                    }
                }
                return _TheWarTargetConfig_id;
            }
        }


        private bool _isInit_TheWarTechConfig_id;
        private DictionGetter<TheWarTechConfig> _TheWarTechConfig_id;
        public DictionGetter<TheWarTechConfig> TheWarTechConfig_id
        {
            get
            {
                if (!_isInit_TheWarTechConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TheWarTechConfig_id)
                        {
                            _TheWarTechConfig_id = GetExcelData<TheWarTechConfig>()["id"];
                            _isInit_TheWarTechConfig_id = true;
                        }
                    }
                }
                return _TheWarTechConfig_id;
            }
        }


        private bool _isInit_TimeLimitActivityTask_id;
        private DictionGetter<TimeLimitActivityTask> _TimeLimitActivityTask_id;
        public DictionGetter<TimeLimitActivityTask> TimeLimitActivityTask_id
        {
            get
            {
                if (!_isInit_TimeLimitActivityTask_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TimeLimitActivityTask_id)
                        {
                            _TimeLimitActivityTask_id = GetExcelData<TimeLimitActivityTask>()["id"];
                            _isInit_TimeLimitActivityTask_id = true;
                        }
                    }
                }
                return _TimeLimitActivityTask_id;
            }
        }


        private bool _isInit_TimeLimitGiftConfig_id;
        private DictionGetter<TimeLimitGiftConfig> _TimeLimitGiftConfig_id;
        public DictionGetter<TimeLimitGiftConfig> TimeLimitGiftConfig_id
        {
            get
            {
                if (!_isInit_TimeLimitGiftConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TimeLimitGiftConfig_id)
                        {
                            _TimeLimitGiftConfig_id = GetExcelData<TimeLimitGiftConfig>()["id"];
                            _isInit_TimeLimitGiftConfig_id = true;
                        }
                    }
                }
                return _TimeLimitGiftConfig_id;
            }
        }


        private bool _isInit_TipConfig_id;
        private DictionGetter<TipConfig> _TipConfig_id;
        public DictionGetter<TipConfig> TipConfig_id
        {
            get
            {
                if (!_isInit_TipConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TipConfig_id)
                        {
                            _TipConfig_id = GetExcelData<TipConfig>()["id"];
                            _isInit_TipConfig_id = true;
                        }
                    }
                }
                return _TipConfig_id;
            }
        }


        private bool _isInit_TitleSytemConfig_id;
        private DictionGetter<TitleSytemConfig> _TitleSytemConfig_id;
        public DictionGetter<TitleSytemConfig> TitleSytemConfig_id
        {
            get
            {
                if (!_isInit_TitleSytemConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TitleSytemConfig_id)
                        {
                            _TitleSytemConfig_id = GetExcelData<TitleSytemConfig>()["id"];
                            _isInit_TitleSytemConfig_id = true;
                        }
                    }
                }
                return _TitleSytemConfig_id;
            }
        }


        private bool _isInit_TrainingBuffProperty_id;
        private DictionGetter<TrainingBuffProperty> _TrainingBuffProperty_id;
        public DictionGetter<TrainingBuffProperty> TrainingBuffProperty_id
        {
            get
            {
                if (!_isInit_TrainingBuffProperty_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingBuffProperty_id)
                        {
                            _TrainingBuffProperty_id = GetExcelData<TrainingBuffProperty>()["id"];
                            _isInit_TrainingBuffProperty_id = true;
                        }
                    }
                }
                return _TrainingBuffProperty_id;
            }
        }


        private bool _isInit_TrainingLuck_id;
        private DictionGetter<TrainingLuck> _TrainingLuck_id;
        public DictionGetter<TrainingLuck> TrainingLuck_id
        {
            get
            {
                if (!_isInit_TrainingLuck_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingLuck_id)
                        {
                            _TrainingLuck_id = GetExcelData<TrainingLuck>()["id"];
                            _isInit_TrainingLuck_id = true;
                        }
                    }
                }
                return _TrainingLuck_id;
            }
        }


        private bool _isInit_TrainingLuckCard_id;
        private DictionGetter<TrainingLuckCard> _TrainingLuckCard_id;
        public DictionGetter<TrainingLuckCard> TrainingLuckCard_id
        {
            get
            {
                if (!_isInit_TrainingLuckCard_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingLuckCard_id)
                        {
                            _TrainingLuckCard_id = GetExcelData<TrainingLuckCard>()["id"];
                            _isInit_TrainingLuckCard_id = true;
                        }
                    }
                }
                return _TrainingLuckCard_id;
            }
        }


        private bool _isInit_TrainingLuckPool_id;
        private DictionGetter<TrainingLuckPool> _TrainingLuckPool_id;
        public DictionGetter<TrainingLuckPool> TrainingLuckPool_id
        {
            get
            {
                if (!_isInit_TrainingLuckPool_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingLuckPool_id)
                        {
                            _TrainingLuckPool_id = GetExcelData<TrainingLuckPool>()["id"];
                            _isInit_TrainingLuckPool_id = true;
                        }
                    }
                }
                return _TrainingLuckPool_id;
            }
        }


        private bool _isInit_TrainingLuckPoolLittle_id;
        private DictionGetter<TrainingLuckPoolLittle> _TrainingLuckPoolLittle_id;
        public DictionGetter<TrainingLuckPoolLittle> TrainingLuckPoolLittle_id
        {
            get
            {
                if (!_isInit_TrainingLuckPoolLittle_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingLuckPoolLittle_id)
                        {
                            _TrainingLuckPoolLittle_id = GetExcelData<TrainingLuckPoolLittle>()["id"];
                            _isInit_TrainingLuckPoolLittle_id = true;
                        }
                    }
                }
                return _TrainingLuckPoolLittle_id;
            }
        }


        private bool _isInit_TrainingMap_mapid;
        private DictionGetter<TrainingMap> _TrainingMap_mapid;
        public DictionGetter<TrainingMap> TrainingMap_mapid
        {
            get
            {
                if (!_isInit_TrainingMap_mapid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingMap_mapid)
                        {
                            _TrainingMap_mapid = GetExcelData<TrainingMap>()["mapid"];
                            _isInit_TrainingMap_mapid = true;
                        }
                    }
                }
                return _TrainingMap_mapid;
            }
        }


        private bool _isInit_TrainingMapEvent_id;
        private DictionGetter<TrainingMapEvent> _TrainingMapEvent_id;
        public DictionGetter<TrainingMapEvent> TrainingMapEvent_id
        {
            get
            {
                if (!_isInit_TrainingMapEvent_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingMapEvent_id)
                        {
                            _TrainingMapEvent_id = GetExcelData<TrainingMapEvent>()["id"];
                            _isInit_TrainingMapEvent_id = true;
                        }
                    }
                }
                return _TrainingMapEvent_id;
            }
        }


        private bool _isInit_TrainingPoint_pointid;
        private DictionGetter<TrainingPoint> _TrainingPoint_pointid;
        public DictionGetter<TrainingPoint> TrainingPoint_pointid
        {
            get
            {
                if (!_isInit_TrainingPoint_pointid)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingPoint_pointid)
                        {
                            _TrainingPoint_pointid = GetExcelData<TrainingPoint>()["pointid"];
                            _isInit_TrainingPoint_pointid = true;
                        }
                    }
                }
                return _TrainingPoint_pointid;
            }
        }


        private bool _isInit_TrainingShop_id;
        private DictionGetter<TrainingShop> _TrainingShop_id;
        public DictionGetter<TrainingShop> TrainingShop_id
        {
            get
            {
                if (!_isInit_TrainingShop_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingShop_id)
                        {
                            _TrainingShop_id = GetExcelData<TrainingShop>()["id"];
                            _isInit_TrainingShop_id = true;
                        }
                    }
                }
                return _TrainingShop_id;
            }
        }


        private bool _isInit_TrainingShopItem_id;
        private DictionGetter<TrainingShopItem> _TrainingShopItem_id;
        public DictionGetter<TrainingShopItem> TrainingShopItem_id
        {
            get
            {
                if (!_isInit_TrainingShopItem_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_TrainingShopItem_id)
                        {
                            _TrainingShopItem_id = GetExcelData<TrainingShopItem>()["id"];
                            _isInit_TrainingShopItem_id = true;
                        }
                    }
                }
                return _TrainingShopItem_id;
            }
        }


        private bool _isInit_UISetting_uiname;
        private DictionGetter<UISetting> _UISetting_uiname;
        public DictionGetter<UISetting> UISetting_uiname
        {
            get
            {
                if (!_isInit_UISetting_uiname)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_UISetting_uiname)
                        {
                            _UISetting_uiname = GetExcelData<UISetting>()["uiname"];
                            _isInit_UISetting_uiname = true;
                        }
                    }
                }
                return _UISetting_uiname;
            }
        }


        private bool _isInit_VIPConfig_id;
        private DictionGetter<VIPConfig> _VIPConfig_id;
        public DictionGetter<VIPConfig> VIPConfig_id
        {
            get
            {
                if (!_isInit_VIPConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_VIPConfig_id)
                        {
                            _VIPConfig_id = GetExcelData<VIPConfig>()["id"];
                            _isInit_VIPConfig_id = true;
                        }
                    }
                }
                return _VIPConfig_id;
            }
        }


        private bool _isInit_VirtualFightConfig_id;
        private DictionGetter<VirtualFightConfig> _VirtualFightConfig_id;
        public DictionGetter<VirtualFightConfig> VirtualFightConfig_id
        {
            get
            {
                if (!_isInit_VirtualFightConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_VirtualFightConfig_id)
                        {
                            _VirtualFightConfig_id = GetExcelData<VirtualFightConfig>()["id"];
                            _isInit_VirtualFightConfig_id = true;
                        }
                    }
                }
                return _VirtualFightConfig_id;
            }
        }


        private bool _isInit_VirtualFightPet_id;
        private DictionGetter<VirtualFightPet> _VirtualFightPet_id;
        public DictionGetter<VirtualFightPet> VirtualFightPet_id
        {
            get
            {
                if (!_isInit_VirtualFightPet_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_VirtualFightPet_id)
                        {
                            _VirtualFightPet_id = GetExcelData<VirtualFightPet>()["id"];
                            _isInit_VirtualFightPet_id = true;
                        }
                    }
                }
                return _VirtualFightPet_id;
            }
        }


        private bool _isInit_VoidStoneConfig_id;
        private DictionGetter<VoidStoneConfig> _VoidStoneConfig_id;
        public DictionGetter<VoidStoneConfig> VoidStoneConfig_id
        {
            get
            {
                if (!_isInit_VoidStoneConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_VoidStoneConfig_id)
                        {
                            _VoidStoneConfig_id = GetExcelData<VoidStoneConfig>()["id"];
                            _isInit_VoidStoneConfig_id = true;
                        }
                    }
                }
                return _VoidStoneConfig_id;
            }
        }


        private bool _isInit_WinningStreakConfig_wincount;
        private DictionGetter<WinningStreakConfig> _WinningStreakConfig_wincount;
        public DictionGetter<WinningStreakConfig> WinningStreakConfig_wincount
        {
            get
            {
                if (!_isInit_WinningStreakConfig_wincount)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_WinningStreakConfig_wincount)
                        {
                            _WinningStreakConfig_wincount = GetExcelData<WinningStreakConfig>()["wincount"];
                            _isInit_WinningStreakConfig_wincount = true;
                        }
                    }
                }
                return _WinningStreakConfig_wincount;
            }
        }


        private bool _isInit_WishWellConfig_id;
        private DictionGetter<WishWellConfig> _WishWellConfig_id;
        public DictionGetter<WishWellConfig> WishWellConfig_id
        {
            get
            {
                if (!_isInit_WishWellConfig_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_WishWellConfig_id)
                        {
                            _WishWellConfig_id = GetExcelData<WishWellConfig>()["id"];
                            _isInit_WishWellConfig_id = true;
                        }
                    }
                }
                return _WishWellConfig_id;
            }
        }


        private bool _isInit_ZeroCostPurchaseCfg_id;
        private DictionGetter<ZeroCostPurchaseCfg> _ZeroCostPurchaseCfg_id;
        public DictionGetter<ZeroCostPurchaseCfg> ZeroCostPurchaseCfg_id
        {
            get
            {
                if (!_isInit_ZeroCostPurchaseCfg_id)
                {
                    object @lock = _lock;
                    lock (@lock)
                    {
                        if (!_isInit_ZeroCostPurchaseCfg_id)
                        {
                            _ZeroCostPurchaseCfg_id = GetExcelData<ZeroCostPurchaseCfg>()["id"];
                            _isInit_ZeroCostPurchaseCfg_id = true;
                        }
                    }
                }
                return _ZeroCostPurchaseCfg_id;
            }
        }


    }
}