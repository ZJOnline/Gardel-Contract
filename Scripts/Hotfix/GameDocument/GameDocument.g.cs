
using ETHotfix.GameManager;

namespace ETHotfix
{
    public partial class GameDocument
    {
        ClientFightManager s_ClientFightManager;
        public ClientFightManager ClientFightManager
        {
            get
            {
                if(s_ClientFightManager==null)
                    s_ClientFightManager = GetManager<ClientFightManager>();
                return s_ClientFightManager;
            }
        }
        ConnectManager s_ConnectManager;
        public ConnectManager ConnectManager
        {
            get
            {
                if(s_ConnectManager==null)
                    s_ConnectManager = GetManager<ConnectManager>();
                return s_ConnectManager;
            }
        }
        DelayInvokeManager s_DelayInvokeManager;
        public DelayInvokeManager DelayInvokeManager
        {
            get
            {
                if(s_DelayInvokeManager==null)
                    s_DelayInvokeManager = GetManager<DelayInvokeManager>();
                return s_DelayInvokeManager;
            }
        }
        FightAudioManager s_FightAudioManager;
        public FightAudioManager FightAudioManager
        {
            get
            {
                if(s_FightAudioManager==null)
                    s_FightAudioManager = GetManager<FightAudioManager>();
                return s_FightAudioManager;
            }
        }
        FightPreloadManager s_FightPreloadManager;
        public FightPreloadManager FightPreloadManager
        {
            get
            {
                if(s_FightPreloadManager==null)
                    s_FightPreloadManager = GetManager<FightPreloadManager>();
                return s_FightPreloadManager;
            }
        }
        ShuraArenaManager s_ShuraArenaManager;
        public ShuraArenaManager ShuraArenaManager
        {
            get
            {
                if(s_ShuraArenaManager==null)
                    s_ShuraArenaManager = GetManager<ShuraArenaManager>();
                return s_ShuraArenaManager;
            }
        }
        AudioManager s_AudioManager;
        public AudioManager AudioManager
        {
            get
            {
                if(s_AudioManager==null)
                    s_AudioManager = GetManager<AudioManager>();
                return s_AudioManager;
            }
        }
        FestivalBossManager s_FestivalBossManager;
        public FestivalBossManager FestivalBossManager
        {
            get
            {
                if(s_FestivalBossManager==null)
                    s_FestivalBossManager = GetManager<FestivalBossManager>();
                return s_FestivalBossManager;
            }
        }
        AdBonusManager s_AdBonusManager;
        public AdBonusManager AdBonusManager
        {
            get
            {
                if(s_AdBonusManager==null)
                    s_AdBonusManager = GetManager<AdBonusManager>();
                return s_AdBonusManager;
            }
        }
        PetEscapeManager s_PetEscapeManager;
        public PetEscapeManager PetEscapeManager
        {
            get
            {
                if(s_PetEscapeManager==null)
                    s_PetEscapeManager = GetManager<PetEscapeManager>();
                return s_PetEscapeManager;
            }
        }
        TheWarManager s_TheWarManager;
        public TheWarManager TheWarManager
        {
            get
            {
                if(s_TheWarManager==null)
                    s_TheWarManager = GetManager<TheWarManager>();
                return s_TheWarManager;
            }
        }
        ActivityManager s_ActivityManager;
        public ActivityManager ActivityManager
        {
            get
            {
                if(s_ActivityManager==null)
                    s_ActivityManager = GetManager<ActivityManager>();
                return s_ActivityManager;
            }
        }
        DailyRechargeManager s_DailyRechargeManager;
        public DailyRechargeManager DailyRechargeManager
        {
            get
            {
                if(s_DailyRechargeManager==null)
                    s_DailyRechargeManager = GetManager<DailyRechargeManager>();
                return s_DailyRechargeManager;
            }
        }
        GrowthFundManager s_GrowthFundManager;
        public GrowthFundManager GrowthFundManager
        {
            get
            {
                if(s_GrowthFundManager==null)
                    s_GrowthFundManager = GetManager<GrowthFundManager>();
                return s_GrowthFundManager;
            }
        }
        AncientCallManager s_AncientCallManager;
        public AncientCallManager AncientCallManager
        {
            get
            {
                if(s_AncientCallManager==null)
                    s_AncientCallManager = GetManager<AncientCallManager>();
                return s_AncientCallManager;
            }
        }
        AncientTempleManager s_AncientTempleManager;
        public AncientTempleManager AncientTempleManager
        {
            get
            {
                if(s_AncientTempleManager==null)
                    s_AncientTempleManager = GetManager<AncientTempleManager>();
                return s_AncientTempleManager;
            }
        }
        ApocalypseBlessingManager s_ApocalypseBlessingManager;
        public ApocalypseBlessingManager ApocalypseBlessingManager
        {
            get
            {
                if(s_ApocalypseBlessingManager==null)
                    s_ApocalypseBlessingManager = GetManager<ApocalypseBlessingManager>();
                return s_ApocalypseBlessingManager;
            }
        }
        ArenaManager s_ArenaManager;
        public ArenaManager ArenaManager
        {
            get
            {
                if(s_ArenaManager==null)
                    s_ArenaManager = GetManager<ArenaManager>();
                return s_ArenaManager;
            }
        }
        ArtifactManager s_ArtifactManager;
        public ArtifactManager ArtifactManager
        {
            get
            {
                if(s_ArtifactManager==null)
                    s_ArtifactManager = GetManager<ArtifactManager>();
                return s_ArtifactManager;
            }
        }
        BagManager s_BagManager;
        public BagManager BagManager
        {
            get
            {
                if(s_BagManager==null)
                    s_BagManager = GetManager<BagManager>();
                return s_BagManager;
            }
        }
        BarrageManager s_BarrageManager;
        public BarrageManager BarrageManager
        {
            get
            {
                if(s_BarrageManager==null)
                    s_BarrageManager = GetManager<BarrageManager>();
                return s_BarrageManager;
            }
        }
        BossBattleManager s_BossBattleManager;
        public BossBattleManager BossBattleManager
        {
            get
            {
                if(s_BossBattleManager==null)
                    s_BossBattleManager = GetManager<BossBattleManager>();
                return s_BossBattleManager;
            }
        }
        BossTowerManager s_BossTowerManager;
        public BossTowerManager BossTowerManager
        {
            get
            {
                if(s_BossTowerManager==null)
                    s_BossTowerManager = GetManager<BossTowerManager>();
                return s_BossTowerManager;
            }
        }
        BroadcastManager s_BroadcastManager;
        public BroadcastManager BroadcastManager
        {
            get
            {
                if(s_BroadcastManager==null)
                    s_BroadcastManager = GetManager<BroadcastManager>();
                return s_BroadcastManager;
            }
        }
        BuffDisplayManager s_BuffDisplayManager;
        public BuffDisplayManager BuffDisplayManager
        {
            get
            {
                if(s_BuffDisplayManager==null)
                    s_BuffDisplayManager = GetManager<BuffDisplayManager>();
                return s_BuffDisplayManager;
            }
        }
        ChatManager s_ChatManager;
        public ChatManager ChatManager
        {
            get
            {
                if(s_ChatManager==null)
                    s_ChatManager = GetManager<ChatManager>();
                return s_ChatManager;
            }
        }
        CompareFightManager s_CompareFightManager;
        public CompareFightManager CompareFightManager
        {
            get
            {
                if(s_CompareFightManager==null)
                    s_CompareFightManager = GetManager<CompareFightManager>();
                return s_CompareFightManager;
            }
        }
        ConditionManager s_ConditionManager;
        public ConditionManager ConditionManager
        {
            get
            {
                if(s_ConditionManager==null)
                    s_ConditionManager = GetManager<ConditionManager>();
                return s_ConditionManager;
            }
        }
        ContestArenaManager s_ContestArenaManager;
        public ContestArenaManager ContestArenaManager
        {
            get
            {
                if(s_ContestArenaManager==null)
                    s_ContestArenaManager = GetManager<ContestArenaManager>();
                return s_ContestArenaManager;
            }
        }
        CourageTrialManager s_CourageTrialManager;
        public CourageTrialManager CourageTrialManager
        {
            get
            {
                if(s_CourageTrialManager==null)
                    s_CourageTrialManager = GetManager<CourageTrialManager>();
                return s_CourageTrialManager;
            }
        }
        CrazyDuelManager s_CrazyDuelManager;
        public CrazyDuelManager CrazyDuelManager
        {
            get
            {
                if(s_CrazyDuelManager==null)
                    s_CrazyDuelManager = GetManager<CrazyDuelManager>();
                return s_CrazyDuelManager;
            }
        }
        CrossArenaCPManager s_CrossArenaCPManager;
        public CrossArenaCPManager CrossArenaCPManager
        {
            get
            {
                if(s_CrossArenaCPManager==null)
                    s_CrossArenaCPManager = GetManager<CrossArenaCPManager>();
                return s_CrossArenaCPManager;
            }
        }
        CrossArenaHonorManager s_CrossArenaHonorManager;
        public CrossArenaHonorManager CrossArenaHonorManager
        {
            get
            {
                if(s_CrossArenaHonorManager==null)
                    s_CrossArenaHonorManager = GetManager<CrossArenaHonorManager>();
                return s_CrossArenaHonorManager;
            }
        }
        CrossArenaTaskManager s_CrossArenaTaskManager;
        public CrossArenaTaskManager CrossArenaTaskManager
        {
            get
            {
                if(s_CrossArenaTaskManager==null)
                    s_CrossArenaTaskManager = GetManager<CrossArenaTaskManager>();
                return s_CrossArenaTaskManager;
            }
        }
        CrossArenaTopPlayManager s_CrossArenaTopPlayManager;
        public CrossArenaTopPlayManager CrossArenaTopPlayManager
        {
            get
            {
                if(s_CrossArenaTopPlayManager==null)
                    s_CrossArenaTopPlayManager = GetManager<CrossArenaTopPlayManager>();
                return s_CrossArenaTopPlayManager;
            }
        }
        CrossArenaVipModuleManager s_CrossArenaVipModuleManager;
        public CrossArenaVipModuleManager CrossArenaVipModuleManager
        {
            get
            {
                if(s_CrossArenaVipModuleManager==null)
                    s_CrossArenaVipModuleManager = GetManager<CrossArenaVipModuleManager>();
                return s_CrossArenaVipModuleManager;
            }
        }
        CumuSignInManager s_CumuSignInManager;
        public CumuSignInManager CumuSignInManager
        {
            get
            {
                if(s_CumuSignInManager==null)
                    s_CumuSignInManager = GetManager<CumuSignInManager>();
                return s_CumuSignInManager;
            }
        }
        DailyFirstRechargeManager s_DailyFirstRechargeManager;
        public DailyFirstRechargeManager DailyFirstRechargeManager
        {
            get
            {
                if(s_DailyFirstRechargeManager==null)
                    s_DailyFirstRechargeManager = GetManager<DailyFirstRechargeManager>();
                return s_DailyFirstRechargeManager;
            }
        }
        DirectPurchaseGiftManager s_DirectPurchaseGiftManager;
        public DirectPurchaseGiftManager DirectPurchaseGiftManager
        {
            get
            {
                if(s_DirectPurchaseGiftManager==null)
                    s_DirectPurchaseGiftManager = GetManager<DirectPurchaseGiftManager>();
                return s_DirectPurchaseGiftManager;
            }
        }
        EndlessSpireManager s_EndlessSpireManager;
        public EndlessSpireManager EndlessSpireManager
        {
            get
            {
                if(s_EndlessSpireManager==null)
                    s_EndlessSpireManager = GetManager<EndlessSpireManager>();
                return s_EndlessSpireManager;
            }
        }
        EnemyIntrusionManager s_EnemyIntrusionManager;
        public EnemyIntrusionManager EnemyIntrusionManager
        {
            get
            {
                if(s_EnemyIntrusionManager==null)
                    s_EnemyIntrusionManager = GetManager<EnemyIntrusionManager>();
                return s_EnemyIntrusionManager;
            }
        }
        ExchangeGoldManager s_ExchangeGoldManager;
        public ExchangeGoldManager ExchangeGoldManager
        {
            get
            {
                if(s_ExchangeGoldManager==null)
                    s_ExchangeGoldManager = GetManager<ExchangeGoldManager>();
                return s_ExchangeGoldManager;
            }
        }
        ExchangeManager s_ExchangeManager;
        public ExchangeManager ExchangeManager
        {
            get
            {
                if(s_ExchangeManager==null)
                    s_ExchangeManager = GetManager<ExchangeManager>();
                return s_ExchangeManager;
            }
        }
        FarmManager s_FarmManager;
        public FarmManager FarmManager
        {
            get
            {
                if(s_FarmManager==null)
                    s_FarmManager = GetManager<FarmManager>();
                return s_FarmManager;
            }
        }
        FeatManager s_FeatManager;
        public FeatManager FeatManager
        {
            get
            {
                if(s_FeatManager==null)
                    s_FeatManager = GetManager<FeatManager>();
                return s_FeatManager;
            }
        }
        FeedbackManager s_FeedbackManager;
        public FeedbackManager FeedbackManager
        {
            get
            {
                if(s_FeedbackManager==null)
                    s_FeedbackManager = GetManager<FeedbackManager>();
                return s_FeedbackManager;
            }
        }
        FightCheckManager s_FightCheckManager;
        public FightCheckManager FightCheckManager
        {
            get
            {
                if(s_FightCheckManager==null)
                    s_FightCheckManager = GetManager<FightCheckManager>();
                return s_FightCheckManager;
            }
        }
        FightConfigManager s_FightConfigManager;
        public FightConfigManager FightConfigManager
        {
            get
            {
                if(s_FightConfigManager==null)
                    s_FightConfigManager = GetManager<FightConfigManager>();
                return s_FightConfigManager;
            }
        }
        FightEventManager s_FightEventManager;
        public FightEventManager FightEventManager
        {
            get
            {
                if(s_FightEventManager==null)
                    s_FightEventManager = GetManager<FightEventManager>();
                return s_FightEventManager;
            }
        }
        FightManager s_FightManager;
        public FightManager FightManager
        {
            get
            {
                if(s_FightManager==null)
                    s_FightManager = GetManager<FightManager>();
                return s_FightManager;
            }
        }
        FightTestManager s_FightTestManager;
        public FightTestManager FightTestManager
        {
            get
            {
                if(s_FightTestManager==null)
                    s_FightTestManager = GetManager<FightTestManager>();
                return s_FightTestManager;
            }
        }
        ForeignInvasionManager s_ForeignInvasionManager;
        public ForeignInvasionManager ForeignInvasionManager
        {
            get
            {
                if(s_ForeignInvasionManager==null)
                    s_ForeignInvasionManager = GetManager<ForeignInvasionManager>();
                return s_ForeignInvasionManager;
            }
        }
        FriendManager s_FriendManager;
        public FriendManager FriendManager
        {
            get
            {
                if(s_FriendManager==null)
                    s_FriendManager = GetManager<FriendManager>();
                return s_FriendManager;
            }
        }
        GiftManager s_GiftManager;
        public GiftManager GiftManager
        {
            get
            {
                if(s_GiftManager==null)
                    s_GiftManager = GetManager<GiftManager>();
                return s_GiftManager;
            }
        }
        GloryRoadManager s_GloryRoadManager;
        public GloryRoadManager GloryRoadManager
        {
            get
            {
                if(s_GloryRoadManager==null)
                    s_GloryRoadManager = GetManager<GloryRoadManager>();
                return s_GloryRoadManager;
            }
        }
        GodOfWarListManager s_GodOfWarListManager;
        public GodOfWarListManager GodOfWarListManager
        {
            get
            {
                if(s_GodOfWarListManager==null)
                    s_GodOfWarListManager = GetManager<GodOfWarListManager>();
                return s_GodOfWarListManager;
            }
        }
        GrowthTrackManager s_GrowthTrackManager;
        public GrowthTrackManager GrowthTrackManager
        {
            get
            {
                if(s_GrowthTrackManager==null)
                    s_GrowthTrackManager = GetManager<GrowthTrackManager>();
                return s_GrowthTrackManager;
            }
        }
        HonorWallManager s_HonorWallManager;
        public HonorWallManager HonorWallManager
        {
            get
            {
                if(s_HonorWallManager==null)
                    s_HonorWallManager = GetManager<HonorWallManager>();
                return s_HonorWallManager;
            }
        }
        LimitLessAchiManager s_LimitLessAchiManager;
        public LimitLessAchiManager LimitLessAchiManager
        {
            get
            {
                if(s_LimitLessAchiManager==null)
                    s_LimitLessAchiManager = GetManager<LimitLessAchiManager>();
                return s_LimitLessAchiManager;
            }
        }
        LoginManager s_LoginManager;
        public LoginManager LoginManager
        {
            get
            {
                if(s_LoginManager==null)
                    s_LoginManager = GetManager<LoginManager>();
                return s_LoginManager;
            }
        }
        LuckRichManManager s_LuckRichManManager;
        public LuckRichManManager LuckRichManManager
        {
            get
            {
                if(s_LuckRichManManager==null)
                    s_LuckRichManManager = GetManager<LuckRichManManager>();
                return s_LuckRichManManager;
            }
        }
        MailManager s_MailManager;
        public MailManager MailManager
        {
            get
            {
                if(s_MailManager==null)
                    s_MailManager = GetManager<MailManager>();
                return s_MailManager;
            }
        }
        MainLineEpisodeManager s_MainLineEpisodeManager;
        public MainLineEpisodeManager MainLineEpisodeManager
        {
            get
            {
                if(s_MainLineEpisodeManager==null)
                    s_MainLineEpisodeManager = GetManager<MainLineEpisodeManager>();
                return s_MainLineEpisodeManager;
            }
        }
        MainLineManager s_MainLineManager;
        public MainLineManager MainLineManager
        {
            get
            {
                if(s_MainLineManager==null)
                    s_MainLineManager = GetManager<MainLineManager>();
                return s_MainLineManager;
            }
        }
        MatchArenaLTManager s_MatchArenaLTManager;
        public MatchArenaLTManager MatchArenaLTManager
        {
            get
            {
                if(s_MatchArenaLTManager==null)
                    s_MatchArenaLTManager = GetManager<MatchArenaLTManager>();
                return s_MatchArenaLTManager;
            }
        }
        MinecraftManager s_MinecraftManager;
        public MinecraftManager MinecraftManager
        {
            get
            {
                if(s_MinecraftManager==null)
                    s_MinecraftManager = GetManager<MinecraftManager>();
                return s_MinecraftManager;
            }
        }
        MissionManager s_MissionManager;
        public MissionManager MissionManager
        {
            get
            {
                if(s_MissionManager==null)
                    s_MissionManager = GetManager<MissionManager>();
                return s_MissionManager;
            }
        }
        MistBattleManager s_MistBattleManager;
        public MistBattleManager MistBattleManager
        {
            get
            {
                if(s_MistBattleManager==null)
                    s_MistBattleManager = GetManager<MistBattleManager>();
                return s_MistBattleManager;
            }
        }
        MistMoveEffectManager s_MistMoveEffectManager;
        public MistMoveEffectManager MistMoveEffectManager
        {
            get
            {
                if(s_MistMoveEffectManager==null)
                    s_MistMoveEffectManager = GetManager<MistMoveEffectManager>();
                return s_MistMoveEffectManager;
            }
        }
        ModuleReconnectManager s_ModuleReconnectManager;
        public ModuleReconnectManager ModuleReconnectManager
        {
            get
            {
                if(s_ModuleReconnectManager==null)
                    s_ModuleReconnectManager = GetManager<ModuleReconnectManager>();
                return s_ModuleReconnectManager;
            }
        }
        MonthlyCardManager s_MonthlyCardManager;
        public MonthlyCardManager MonthlyCardManager
        {
            get
            {
                if(s_MonthlyCardManager==null)
                    s_MonthlyCardManager = GetManager<MonthlyCardManager>();
                return s_MonthlyCardManager;
            }
        }
        NewBeeGiftManager s_NewBeeGiftManager;
        public NewBeeGiftManager NewBeeGiftManager
        {
            get
            {
                if(s_NewBeeGiftManager==null)
                    s_NewBeeGiftManager = GetManager<NewBeeGiftManager>();
                return s_NewBeeGiftManager;
            }
        }
        NewbeeGuideManager s_NewbeeGuideManager;
        public NewbeeGuideManager NewbeeGuideManager
        {
            get
            {
                if(s_NewbeeGuideManager==null)
                    s_NewbeeGuideManager = GetManager<NewbeeGuideManager>();
                return s_NewbeeGuideManager;
            }
        }
        NoticeManager s_NoticeManager;
        public NoticeManager NoticeManager
        {
            get
            {
                if(s_NoticeManager==null)
                    s_NoticeManager = GetManager<NoticeManager>();
                return s_NoticeManager;
            }
        }
        NoviceCreditManager s_NoviceCreditManager;
        public NoviceCreditManager NoviceCreditManager
        {
            get
            {
                if(s_NoviceCreditManager==null)
                    s_NoviceCreditManager = GetManager<NoviceCreditManager>();
                return s_NoviceCreditManager;
            }
        }
        OfferRewardManager s_OfferRewardManager;
        public OfferRewardManager OfferRewardManager
        {
            get
            {
                if(s_OfferRewardManager==null)
                    s_OfferRewardManager = GetManager<OfferRewardManager>();
                return s_OfferRewardManager;
            }
        }
        PatrolManager s_PatrolManager;
        public PatrolManager PatrolManager
        {
            get
            {
                if(s_PatrolManager==null)
                    s_PatrolManager = GetManager<PatrolManager>();
                return s_PatrolManager;
            }
        }
        PetDelegateManager s_PetDelegateManager;
        public PetDelegateManager PetDelegateManager
        {
            get
            {
                if(s_PetDelegateManager==null)
                    s_PetDelegateManager = GetManager<PetDelegateManager>();
                return s_PetDelegateManager;
            }
        }
        PetGemInscriptionManager s_PetGemInscriptionManager;
        public PetGemInscriptionManager PetGemInscriptionManager
        {
            get
            {
                if(s_PetGemInscriptionManager==null)
                    s_PetGemInscriptionManager = GetManager<PetGemInscriptionManager>();
                return s_PetGemInscriptionManager;
            }
        }
        PetGemManager s_PetGemManager;
        public PetGemManager PetGemManager
        {
            get
            {
                if(s_PetGemManager==null)
                    s_PetGemManager = GetManager<PetGemManager>();
                return s_PetGemManager;
            }
        }
        PetTurntableManager s_PetTurntableManager;
        public PetTurntableManager PetTurntableManager
        {
            get
            {
                if(s_PetTurntableManager==null)
                    s_PetTurntableManager = GetManager<PetTurntableManager>();
                return s_PetTurntableManager;
            }
        }
        PetAdvanceManager s_PetAdvanceManager;
        public PetAdvanceManager PetAdvanceManager
        {
            get
            {
                if(s_PetAdvanceManager==null)
                    s_PetAdvanceManager = GetManager<PetAdvanceManager>();
                return s_PetAdvanceManager;
            }
        }
        PetFreeManger s_PetFreeManger;
        public PetFreeManger PetFreeManger
        {
            get
            {
                if(s_PetFreeManger==null)
                    s_PetFreeManger = GetManager<PetFreeManger>();
                return s_PetFreeManger;
            }
        }
        PetMapManager s_PetMapManager;
        public PetMapManager PetMapManager
        {
            get
            {
                if(s_PetMapManager==null)
                    s_PetMapManager = GetManager<PetMapManager>();
                return s_PetMapManager;
            }
        }
        PetViewManager s_PetViewManager;
        public PetViewManager PetViewManager
        {
            get
            {
                if(s_PetViewManager==null)
                    s_PetViewManager = GetManager<PetViewManager>();
                return s_PetViewManager;
            }
        }
        PlanManager s_PlanManager;
        public PlanManager PlanManager
        {
            get
            {
                if(s_PlanManager==null)
                    s_PlanManager = GetManager<PlanManager>();
                return s_PlanManager;
            }
        }
        PlayerManager s_PlayerManager;
        public PlayerManager PlayerManager
        {
            get
            {
                if(s_PlayerManager==null)
                    s_PlayerManager = GetManager<PlayerManager>();
                return s_PlayerManager;
            }
        }
        PoinInstanceManager s_PoinInstanceManager;
        public PoinInstanceManager PoinInstanceManager
        {
            get
            {
                if(s_PoinInstanceManager==null)
                    s_PoinInstanceManager = GetManager<PoinInstanceManager>();
                return s_PoinInstanceManager;
            }
        }
        PopupMissionManager s_PopupMissionManager;
        public PopupMissionManager PopupMissionManager
        {
            get
            {
                if(s_PopupMissionManager==null)
                    s_PopupMissionManager = GetManager<PopupMissionManager>();
                return s_PopupMissionManager;
            }
        }
        PrepareWarManager s_PrepareWarManager;
        public PrepareWarManager PrepareWarManager
        {
            get
            {
                if(s_PrepareWarManager==null)
                    s_PrepareWarManager = GetManager<PrepareWarManager>();
                return s_PrepareWarManager;
            }
        }
        QualifyingManager s_QualifyingManager;
        public QualifyingManager QualifyingManager
        {
            get
            {
                if(s_QualifyingManager==null)
                    s_QualifyingManager = GetManager<QualifyingManager>();
                return s_QualifyingManager;
            }
        }
        RechargeManager s_RechargeManager;
        public RechargeManager RechargeManager
        {
            get
            {
                if(s_RechargeManager==null)
                    s_RechargeManager = GetManager<RechargeManager>();
                return s_RechargeManager;
            }
        }
        ReconnectManager s_ReconnectManager;
        public ReconnectManager ReconnectManager
        {
            get
            {
                if(s_ReconnectManager==null)
                    s_ReconnectManager = GetManager<ReconnectManager>();
                return s_ReconnectManager;
            }
        }
        RedNoticeManager s_RedNoticeManager;
        public RedNoticeManager RedNoticeManager
        {
            get
            {
                if(s_RedNoticeManager==null)
                    s_RedNoticeManager = GetManager<RedNoticeManager>();
                return s_RedNoticeManager;
            }
        }
        ServerRedManger s_ServerRedManger;
        public ServerRedManger ServerRedManger
        {
            get
            {
                if(s_ServerRedManger==null)
                    s_ServerRedManger = GetManager<ServerRedManger>();
                return s_ServerRedManger;
            }
        }
        ResourceBattleManager s_ResourceBattleManager;
        public ResourceBattleManager ResourceBattleManager
        {
            get
            {
                if(s_ResourceBattleManager==null)
                    s_ResourceBattleManager = GetManager<ResourceBattleManager>();
                return s_ResourceBattleManager;
            }
        }
        ResourceRecycleManager s_ResourceRecycleManager;
        public ResourceRecycleManager ResourceRecycleManager
        {
            get
            {
                if(s_ResourceRecycleManager==null)
                    s_ResourceRecycleManager = GetManager<ResourceRecycleManager>();
                return s_ResourceRecycleManager;
            }
        }
        RuneManager s_RuneManager;
        public RuneManager RuneManager
        {
            get
            {
                if(s_RuneManager==null)
                    s_RuneManager = GetManager<RuneManager>();
                return s_RuneManager;
            }
        }
        RuneTreasureManager s_RuneTreasureManager;
        public RuneTreasureManager RuneTreasureManager
        {
            get
            {
                if(s_RuneTreasureManager==null)
                    s_RuneTreasureManager = GetManager<RuneTreasureManager>();
                return s_RuneTreasureManager;
            }
        }
        SettingManager s_SettingManager;
        public SettingManager SettingManager
        {
            get
            {
                if(s_SettingManager==null)
                    s_SettingManager = GetManager<SettingManager>();
                return s_SettingManager;
            }
        }
        ShopManager s_ShopManager;
        public ShopManager ShopManager
        {
            get
            {
                if(s_ShopManager==null)
                    s_ShopManager = GetManager<ShopManager>();
                return s_ShopManager;
            }
        }
        StarrySkyTreasureManager s_StarrySkyTreasureManager;
        public StarrySkyTreasureManager StarrySkyTreasureManager
        {
            get
            {
                if(s_StarrySkyTreasureManager==null)
                    s_StarrySkyTreasureManager = GetManager<StarrySkyTreasureManager>();
                return s_StarrySkyTreasureManager;
            }
        }
        StoneRiftManager s_StoneRiftManager;
        public StoneRiftManager StoneRiftManager
        {
            get
            {
                if(s_StoneRiftManager==null)
                    s_StoneRiftManager = GetManager<StoneRiftManager>();
                return s_StoneRiftManager;
            }
        }
        TargetManager s_TargetManager;
        public TargetManager TargetManager
        {
            get
            {
                if(s_TargetManager==null)
                    s_TargetManager = GetManager<TargetManager>();
                return s_TargetManager;
            }
        }
        TempTeamManager s_TempTeamManager;
        public TempTeamManager TempTeamManager
        {
            get
            {
                if(s_TempTeamManager==null)
                    s_TempTeamManager = GetManager<TempTeamManager>();
                return s_TempTeamManager;
            }
        }
        ThatCardManager s_ThatCardManager;
        public ThatCardManager ThatCardManager
        {
            get
            {
                if(s_ThatCardManager==null)
                    s_ThatCardManager = GetManager<ThatCardManager>();
                return s_ThatCardManager;
            }
        }
        TimeLimitGiftManager s_TimeLimitGiftManager;
        public TimeLimitGiftManager TimeLimitGiftManager
        {
            get
            {
                if(s_TimeLimitGiftManager==null)
                    s_TimeLimitGiftManager = GetManager<TimeLimitGiftManager>();
                return s_TimeLimitGiftManager;
            }
        }
        TitleManager s_TitleManager;
        public TitleManager TitleManager
        {
            get
            {
                if(s_TitleManager==null)
                    s_TitleManager = GetManager<TitleManager>();
                return s_TitleManager;
            }
        }
        TrainingManager s_TrainingManager;
        public TrainingManager TrainingManager
        {
            get
            {
                if(s_TrainingManager==null)
                    s_TrainingManager = GetManager<TrainingManager>();
                return s_TrainingManager;
            }
        }
        ZeroBuyManager s_ZeroBuyManager;
        public ZeroBuyManager ZeroBuyManager
        {
            get
            {
                if(s_ZeroBuyManager==null)
                    s_ZeroBuyManager = GetManager<ZeroBuyManager>();
                return s_ZeroBuyManager;
            }
        }
        CommentManager s_CommentManager;
        public CommentManager CommentManager
        {
            get
            {
                if(s_CommentManager==null)
                    s_CommentManager = GetManager<CommentManager>();
                return s_CommentManager;
            }
        }

    }
}
