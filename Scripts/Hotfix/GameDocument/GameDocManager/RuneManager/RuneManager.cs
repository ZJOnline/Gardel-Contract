using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using ETHotfix.PetUtils;

namespace ETHotfix.GameManager
{
    public partial class RuneManager : GameDocManagerBase
    {
        public List<int> RuneRaritys = new List<int>();

        #region 配置
        //宠物符文
        private List<PetRuneInfo> petRuneInfo = new List<PetRuneInfo>();
        /// <summary>
        /// 宠物符文装备字典
        /// </summary>
        public Dictionary<string, Dictionary<int, PetRuneInfo>> PetRuneEquipDic { get; private set; } = new Dictionary<string, Dictionary<int, PetRuneInfo>>();
        /// <summary>
        /// 没有装备的符文
        /// </summary>
        public Dictionary<int, List<PetRuneInfo>> NotEquipDic { get; private set; } = new Dictionary<int, List<PetRuneInfo>>();

        //宠物符文套装
        private MultiKeyDictionary<PetRuneSuitProperties> petRuneSuitPropertiesDataInfo => GameDocument.Instance.ExcelLoader.GetExcelData<PetRuneSuitProperties>();


        //宠物符文
        private MultiKeyDictionary<PetRuneProperties> petRuneDataInfo => GameDocument.Instance.ExcelLoader.GetExcelData<PetRuneProperties>();
        private MultiKeyDictionary<PetRuneWorth> petRuneWorthDataInfo => GameDocument.Instance.ExcelLoader.GetExcelData<PetRuneWorth>();
        public MultiKeyDictionary<PetRuneUpConsume> PetRuneUpConsumes => GameDocument.Instance.ExcelLoader.GetExcelData<PetRuneUpConsume>();

        public MultiKeyDictionary<PetRuneProperties> PetRuneDataInfo { get => petRuneDataInfo; }
        public MultiKeyDictionary<PetRuneWorth> PetRuneWorthDataInfo { get => petRuneWorthDataInfo; }
        public MultiKeyDictionary<PetRuneSuitProperties> PetRuneSuitPropertiesDataInfo { get => petRuneSuitPropertiesDataInfo; }
        public MultiKeyDictionary<PetRuneExp> PetRuneExpConfig { get => petRuneExpConfig; }
        private MultiKeyDictionary<PetRuneExp> petRuneExpConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetRuneExp>();
        private MultiKeyDictionary<PetRuneBlessPropertyCfg> PetRuneBlessPropertyCfg => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetRuneBlessPropertyCfg>();
        private MultiKeyDictionary<PetRuneBlessCfg> PetRuneBlessCfg => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetRuneBlessCfg>();
        private MultiKeyDictionary<PetRuneBlessRatingCfg> PetRuneBlessRatingCfg => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetRuneBlessRatingCfg>();

        private MultiKeyDictionary<PetRuneBlessRateCfg> PetRuneBlessRates => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetRuneBlessRateCfg>();
        /// <summary>
        /// 符文种类配置 套装->种类
        /// key：suitid
        /// value：kind
        /// </summary>
        Dictionary<int, int> PetRuneKindDic = new Dictionary<int, int>();
        /// <summary>
        /// 符文升阶字典 id->RuneRarityUp
        /// </summary>
        Dictionary<int, RuneRarityUp> RuneRarityUpDic = new Dictionary<int, RuneRarityUp>();
        public HotfixExcel.Hotfix_GameConfig GameConfig;
        #endregion

        #region 缓存数据

        public bool IsInitRunePackage { get; set; }

        //符文解锁等级
        public Dictionary<Vector2Int, List<int>> UnlockLvls
        {
            get
            {
                return unlockLvls;
            }
        }
        /// <summary>
        /// 部位、稀有度
        /// </summary>
        private Dictionary<Vector2Int, List<int>> unlockLvls = new Dictionary<Vector2Int, List<int>>();
        /// <summary>
        /// 部位、稀有度
        /// </summary>
        private Dictionary<Vector2Int, List<int>> runeAccumExp = new Dictionary<Vector2Int, List<int>>();
        /// <summary>
        ///等级、部位、稀有度
        /// </summary>
        public Dictionary<Vector3Int, PetRuneExp> RuneExpCfgDic { get; private set; } = new Dictionary<Vector3Int, PetRuneExp>();
        /// <summary>
        /// 符文最大等级 key:稀有度  
        /// </summary>
        private Dictionary<int, int> RuneMaxLvlByRarity = new Dictionary<int, int>();

        public List<PetRuneInfo> PetRuneInfo { get => petRuneInfo; }
        public Dictionary<string, PetRuneInfo> PetRuneDic = new Dictionary<string, PetRuneInfo>();

        List<PetRuneInfo> tempRuneInfo = new List<PetRuneInfo>();

        private int runeAddPackageNumber;
        private int runePackageCapacity;
        public int RuneAddPackageNumber { get => runeAddPackageNumber; }
        public int RunePackageCapacity { get => runePackageCapacity; }
        /// <summary>
        /// vector2int(品质,评级)
        /// </summary>
        Dictionary<Vector2Int, PetRuneBlessRatingCfg> PetRuneBlessRatingDic = new Dictionary<Vector2Int, PetRuneBlessRatingCfg>();

        public Dictionary<int, PetRuneBlessPropertyCfg> PetRuneBlessPropertyDic = new Dictionary<int, PetRuneBlessPropertyCfg>();

        public RuneBlessUpData RuneBlessUpData = new RuneBlessUpData() { BlessRating = new Dictionary<int, int>() };
        #endregion

        #region 事件
        //符文背包消息
        public delegate void OnPetRunePackageInitHandle(List<PetRuneInfo> runeList);
        public event OnPetRunePackageInitHandle OnPetRunePackageInit;

        public event Action<string, List<string>> OnPetRuneEquip;
        public event Action<string, string> PetRuneUnEuipAction;
        //初始化宠物符文
        public delegate void OnPetRuneInitHandle(Google.Protobuf.Collections.RepeatedField<ETHotfix.Proto.Rune> runeList, string petId);
        public event OnPetRuneInitHandle OnPetRuneInit;
        //符文升级
        public delegate void OnPetRuneLvlUpHandle(ETHotfix.Proto.Rune rune);
        public event OnPetRuneLvlUpHandle OnPetRuneLvlUp;
        /// <summary>
        /// 符文升级详细信息
        /// </summary>
        public event System.Action<Rune, RepeatedField<RuneExp>, Rune> OnPetRuneInfoLvlUp;

        //一键卸下符文
        public delegate void OnPetRuneDischargeHandle(string petIdx, List<string> rune);
        public event OnPetRuneDischargeHandle OnPetRuneDischarge;
        //宠物改变符文装备类型
        public event Action<string, int> PetChangeEquipType;

        /// <summary>
        /// 有新的最好的符文
        /// </summary>
        public event System.Action<Dictionary<int, Dictionary<int, PetRuneInfo>>> NewBestRuneAction;
        //符文卖出
        public delegate void OnPetRuneSellHandle(List<PetRuneInfo> runeList);
        public event OnPetRuneSellHandle OnPetRuneSell;

        public event Action<List<PetRuneInfo>> AddPetRune;
        public event Action<List<PetRuneInfo>> RemovePetRune;
        public event Action RuneUpdateAction;

        public event Action<int> PetRuneLockChange;
        //背包扩容
        public event Action OnAddPackageCapacity;
        public event Action<Rune> BlessUpAction;
        public
        #endregion

        #region 协议

        #endregion
        const string runeId = "runeId";
        protected override void OnInit()
        {
            GameConfig = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_GameConfig>()["id"][1];
            petRuneInfo = new List<PetRuneInfo>();

            MessageDispatcher.AddListener(MessageId.SC_PetRuneRemove, PetRuneRemove);
            MessageDispatcher.AddListener(MessageId.SC_PetRuneGet, PetRuneGet);
            MessageDispatcher.AddListener(MessageId.SC_PetRuneUnEquip, PetRuneUnEquip);

            InitPetRuneExp();
            InitRuneBlessRating();

            //符文合成
            MultiKeyDictionary<HotfixExcel.Hotfix_PetRuneKindCfg> PetRuneKindCfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetRuneKindCfg>();
            MultiKeyDictionary<HotfixExcel.Hotfix_PetRuneRairtyUpCfg> PetRuneRairtyUpCfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetRuneRairtyUpCfg>();
            foreach (HotfixExcel.Hotfix_PetRuneKindCfg item in PetRuneKindCfg)
            {
                foreach (var suitId in item.suitids)
                {
                    PetRuneKindDic.Add(suitId, item.runekind);
                }
            }
            Dictionary<Vector2Int, HotfixExcel.Hotfix_PetRuneRairtyUpCfg> upRairtyDic = new Dictionary<Vector2Int, HotfixExcel.Hotfix_PetRuneRairtyUpCfg>();
            foreach (HotfixExcel.Hotfix_PetRuneRairtyUpCfg upcfg in PetRuneRairtyUpCfg)
            {
                upRairtyDic.Add(new Vector2Int(upcfg.runekind, upcfg.rairty), upcfg);
            }

            Dictionary<Vector2Int, List<RuneRarityUp>> RuneRairtyUpListDic = new Dictionary<Vector2Int, List<RuneRarityUp>>();
            foreach (PetRuneProperties item in PetRuneDataInfo)
            {
                if (!RuneRaritys.Contains(item.runerarity))
                    RuneRaritys.Add(item.runerarity);

                if (PetRuneKindDic.TryGetValue(item.runesuit, out var kind))
                {
                    var runeRarityUp = new RuneRarityUp();
                    runeRarityUp.RuneId = item.runeid;
                    runeRarityUp.RuneKind = kind;
                    runeRarityUp.Rarity = item.runerarity;
                    if (upRairtyDic.TryGetValue(new Vector2Int(kind, item.runerarity), out var cfg))
                    {
                        runeRarityUp.Consumes = cfg.consumes;
                    }
                    RuneRarityUpDic.Add(runeRarityUp.RuneId, runeRarityUp);
                    var rairtyUpKey = new Vector2Int(kind, item.runetype);
                    if (!RuneRairtyUpListDic.ContainsKey(rairtyUpKey))
                    {
                        RuneRairtyUpListDic.Add(rairtyUpKey, new List<RuneRarityUp>());
                    }
                    RuneRairtyUpListDic[rairtyUpKey].Add(runeRarityUp);
                }
                else
                {
                    Debug.LogError($"not find suit id {item.runesuit} in PetRuneKindCfg");
                }
            }
            RuneRaritys = RuneRaritys.OrderBy((s) => s).ToList();
            foreach (var list in RuneRairtyUpListDic)
            {
                foreach (var item in list.Value)
                {
                    int targetRarity = item.Rarity + 1;
                    foreach (var target in list.Value)
                    {
                        if (target.Rarity == targetRarity)
                        {
                            item.TargetRuneId = target.RuneId;
                            break;
                        }
                    }
                    if (item.TargetRuneId == 0)
                    {
                        if (item.Rarity < 10)
                        {
                            Debug.LogError($"符文({item.RuneId}) 类型：{item.RuneKind} 装备部位：{list.Key.y} 未发现下一级的符文");
                        }
                    }
                    else
                    {
                        //Debug.Log($"rune {item.RuneId} => {item.TargetRuneId} ");
                    }
                }
            }
        }

        public override void Reset()
        {
            SortRunes.Clear();
            PetRuneInfo.Clear();
            NotEquipDic.Clear();
            PetRuneDic.Clear();
            PetRuneEquipDic.Clear();
            tempRuneInfo.Clear();
            newBestRuneDic.Clear();
            IsInitRunePackage = false;
            runeAddPackageNumber = 0;
            runePackageCapacity = 0;
        }
        #region 配置处理


        public List<PetRuneExp> GetRuneExps(int id)
        {
            PetRuneProperties runeCfg = PetRuneBaseFindId(id);
            int rarity = runeCfg.runerarity;
            return PetRuneExpUPByRarity(rarity, runeCfg.runetype);
        }
        public List<int> GetRuneNewProperty(int id)
        {
            var toList = GetRuneExps(id).Where((it) => it.newproperties == 1).Select(it => it.runelvl).ToList();

            return toList;
        }
        /// <summary>
        /// 符文突破的最小等级
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int GetRuneMinAdvanceLvl(int id)
        {
            return 0;//去掉符文强化
            var list = GetRuneNewProperty(id);
            if (list.Count == 0)
            {
                PetRuneProperties petRuneBaseFindId = PetRuneBaseFindId(id);
                Debug.LogError($"id:{id} rarity：{petRuneBaseFindId.runerarity} not find newproperties");
                return 0;
            }
            return list.Last() + 1;
        }
        public int GetRuneMaxLvl(int rairty)
        {
            if (RuneMaxLvlByRarity.ContainsKey(rairty))
            {
                return RuneMaxLvlByRarity[rairty];
            }
            else
            {
                Debug.Log($"未找到相应品质：" + rairty);
                return 0;
            }
        }
        //将要获得强化属性的等级（+1为已经强化属性的等级）
        public List<int> GetRuneIntensifyProperty(int id)
        {
            return GetRuneExps(id).Where((it) => it.newproperties == 2).Select(it => it.runelvl).ToList();
        }
        /// <summary>
        /// 根据稀有度读取符文
        /// </summary>
        public List<PetRuneExp> PetRuneExpUPByRarity(int rarity, int runeType)
        {
            List<PetRuneExp> list = new List<PetRuneExp>();
            var configList = petRuneExpConfig.ToList();
            foreach (var data in configList)
            {
                if (data.rarity == rarity && data.runetype == runeType)
                {
                    list.Add(data);
                }
            }
            return list;
        }
        public int GetRuneAccumExpByLvl(int runeType, int rarity, int lvl)
        {
            Vector2Int key = new Vector2Int() { x = runeType, y = rarity };
            return runeAccumExp[key][lvl];
        }
        /// <summary>
        /// 根据累计经验获得等级
        /// </summary>
        /// <returns></returns>
        public int GetPetRuneLevel(int runeType, int rarity, int currentExp, int currentLevel)
        {
            Vector2Int key = new Vector2Int() { x = runeType, y = rarity };
            List<int> expList = runeAccumExp[key];
            int level = expList.Count;
            int sumExp = currentExp;
            if (currentLevel >= 1)
                sumExp += expList[currentLevel - 1];
            List<int> list = null;
            if (runeAccumExp.TryGetValue(key, out list))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (sumExp < list[i])
                    {
                        level = i;
                        break;
                    }
                }
            }
            return Mathf.Min(GetRuneMaxLvl(rarity), level);
        }
        public PetRuneExp GetPetRuneExpCfgByRun(int bookId, int runeLvl)
        {
            PetRuneProperties rune = PetRuneBaseFindId(bookId);
            int rarity = rune.runerarity;
            return GetPetRuneExpCfg(rune.runetype, rarity, runeLvl);
        }
        public PetRuneExp GetPetRuneExpCfgByRunBaseCfg(PetRuneProperties petRune, int lvl)
        {
            return GetPetRuneExpCfg(petRune.runetype, petRune.runerarity, lvl);
        }
        /// <summary>
        /// 获得当前等级的累积经验
        /// </summary>
        /// <param name="rarity"></param>
        /// <param name="lvl"></param>
        /// <returns></returns>
        public PetRuneExp GetPetRuneExpCfg(int runeType, int rarity, int lvl)
        {
            Vector3Int key = new Vector3Int() { x = lvl, y = runeType, z = rarity };
            PetRuneExp petRuneExp = null;
            RuneExpCfgDic.TryGetValue(key, out petRuneExp);
            return petRuneExp;
        }
        /// <summary>
        ///  消耗某个符文升级时，某个符文提供的经验
        /// </summary>
        /// <param name="rarity"></param>
        /// <param name="currentLvl"></param>
        /// <param name="currentExp"></param>
        /// <returns></returns>
        public int GetRuneUpExp(int runeType, int rarity, int currentLvl, int currentExp)
        {
            var acountExp = GetPetRuneExpCfg(runeType, rarity, currentLvl - 1).accumexp;
            int sumExp = (int)((acountExp + currentExp) * (GameDocument.Instance.GameConfig.runeexpaddproportion / PropertyUtil.PROPERTY_RATE));
            return sumExp;
        }
        /// <summary>
        /// 根据品质读取符文经验
        /// </summary>
        /// <param name="Rarity"></param>
        /// <returns></returns>
        public PetRuneWorth PetRuneWorthExpByRarity(int Rarity, int lvl)
        {
            PetRuneWorth it = null;
            foreach (PetRuneWorth s in petRuneWorthDataInfo)
            {
                if (s.runerarity == Rarity && s.runelvl == lvl)
                {
                    it = s;
                    break;
                }
            }
            if (it == null)
            {
                Debug.LogError($"not find rarity {Rarity} in PetRuneWorth");
            }
            return it;
        }
        public string GetRunePriceByRarity(Rune rune, PetRuneProperties runeConfig)
        {
            int allExp = GetRuneUpExp(runeConfig.runetype, runeConfig.runerarity, rune.RuneLvl, rune.RuneExp);
            var listlist = GameDocument.Instance.GameConfig.runeexpexchangerate;
            List<int> maxList = listlist[0];
            List<int> minList = listlist[1];
            if (listlist[0][1] < listlist[1][1])
            {
                maxList = listlist[1];
                minList = listlist[0];
            }
            int maxNumber = allExp / maxList[1];
            int minNumber = allExp % maxList[1] / minList[1];

            var it = PetRuneWorthExpByRarity(runeConfig.runerarity, rune.RuneLvl);
            string itemText = string.Empty;
            foreach (var list in it.runesale)
            {
                itemText += ResUtil.GetTextResIconWithNumber(list);
            }
            if (rune.BlessRating != null)
            {
                foreach (var item in rune.BlessRating.Consumes)
                {
                    itemText += ResUtil.GetTextResIconWithNumber(item.RewardType, item.Id, item.Count);
                }
            }
            return (maxNumber > 0 ? ResUtil.GetTextResIconWithNumber(RewardTypeEnum.RteItem, (int)ItemIDEnum.HighRuneExp, maxNumber) : string.Empty) + (minNumber > 0 ? ResUtil.GetTextResIconWithNumber(RewardTypeEnum.RteItem, (int)ItemIDEnum.RuneExp, minNumber) : string.Empty) + itemText;
        }
        public int GetRuneExpRate(int id)
        {
            foreach (var it in GameDocument.Instance.GameConfig.runeexpexchangerate)
            {
                if (it[0] == id)
                {
                    return it[1];
                }
            }
            return 0;
        }
        /// <summary>
        /// 根据Id读取符文套装属性
        /// </summary>
        public PetRuneSuitProperties PetRuneSuitById(int suitId)
        {
            return petRuneSuitPropertiesDataInfo["suitId"][suitId];
        }
        public List<List<int>> GetRuneBuffid(int suitId)
        {
            PetRuneSuitProperties petRuneSuit = petRuneSuitPropertiesDataInfo["suitId"][suitId];
            return petRuneSuit.buffid;
        }

        /// <summary>
        /// 宠物符文基础属性表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PetRuneProperties PetRuneBaseFindId(int id)
        {
            return PetRuneDataInfo[runeId][id];
        }
        void InitPetRuneExp()
        {
            RuneExpCfgDic.Clear();
            List<PetRuneExp> petRuneExps = petRuneExpConfig.ToList();
            foreach (PetRuneExp petRuneEx in petRuneExps)
            {
                Vector3Int key = new Vector3Int() { x = petRuneEx.runelvl, y = petRuneEx.runetype, z = petRuneEx.rarity };
                if (!RuneExpCfgDic.ContainsKey(key))
                {
                    RuneExpCfgDic.Add(key, petRuneEx);
                }
                Vector2Int key1 = new Vector2Int() { x = petRuneEx.runetype, y = petRuneEx.rarity };
                if (!runeAccumExp.ContainsKey(key1))
                {
                    runeAccumExp.Add(key1, new List<int>());
                }
                runeAccumExp[key1].Add(petRuneEx.accumexp);
                if (!RuneMaxLvlByRarity.ContainsKey(petRuneEx.rarity) || RuneMaxLvlByRarity[petRuneEx.rarity] < petRuneEx.runelvl)
                {
                    RuneMaxLvlByRarity[petRuneEx.rarity] = petRuneEx.runelvl;
                }

                if (!unlockLvls.ContainsKey(key1))
                {
                    unlockLvls.Add(key1, new List<int>());
                }
                if (petRuneEx.newproperties == 1)
                {
                    unlockLvls[key1].Add(petRuneEx.runelvl + 1);//配置文件中表示的是下一级有新属性
                                                                //maxRuneLock = MaxRuneLock < unlockLvls[petRuneEx.rarity].Count ? unlockLvls[petRuneEx.rarity].Count : MaxRuneLock;
                }
            }
        }

        public List<Rune> GetPetRunes(string petID)
        {
            List<Rune> runes = new List<Rune>();
            foreach (var run in PetRuneInfo)
            {
                if (run.rune.RunePet == petID)
                {
                    runes.Add(run.rune);
                }
            }
            return runes;
        }
        public PetRuneInfo GetPetRuneByIdx(string idx)
        {
            if (idx == null) return null;

            if (PetRuneDic.ContainsKey(idx))
            {
                return PetRuneDic[idx];
            }
            return null;
        }

        public List<PetRuneInfo> FindPetRunesByPetIdx(string petIdx)
        {
            List<PetRuneInfo> runes = new List<PetRuneInfo>();
            foreach (var it in PetRuneDic)
            {
                if (it.Value.rune.RunePet == petIdx)
                {
                    runes.Add(it.Value);
                }
            }
            return runes;
        }
        //屏蔽符文资源消耗
        private List<int> GetRuneLvlUpConsum(int id, int lvl)
        {
            foreach (PetRuneUpConsume it in PetRuneUpConsumes)
            {
                if (it.runeid == id && it.runelvl == lvl)
                {
                    return it.consume;
                }
            }
            Debug.LogError($"策划大哥，请检查配置PetRuneUpConsume，没有找到对应配置，runeId:{id}, runeLvl:{lvl}");
            return null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public List<int> GetRuneLvlUpConsum(Rune rune)
        {
            return GetRuneLvlUpConsum(rune.RuneBookId, rune.RuneLvl);

        }
        List<List<int>> runeConsum = new List<List<int>>();
        /// <summary>
        /// list长度为0 表示需要使用符文突破
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="targetLvl">目标等级</param>
        /// <returns></returns>
        public List<List<int>> GetRuneLvlUpConsum(Rune rune, int targetLvl)
        {
            runeConsum.Clear();
            int startLvl = rune.RuneLvl;
            for (int i = 0; i <= targetLvl; i++)
            {
                foreach (PetRuneUpConsume it in PetRuneUpConsumes)
                {
                    if (it.runeid == rune.RuneBookId && it.runelvl == i)
                    {
                        List<int> consume = runeConsum.FirstOrDefault((s) => (s[0] == it.consume[0] && s[1] == it.consume[1]));
                        if (consume == null)
                        {
                            runeConsum.Add(it.consume);
                        }
                        else
                        {
                            consume[2] += it.consume[2];
                        }
                        break;
                    }
                }
            }
            return runeConsum;
        }

        public PetRuneBlessCfg GetPetRuneBlessCfg(int lvl)
        {
            return PetRuneBlessCfg["lvl"][lvl];
        }
        public PetRuneBlessPropertyCfg GetPetRuneBlessPropertyCfg(int runerarity)
        {
            return PetRuneBlessPropertyCfg["runerarity"][runerarity];
        }
        public PetRuneBlessRatingCfg GetPetRuneBlessRatingCfg(int rarity, int blessRating)
        {
            var key = new Vector2Int(rarity, blessRating);
            if (PetRuneBlessRatingDic.ContainsKey(key))
            {
                return PetRuneBlessRatingDic[key];
            }
            Debug.LogError($"not find rairty:{rarity} blessRating:{blessRating} in Hotfix_PetRuneBlessRatingCfg");
            return null;
        }

        private void InitRuneBlessRating()
        {
            foreach (PetRuneBlessRatingCfg item in PetRuneBlessRatingCfg)
            {
                Vector2Int key = new Vector2Int(item.runerarity, item.blesslevel);
                if (!PetRuneBlessRatingDic.ContainsKey(key))
                {
                    PetRuneBlessRatingDic.Add(key, item);
                }
            }
            foreach (PetRuneBlessPropertyCfg item in PetRuneBlessPropertyCfg)
            {
                PetRuneBlessPropertyDic.Add(item.runerarity, item);
            }
        }
        /// <summary>
        /// 活动评级成功率字符串
        /// </summary>
        /// <param name="successfulRateLvl"></param>
        /// <returns></returns>
        public string GetRuneBlessRateTag(int successfulRateLvl)
        {
            var cfg = PetRuneBlessRates["lvl"][successfulRateLvl];
            if (cfg != null)
            {
                return GameDoc.StrLib[cfg.tag];
            }
            return string.Empty;
        }

        public RuneRarityUp GetRarityUpInfo(int runeId)
        {
            if (RuneRarityUpDic.TryGetValue(runeId, out var runeRarityUp))
            {
                return runeRarityUp;
            }
            return null;
        }
        /// <summary>
        /// 是否能提升品质
        /// </summary>
        /// <param name="runeId"></param>
        /// <returns></returns>
        public bool CanMakeRune(int runeId)
        {
            var rarityUp = GetRarityUpInfo(runeId);
            if (rarityUp == null || !rarityUp.CanMake)
                return false;
            return true;
        }
        /// <summary>
        /// 是否可以一键打造
        /// </summary>
        /// <param name="runeId"></param>
        /// <returns></returns>
        public bool CanOneKeyMakeRune()
        {
            foreach (var it in PetRuneEquipDic)
            {
                var dic = it.Value;
                foreach (var item in dic)
                {
                    var rune = item.Value;
                    var canMakeRune = CanMakeRune(rune.ID);
                    if (canMakeRune)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        #endregion


        #region 协议
        RepeatedField<RuneExp> tempRuneExps = new RepeatedField<RuneExp>();
        /// <summary>
        /// 符文强化
        /// </summary>
        public void PetRuneIntensify(string runeId, List<string> materialsRuneList, Dictionary<int, int> expItems = null, bool OneClickUpgrade = false)
        {
            Google.Protobuf.Collections.RepeatedField<string> temp = null;
            if (materialsRuneList != null)
            {
                temp = new RepeatedField<string>() { materialsRuneList };
            }
            else
            {
                temp = new RepeatedField<string>() { };
            }
            tempRuneExps.Clear();
            if (expItems != null)
            {
                foreach (var it in expItems)
                {
                    tempRuneExps.Add(new RuneExp() { Id = it.Key, Num = it.Value });
                }
            }
            MessageSendHelper.Send(new CS_PetRuneLvlUp
            {
                UpRuneId = runeId,
                MaterialRune = temp,
                MaterialRuneExp = tempRuneExps,
                OneClickUpgrade = OneClickUpgrade
            });
        }
        /// <summary>
        /// 符文卖出
        /// </summary>
        /// <param name="id"></param>
        public async void PetRuneSale(string id)
        {
            var response = await MessageSendHelper.CsPetrunesale(new CS_PetRuneSale() { Id = id });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetRuneSell?.Invoke(petRuneInfo);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        public async void PetRuneLock(string id, int lockState)
        {
            var response = await MessageSendHelper.CsPetrunelockstatus(new CS_PetRuneLockStatus() { RuneId = id, LockStatus = lockState });
            var rune = petRuneInfo.FirstOrDefault((it) => it.rune.Id == id);
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (rune != null)
                    rune.rune.RuneLockStatus = lockState;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
            if (rune != null)
            {
                PetRuneLockChange?.Invoke(rune.rune.RuneLockStatus);
            }
        }
        /// <summary>
        /// 卸载符文
        /// </summary>
        private void PetRuneUnEquip(object toc)
        {
            SC_PetRuneUnEquip data = toc as SC_PetRuneUnEquip;
            if (data == null) { return; }
            if (data.Result == null) { return; }
            if (data.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                string runePet = string.Empty;
                foreach (var info in data.RuneId)
                {
                    for (int i = 0; i < petRuneInfo.Count; i++)
                    {
                        if (petRuneInfo[i].rune.Id == info)
                        {
                            runePet = petRuneInfo[i].rune.RunePet;
                            UpdateEquipRuneDic(petRuneInfo[i], false, string.Empty);
                            petRuneInfo[i].rune.RunePet = string.Empty;
                            PetRuneUnEuipAction?.Invoke(runePet, petRuneInfo[i].rune.Id);
                            break;
                        }
                    }
                }
                OnPetRuneDischarge?.Invoke(runePet, data.RuneId.ToList());
                SortRunesByUnEquip(PetRuneInfo.Where((it) => data.RuneId.Contains(it.rune.Id)).ToList());
            }
            else
            {
                TipsView.ShowTipsView(data.Result.RetCode_, data.Result.Params);
            }
        }

        private void RemoveRuneList(IList<string> runeIds)
        {
            tempRuneInfo.Clear();
            foreach (var id in runeIds)
            {
                if (PetRuneDic.ContainsKey(id))
                {
                    PetRuneInfo petRune = PetRuneDic[id];
                    PetRuneDic.Remove(id);
                    tempRuneInfo.Add(petRune);
                    petRuneInfo.Remove(petRune);
                }
            }

            RemveSortRunes(tempRuneInfo);
            RemovePetRune?.Invoke(tempRuneInfo);
            RuneUpdateAction?.Invoke();
        }

        /// <summary>
        /// 符文删除
        /// </summary>
        /// <param name="toc"></param>
        private void PetRuneRemove(object toc)
        {
            SC_PetRuneRemove data = toc as SC_PetRuneRemove;
            RemoveRuneList(data.RemoveId);
        }

        private void AddNewRune(IList<Rune> runeList, int finshState = 1)
        {
            tempRuneInfo.Clear();
            foreach (var item in runeList)
            {
                PetRuneInfo runeInfo = new PetRuneInfo(item);
                petRuneInfo.Add(runeInfo);
                tempRuneInfo.Add(runeInfo);
                PetRuneDic.Add(runeInfo.rune.Id, runeInfo);
                AddEquipRuneDic(runeInfo);
            }
            SortNewRunes(tempRuneInfo);
            AddPetRune?.Invoke(tempRuneInfo);
            if (finshState == 1)
            {
                petRuneInfo = petRuneInfo.OrderByDescending(s => s.petRuneConfig.runerarity).ToList();
                RuneUpdateAction?.Invoke();
            }
        }

        /// <summary>
        /// 符文增加
        /// </summary>
        private void PetRuneGet(object toc)
        {
            SC_PetRuneGet data = toc as SC_PetRuneGet;
            AddNewRune(data.Rune, data.Finish);
        }
        public bool IsReconnect;
        /// <summary>
        /// 符文背包初始化
        /// </summary>
        public void TryPackageRuneInit()
        {
            //if (IsInitRunePackage)//屏蔽掉，断线重连需要拿到最新数据，防止被顶号后出现问题
            //{//有背包数据了就不向服务器请求了
            //    OnPetRunePackageInit?.Invoke(petRuneInfo);
            //    return;
            //}
            petRuneInfo.Clear();
            PetRuneDic.Clear();
            NotEquipDic.Clear();
            PetRuneEquipDic.Clear();
            IsReconnect = GameDoc.LoginManager.LoginSucess;
            MessageSendHelper.Send(new CS_PetRuneBagInit());

        }

        private void AddEquipRuneDic(PetRuneInfo petRune)
        {
            string key = string.Empty;
            if (!string.IsNullOrEmpty(petRune.rune.RunePet))
            {
                key = petRune.rune.RunePet;
                if (!PetRuneEquipDic.ContainsKey(key))
                {
                    PetRuneEquipDic.Add(key, new Dictionary<int, PetRuneInfo>());
                }
                PetRuneEquipDic[key][petRune.petRuneConfig.runetype] = petRune;
            }
            else
            {
                if (!NotEquipDic.ContainsKey(petRune.petRuneConfig.runetype))
                {
                    NotEquipDic.Add(petRune.petRuneConfig.runetype, new List<PetRuneInfo>());
                }
                NotEquipDic[petRune.petRuneConfig.runetype].Add(petRune);
            }
        }
        private void RemoveEquipRuneDic(PetRuneInfo petRune)
        {
            string key = string.Empty;
            if (!string.IsNullOrEmpty(petRune.rune.RunePet))
            {
                key = petRune.rune.RunePet;
                if (PetRuneEquipDic.ContainsKey(key))
                {
                    PetRuneEquipDic[key].Remove(petRune.petRuneConfig.runetype);
                }
            }
            else
            {
                if (NotEquipDic.ContainsKey(petRune.petRuneConfig.runetype))
                {
                    NotEquipDic[petRune.petRuneConfig.runetype].Remove(petRune);
                }
            }
        }
        /// <summary>
        /// 赋值符文的宠物id之前调用
        /// </summary>
        /// <param name="petRune"></param>
        /// <param name="isEquip"></param>
        /// <param name="equipPetId">装备宠物id</param>
        private void UpdateEquipRuneDic(PetRuneInfo petRune, bool isEquip, string equipPetId)
        {
            if (isEquip)
            {
                //if (NotEquipDic.ContainsKey(petRune.petRuneConfig.runetype))
                NotEquipDic[petRune.petRuneConfig.runetype].Remove(petRune);
                if (!PetRuneEquipDic.ContainsKey(equipPetId))
                {
                    PetRuneEquipDic.Add(equipPetId, new Dictionary<int, PetRuneInfo>());
                }
                PetRuneEquipDic[equipPetId][petRune.petRuneConfig.runetype] = petRune;
            }
            else
            {
                if (!NotEquipDic.ContainsKey(petRune.petRuneConfig.runetype))
                {
                    NotEquipDic.Add(petRune.petRuneConfig.runetype, new List<PetRuneInfo>());
                }
                NotEquipDic[petRune.petRuneConfig.runetype].Add(petRune);
                if (PetRuneEquipDic.ContainsKey(petRune.rune.RunePet))
                {
                    PetRuneEquipDic[petRune.rune.RunePet].Remove(petRune.petRuneConfig.runetype);
                }
            }
        }

        [MessageHandler(MessageId.SC_PetRuneBagInit)]
        public void OnRuneInit(SC_PetRuneBagInit response)
        {
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var data in response.Rune)
                {
                    if (PetRuneDic.ContainsKey(data.Id))
                    {
                        continue;
                    }
                    var newPetRune = new PetRuneInfo(data);
                    petRuneInfo.Add(newPetRune);
                    PetRuneDic[newPetRune.rune.Id] = newPetRune;
                    AddEquipRuneDic(newPetRune);
                }
                runeAddPackageNumber = response.EnlargeTime;
                runePackageCapacity = response.Capacity;
                IsInitRunePackage = response.PageNum >= response.TotalPage;
                if (response.PageNum > response.TotalPage)
                {
                    Debug.LogError("服务器符文数据异常 PageNum>TotalPage");
                }
                if (response.PageNum >= response.TotalPage)
                {
                    Debug.Log("符文初始化完成 符文总数：" + petRuneInfo.Count);
                    if (GameDoc.PetViewManager.IsGetAllPetData)
                        GameDoc.PetViewManager.InitPetAndRune();
                    OnPetRunePackageInit?.Invoke(petRuneInfo);
                }

            }
            else
            {
                IsInitRunePackage = true;
            }
        }

        private int GetRuneSort(PetRuneInfo s)
        {
            return s.rune.GetRuneBlessLvl() + s.petRuneConfig.runerarity * 10000 + s.petRuneConfig.runeid + s.Level * 100 + (string.IsNullOrEmpty(s.rune.Id) ? 10 : 0);
        }

        /// <summary>
        /// 降序排序列表  不要频繁调用，调用时会执行排序
        /// </summary>
        public List<PetRuneInfo> PetDescendingSortRunes
        {
            get
            {
                return petRuneInfo.OrderByDescending(s => GetRuneSort(s)).ToList();
            }
        }
        /// <summary>
        /// 升序排序列表
        /// </summary>
        public List<PetRuneInfo> PetSortRunes
        {
            get
            {
                return petRuneInfo.OrderBy(s => GetRuneSort(s)).ToList();
            }
        }
        //初始化宠物符文
        public async void PetRuneInit(string petId)
        {
            var response = await MessageSendHelper.CsPetrunequery(new CS_PetRuneQuery() { PetId = petId });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetRuneInit?.Invoke(response.Rune, petId);
            }
        }

        private void OnEquipRune(IList<string> EquipRuneId, IList<string> UnEquipRuneId, string petId)
        {
            List<PetRuneInfo> needEquipRune = new List<PetRuneInfo>();
            foreach (PetRuneInfo info in petRuneInfo)//更新本地符文表
            {
                foreach (var eqRuneId in EquipRuneId)
                {
                    if (info.rune.Id == eqRuneId)
                    {
                        needEquipRune.Add(info);
                    }
                }
                if (UnEquipRuneId != null)
                    foreach (var eqRuneId in UnEquipRuneId)
                    {
                        if (info.rune.Id == eqRuneId)
                        {
                            UpdateEquipRuneDic(info, false, string.Empty);
                            info.rune.RunePet = string.Empty;
                            PetRuneUnEuipAction?.Invoke(petId, eqRuneId);
                        }
                    }
            }
            foreach (var info in needEquipRune)//先卸载再装备
            {
                UpdateEquipRuneDic(info, true, petId);
                info.rune.RunePet = petId;
            }

            if (UnEquipRuneId != null && UnEquipRuneId.Count > 0)
                OnPetRuneDischarge?.Invoke(petId, UnEquipRuneId.ToList());
            OnPetRuneEquip?.Invoke(petId, EquipRuneId.ToList());
            SortRunesByEquip(PetRuneInfo.Where((it) => EquipRuneId.Contains(it.rune.Id)).ToList());
        }

        /// <summary>
        /// 装备宠物符文
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="runeId"></param>
        public async void PetRuneEquip(string petId, List<string> runeId)
        {
            var response = await MessageSendHelper.CsPetruneequip(new CS_PetRuneEquip()
            {
                PetId = petId,
                RuneId = new RepeatedField<string>() { runeId }
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnEquipRune(response.EquipRuneId, response.UnEquipRuneId, petId);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        /// <summary>
        /// 卸下符文
        /// </summary>
        public void PetRuneDischarge(List<ETHotfix.Proto.Rune> rune, string petId)
        {
            MessageSendHelper.Send(new CS_PetRuneUnEquip()
            {
                RuneId = new RepeatedField<string> { rune.Select((it) => it.Id) }
            });
        }
        /// <summary>
        /// 选择符文装备推荐类型
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="type"></param>
        public async void PetEquipType(string petId, int type)
        {
            var response = await MessageSendHelper.CsPetequiptype(new CS_PetEquipType()
            {
                EquipType = type,
                PetId = petId
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PetInfo petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(petId);
                if (petInfo != null)
                {
                    petInfo.petProto.OneKeyEquipType = type;
                }
                PetChangeEquipType?.Invoke(petId, type);
            }
        }

        [MessageHandler(MessageId.SC_PetRuneLvlUp)]
        public void OnPetRuneIntensify(SC_PetRuneLvlUp response)
        {
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var petRune = GetPetRuneByIdx(response.Rune.Id);
                var lastRune = petRune.rune;
                RuneUpdate(response.Rune);
                OnPetRuneLvlUp?.Invoke(response.Rune);
                OnPetRuneInfoLvlUp?.Invoke(lastRune, response.RemainRuneExp, response.Rune);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        [MessageHandler(MessageId.SC_PetRuneBagRefresh)]
        public void PackageCapacity(SC_PetRuneBagRefresh refresh)
        {
            GameDoc.RuneManager.SetBagPackage(GameDoc.RuneManager.RuneAddPackageNumber, refresh.Capacity);
            OnAddPackageCapacity?.Invoke();
        }


        public void OnRuneBlessUp(SC_PetRuneBless response)
        {
            string runeId = response.NewRune.Id;
            var petRune = GetPetRuneByIdx(runeId);
            if (petRune == null)
                return;
            int oldTotalLvl = petRune.BlessLvl;
            RuneUpdate(response.NewRune);
            OnPetRuneLvlUp?.Invoke(response.NewRune);
            RuneBlessUpData.OldBlessLvl = oldTotalLvl;
            RuneBlessUpData.BlessRating.Clear();
            for (int i = 0; i < response.PropertyRating.count; i++)
            {
                if (response.PropertyRating[i] > 0)
                {
                    int rating = response.PropertyRating[i];//评级：大成功。。。
                    RuneBlessUpData.BlessRating.Add(i, rating);
                }
            }
            BlessUpAction?.Invoke(response.NewRune);
        }

        public async void PetRuneBless(string runeId)
        {
            var response = await MessageSendHelper.CsPetrunebless(new CS_PetRuneBless() { RuneId = runeId });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnRuneBlessUp(response);
                return;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        public async void ReqMakeRune(RepeatedField<string> runeList, System.Action<bool> onfinsh)
        {
            var response = await MessageSendHelper.CsPetrunemake(new CS_PetRuneMake() { Id = runeList });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //List<string> removeRuneIds = new List<string>();
                //foreach (var rune in response.NewRune)
                //{
                //    removeRuneIds.Add(rune.Id);
                //}
                //RemoveRuneList(removeRuneIds);
                //AddNewRune(response.NewRune);
                Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
                foreach (var item in response.NewRune)
                {
                    if (!string.IsNullOrEmpty(item.RunePet))
                    {
                        if (!dic.ContainsKey(item.RunePet))
                        {
                            dic.Add(item.RunePet, new List<string>());
                        }
                        dic[item.RunePet].Add(item.Id);
                    }
                }
                foreach (var item in dic)
                {
                    OnEquipRune(item.Value, null, item.Key);
                }

                onfinsh?.Invoke(true);
            }
            else
            {
                TipsView.ShowTipsView(response.Result);
                onfinsh?.Invoke(false);
            }
        }
        public RepeatedField<string> GetOneKeyMakeRune(out List<List<int>> consume)
        {
            RepeatedField<string> runeList = new RepeatedField<string>();
            List<PetRuneInfo> petRuneList = new List<PetRuneInfo>();
            consume = new List<List<int>>();
            foreach (var it in PetRuneEquipDic)
            {
                var dic = it.Value;
                foreach (var item in dic)
                {
                    var rune = item.Value;
                    var canMakeRune = CanMakeRune(rune.ID);
                    if (canMakeRune)
                    {
                        petRuneList.Add(rune);
                    }
                }
            }
            petRuneList = petRuneList.OrderByDescending(s => GetRuneSort(s)).ToList();
            foreach (var rune in petRuneList)
            {
                if (ResUtil.TryUseResNotShowTips(consume, () => { }))
                {
                    if (runeList.count >= GameConfig.maxmakerunenumber)
                    {
                        break;
                    }
                    RuneRarityUp rarityUp = GetRarityUpInfo(rune.ID);
                    consume.AddRess(rarityUp.Consumes);
                    runeList.Add(rune.rune.Id);

                }
                else
                {
                    break;
                }
            }
            if (runeList.count == 0)
            {
                ResUtil.TryUseResNotShowTips(consume);
            }
            return runeList;
        }
        #endregion

        #region 排序
        //服务器记录的一键装备类型为0 1 2 3 4
        public const int oneKeyRuneMax = 5;
        public const int runeTyeMax = 4;
        /// <summary>
        /// 每个槽位的装备方案符文排序<槽位,Dictionary<排序类型，排序列表>>
        /// </summary>
        Dictionary<int, Dictionary<int, List<PetRuneInfo>>> sortRunes = new Dictionary<int, Dictionary<int, List<PetRuneInfo>>>();
        public Dictionary<int, Dictionary<int, List<PetRuneInfo>>> SortRunes
        {
            get { return sortRunes; }
            set { sortRunes = value; }
        }

        //private void TestLogPetRune()
        //{
        //    Debug.Log("TestLogPetRune");
        //    foreach (var it in petRuneInfo.GroupBy((it) => it.petRuneConfig.runetype))
        //    {
        //        Debug.Log("[runeTye:" + it.Key + " count:" + it.Count() + "]");
        //    }
        //    for (int i = 1; i <= runeTyeMax; i++)
        //    {
        //        Debug.Log("[runeType:" + i + "]");
        //        for (int j = 0; j < oneKeyRuneMax; j++)
        //        {
        //            Debug.Log("[oneKey:" + j + " count:" + sortRunes[i][j].Count + "]");
        //            //foreach (var it in sortRunes[i][j])
        //            //{
        //            //    Debug.Log(it.rune.Id + ": " + it.GetSortPetRuneweight(j) + "petId:" + it.rune.RunePet);
        //            //}
        //        }
        //    }
        //}
        /// <summary>
        /// 所有符文排序
        /// </summary>
        public void SortAllRuneList()
        {
            SortRuneList(PetRuneInfo, SortRunes);
            //TestLogPetRune();
        }

        public void SortRuneList(List<PetRuneInfo> list, Dictionary<int, Dictionary<int, List<PetRuneInfo>>> sortRunes)
        {
            sortRunes.Clear();
            for (int i = 0; i < oneKeyRuneMax; i++)
            {
                for (int j = 1; j <= runeTyeMax; j++)
                {
                    if (!sortRunes.ContainsKey(j))
                    {
                        sortRunes.Add(j, new Dictionary<int, List<PetRuneInfo>>());
                    }
                    if (!sortRunes[j].ContainsKey(i))
                    {
                        sortRunes[j].Add(i, new List<PetRuneInfo>());
                    }
                    sortRunes[j][i] = list.Where(it => ((it.petRuneConfig.runetype == j))).OrderByDescending((it) => it.GetSortPetRuneweight(i)).ToList();
                }
            }
        }

        Dictionary<int, Dictionary<int, PetRuneInfo>> newBestRuneDic = new Dictionary<int, Dictionary<int, PetRuneInfo>>();
        /// <summary>
        /// 新加的符文排序
        /// </summary>
        /// <param name="runes"></param>
        public void SortNewRunes(List<PetRuneInfo> runes)
        {
            newBestRuneDic.Clear();
            Dictionary<int, Dictionary<int, List<PetRuneInfo>>> sortNewRunes = new Dictionary<int, Dictionary<int, List<PetRuneInfo>>>();
            SortRuneList(runes, sortNewRunes);
            foreach (var it in sortNewRunes)
            {
                foreach (var dic in it.Value)
                {
                    if (dic.Value.Count == 0)
                        continue;
                    //新的列表
                    List<PetRuneInfo> newList = dic.Value;
                    int index = -1;
                    int runeType = it.Key;
                    int sortType = dic.Key;
                    //以前的列表
                    List<PetRuneInfo> oldList = SortRunes[runeType][sortType];
                    if (oldList.Count == 0)
                    {
                        oldList.AddRange(newList);
                    }
                    else
                    {
                        int j = oldList.Count - 1;
                        for (int i = newList.Count - 1; i >= 0; i--)
                        {
                            var item = newList[i];
                            for (; j >= 0; j--)
                            {
                                if (item.GetSortPetRuneweight(sortType) < oldList[j].GetSortPetRuneweight(sortType))
                                {
                                    oldList.Insert(j + 1, item);
                                    j = j + 1;
                                    break;
                                }
                                if (j == 0)
                                {//新符文最大
                                    oldList.Insert(0, item);
                                    break;
                                }
                            }
                        }
                    }
                    //空闲的符文
                    IEnumerator<PetRuneInfo> ator = oldList.Where((s) => string.IsNullOrEmpty(s.rune.RunePet)).GetEnumerator();
                    if (ator.MoveNext())
                    {
                        if (runes.Contains(ator.Current))
                        {
                            if (!newBestRuneDic.ContainsKey(ator.Current.petRuneConfig.runetype))
                            {
                                newBestRuneDic.Add(runeType, new Dictionary<int, PetRuneInfo>());
                            }
                            if (!newBestRuneDic[runeType].ContainsKey(sortType))
                                newBestRuneDic[runeType][sortType] = ator.Current;
                        }
                    }
                }
            }
            if (newBestRuneDic.Count > 0)
            {
                NewBestRuneAction?.Invoke(newBestRuneDic);
            }
            //TestLogPetRune();
        }

        public void RemveSortRunes(List<PetRuneInfo> runes)
        {
            newBestRuneDic.Clear();
            Dictionary<int, List<PetRuneInfo>> dic;
            foreach (var item in runes)
            {
                RemoveEquipRuneDic(item);
                if (SortRunes.TryGetValue(item.petRuneConfig.runetype, out dic))
                {
                    for (int i = 0; i < oneKeyRuneMax; i++)
                    {
                        if (string.IsNullOrEmpty(item.rune.RunePet))
                        {
                            IEnumerator<PetRuneInfo> ator = dic[i].Where((it) => string.IsNullOrEmpty(it.rune.RunePet)).GetEnumerator();
                            ator.MoveNext();
                            if (ator.Current == item)
                            {//最好的符文已删除用第二好的符文
                                if (ator.MoveNext())
                                {
                                    if (!newBestRuneDic.ContainsKey(ator.Current.petRuneConfig.runetype))
                                    {
                                        newBestRuneDic.Add(ator.Current.petRuneConfig.runetype, new Dictionary<int, PetRuneInfo>());
                                    }
                                    newBestRuneDic[ator.Current.petRuneConfig.runetype][i] = ator.Current;
                                }
                            }
                        }
                        dic[i].Remove(item);
                    }
                }
            }
            NewBestRuneAction?.Invoke(newBestRuneDic);

        }
        /// <summary>
        /// 符文属性发生变化排序,目前只有升级
        /// </summary>
        /// <param name="rune"></param>
        public void SortRunesByProperty(PetRuneInfo petRuneInfo)
        {
            newBestRuneDic.Clear();
            for (int i = 0; i < oneKeyRuneMax; i++)
            {
                List<PetRuneInfo> oldList = SortRunes[petRuneInfo.petRuneConfig.runetype][i];
                if (oldList.Count == 0 || (oldList.Count == 1 && oldList[0] == petRuneInfo))
                {//当有且只有一个符文时，不做任何排序处理

                }
                else
                {
                    oldList.Remove(petRuneInfo);

                    int middleIndex = oldList.Count / 2;
                    PetRuneInfo firstRune = oldList.First();
                    PetRuneInfo middleRune = oldList[middleIndex];
                    PetRuneInfo lastRune = oldList.Last();

                    long runeNumber = petRuneInfo.GetSortPetRuneweight(i);
                    long firstNumber = firstRune.GetSortPetRuneweight(i);
                    long middleNumber = middleRune.GetSortPetRuneweight(i);
                    long lastNumber = lastRune.GetSortPetRuneweight(i);

                    int startIndex = 0;
                    int endIndex = 0;
                    if (runeNumber >= firstNumber)
                    {//大于最大一个 为最大
                        oldList.Insert(0, petRuneInfo);
                        startIndex = -1;
                    }
                    else
                    {//小于最大一个
                        if (runeNumber >= middleNumber)
                        {//大于中间小于最大
                            startIndex = middleIndex;
                            endIndex = oldList.Count - 1;
                        }
                        else
                        {//小于中间值
                            if (runeNumber >= lastNumber)//小于中间，大于最小
                            {
                                startIndex = 0;
                                endIndex = middleIndex;
                            }
                            else
                            {//小于最小值
                                oldList.Add(petRuneInfo);
                                startIndex = -1;
                            }
                        }
                    }

                    if (startIndex >= 0)
                    {
                        for (int j = endIndex; j >= startIndex; j--)
                        {
                            if (runeNumber < oldList[j].GetSortPetRuneweight(i))
                            {
                                oldList.Insert(j + 1, petRuneInfo);
                                break;
                            }
                            if (j == startIndex)
                            {//符文最大
                                oldList.Insert(startIndex, petRuneInfo);
                                break;
                            }
                        }
                    }
                }
                IEnumerator<PetRuneInfo> ator = oldList.Where((s) => string.IsNullOrEmpty(s.rune.RunePet)).GetEnumerator();
                if (ator.MoveNext())
                {
                    if (petRuneInfo == ator.Current)
                    {
                        if (!newBestRuneDic.ContainsKey(petRuneInfo.petRuneConfig.runetype))
                        {
                            newBestRuneDic.Add(petRuneInfo.petRuneConfig.runetype, new Dictionary<int, PetRuneInfo>());
                        }
                        newBestRuneDic[petRuneInfo.petRuneConfig.runetype][i] = ator.Current;
                    }
                }

            }
            if (newBestRuneDic.Count > 0)
            {
                NewBestRuneAction?.Invoke(newBestRuneDic);
            }
        }
        /// <summary>
        /// 装备符文时触发最优符文（红点）
        /// </summary>
        /// <param name="petRunes"></param>
        public void SortRunesByEquip(List<PetRuneInfo> petRunes)
        {
            newBestRuneDic.Clear();
            foreach (var it in sortRunes)
            {
                foreach (var dic in it.Value)
                {
                    if (dic.Value.Count == 0)
                        continue;
                    List<PetRuneInfo> oldList = dic.Value;
                    IEnumerator<PetRuneInfo> ator = oldList.Where((s) => string.IsNullOrEmpty(s.rune.RunePet)).GetEnumerator();
                    if (ator.MoveNext())
                    {
                        //有新的最好
                        PetRuneInfo oldBest = petRunes.FirstOrDefault((s) => s.GetSortPetRuneweight(dic.Key) > ator.Current.GetSortPetRuneweight(dic.Key));
                        if (oldBest != null)
                        {
                            if (!newBestRuneDic.ContainsKey(ator.Current.petRuneConfig.runetype))
                            {
                                newBestRuneDic.Add(ator.Current.petRuneConfig.runetype, new Dictionary<int, PetRuneInfo>());
                            }
                            if (!newBestRuneDic[ator.Current.petRuneConfig.runetype].ContainsKey(dic.Key))
                            {
                                newBestRuneDic[ator.Current.petRuneConfig.runetype].Add(dic.Key, ator.Current);
                            }
                            else
                            {
                                if (newBestRuneDic[ator.Current.petRuneConfig.runetype][dic.Key].GetSortPetRuneweight(dic.Key) < ator.Current.GetSortPetRuneweight(dic.Key))
                                {
                                    newBestRuneDic[ator.Current.petRuneConfig.runetype][dic.Key] = ator.Current;
                                }
                            }
                        }
                    }
                }
            }
            NewBestRuneAction?.Invoke(newBestRuneDic);

        }
        /// <summary>
        /// 卸载符文时触发最优符文（红点）
        /// </summary>
        /// <param name="petRunes"></param>
        public void SortRunesByUnEquip(List<PetRuneInfo> petRunes)
        {
            newBestRuneDic.Clear();
            foreach (var it in sortRunes)
            {
                foreach (var dic in it.Value)
                {
                    if (dic.Value.Count == 0)
                        continue;
                    List<PetRuneInfo> oldList = dic.Value;
                    IEnumerator<PetRuneInfo> ator = oldList.Where((s) => string.IsNullOrEmpty(s.rune.RunePet)).GetEnumerator();
                    if (ator.MoveNext())
                    {
                        //有新的最好
                        if (petRunes.Contains(ator.Current))
                        {
                            if (!newBestRuneDic.ContainsKey(ator.Current.petRuneConfig.runetype))
                            {
                                newBestRuneDic.Add(ator.Current.petRuneConfig.runetype, new Dictionary<int, PetRuneInfo>());
                            }
                            if (!newBestRuneDic[ator.Current.petRuneConfig.runetype].ContainsKey(dic.Key))
                            {
                                newBestRuneDic[ator.Current.petRuneConfig.runetype].Add(dic.Key, ator.Current);
                            }
                            else
                            {
                                if (newBestRuneDic[ator.Current.petRuneConfig.runetype][dic.Key].GetSortPetRuneweight(dic.Key) < ator.Current.GetSortPetRuneweight(dic.Key))
                                {
                                    newBestRuneDic[ator.Current.petRuneConfig.runetype][dic.Key] = ator.Current;
                                }
                            }
                        }
                    }
                }
            }
            if (newBestRuneDic.Count > 0)
            {
                NewBestRuneAction?.Invoke(newBestRuneDic);
            }
        }
        #endregion

        #region  背包
        public void SetBagPackage(int addPackageNumber, int packageCapacity)
        {
            runeAddPackageNumber = addPackageNumber;
            runePackageCapacity = packageCapacity;
        }

        #endregion

        #region 其他

        private void RuneUpdate(Rune rune)
        {
            var petRune = GetPetRuneByIdx(rune.Id);
            if (petRune != null)
            {
                petRune.UpdateRune(rune);
                SortRunesByProperty(petRune);
            }
        }
        #endregion
    }
}