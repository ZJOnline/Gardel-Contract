using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using FightLogic_Hotfix.Scripts.Skill;
using Google.Protobuf.Collections;
using HotfixExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public partial class PetViewManager : GameDocManagerBase
    {
        #region 配置数据
        //宠物
        private Dictionary<string, PetInfo> petDataInfo;
        //按等级排序
        private List<PetCommonData> petLvlSortList;
        //按宠物品质排序
        private List<PetCommonData> petQualitySortList;
        //根据宠物类型等级分类
        private Dictionary<int, List<PetCommonData>> petLvlTypeDic;
        //根据宠物类型质量分类
        private Dictionary<int, List<PetCommonData>> petQualityTypeDic;

        //宠物碎片
        private Dictionary<string, PetDebrisInfo> petDebrisInfoDic;
        //碎片数据
        public List<PetCommonData> DebrisCommonDataList { get; private set; }


        /// <summary>
        /// 记录宠物数量
        /// </summary>
        private Dictionary<int, int> petNumberDic;
        /// <summary>
        /// 数据缓存
        /// </summary>
        Dictionary<string, PetCommonData> PetDatas = new Dictionary<string, PetCommonData>();
        /// <summary>
        /// 背包里的宠物
        /// </summary>
        public Dictionary<string, PetInfo> PetDataInfoDic { get => petDataInfo; }
        public List<PetCommonData> PetLvlSortList { get => petLvlSortList; }
        public List<PetCommonData> PetQualitySortList { get => petQualitySortList; }
        public Dictionary<int, List<PetCommonData>> PetLvlTypeDic { get => petLvlTypeDic; }
        public Dictionary<int, List<PetCommonData>> PetQualityTypeDic { get => petQualityTypeDic; }


        //public Dictionary<int, Dictionary<int, PetFreeConfig>> PetRarityAndStarFrees;
        //读取宠物技能信息
        private MultiKeyDictionary<PetSkillConfig> petSkillConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetSkillConfig>();
        private MultiKeyDictionary<PetSkillLevelConfig> petSkillLevelConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<PetSkillLevelConfig>();
        private Dictionary<int, List<PetSkillLevelConfig>> _petSkillLvls;
        Dictionary<int, List<PetSkillLevelConfig>> petSkillLvls
        {
            get
            {
                if (_petSkillLvls == null)
                {
                    _petSkillLvls = new Dictionary<int, List<PetSkillLevelConfig>>();
                    foreach (PetSkillLevelConfig config in petSkillLevelConfigs)
                    {
                        if (!_petSkillLvls.ContainsKey(config.skillid))
                        {
                            _petSkillLvls.Add(config.skillid, new List<PetSkillLevelConfig>());
                        }
                        _petSkillLvls[config.skillid].Add(config);
                    }
                }
                return _petSkillLvls;
            }
        }
        //存储宠物碎片信息
        public Dictionary<string, PetDebrisInfo> PetDebrisInfoDic { get => petDebrisInfoDic; }

        //宠物升级
        public MultiKeyDictionary<PetUpConsume> petUpConsume => GameDocument.Instance.ExcelLoader.GetExcelData<PetUpConsume>();

        public int CollectIndex
        {
            get { return collectIndex; }
        }

        private int petAddPackageNumber;
        private int petPackageCapacity;
        /// <summary>
        /// 当前领取的奖励进度
        /// </summary>
        private int collectIndex = 0;
        //背包扩充
        private MultiKeyDictionary<PetBagConfig> petBagDataInfo => GameDocument.Instance.ExcelLoader.GetExcelData<PetBagConfig>();
        //战斗系数

        //宠物升级比率
        private Dictionary<PetUpType, List<PetUpProperties>> petUpPropertirs;

        //宠物

        public MultiKeyDictionary<Item> ItemCfg
        {
            get => itemCfg;
        }
        public MultiKeyDictionary<PetSkillConfig> PetSkillConfig { get => petSkillConfig; }

        public MultiKeyDictionary<PetBagConfig> PetBagDataInfo { get => petBagDataInfo; }
        public MultiKeyDictionary<PetUpConsume> PetUpConsume { get => petUpConsume; }
        public Dictionary<int, int> PetNumberDic { get => petNumberDic; }
        public int PetAddPackageNumber { get => petAddPackageNumber; }
        public int PetPackageCapacity { get => petPackageCapacity; }
        public HashSet<int> AllUpLvls = new HashSet<int>();
        //宠物升级消耗
        private Dictionary<PetUpType, List<PetUpConsume>> petUpConfig;

        /// <summary>
        /// 宠物升阶消耗 (品质，种族) 顺序为从大到小排列
        /// </summary>
        public Dictionary<RarityUpCondition, List<PetInfo>> ConditionAdvanceMap = new Dictionary<RarityUpCondition, List<PetInfo>>();
        /// <summary>
        ///  宠物进阶所需要的材料（品质，宠物id）
        /// </summary>
        public Dictionary<Vector2Int, PetUpConsume> PetAdvanceConsume = new Dictionary<Vector2Int, PetUpConsume>();
        /// <summary>
        /// 宠物升级消耗的物品资源
        /// </summary>
        public HashSet<Vector2Int> PetUpRes = new HashSet<Vector2Int>();

        public Dictionary<PetUpType, List<PetUpConsume>> PetUpConfig
        {
            get
            {
                InitUpConsumeConfig();

                return petUpConfig;
            }
        }
        public Dictionary<PetUpType, List<PetUpProperties>> PetUpPropertirs { get => petUpPropertirs; }

        public MultiKeyDictionary<PetBaseProperties> PetBaseProperties => GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>();
        public List<PetBaseProperties> PetBasePropertyList = new List<PetBaseProperties>();
        private MultiKeyDictionary<Excel.PetFragmentConfig> PetDebrisConfig => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetFragmentConfig>();

        private MultiKeyDictionary<Item> itemCfg => GameDocument.Instance.ExcelLoader.GetExcelData<Item>();
        private MultiKeyDictionary<Collectingrewards> collectingrewards => GameDocument.Instance.ExcelLoader.GetExcelData<Collectingrewards>();
        private MultiKeyDictionary<PetRarityConfig> petRarityConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<PetRarityConfig>();
        private MultiKeyDictionary<RarityConfig> RarityConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<RarityConfig>();
        private MultiKeyDictionary<VoidStoneConfig> voidStoneConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<VoidStoneConfig>();
        public Dictionary<int, RarityConfig> RarityConfigDic = new Dictionary<int, RarityConfig>();
        public Dictionary<int, int> RarityMaxLvlDic = new Dictionary<int, int>();
        public MultiKeyDictionary<PetClassConfig> PetClassConfigs => GameDoc.ExcelLoader.GetExcelData<PetClassConfig>();

        /// <summary>
        /// item1 品质 item2 petClass
        /// </summary>
        public Dictionary<Vector2Int, PetRarityConfig> AllPetRarityCfgs { get; } = new Dictionary<Vector2Int, PetRarityConfig>();


        /// <summary>
        /// 最强宠物的玩家
        /// </summary>
        public Dictionary<int, SC_StrongestPetPlayer> BestPetPlayerDic = new Dictionary<int, SC_StrongestPetPlayer>();
        /// <summary>
        /// 最强宠物的详情
        /// </summary>
        public Dictionary<int, SC_StrongestPetDetail> BestPetDetailDic = new Dictionary<int, SC_StrongestPetDetail>();

        /// <summary>
        /// 最强魔灵有效时间
        /// </summary>
        long bestPetValidTime;
        public bool IsGetAllPetData { set; get; }
        /// <summary>
        /// x:id y:lvl
        /// </summary>
        private Dictionary<Vector2Int, PetSkin> PetSkinCfg = new Dictionary<Vector2Int, PetSkin>();
        #endregion

        #region 事件
        public event Action<string> OnPetLvlUpdate;

        public event Action<int> PetLvlUpErrorAction;



        public delegate void OnPetLoackUpdateHandle(bool isLock);
        public event OnPetLoackUpdateHandle OnPetLoackHandle;







        //宠物碎片更新
        public event Action<List<PetDebrisInfo>> OnPetFragmentUpdate;
        public event Action PetFragmentInit;
        public event Action<PetDebrisInfo> OnRemoveFragment;
        public event Action<PetDebrisInfo> OnPetFragmentAdd;
        //宠物收集更新
        public event Action<List<string>> PetUpdateAction;


        public event Action<List<PetInfo>> OnNewPetAdd;
        public event Action<List<PetInfo>> RemovePetAction;
        public event Action PetbagInit;

        public event Action PetAndRuneInitAction;

        public System.Action PetUpdate;
        //背包扩容
        public event Action OnAddPackageCapacity;
        /// <summary>
        /// true 上阵 false 下阵
        /// </summary>
        public event Action<PetInfo, bool> TeamChangeAction;
        #endregion
        /// <summary>
        /// 宠物进阶所需最大数量
        /// </summary>
        public const int AdvanceContionMaxNumber = 3;
        /// <summary>
        /// 宠物进化管理类
        /// </summary>
        public EvolveAgent EvolveAgent { get; private set; } = new EvolveAgent();
        public List<PetBaseProperties> PetCfgSortList;
        /// <summary>
        /// 宠物排序权重
        /// </summary>
        public Dictionary<int, int> PetIdSortWeight = new Dictionary<int, int>();

        private AudioSource _petUIAudio;
        public PetAwakenLogic PetAwakenLogic = new PetAwakenLogic();
        protected override void OnInit()
        {
            PetAwakenLogic.Init(this);
            petLvlSortList = new List<PetCommonData>();
            petQualitySortList = new List<PetCommonData>();
            petDataInfo = new Dictionary<string, PetInfo>();
            petLvlTypeDic = new Dictionary<int, List<PetCommonData>>();
            petQualityTypeDic = new Dictionary<int, List<PetCommonData>>();
            petNumberDic = new Dictionary<int, int>();
            DebrisCommonDataList = new List<PetCommonData>();

            petDebrisInfoDic = new Dictionary<string, PetDebrisInfo>();

            petUpPropertirs = new Dictionary<PetUpType, List<PetUpProperties>>();

            PetBasePropertyList = PetBaseProperties.ToList();

            MessageDispatcher.AddListener(MessageId.SC_PetRemove, PetRemoveInfo);
            MessageDispatcher.AddListener(MessageId.SC_PetUpdate, PetUpdataInfo);
            MessageDispatcher.AddListener(MessageId.SC_PetTeamStatus, PetTeamStatus);
            MessageDispatcher.AddListener(MessageId.SC_PetAliveStatus, PetAliveStatus);


            MessageDispatcher.AddListener(MessageId.SC_PetMissionStatus, PetMissionStatus);

            PetCfgSortList = GameDocument.Instance.PetViewManager.PetBasePropertyList.OrderByDescending(s => s.GetPetCfgSortWeight()).ToList();
            for (int i = 0; i < PetCfgSortList.Count; i++)
            {
                PetIdSortWeight.Add(PetCfgSortList[i].petid, PetCfgSortList.Count - i);
            }
            InitPetRarityCfg();
            InitUpConsumeConfig();
            InitPetLevelSkill();
            InitSetting();
            //InitVoidStone();
            InitPetSkinCfg();
            VibrationManager.Ins.Init();
            EvolveAgent.Init();
            GameDocument.Instance.PetMapManager.InitSetting();

        }

        public override void Reset()
        {
            PetDatas.Clear();
            PetDataInfoDic.Clear();
            PetLvlSortList.Clear();
            PetLvlTypeDic.Clear();
            PetQualitySortList.Clear();
            PetQualityTypeDic.Clear();

            petNumberDic.Clear();

            DebrisCommonDataList.Clear();
            PetDebrisInfoDic.Clear();
            CleanAdvanceMaterial();


            IsGetAllPetData = false;

            collectIndex = 0;
            petAddPackageNumber = 0;
            petPackageCapacity = 0;

            InitSetting();
            VibrationManager.Ins.Rest();

            BestPetDetailDic.Clear();
            BestPetPlayerDic.Clear();
            ClearCoditionAdvanceMap();

        }

        private void InitUpConsumeConfig()
        {
            if (petUpConfig == null)
            {
                petUpConfig = new Dictionary<PetUpType, List<PetUpConsume>>();
                ConditionAdvanceMap.Clear();
                var list = petUpConsume.ToList();
                int count = list.Count;
                PetUpConsume consume;
                for (int i = 0; i < count; i++)
                {
                    consume = list[i];
                    PetUpType type = (PetUpType)consume.uptype;
                    if (!petUpConfig.ContainsKey(type))
                    {
                        petUpConfig.Add(type, new List<PetUpConsume>());
                    }
                    petUpConfig[type].Add(consume);
                    if (type == PetUpType.level)
                    {
                        foreach (var it in consume.upconsume)
                            PetUpRes.Add(new Vector2Int() { x = it[0], y = it[1] });
                    }
                    else if (type == PetUpType.rarity)
                    {//升阶
                        foreach (var intList in consume.upconsume)
                        {
                            RarityUpCondition key = new RarityUpCondition(intList);
                            if (!ConditionAdvanceMap.ContainsKey(key))
                            {
                                ConditionAdvanceMap.Add(key, new List<PetInfo>());
                            }
                        }
                        Vector2Int advanceKey = new Vector2Int(consume.uplvl, consume.petcfgid);
                        if (!PetAdvanceConsume.ContainsKey(advanceKey))
                        {
                            PetAdvanceConsume.Add(advanceKey, consume);
                        }
                    }
                }
                foreach (var it in petUpConfig[PetUpType.rarity])
                {
                    AllUpLvls.Add(it.uplvl);
                }
            }
        }
        public int MaxRarity { get; private set; }
        private void InitPetRarityCfg()
        {
            AllPetRarityCfgs.Clear();
            RarityConfigDic.Clear();
            RarityMaxLvlDic.Clear();
            foreach (PetRarityConfig it in petRarityConfigs)
            {
                AllPetRarityCfgs.Add(new Vector2Int() { x = it.rarity, y = it.propertymodel }, it);
                if (it.propertymodel == 1)
                {
                    RarityMaxLvlDic[it.rarity] = it.maxlvl;
                }
            }
            foreach (RarityConfig config in RarityConfigs)
            {
                RarityConfigDic.Add(config.key, config);
                if (MaxRarity < config.key)
                {
                    MaxRarity = config.key;
                }
            }
        }

        void InitPetSkinCfg()
        {
            PetSkinCfg.Clear();
            var cfg = GameDoc.ExcelLoader.GetExcelData<PetSkin>();
            foreach (PetSkin skinCfg in cfg)
            {
                int id = skinCfg.key / 100;
                int lvl = skinCfg.key % 100;
                Vector2Int key = new Vector2Int(id, lvl);
                PetSkinCfg.Add(key, skinCfg);
            }
        }
        private void CleanAdvanceMaterial()
        {
            foreach (var keyValue in ConditionAdvanceMap)
            {
                keyValue.Value.Clear();
            }
        }

        internal void RestToNewDayData()
        {
            BestPetDetailDic.Clear();
            BestPetPlayerDic.Clear();
        }

        private void ClearCoditionAdvanceMap()
        {
            foreach (var item in ConditionAdvanceMap)
            {
                item.Value.Clear();
            }
        }


        #region 配置 数据缓存
        public Item FindItemById(int id)
        {
            return itemCfg["ID"][id];
        }
        public PetBaseProperties FindPetCfgByBookId(int petId)
        {
            var petBaseProperties = PetBaseProperties["petid"][petId];
            if (petBaseProperties == null)
            {
                Debug.LogError($"not find id {petId} in PetBaseProperties excel");
            }
            return petBaseProperties;
        }
        public Excel.PetFragmentConfig PetDebrisFindById(int petDebrisId)
        {
            PetFragmentConfig config = PetDebrisConfig["ID"][petDebrisId];
            if (config == null)
                Debug.LogError($"在配置表PetFragmentConfig里未发现id为{petDebrisId}的配置");
            return PetDebrisConfig["ID"][petDebrisId];
        }
        /// <summary>
        /// 技能
        /// </summary>
        /// <param name="petDebrisIdx"></param>
        /// <returns></returns>
        public PetSkillConfig PetSkillByIdFindId(int id)
        {
            var cfg = PetSkillConfig["skillId"][id];
            if (cfg == null)
            {
                Debug.LogError($"not find id: {id} in PetSkillConfig");
            }
            return cfg;
        }
        private void InitPetLevelSkill()
        {
            if (Define.IsEditorMode)
            {
                foreach (PetSkillLevelConfig config in petSkillLevelConfigs)
                {
                    //TODO:策划测试配置 正式版删除
                    SkillUtil.GetSkillDesc(config.skillid, config.level);
                }
            }
        }
        public PetSkillLevelConfig GetSkillLvlCfg(int skillId, int skillLvl)
        {
            try
            {
                List<PetSkillLevelConfig> list = GetPetLevelSkillsBySkillId(skillId);
                if (list.Count >= skillLvl)
                {
                    var config = list[skillLvl - 1];
                    return config;
                }
                else
                {
                    Debug.LogError(string.Format("配置出问题 id:{0} level:{1} ", skillId, skillLvl));
                }

            }
            catch (Exception ex)
            {
                Debug.LogError(string.Format("配置出问题 id:{0} level:{1} error:{2}", skillId, skillLvl, ex));
            }
            return null;
        }
        public List<PetSkillLevelConfig> GetPetLevelSkillsBySkillId(int id)
        {
            if (!petSkillLvls.ContainsKey(id))
            {
                Debug.LogError($"策划，技能id{id}未找到");
                return new List<PetSkillLevelConfig>();
            }
            return petSkillLvls[id];
        }
        public int GetSkillMaxLvl(int id)
        {
            List<PetSkillLevelConfig> list = GetPetLevelSkillsBySkillId(id);
            if (list.Count == 0) return default;
            else return list[list.Count - 1].level;
        }

        /// <summary>
        /// 通过碎片id查找宠物信息
        /// </summary>
        /// <param name="petDebrisIdx"></param>
        /// <returns></returns>
        public PetBaseProperties FindPetInfoByDebrisIdx(int petDebrisIdx)
        {
            var config = PetDebrisFindById(petDebrisIdx);
            return FindPetCfgByBookId(config.petid);
        }
        public PetBagConfig PetBagfindByEnlargeTime(int enlargetime)
        {
            if (IsMaxBag(enlargetime))
            {
                return null;
            }
            return petBagDataInfo["enlargetime"][enlargetime];
        }
        public bool IsMaxBag(int enlargetime)
        {
            return GetMaxExtraBagCount() <= enlargetime;
        }
        /// <summary>
        /// 获得额外最大的扩展背包次数，跟vip无关
        /// </summary>
        /// <returns></returns>
        public int GetMaxExtraBagCount()
        {
            return petBagDataInfo.Last().enlargetime + 1;
        }
        /// <summary>
        /// 注意end要减1，因为end前一级才是正确的消耗
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public List<PetBagConfig> GetAddBagCfgs(int start, int end)
        {
            if (start > end)
            {
                return null;
            }
            List<PetBagConfig> addBagList = new List<PetBagConfig>();
            foreach (PetBagConfig it in petBagDataInfo)
            {
                if (it.enlargetime >= start && it.enlargetime <= end)
                {
                    addBagList.Add(it);
                }
            }
            return addBagList;
        }

        /// <summary>
        /// 根据宠物ID 查找宠物
        /// </summary>
        /// <param name="petIdx"></param>
        /// <returns></returns>
        public PetInfo FindPetInfoByIdx(string petIdx)
        {
            PetInfo petInfo = null;
            if (petIdx == null) return null;
            petDataInfo.TryGetValue(petIdx, out petInfo);
            return petInfo;
        }
        public PetInfo FindPetInfoByBookId(int bookId)
        {
            foreach (var petInfo in petDataInfo.Values)
            {
                if (petInfo.Id == bookId)
                    return petInfo;
            }

            return default;
        }

        public void TrySetPetInfoByIdx(string petIdx, System.Action<PetInfo> getAction)
        {
            PetInfo petInfo = FindPetInfoByIdx(petIdx);
            if (petInfo != null)
            {
                getAction?.Invoke(petInfo);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="petType"></param>
        /// <param name="isLvl">是不是按等级排序 是按等级排序 否者按品质排序</param>
        /// <returns></returns>
        public List<PetCommonData> FindPetsByType(int petType, bool isLvl = true)
        {
            List<PetCommonData> value;
            if (petType == 0)
            {
                value = PetLvlSortList;
            }
            else
            {
                if (isLvl)
                {
                    PetLvlTypeDic.TryGetValue(petType, out value);
                }
                else
                {
                    PetQualityTypeDic.TryGetValue(petType, out value);
                }
            }
            if (value == null)
            {
                value = new List<PetCommonData>();
            }
            return value;
        }
        HashSet<int> tempIds = new HashSet<int>();
        public List<PetCommonData> GetBestFightPets()
        {
            tempIds.Clear();
            var iEnumerable = petLvlSortList.OrderByDescending((it) => it.GetPetInfo().Ability);
            List<PetCommonData> list = new List<PetCommonData>();
            foreach (var item in iEnumerable)
            {
                int id = item.GetPetInfo().Id;
                if (tempIds.Add(id))//去掉相同宠物配置id的情况。
                {
                    list.Add(item);
                }

            }
            return list;
        }

        /// <summary>
        /// 根据品质和职业获取配置
        /// </summary>
        /// <param name="rarity"></param>
        /// <param name="petClass"></param>
        /// <returns></returns>
        public PetRarityConfig GetPetRarityCfgByRarityAndPetClass(int rarity, int petClass)
        {
            Vector2Int key = new Vector2Int() { x = rarity, y = petClass };

            if (AllPetRarityCfgs.ContainsKey(key))
            {
                return AllPetRarityCfgs[key];
            }
            Debug.Log($"not find rarity:{rarity} petClass:{petClass} in PetRarityConfig");
            return null;
        }
        public PetClassConfig GetPetClassConfig(int petClass)
        {
            return PetClassConfigs["petclass"][petClass];
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id">宠物配置id</param>
        /// <param name="evolutionLvl">进化等级</param>
        /// <param name="petSkin"></param>
        /// <returns></returns>
        public bool TryGetPetSkin(int id, int evolutionLvl, out PetSkin petSkin)
        {
            return PetSkinCfg.TryGetValue(new Vector2Int(id, evolutionLvl), out petSkin);
        }
        public string GetPetHeadIcon(PetBaseProperties cfg, int evolutionLvl)
        {
            if (cfg == null)
                return default;
            if (TryGetPetSkin(cfg.petid, evolutionLvl, out PetSkin skin))
            {
                return skin.headicon;
            }
            return cfg.petres;
        }
        public bool HasPetEvolveLvByBookId(int petId)
        {
            var cfg = FindPetCfgByBookId(petId);
            var list = FindPetsByType(cfg.pettype, false);
            foreach (var s in list)
            {
                var petInfo = s.GetPetInfo();
                if (petInfo.Id == petId && petInfo.EvolveLv > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public int GetPetCfgWeight(int petid)
        {
            return PetIdSortWeight[petid];
        }
        #endregion


        #region 宠物背包

        [MessageHandler(MessageId.SC_PetBagRefresh)]
        public void PackageCapacity(SC_PetBagRefresh refresh)
        {
            petPackageCapacity = refresh.Capacity;
            OnAddPackageCapacity?.Invoke();
        }
        /// <summary>
        /// 背包扩容
        /// </summary>
        /// <param name="packageType"></param>
        public async void AddPackageCapacity(int packageType, int enlargeTimes = 1)
        {
            var response = await MessageSendHelper.CsPetbagenlarge(new CS_PetBagEnlarge()
            {
                BagType = packageType,
                EnlargeTimes = enlargeTimes
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (packageType == 1)
                {
                    GameDoc.RuneManager.SetBagPackage(response.EnlargeTime, response.Capacity);
                }
                else
                {
                    int lastCapacity = petPackageCapacity;
                    petPackageCapacity = response.Capacity;
                    petAddPackageNumber = response.EnlargeTime;
                    MessageBox.Invoke(GameDoc.StrLib[333], string.Format(GameDoc.StrLib[1370], lastCapacity, petPackageCapacity), MessageBox.MessageBoxStyleFlag.BTN_OK);
                    OnAddPackageCapacity?.Invoke();
                }
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 宠物总览
        /// </summary>
        public void PetBagInitSend()
        {
            Reset();
            MessageSendHelper.Send(new CS_PetBagInit());
        }
        [MessageHandler(MessageId.SC_PetBagInit)]
        public void OnPetInit(SC_PetBagInit respons)
        {
            foreach (var item in respons.Pet)
            {
                if (petDataInfo.ContainsKey(item.Id))
                {
                    continue;
                }
                var config = FindPetCfgByBookId(item.PetBookId);
                if (config != null)
                {
                    var newPet = new PetInfo(item, config);
                    petDataInfo.Add(item.Id, newPet);
                    PetDatas.Add(newPet.InsId, new PetCommonData(PetBagPage.PetBag, newPet.InsId));
                    AddPetItem(newPet);
                }
                else
                {
                    Debug.Log("找不到宠物配置表:" + item.PetBookId);
                }
            }
            petAddPackageNumber = respons.EnlargeTime;
            petPackageCapacity = respons.Capacity;
            IsGetAllPetData = respons.PageNum >= respons.TotalPage;
            if (respons.PageNum > respons.TotalPage)
            {
                Debug.LogError("服务器宠物数据异常 PageNum>TotalPage");
            }

            if (respons.PageNum >= respons.TotalPage)
            {
                Debug.Log("取完了所有宠物数据 宠物总数：" + petDataInfo.Count);
                InitPetSortList();
                foreach (var data in PetDataInfoDic)
                {
                    if (!PetNumberDic.ContainsKey(data.Value.petProto.PetBookId))
                    {
                        PetNumberDic.Add(data.Value.petProto.PetBookId, 1);
                    }
                    else
                    {
                        PetNumberDic[data.Value.petProto.PetBookId] += 1;
                    }
                }
                PetbagInit?.Invoke();
                if (GameDoc.RuneManager.IsInitRunePackage)
                    InitPetAndRune();
            }
        }
        public void InitPetAndRune()
        {
            GameDoc.RuneManager.SortAllRuneList();
            PetAndRuneInitAction?.Invoke();
        }
        /// <summary>
        /// 宠物加锁
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async void PetLock(string id, System.Action<bool> successAction)
        {
            var response = await MessageSendHelper.CsPetlock(new CS_PetLock()
            {
                Id = id
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PetDataInfoDic[id].petProto.PetLockStatus = 1;
                successAction?.Invoke(true);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                successAction?.Invoke(false);
            }
        }

        /// <summary>
        /// 宠物解锁
        /// </summary>
        /// <param name="id"></param>
        public async void PetUnLock(string id, System.Action<bool> successAction)
        {
            var response = await MessageSendHelper.CsPetunlock(new CS_PetUnLock()
            {
                Id = id
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TrySetPetInfoByIdx(id, (petInfo) => petInfo.petProto.PetLockStatus = 0);
                successAction?.Invoke(true);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                successAction?.Invoke(false);
            }
        }


        [MessageHandler(MessageId.SC_PetLvlUp)]
        void OnPetLvlUp(SC_PetLvlUp response)
        {
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                switch (response.UpType)
                {
                    case 0:
                        OnPetLvlUpdate?.Invoke(response.PetId);
                        break;
                    case 1:
                        //TipsView.ShowTipsView(GameDocument.Instance.StrLib[910]);//宠物突破成功
                        currentSetting.CleaAdvance();
                        break;
                    case 2:
                        PetAwakenLogic.OnPetAwakeLvlUp(response);
                        break;
                }
            }
            else
            {
                switch (response.UpType)
                {
                    case 0:
                        TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                        break;
                    case 1:
                        TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                        break;
                    case 2:
                        TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                        break;
                }
                PetLvlUpErrorAction?.Invoke(response.UpType);

            }
        }

        /// <summary>
        /// 宠物升级、进化、觉醒
        /// </summary>
        /// <param name="protoInfo"></param>

        public void PetLvlUp(string petId, int upType, int upLvl, List<string> idList)
        {
            var temp = new Google.Protobuf.Collections.RepeatedField<string>();
            if (idList != null)
            {
                foreach (var data in idList)
                {
                    temp.Add(data);
                }
            }
            MessageSendHelper.Send(new CS_PetLvlUp()
            {
                PetId = petId,
                UpType = upType,
                UpLevel = upLvl,
                Id = temp,
            });
        }
        /// <summary>
        /// 删除宠物
        /// </summary>
        /// <param name="toc"></param>
        private void PetRemoveInfo(object toc)
        {
            SC_PetRemove data = toc as SC_PetRemove;
            if (data == null) { return; }
            List<PetInfo> petInfos = new List<PetInfo>();
            for (int i = 0; i < data.Id.count; i++)
            {
                if (PetDataInfoDic.ContainsKey(data.Id[i]))
                {
                    PetInfo petInfo = FindPetInfoByIdx(data.Id[i]);
                    int petBookId;
                    if (petInfo != null)
                    {
                        petBookId = petInfo.petProto.PetBookId;
                        if (petNumberDic.ContainsKey(petBookId))
                        {
                            PetNumberDic[petBookId] -= 1;
                        }
                        RemvePet(petInfo);
                        petInfos.Add(petInfo);
                    }
                }
            }
            RemovePetAction?.Invoke(petInfos);
        }
        /// <summary>
        /// 更新单个以后的宠物
        /// </summary>
        /// <param name="pet"></param>
        public void UpdatePetInfo(PetInfo pet)
        {
            updateIds.Clear();
            RemoveAdvanceCondtion(pet);
            UpdateItemSort(pet);
            AddAdvanceCondtion(pet);
            updateIds.Add(pet.InsId);
            PetUpdateAction?.Invoke(updateIds);
            PetUpdate?.Invoke();
        }
        List<string> updateIds = new List<string>();
        List<PetInfo> newPetInfos = new List<PetInfo>();

        /// <summary>
        /// 修改宠物数据
        /// </summary>
        private void PetUpdataInfo(object toc)
        {
            SC_PetUpdate data = toc as SC_PetUpdate;
            if (data == null) { return; }
            newPetInfos.Clear();
            updateIds.Clear();
            foreach (var it in data.Pet)
            {
                PetInfo pet = FindPetInfoByIdx(it.Id);
                if (pet != null)
                {
                    int oldLvl = pet.Level;
                    int oldRarity = pet.Rarity;
                    int oldEvolveLv = pet.EvolveLv;
                    RemoveAdvanceCondtion(pet);
                    pet.UpdateProto(it);
                    if (oldLvl != it.PetLvl || oldRarity != it.PetRarity || oldEvolveLv != it.EvolveLv)
                    {
                        UpdateItemSort(pet);
                    }
                    if (pet.petProto.PetBookId != pet.PetConfig.petid)//更换了新的宠物
                    {
                        pet.SetCfg(FindPetCfgByBookId(pet.petProto.PetBookId));
                    }
                    AddAdvanceCondtion(pet);
                    updateIds.Add(it.Id);
                }
                else
                {
                    if (!petNumberDic.ContainsKey(it.PetBookId))
                    {
                        petNumberDic.Add(it.PetBookId, 0);
                    }
                    PetNumberDic[it.PetBookId] += 1;
                    PetInfo info = new PetInfo(it, FindPetCfgByBookId(it.PetBookId));
                    PetDatas.Add(info.InsId, new PetCommonData(PetBagPage.PetBag, info.InsId));
                    petDataInfo.Add(info.InsId, info);
                    newPetInfos.Add(info);
                    UpdateItemSort(info);
                    AddPetItem(info);
                }
            }
            if (updateIds.Count > 0)
                PetUpdateAction?.Invoke(updateIds);
            if (newPetInfos.Count > 0)
            {
                OnNewPetAdd?.Invoke(newPetInfos);
            }
            PetUpdate?.Invoke();
        }
        [MessageHandler(MessageId.SC_AddPets)]
        public void OnAddPet(SC_AddPets notify)
        {
            List<string> updateIds = new List<string>();
            List<PetInfo> newPetInfos = new List<PetInfo>();
            for (int i = 0; i < notify.PetId.count; i++)
            {
                int bookId = notify.BookId[i];
                if (!petNumberDic.ContainsKey(bookId))
                {
                    petNumberDic.Add(bookId, 0);
                }
                PetNumberDic[bookId] += 1;
                PetInfo info = new PetInfo(notify.PetId[i], notify.BookId[i], notify.Rarity[i]);
                PetDatas.Add(info.InsId, new PetCommonData(PetBagPage.PetBag, info.InsId));
                petDataInfo.Add(info.InsId, info);
                newPetInfos.Add(info);
                UpdateItemSort(info);
                AddPetItem(info);
            }
            PetUpdate?.Invoke();
            OnNewPetAdd?.Invoke(newPetInfos);
        }

        public event System.Action<List<PetInfo>> PetTeamUpdate;
        /// <summary>
        /// 更新宠物编队状态
        /// </summary>
        private void PetTeamStatus(object obj)
        {
            SC_PetTeamStatus sc = obj as SC_PetTeamStatus;
            List<PetInfo> petInfos = new List<PetInfo>();
            if (sc.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var data in sc.PetStatus)
                {
                    PetInfo petinfo = FindPetInfoByIdx(data.PetId);
                    if (petinfo != null)
                    {
                        int oldTeam = petinfo.petProto.PetTeamStatus;

                        petinfo.petProto.PetTeamStatus = data.Status;
                        petInfos.Add(petinfo);

                        if (oldTeam == 0 && data.Status > 0)
                        { //上阵
                            TeamChangeAction?.Invoke(petinfo, true);
                        }
                        if (data.Status == 0 && oldTeam > 0)
                        { //下阵
                            TeamChangeAction?.Invoke(petinfo, false);
                        }
                    }

                }
            }
            PetTeamUpdate?.Invoke(petInfos);
        }
        /// <summary>
        /// 更新宠物存活状态
        /// </summary>
        /// <param name="obj"></param>
        private void PetAliveStatus(object obj)
        {
            SC_PetAliveStatus data = obj as SC_PetAliveStatus;
            if (data.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TrySetPetInfoByIdx(data.PetStatus.PetId, (petinfo) => petinfo.petProto.PetAliveStatus = data.PetStatus.Status);
            }
        }
        /// <summary>
        /// 排序
        /// </summary>
        public void InitPetSortList()
        {
            petLvlTypeDic.Clear();
            PetQualityTypeDic.Clear();
            //根据等级排序
            IEnumerable<PetCommonData> datas = PetDatas.Select((it) => it.Value);
            var powerOrder = datas.OrderByDescending(it =>
            {
                PetInfo s = FindPetInfoByIdx(it.insId);
                return s.petProto.Ability;
            });
            petLvlSortList = powerOrder.OrderByDescending(it =>
            {
                PetInfo s = FindPetInfoByIdx(it.insId);
                return s.GetPetSortLvlWeight();
            }).ToList();
            petLvlTypeDic.Add(0, petLvlSortList);
            for (int i = 0; i < petLvlSortList.Count; i++)
            {
                PetInfo s = FindPetInfoByIdx(petLvlSortList[i].insId);
                if (s.PetConfig.pettype == 0)
                {
                    Debug.LogError($"pettype == 0 petid:{s.PetConfig.petid}");
                    continue;
                }

                if (!petLvlTypeDic.ContainsKey(s.PetConfig.pettype))
                {
                    PetLvlTypeDic.Add(s.PetConfig.pettype, new List<PetCommonData>());
                }
                petLvlTypeDic[s.PetConfig.pettype].Add(petLvlSortList[i]);
            }


            //根据品质排序
            petQualitySortList = powerOrder.OrderByDescending(
                it =>
                {
                    PetInfo s = FindPetInfoByIdx(it.insId);
                    return s.GetPetSortRarityWeight();
                }).ToList();
            petQualityTypeDic.Add(0, petQualitySortList);
            for (int i = 0; i < petQualitySortList.Count; i++)
            {
                PetInfo s = FindPetInfoByIdx(petQualitySortList[i].insId);
                if (s.PetConfig.pettype == 0)
                {
                    Debug.LogError($"pettype == 0 petid:{s.PetConfig.petid}");
                    continue;
                }
                if (!petQualityTypeDic.ContainsKey(s.PetConfig.pettype))
                {
                    petQualityTypeDic.Add(s.PetConfig.pettype, new List<PetCommonData>());
                }
                petQualityTypeDic[s.PetConfig.pettype].Add(petQualitySortList[i]);
            }
        }
        /// <summary>
        /// 更新单个宠物顺序
        /// </summary>
        /// <param name="petInfo"></param>
        void UpdateItemSort(PetInfo petInfo)
        {
            UpdateSortPetList(petLvlSortList, petInfo, s => s.GetPetSortLvlWeight());
            List<PetCommonData> list;
            if (PetLvlTypeDic.TryGetValue(petInfo.PetConfig.pettype, out list))
            {
                UpdateSortPetList(list, petInfo, s => s.GetPetSortLvlWeight());
            }
            else
            {
                PetLvlTypeDic.Add(petInfo.PetConfig.pettype, new List<PetCommonData> { PetDatas[petInfo.InsId] });
            }

            UpdateSortPetList(petQualitySortList, petInfo, s => s.GetPetSortRarityWeight());
            if (PetQualityTypeDic.TryGetValue(petInfo.PetConfig.pettype, out list))
            {
                UpdateSortPetList(list, petInfo, s => s.GetPetSortRarityWeight());
            }
            else
            {
                PetQualityTypeDic.Add(petInfo.PetConfig.pettype, new List<PetCommonData> { PetDatas[petInfo.InsId] });
            }
        }

        void RemvePet(PetInfo petInfo)
        {
            petDataInfo.Remove(petInfo.InsId);
            PetDatas.Remove(petInfo.InsId);
            PetCommonData data = petLvlSortList.FirstOrDefault((it) => it.insId == petInfo.InsId);
            if (data != null)
                petLvlSortList.Remove(data);
            List<PetCommonData> list;
            if (PetLvlTypeDic.TryGetValue(petInfo.PetConfig.pettype, out list))
            {
                data = list.FirstOrDefault((it) => it.insId == petInfo.InsId);
                if (data != null)
                    list.Remove(data);
            }
            data = petQualitySortList.FirstOrDefault((it) => it.insId == petInfo.InsId);
            if (data != null)
                petQualitySortList.Remove(data);
            if (PetQualityTypeDic.TryGetValue(petInfo.PetConfig.pettype, out list))
            {
                data = list.FirstOrDefault((it) => it.insId == petInfo.InsId);
                if (data != null)
                    list.Remove(data);
            }
            RemoveAdvanceCondtion(petInfo);
        }
        public void AddPetItem(PetInfo petInfo)
        {
            AddAdvanceCondtion(petInfo);
        }

        public void AddAdvanceCondtion(PetInfo petInfo)
        {
            for (int i = 1; i <= AdvanceContionMaxNumber; i++)//最大宠物数
            {
                RarityUpCondition fixePetIdkey = new RarityUpCondition(RarityUpConditionType.FixedPetId, petInfo.Rarity, petInfo.Id, i, petInfo.PetType);
                RarityUpCondition fixeRaritykey = new RarityUpCondition(RarityUpConditionType.FixedRarity, petInfo.Rarity, petInfo.Id, i, petInfo.PetType);
                InserAdvanceByOrder(petInfo, fixePetIdkey);
                InserAdvanceByOrder(petInfo, fixeRaritykey);
            }
        }
        public void InserAdvanceByOrder(PetInfo petInfo, RarityUpCondition key)
        {
            if (ConditionAdvanceMap.ContainsKey(key))
            {
                var list = ConditionAdvanceMap[key];
                int count = list.Count - 1;
                long petSortRarityWeight = petInfo.GetPetSortRarityWeight();
                SortUtils.PetDesOrderByBinaryInsert(list, petInfo, petSortRarityWeight, 0, count);
            }
        }

        private void RemoveAdvanceCondtion(PetInfo petInfo)
        {
            for (int i = 1; i <= AdvanceContionMaxNumber; i++)//最大宠物数
            {
                RarityUpCondition fixePetIdkey = new RarityUpCondition(RarityUpConditionType.FixedPetId, petInfo.Rarity, petInfo.Id, i, petInfo.PetType);
                RarityUpCondition fixeRaritykey = new RarityUpCondition(RarityUpConditionType.FixedRarity, petInfo.Rarity, petInfo.Id, i, petInfo.PetType);
                if (ConditionAdvanceMap.ContainsKey(fixePetIdkey))
                {
                    ConditionAdvanceMap[fixePetIdkey].Remove(petInfo);
                }
                if (ConditionAdvanceMap.ContainsKey(fixeRaritykey))
                {
                    ConditionAdvanceMap[fixeRaritykey].Remove(petInfo);
                }
            }
        }

        void UpdateSortPetList(List<PetCommonData> pets, PetInfo petInfo, Func<PetInfo, double> func)
        {
            PetCommonData petData = null;
            if (!PetDatas.TryGetValue(petInfo.InsId, out petData))
            {
                petData = new PetCommonData(PetBagPage.PetBag, petInfo.InsId);
            }
            if (pets.Count == 0)
            {
                pets.Add(petData);
                return;
            }
            if (pets.Contains(petData))
                pets.Remove(petData);
            double value = func(petInfo);

            SortUtils.DesOrderByBinaryInsert(pets, petData, value, 0, pets.Count - 1, (index) =>
              {
                  return func(pets[index].GetPetInfo());
              });
        }
        /// <summary>
        /// 获得能用的宠物（排序为品质＞等级＞类型＞宠物id）
        /// </summary>
        public List<PetInfo> GetCanUsePets(Func<PetInfo, bool> condition = null)
        {
            List<PetInfo> canUsePet = new List<PetInfo>();
            for (int i = PetQualitySortList.Count - 1; i >= 0; i--)
            {
                PetInfo petInfo = FindPetInfoByIdx(PetQualitySortList[i].insId);
                if (petInfo.petProto.PetLockStatus == 0 &&
                    petInfo.petProto.PetMissionStatus == 0 &&
                    petInfo.petProto.PetMineStatus == 0 &&
                     petInfo.petProto.PetTeamStatus == 0 &&
                     petInfo.petProto.PetChangeStatus == 0)
                {
                    if (condition == null || condition.Invoke(petInfo))
                        canUsePet.Add(petInfo);
                }
            }
            return canUsePet;
        }

        //public void PetCollectRewardRequest()
        //{
        //    //MessageSendHelper.Send(new CS_PetCollectionReward { RewardId = collectIndex });
        //}
        //[MessageHandler(MessageId.SC_PetCollectionReward)]
        //public void OnPetCollectionReward(SC_PetCollectionReward response)
        //{
        //    if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        collectIndex++;
        //        UpdatePetCollectAction?.Invoke();
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
        //    }
        //}
        //[MessageHandler(MessageId.SC_PetCollection)]
        //public void OnPetCollection(SC_PetCollection response)
        //{
        //    collectIndex = response.RewardId;
        //    collectedPets = response.CfgId.ToList();
        //    CollectedPetCount = collectedPets.Count;
        //    UpdatePetCollectAction?.Invoke();
        //}
        //[MessageHandler(MessageId.SC_PetCollectionUpdate)]
        //public void OnPetCollectionUpdate(SC_PetCollectionUpdate update)
        //{
        //    CollectedPetCount = update.Collection;
        //    foreach (var it in update.NewPetBookIds)
        //    {
        //        collectedPets.Add(it);
        //    }

        //    UpdatePetCollectAction?.Invoke();
        //}
        ///// <summary>
        ///// 获取当前图鉴收集奖励
        ///// </summary>
        ///// <returns></returns>
        //public Collectingrewards GetCurrentCollectRewards()
        //{
        //    Collectingrewards rewards = collectingrewards["id"][collectIndex];
        //    return rewards;
        //}
        //public int GetCurrentCollectRewardsCount()
        //{
        //    Collectingrewards rewards = GetCurrentCollectRewards();
        //    return rewards == null ? 0 : rewards.count;
        //}
        [MessageHandler(MessageId.SC_PetChangeStatus)]
        public void OnPetChangeStatus(SC_PetChangeStatus push)
        {
            if (push.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                FindPetInfoByIdx(push.PetStatus.PetId).petProto.PetChangeStatus = push.PetStatus.Status;
                PetUpdateAction?.Invoke(new List<string> { push.PetStatus.PetId });
            }
        }

        #endregion

        #region 碎片
        /// <summary>
        /// 碎片状态更新
        /// </summary>
        public void PetDebrisDataUpdate(RepeatedField<PetFragment> fragments)
        {
            List<PetDebrisInfo> infos = new List<PetDebrisInfo>();
            foreach (var fragment in fragments)
            {
                PetDebrisInfo info = GetPetbrisInfo(fragment.Id);
                PetFragmentConfig config;
                if (info != null)
                {
                    info.petDebrisProto.Number = fragment.Number;
                    info.RaisePetCountChange();
                    config = info.petDebrisConfig;
                    if (fragment.Number == 0)
                    {
                        RewmoveDebris(info);
                        OnRemoveFragment?.Invoke(info);
                    }
                }
                else
                {
                    config = PetDebrisFindById(fragment.CfgId);
                    if (config != null)
                    {
                        info = new PetDebrisInfo(fragment, config);
                        AddNewDebris(info);
                        OnPetFragmentAdd?.Invoke(info);
                    }
                }
                infos.Add(info);
            }
            OnPetFragmentUpdate?.Invoke(infos);
        }
        public PetDebrisInfo GetPetbrisInfo(string id)
        {
            PetDebrisInfo petDebris = null;
            PetDebrisInfoDic.TryGetValue(id, out petDebris);
            return petDebris;
        }
        public PetDebrisInfo GetPetDebrisInfoByCfgId(int cfgId)
        {
            foreach (var it in PetDebrisInfoDic)
            {
                if (it.Value.petDebrisConfig.id == cfgId)
                {
                    return it.Value;
                }
            }
            return null;
        }
        /// <summary>
        /// 宠物碎片
        /// </summary>
        /// <returns></returns>
        public async ETTask PetDebrisInitSend()
        {
            petDebrisInfoDic.Clear();
            DebrisCommonDataList.Clear();
            var responsp = await MessageSendHelper.CsPetfragmentinit(new CS_PetFragmentInit());

            foreach (var item in responsp.PetFragment)
            {
                var config = PetDebrisFindById(item.CfgId);
                if (config != null)
                {
                    var newFrag = new PetDebrisInfo(item, config);
                    AddNewDebris(newFrag);
                }
            }
            PetFragmentInit?.Invoke();
        }
        [MessageHandler(MessageId.SC_PetFragmetUpdate)]
        public void PetFragmetUpdate(SC_PetFragmetUpdate response)
        {
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PetDebrisDataUpdate(response.Fragment);
            }
        }
        /// <summary>
        /// 碎片合成回调
        /// </summary>
        /// <returns></returns>
        public async void PetDebrisCompoundSend(string fragmentId, int count)
        {
            if (PetPackageCapacity - PetDataInfoDic.Count < count)
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[994], MessageBox.MessageBoxStyleFlag.BTN_OK);
                return;
            }
            var response = await MessageSendHelper.CsPetfragmentuse(new CS_PetFragmentUse()
            {
                Id = fragmentId,
                Amount = count
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //int removeDebrisCount = count * petDebrisInfo.FirstOrDefault(s => s.petDebrisProto.Id == fragmentId).petDebrisConfig.amount;
                //petDebrisInfo.FirstOrDefault(s => s.petDebrisProto.Id == fragmentId).petDebrisProto.Number -= removeDebrisCount;
                EventManager.Dispatch(HotfixEventId.PetComposite);
                AudioManager.PlaySound(40);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        public void TryCSPetFragmentAllUse()
        {
            if (PetPackageCapacity <= PetDataInfoDic.Count)
            {
                TryEnterAddPetBagView();
            }
            else
            {
                bool compose = false;
                foreach (var it in PetDebrisInfoDic)
                {
                    if (it.Value.petDebrisProto.Number >= it.Value.petDebrisConfig.amount)
                    {
                        compose = true;
                        break;
                    }
                }
                if (compose)
                {
                    CSPetFragmentAllUse();
                }
                else
                {
                    TipsView.ShowTipsView(GameDoc.StrLib[1373]);
                }
            }
        }
        public void TryEnterAddPetBagView()
        {
            if (GameDocument.Instance.PlayerManager.VipLevel >= GameDocument.Instance.PlayerManager.MaxVipConfig.id && IsMaxBag(PetAddPackageNumber))
            {
                TipsView.ShowTipsView(GameDoc.StrLib[1352]);
            }
            else
            {
                GameDoc.UIManager.ShowUI<AddPetBagView>();
            }
        }
        public async void CSPetFragmentAllUse()
        {
            int sum = 0;
            foreach (var it in PetDebrisInfoDic)
            {
                sum += it.Value.petDebrisProto.Number / it.Value.petDebrisConfig.amount;
            }
            sum = Mathf.Min(sum, GameDocument.Instance.GameConfig.maxonekeycomposepetcount);//一次最大只能合成{0}次
            sum += petDataInfo.Count;
            bool isultraCapacity = sum > PetPackageCapacity;
            var response = await MessageSendHelper.CsPetfragmentalluse(new CS_PetFragmentAllUse());
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (response.RewardList.count > 0)
                {
                    List<RewardView> rewards = PetRewardsToRewardView(response.RewardList);
                    CommGetView.Invoke(rewards).HideAction = () =>
                    {
                        if (isultraCapacity)
                            TryEnterAddPetBagView();
                    };
                }
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        /// <summary>
        ///  碎片是否能合成新宠物
        /// </summary>
        /// <param name="fragmentId">碎片id</param>
        /// <param name="currentFragmentCount">当前获得碎片数量</param>
        /// <param name="isAddCompletepet">是否是个完整的宠物</param>
        /// <returns></returns>
        public bool IsCompoundNewPet(int fragmentId, bool isAddCompletepet = true, int currentFragmentCount = 0)
        {
            if (!GameDocument.Instance.PetMapManager.HasNotCollectedPet(fragmentId))
            {
                return false;
            }
            var fragment = PetDebrisInfoDic.FirstOrDefault((it) => it.Value.petDebrisConfig.id == fragmentId).Value;
            int bagCount = fragment != null ? fragment.petDebrisProto.Number : 0;
            PetFragmentConfig config = PetDebrisFindById(fragmentId);
            if (bagCount >= config.amount)
                return false;
            if (isAddCompletepet)
            {
                return true;
            }
            return config.amount <= bagCount + currentFragmentCount;
        }
        /// <summary>
        /// 是否是新的碎片
        /// </summary>
        /// <param name="fragmentId"></param>
        /// <returns></returns>
        public bool IsNewFragement(int fragmentId)
        {
            if (!GameDocument.Instance.PetMapManager.HasNotCollectedPet(fragmentId))
            {
                return false;
            }
            bool isFindDebris = PetDebrisInfoDic.FirstOrDefault((it) => it.Value.petDebrisConfig.id == fragmentId).Value != null;
            if (isFindDebris)
            {
                return false;
            }
            return true;
        }

        void AddNewDebris(PetDebrisInfo info)
        {
            if (!petDebrisInfoDic.ContainsKey(info.petDebrisProto.Id))
            {
                petDebrisInfoDic.Add(info.petDebrisProto.Id, info);
                DebrisCommonDataList.Add(new PetCommonData(PetBagPage.Debris, info.petDebrisProto.Id));
            }
        }
        void RewmoveDebris(PetDebrisInfo info)
        {
            if (petDebrisInfoDic.ContainsKey(info.petDebrisProto.Id))
            {
                petDebrisInfoDic.Remove(info.petDebrisProto.Id);
                PetCommonData petData = DebrisCommonDataList.FirstOrDefault((it) => it.insId == info.petDebrisProto.Id);
                DebrisCommonDataList.Remove(petData);
            }
        }

        private List<RewardView> PetRewardsToRewardView(RepeatedField<global::ETHotfix.Proto.PetReward> rewardList)
        {
            List<RewardView> rewards = new List<RewardView>();
            foreach (var it in rewardList)
            {
                var rewardView = new RewardView(RewardTypeEnum.RtePet, it.BookId, 1);
                rewardView.ExtraParameter = new PetInfo(FindPetCfgByBookId(it.BookId), it.Rarity);
                rewards.Add(rewardView);
            }
            return rewards;
        }

        [MessageHandler(MessageId.SC_DisplayPetRewards)]
        void OnDisplayPetRewards(SC_DisplayPetRewards msg)
        {
            List<RewardView> rewards = PetRewardsToRewardView(msg.RewardList);
            CommGetView.Invoke(rewards);
        }
        #endregion

        #region 宠物委托
        /// <summary>
        /// 宠物委托状态实体
        /// </summary>
        /// <param name="obj"></param>
        private void PetMissionStatus(object obj)
        {
            SC_PetMissionStatus data = obj as SC_PetMissionStatus;
            if (data.Result.RetCode_ == RetCodeEnum.RceSuccess && data.PetStatus != null)
            {
                foreach (var petStatus in data.PetStatus)
                {
                    TrySetPetInfoByIdx(petStatus.PetId, (petinfo) => petinfo.petProto.PetMissionStatus = petStatus.Status);
                }
            }
        }
        #endregion

        #region 最强宠物
        public async void ReqStrongestPetPlayer(int bookId, System.Action<SC_StrongestPetPlayer> onfinsh)
        {
            if (CommonTools.CurrentTimestamp >= bestPetValidTime)
            {
                BestPetPlayerDic.Clear();
            }

            if (BestPetPlayerDic.ContainsKey(bookId))//有缓存数据则不需要重新请求
            {
                onfinsh?.Invoke(BestPetPlayerDic[bookId]);
                return;
            }
            SC_StrongestPetPlayer response = await MessageSendHelper.CsStrongestpetplayer(new CS_StrongestPetPlayer() { PetBookId = bookId });
            bestPetValidTime = response.MsgExpireTime;
            if (!BestPetPlayerDic.ContainsKey(bookId))
            {
                BestPetPlayerDic.Add(bookId, response);
            }
            else
            {
                BestPetPlayerDic[bookId] = response;
            }
            onfinsh?.Invoke(response);
        }
        public async void ReqStrongestPetDetail(int bookId, System.Action<SC_StrongestPetDetail> onfinsh)
        {
            if (CommonTools.CurrentTimestamp >= bestPetValidTime)
            {
                BestPetDetailDic.Clear();
            }
            if (BestPetDetailDic.ContainsKey(bookId))
            {//有缓存数据则不需要重新请求
                onfinsh?.Invoke(BestPetDetailDic[bookId]);
                return;
            }
            SC_StrongestPetDetail response = await MessageSendHelper.CsStrongestpetdetail(new CS_StrongestPetDetail() { PetBookId = bookId });
            BestPetDetailDic.Add(bookId, response);
            onfinsh?.Invoke(response);
        }
        #endregion

        #region 宠物设置

        private void InitSetting()
        {
            currentSetting = new PetSetting();
            currentSetting.sortType = SortPetEnum.Level;
        }
        /// <summary>
        /// 宠物详情界面环境变量
        /// </summary>
        public PetSetting currentSetting;
        public void ShowPetViewInfo(PetInfo petInfo, PetInfoPageType type = PetInfoPageType.Property)
        {
            currentSetting.choesIdx = petInfo.petProto.Id;
            currentSetting.petInfoPageType = type;
            currentSetting.petBagPage = PetBagPage.PetBag;
            PetView uIViewModel = GameDoc.UIManager.GetUIViewModel<PetView>();
            if (uIViewModel != null && uIViewModel.UIState == UIObject.EnumViewState.Shown)
            {
                uIViewModel.ShowViewBySetting();
            }
            else
            {
                GameDoc.UIManager.ShowUI<PetView>();
            }
        }
        public void SetShowMapViewInfo(int petid, PetInfoPageType type = PetInfoPageType.Property)
        {
            currentSetting.choesIdx = petid.ToString();
            currentSetting.petInfoPageType = type;
            currentSetting.petBagPage = PetBagPage.Map;
            PetView uIViewModel = GameDoc.UIManager.GetUIViewModel<PetView>();
            if (uIViewModel != null && uIViewModel.UIState == UIObject.EnumViewState.Shown)
            {
                uIViewModel.ShowViewBySetting();
            }
            else
            {
                GameDoc.UIManager.ShowUI<PetView>();
            }
        }
        #endregion

        #region 虚空宝石(已废弃)
        //public VoidStoneConfig FindVoidStoneConfig(int id)
        //{
        //    return voidStoneConfigs["id"][id];
        //}
        //public VoidStoneConfig GetNextVoidStone(int id)
        //{
        //    var cfg = FindVoidStoneConfig(id);
        //    List<VoidStoneConfig> list = OrderStoneTypeDic[cfg.propertytype];
        //    int index = list.FindIndexEx(it => it.id == id);
        //    if (index == -1)
        //        return null;
        //    if (index + 1 >= list.Count)
        //    {
        //        return null;
        //    }
        //    return list[index + 1];
        //}
        //public VoidStoneConfig MaxVoidStoneCfg;
        //public Dictionary<int, List<VoidStoneConfig>> OrderStoneTypeDic = new Dictionary<int, List<VoidStoneConfig>>();
        //public void InitVoidStone()
        //{
        //    OrderStoneTypeDic.Clear();
        //    if (voidStoneConfigs.Count() == 0)
        //    {
        //        Debug.LogError("配置VoidStoneConfig为null");
        //        return;
        //    }
        //    int maxRarity = 0;
        //    Dictionary<int, List<VoidStoneConfig>> temp = new Dictionary<int, List<VoidStoneConfig>>();
        //    foreach (VoidStoneConfig it in voidStoneConfigs)
        //    {
        //        maxRarity = it.rarity > maxRarity ? it.rarity : maxRarity;
        //        if (!temp.ContainsKey(it.propertytype))
        //        {
        //            temp.Add(it.propertytype, new List<VoidStoneConfig>());
        //        }
        //        temp[it.propertytype].Add(it);
        //    }
        //    VoidStoneConfig maxStone = voidStoneConfigs.First();
        //    foreach (VoidStoneConfig it in voidStoneConfigs)
        //    {
        //        if (it.rarity == maxRarity)
        //        {
        //            if (it.lv > maxStone.lv)
        //            {
        //                maxStone = it;
        //            }
        //        }
        //    }
        //    MaxVoidStoneCfg = maxStone;

        //    foreach (var it in temp)
        //    {
        //        OrderStoneTypeDic.Add(it.Key, it.Value.OrderBy((s) => s.rarity * 100 + s.lv).ToList());
        //    }
        //}
        //public event System.Action StoneUpdateAction;
        ///// <summary>
        ///// 升级
        ///// </summary>
        //public event System.Action<int> StoneLvlUpAction;
        ///// <summary>
        ///// 转化
        ///// </summary>
        //public event System.Action<int> StoneConvertAction;
        ///// <summary>
        ///// 解锁
        ///// </summary>
        //public event System.Action<string, int> StoneUnLockAction;
        //public async void ReqVoidStoneLvUp(string petId, bool isLock)
        //{
        //    var response = await MessageSendHelper.CsVoidstonelvup(new CS_VoidStoneLvUp() { LockProperty = isLock, PetId = petId });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        FindPetInfoByIdx(petId).petProto.VoidStoneId = response.NewStoneId;
        //        StoneLvlUpAction?.Invoke(response.NewStoneId);
        //        StoneUpdateAction?.Invoke();
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //}
        //public async void ReqVoidStoneUnLock(string petId)
        //{
        //    var response = await MessageSendHelper.CsVoidstoneunlock(new CS_VoidStoneUnLock() { PetId = petId });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        FindPetInfoByIdx(petId).petProto.VoidStoneId = response.NewStoneId;
        //        StoneUnLockAction?.Invoke(petId, response.NewStoneId);
        //        StoneUpdateAction?.Invoke();
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //}
        //int lasStoneId;
        //public async void ReqVoidStoneConvert(string petId)
        //{
        //    var response = await MessageSendHelper.CsVoidstoneconvert(new CS_VoidStoneConvert() { PetId = petId });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        lasStoneId = response.NewStoneId;
        //        StoneConvertAction?.Invoke(response.NewStoneId);
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //}
        //public async void ReqVoidStoneConvertSave(string petId)
        //{
        //    var response = await MessageSendHelper.CsVoidstoneconvertsave(new CS_VoidStoneConvertSave() { PetId = petId });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        FindPetInfoByIdx(petId).petProto.VoidStoneId = lasStoneId;
        //        CommGetView.Invoke(new List<RewardView>() { new RewardView(RewardTypeEnum.RteVoidStone, lasStoneId, 1) });
        //        StoneUpdateAction?.Invoke();
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //}
        #endregion



        [MessageHandler(MessageId.SC_PetAbilityUpdate)]
        void OnPetAbilityUpdate(SC_PetAbilityUpdate notify)
        {
            FightNumberChangeView.Invoke(notify.AbilityUpdate, notify.BeforeAbility, notify.UpdateType);
        }

        #region 魔晶等级
        public TeamInfo CouponTeam => GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneCoupon);
        public int CouponLvl
        {
            get
            {
                var teamInfo = GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneCoupon);
                if (teamInfo == null)
                {
                    return 0;
                }
                var petinfo = FindPetInfoByIdx(teamInfo.PetMap[0].PetIdx);
                if (petinfo == null)
                    return 0;

                int maxLvl = petinfo.Level;
                return maxLvl;
            }
        }
        public int MinCouponLvl
        {

            get
            {
                var teamInfo = GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneCoupon);
                int lvl = FindPetInfoByIdx(teamInfo.PetMap.Last().PetIdx).Level;
                return lvl;
            }
        }
        List<int> CouponTeamLevels = new List<int>();
        /// <summary>
        /// 获得由魔晶编队限制后的最大等级
        /// </summary>
        /// <returns></returns>
        public int GetMaxlLvlCouponLimit(int petLvl)
        {
            CouponTeamLevels.Clear();
            var teamInfo = GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneCoupon);
            foreach (var item in teamInfo.PetMap)
            {
                PetInfo pet = FindPetInfoByIdx(item.PetIdx);
                if (pet == null)
                {
                    //Debug.LogError("petId=>" + item.PetIdx + "is not find");
                    continue;
                }
                int lvl = pet.Level;
                CouponTeamLevels.Add(lvl);
            }
            if (CouponTeamLevels.Count == 0)
            {
                Debug.LogError("魔晶编队数量为0");
                return int.MaxValue;
            }
            if (CouponTeamLevels.Count == 1 && petLvl == CouponTeamLevels[0])//当队伍只有1个并且是自己的时候直接返回最大值
            {
                return int.MaxValue;
            }
            int targetLvl = 0;
            int minLvl = CouponTeamLevels.Last();
            int maxLvl = CouponTeamLevels.First();
            int coupteampetlvdif = GameDocument.Instance.GameConfig.coupteampetlvdif;
            if (maxLvl - minLvl > coupteampetlvdif)
            {
                return Mathf.Max(GameDocument.Instance.GameConfig.coupteamminlv, maxLvl);
            }
            else
            {

                if (GameDoc.PrepareWarManager.UnlockPosition > CouponTeamLevels.Count)//当未填满队伍时，只需要与最后一个比较
                {
                    targetLvl = minLvl;
                }
                else
                {
                    if (petLvl <= CouponTeamLevels.Last())//少于等于最小等级则只需与倒数第二等级比较
                    {
                        targetLvl = CouponTeamLevels[CouponTeamLevels.Count - 2];
                    }
                    else//大于最小等级则只需与倒数第-等级比较
                    {
                        targetLvl = minLvl;
                    }
                }
                return Mathf.Max(GameDocument.Instance.GameConfig.coupteamminlv, targetLvl + GameDocument.Instance.GameConfig.coupteampetlvdif);
            }

        }
        #endregion


        #region 宠物UI音效
        public void PlayPetUIAudio(int petCfgId)
        {
            StopPetUIAudio();
            var petConfig = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_PetBaseProperties>()["petid"][petCfgId];
            List<List<int>> audioIdList = petConfig.uiaudioidlist;
            int count = audioIdList.Count;
            if (count > 0)
            {
                var audioId = MathUtils.RandomByWeight(audioIdList);
                _petUIAudio = AudioManager.PlaySound(audioId);
            }
        }

        public void StopPetUIAudio()
        {
            if (_petUIAudio != null)
            {
                _petUIAudio.Stop();
                _petUIAudio = null;
            }
        }
        #endregion

    }

    public enum PetUpType
    {
        /// <summary>
        /// 等级
        /// </summary>
        level = 1,
        /// <summary>
        /// 品质
        /// </summary>
        rarity = 2,
        /// <summary>
        /// 进化
        /// </summary>
        evolution = 3

    }

    public enum DataUpdate
    {
        Update,
        Remove,
        Add,
        Null
    }
}