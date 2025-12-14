using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public struct RarityGemType
    {
        public int rarity;
        public int gemType;

        public override bool Equals(object obj)
        {
            if (obj is RarityGemType rarityGemType)
            {
                return rarity == rarityGemType.rarity && gemType == rarityGemType.gemType;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return new UnityEngine.Vector2Int { x = rarity, y = gemType }.GetHashCode();
        }
    }

    public struct RarityStar
    {
        public int rarity;
        public int star;

        public override bool Equals(object obj)
        {
            if (obj is RarityStar rarityStar)
            {
                return rarity == rarityStar.rarity && star == rarityStar.star;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return new UnityEngine.Vector2Int { x = rarity, y = star }.GetHashCode();
        }
    }

    public struct RarityGemTypeStar
    {
        public int rarity;
        public int gemType;
        public int star;

        public override bool Equals(object obj)
        {
            if (obj is RarityGemTypeStar gemTypeStar)
            {
                return rarity == gemTypeStar.rarity && gemType == gemTypeStar.gemType && star == gemTypeStar.star;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return new UnityEngine.Vector3Int { x = rarity, y = gemType, z = star }.GetHashCode();
        }
    }
    public class PetGemInfoExtraParameter
    {
        public bool isTemp;
        public bool isShowStart;
    }

    public class InscriptionSlot
    {
        private int index;
        private string guid;
        private int currLv;
        private int needLv;
        private int tipsId;

        public int Index { get => index; }
        public string InsId { get => guid; }
        public bool IsOpen { get => currLv >= needLv; }
        public string Tips
        {
            get
            {
                if (currLv >= needLv && string.IsNullOrEmpty(guid))
                {
                    return GameDocument.Instance.StrLib[2655];
                }
                else if (currLv < needLv)
                {
                    return string.Format(GameDocument.Instance.StrLib[2654], needLv);
                }
                return string.Empty;
            }
        }

        public InscriptionSlot(string sGuid, int iIndex, int iCurrLv, int iNeedLv)
        {
            guid = sGuid;
            index = iIndex;
            currLv = iCurrLv;
            needLv = iNeedLv;
        }
    }

    public class PetGemInfo
    {
        public Gem gem;
        public PetGemConfig petGemConfig;
        public PetGemConfigAdvance AdvancesConfig;
        private string name = string.Empty;
        private string icon = string.Empty;
        private string desc = string.Empty;
        private List<List<int>> uplvconsume;
        private List<List<int>> gemsale;

        public PetGemConfig CopypetGemConfig;
        private List<string> inscriptionIds;

        private List<InscriptionSlot> inscriptionSlots;
        public PetGemInfo(Gem scGem)
        {
            init(scGem);
        }

        private void init(Gem scGem)
        {
            petGemConfig = GameDocument.Instance.PetGemManager.FindPetGemConfigById(scGem.GemConfigId);
            CopypetGemConfig = petGemConfig;
            gem = scGem;
            var config = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{petGemConfig.rarity}{petGemConfig.gemtype}");
            if (config != null)
            {
                name = GameDocument.Instance.StrLib[config.name];
                icon = config.icon;
                desc = GameDocument.Instance.StrLib[config.desc]; ;
            }
            else
            {
                name = string.Empty;
                icon = string.Empty;
            }
            var levelconfig = GameDocument.Instance.PetGemManager.FindPetGemLevelConfigByLevelCost(petGemConfig.lv);
            if (levelconfig != null)
            {
                uplvconsume = levelconfig.uplvconsume;
                gemsale = levelconfig.gemsale;
            }
            else
            {
                uplvconsume = new List<List<int>>();
                gemsale = new List<List<int>>();

            }
            var advancesConfig = GameDocument.Instance.PetGemManager.FindPetGemConfigAdvancesConfigByStar($"{petGemConfig.rarity}{petGemConfig.gemtype}{petGemConfig.star}");
            if (advancesConfig != null)
            {
                AdvancesConfig = advancesConfig;
            }

            if (InscriptionSlots == null)
            {
                inscriptionSlots = new List<InscriptionSlot>();
            }
            inscriptionSlots.Clear();
            for (int i = 0; i < GameDocument.Instance.GameConfig.inscriptionopenlv.Count; i++)
            {
                var openLv = GameDocument.Instance.GameConfig.inscriptionopenlv[i];
                string guid = string.Empty;
                if (scGem.InscriptionId.Count > i)
                {
                    guid = scGem.InscriptionId[i];
                }
                inscriptionSlots.Add(new InscriptionSlot(guid, i, petGemConfig.lv, openLv));
            }
        }

        public void Update(Gem scGem)
        {
            init(scGem);
        }

        public void SimulationUpLvl()
        {
            var nextConfig = GameDocument.Instance.PetGemManager.FindPetGemNextLevel(CopypetGemConfig, false);
            if (nextConfig != null)
            {
                CopypetGemConfig = nextConfig;
            }
        }
        public void SetInscriptionSlots(List<InscriptionSlot> slots) 
        {
            inscriptionSlots = slots;
        }

        public void RestSimulationUp()
        {
            CopypetGemConfig = petGemConfig;
        }

        public int ConfigID => petGemConfig != null ? petGemConfig.id : 0;
        public int Level => petGemConfig != null ? petGemConfig.lv : 0;
        public int GemType => petGemConfig != null ? petGemConfig.gemtype : 0;
        public string Name => Level>0?$"{name}+{Level}": name;
        public string Desc => desc;
        public string Icon => icon;
        public string Id => gem != null ? gem.Id : string.Empty;
        public string GemPet => gem != null ? gem.GemPet : string.Empty;
        public int Rarity => petGemConfig != null ? petGemConfig.rarity : 0;
        public int Star => petGemConfig != null ? petGemConfig.star : 0;
        public List<List<int>> Uplvconsume => uplvconsume;
        public List<List<int>> Gemsale => gemsale;
        public List<InscriptionSlot> InscriptionSlots { get => inscriptionSlots; }

        public bool isNewGet;
    }
    public class PetGemManager : GameDocManagerBase
    {
        public event Action<string, string> OnPetGemEquip;
        public event Action<string, string> OnPetGemUnEuip;
        public event Action<List<PetGemInfo>> OnPetGemAdd;
        public event Action<List<PetGemInfo>> OnPetGemRemove;
        public delegate void OnPetGemPackageInitHandle();
        public event OnPetGemPackageInitHandle OnPetGemPackageInit;

        public delegate void OnPetGemUpDateHandle();
        public event OnPetGemUpDateHandle OnPetGemUpDate;

        public delegate void OnPetGemSaleHandle();
        public event OnPetGemSaleHandle OnPetGemSaleUpDate;

        public delegate void OnPetGemStarHandle();
        public event OnPetGemStarHandle OnPetGemStarUpDate;

        public delegate void OnPetGemNewStatusHandle();
        public event OnPetGemNewStatusHandle OnPetGemNewStatusUpDate;

        public event Action<int> PetGemLockChange;
        public int GemPackageCapacity { get => gemPackageCapacity; }
        private MultiKeyDictionary<Excel.PetGemConfig> PetGemsConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetGemConfig>();
        private MultiKeyDictionary<Excel.PetGemConfigAdvance> PetGemConfigAdvances => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetGemConfigAdvance>();
        private MultiKeyDictionary<Excel.PetGemConfigLeve> PetGemConfigLeves => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetGemConfigLeve>();
        private MultiKeyDictionary<Excel.PetGemNameIconConfig> PetGemNameIconConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetGemNameIconConfig>();
        public bool IsInitPackage { get; private set; }
        /// <summary>容量 </summary>
        private int gemPackageCapacity;
        /// <summary> 扩容次数 </summary>
        private int gemAddPackageNumber;

        public Dictionary<string, PetGemInfo> PetGemInfoDic = new Dictionary<string, PetGemInfo>();
        public List<PetGemInfo> PetGemInfoList { get => PetGemInfoDic.Values.ToList(); }

        public List<PetGemInfo> PetGemInfoDescendingSort
        {
            get
            {
                return PetGemInfoDic.Values.OrderByDescending(s => s.Rarity * 100000 + s.Star * 10000 + s.Level * 1000 + (string.IsNullOrEmpty(s.GemPet) ? 0 : 100) + s.GemType).ToList();
            }
        }
        public PetGemConfig FindPetGemConfigById(int id)
        {
            return PetGemsConfigs["id"][id];
        }

        public PetGemNameIconConfig FindPetGemNameIconByRarityGemType(string rarityGemType)
        {
            return PetGemNameIconConfigs["id"][rarityGemType];
        }

        public PetGemConfigLeve FindPetGemLevelConfigByLevelCost(int level)
        {
            return PetGemConfigLeves["lv"][level];
        }

        public PetGemConfigAdvance FindPetGemConfigAdvancesConfigByStar(string rarityGemTypeStar)
        {
            return PetGemConfigAdvances["id"][rarityGemTypeStar];
        }


        public Dictionary<RarityGemType, List<PetGemConfig>> RarityGemTypeDicConfig = new Dictionary<RarityGemType, List<PetGemConfig>>();

        public Dictionary<RarityGemTypeStar, List<PetGemConfig>> RarityGemTypeStarDicConfig = new Dictionary<RarityGemTypeStar, List<PetGemConfig>>();

        public Dictionary<RarityStar, List<PetGemConfig>> RarityStarDicConfig = new Dictionary<RarityStar, List<PetGemConfig>>();

        /// <summary> 已经拥有宝石 key是品质、星级 </summary>
        public Dictionary<RarityStar, List<PetGemInfo>> OwnRarityStarDic = new Dictionary<RarityStar, List<PetGemInfo>>();


        public Dictionary<string, bool> RedStatusDis = new Dictionary<string, bool>();

        public static int MaxStar = 5;
        public static int MaxRarity = 5;
        public static int InitLevel = 0;
        protected override void OnInit()
        {
            foreach (PetGemConfig item in PetGemsConfigs)
            {
                var key = new RarityGemType() { rarity = item.rarity, gemType = item.gemtype };
                if (!RarityGemTypeDicConfig.ContainsKey(key))
                {
                    RarityGemTypeDicConfig[key] = new List<PetGemConfig>();
                    RarityGemTypeDicConfig[key].Add(item);
                }
                var key2 = new RarityGemTypeStar() { rarity = item.rarity, gemType = item.gemtype, star = item.star };
                if (!RarityGemTypeStarDicConfig.ContainsKey(key2))
                {
                    RarityGemTypeStarDicConfig[key2] = new List<PetGemConfig>();
                }
                RarityGemTypeStarDicConfig[key2].Add(item);

                var key3 = new RarityStar() { rarity = item.rarity, star = item.star };
                if (!RarityStarDicConfig.ContainsKey(key3))
                {
                    RarityStarDicConfig[key3] = new List<PetGemConfig>();
                }
                RarityStarDicConfig[key3].Add(item);
            }
        }

        public bool OneKeyStartFlage()
        {
            bool flage = false;
            foreach (var item in RedStatusDis)
            {
                if (item.Value)
                {
                    if (PetGemInfoDic.ContainsKey(item.Key))
                    {
                        if (PetGemInfoDic[item.Key].Level == InitLevel && string.IsNullOrEmpty(PetGemInfoDic[item.Key].GemPet))
                        {
                            return true;
                        }
                    }
                }
            }
            return flage;
        }

        public PetGemConfig FindPetGemNextLevel(PetGemConfig config, bool isFindNextStar = true)
        {
            var key = new RarityGemTypeStar() { rarity = config.rarity, gemType = config.gemtype, star = config.star };
            PetGemConfig nextConfig = null;
            if (RarityGemTypeStarDicConfig.ContainsKey(key))
            {
                foreach (var item in RarityGemTypeStarDicConfig[key])
                {
                    if (config.lv != config.maxlv)
                    {
                        if (item.lv == config.lv + 1)
                        {
                            nextConfig = item;
                            break;
                        }
                    }
                }
            }
            //当前星级满级后提示下一个星级的第一级
            if (isFindNextStar && nextConfig == null)
            {
                var key2 = new RarityGemTypeStar() { rarity = config.rarity, gemType = config.gemtype, star = config.star + 1 };
                if (RarityGemTypeStarDicConfig.ContainsKey(key2))
                {
                    foreach (var item in RarityGemTypeStarDicConfig[key2])
                    {
                        if (item.lv == config.lv)
                        {
                            nextConfig = item;
                            break;
                        }
                    }
                }
            }
            return nextConfig;
        }

        public PetGemConfig FindPetGemConfigByRarityStar(int rarity, int star)
        {
            var key3 = new RarityStar() { rarity = rarity, star = star };
            if (RarityStarDicConfig.ContainsKey(key3))
            {
                if (RarityStarDicConfig[key3].Count > 0)
                {
                    return RarityStarDicConfig[key3][0];
                }
            }
            return null;
        }


        public bool JudgmentUpLevel(PetGemInfo petGem)
        {
            if (petGem != null)
            {
                if (petGem.Level < petGem.petGemConfig.maxlv)
                {
                    bool isConditon = true;
                    foreach (var item in petGem.Uplvconsume)
                    {
                        if (!ResUtil.EnoughRes(item))
                        {
                            isConditon = false;
                            break;
                        }
                    }
                    return isConditon;
                }

            }
            return false;
        }

        public bool NotEquippedGem()
        {
            foreach (var item in PetGemInfoDic)
            {
                if (string.IsNullOrEmpty(item.Value.GemPet))
                {
                    return true;
                }
            }
            return false;
        }


        public Dictionary<RarityStar, bool> UpStarRed = new Dictionary<RarityStar, bool>();
        public bool JudgmentUpStar(PetGemInfo petGem)
        {
            if (petGem != null&& GameDoc.PlayerManager.PlayerLv >= petGem.petGemConfig.advanceneedplayerlv)
            {
                var key = new RarityStar() { rarity = petGem.Rarity, star = petGem.Star };
                if (!UpStarRed.ContainsKey(key))
                {
                    if (petGem.Star < MaxStar || petGem.Rarity < MaxRarity)
                    {
                        //宝石消耗的宝石是否足够
                        bool isMaterialsConditon = true;
                        foreach (var item in petGem.AdvancesConfig.advancegemconsume)
                        {
                            if (item.Count == 2)
                            {
                                var OwnMaterials = GetOwnOnePetGemByRarityStar(item[0], item[1]);
                                if (OwnMaterials == null)
                                {
                                    isMaterialsConditon = false;
                                    break;
                                }
                                else
                                {
                                    var materialsCount = 0;
                                    foreach (var materialsItem in OwnMaterials)
                                    {
                                        if (materialsItem.Id != petGem.Id)
                                        {
                                            materialsCount++;
                                        }
                                    }
                                    if (materialsCount == 0)
                                    {
                                        isMaterialsConditon = false;
                                        break;
                                    }
                                }
                            }
                        }

                        //消耗的资源是否足够
                        bool isConditon = true;
                        foreach (var item in petGem.AdvancesConfig.advancesourceconsume)
                        {
                            if (!ResUtil.EnoughRes(item))
                            {
                                isConditon = false;
                                break;
                            }
                        }
                        UpStarRed[key] = isMaterialsConditon && isConditon;
                        return isMaterialsConditon && isConditon;
                    }
                    else
                    {
                        return false;
                    }

                }
                else
                {
                    return UpStarRed[key];
                }

            }
            return false;
        }

        public List<PetGemInfo> GetOwnOnePetGemByRarityStar(int rarity, int star)
        {
            var key = new RarityStar() { rarity = rarity, star = star };
            if (OwnRarityStarDic.TryGetValue(key, out List<PetGemInfo> list))
            {
                //if (OwnRarityStarDic[key].Count > 0)
                //{
                //var a= OwnRarityStarDic[key].OrderBy(s => s.Rarity * 1000 + s.Star * 100 + s.Level * 10);
                // return OwnRarityStarDic[key].Where(s => s.Level == 1 && s.Id != petGemId);
                return list;
                //}
            }
            return new List<PetGemInfo>();
        }

        public PetGemConfig FindPetGemConfigByRarityStarNext(int rarity, int star, int gemtype, int level)
        {
            if (star + 1 <= MaxStar)
            {
                var key3 = new RarityStar() { rarity = rarity, star = star + 1 };
                if (RarityStarDicConfig.ContainsKey(key3))
                {
                    if (RarityStarDicConfig[key3].Count > 0)
                    {
                        foreach (var item in RarityStarDicConfig[key3])
                        {
                            if (item.gemtype == gemtype && item.lv == level)
                            {
                                return item;
                            }
                        }
                    }
                }
            }

            if (rarity + 1 <= MaxRarity)
            {
                return FindPetGemConfigByRarityStarNext(rarity + 1,0, gemtype, level);
            }

            return null;
        }

        public List<PetGemConfig> GetRarityGemType(PetGemConfig config)
        {
            List<PetGemConfig> next = new List<PetGemConfig>();
            foreach (var item in RarityGemTypeDicConfig.Keys)
            {
                if (item.rarity > config.rarity && item.gemType == config.gemtype)
                {
                    if (RarityGemTypeDicConfig[item].Count > 0)
                    {
                        next.Add(RarityGemTypeDicConfig[item][0]);
                    }
                }
            }
            return next;
        }

        public override void Reset()
        {
            PetGemInfoDic.Clear();
            OwnRarityStarDic.Clear();
            RedStatusDis.Clear();
            IsInitPackage = false;
        }

        public void TryPetGemBagInit()
        {
            //if (IsInitPackage)
            //{//有数据了就不向服务器请求了
            //    OnPetGemPackageInit?.Invoke();
            //    return;
            //}
            PetGemInfoDic.Clear();
            RedStatusDis.Clear();
            OwnRarityStarDic.Clear();
            MessageSendHelper.Send(new CS_PetGemBagInit());

        }

        public void RestNewGet()
        {
            foreach (var itemData in PetGemInfoDic.Values)
            {
                itemData.isNewGet = false;
            }
            OnPetGemNewStatusUpDate?.Invoke();
        }

        [MessageHandler(MessageId.SC_PetGemBagInit)]
        private void SC_PetGemBagInit(SC_PetGemBagInit respones)
        {
            if (respones.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

                foreach (var item in respones.Gem)
                {
                    var petGemInfo = new PetGemInfo(item);
                    if (!PetGemInfoDic.ContainsKey(petGemInfo.gem.Id))
                    {
                        PetGemInfoDic.Add(petGemInfo.gem.Id, petGemInfo);

                        var tempKey = new RarityStar() { rarity = petGemInfo.Rarity, star = petGemInfo.Star };
                        if (!OwnRarityStarDic.ContainsKey(tempKey))
                        {
                            OwnRarityStarDic[tempKey] = new List<PetGemInfo>();
                        }
                        OwnRarityStarDic[tempKey].Add(petGemInfo);
                    }
                    else
                    {
                        Debug.Log($"{petGemInfo.gem.Id}已存在");
                    }

                }
                gemAddPackageNumber = respones.EnlargeTime;
                gemPackageCapacity = respones.Capacity;

                if (respones.PageNum == respones.TotalPage)
                {
                    OnPetGemPackageInit?.Invoke();
                    IsInitPackage = true;
                }
            }
            else
            {
                IsInitPackage = true;
            }

        }


        public async void PetGemEquip(string petId, string GemId, Action action = null)
        {
            var response = await MessageSendHelper.CsPetgemequip(new CS_PetGemEquip()
            {
                PetId = petId,
                GemId = GemId,
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (PetGemInfoDic.ContainsKey(GemId))
                {
                    OnPetGemEquip?.Invoke(response.PetId, response.EquipGemId);
                    action?.Invoke();
                }
                AudioManager.PlaySound(32);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        public async void PetGemUnEquip(string GemId, Action action)
        {
            var response = await MessageSendHelper.CsPetgemunequip(new CS_PetGemUnEquip()
            {
                GemId = GemId
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var PetId = string.Empty;
                if (PetGemInfoDic.ContainsKey(response.GemId))
                {
                    var gemInfo = PetGemInfoDic[response.GemId];
                    PetId = gemInfo.gem.GemPet;
                    gemInfo.gem.GemPet = string.Empty;
                    OnPetGemUnEuip?.Invoke(PetId, response.GemId);
                    action?.Invoke();
                }
                AudioManager.PlaySound(33);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }


        public async void PetGemLevelUp(string GemId, int upLv)
        {
            var response = await MessageSendHelper.CsPetgemlvlup(new CS_PetGemLvlUp()
            {
                UpGemId = GemId,
                UpLvNum = upLv
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var PetId = string.Empty;

                // OnPetGemUnEuip?.Invoke(PetId, response.EquipGemId);
            }
            else
            {
                if (PetGemInfoDic.ContainsKey(GemId))
                {
                    PetGemInfoDic[GemId].RestSimulationUp();
                }
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }

        /// <summary>
        /// 还原
        /// </summary>
        /// <param name="gemId"></param>
        public async void PetGemSale(RepeatedField<string> gemId)
        {
            var response = await MessageSendHelper.CsPetgemsale(new CS_PetGemSale()
            {
                Ids = gemId
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetGemSaleUpDate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }
        //出售
        public async void PetGemSell(List<string> gemId)
        {
            var response = await MessageSendHelper.CsPetgemsell(new CS_PetGemSell()
            {
                Ids = new RepeatedField<string>() { gemId }

            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetGemSaleUpDate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }

        public async void PetGemLockStatus(string gemId, int status)
        {
            var response = await MessageSendHelper.CsPetgemlockstatus(new CS_PetGemLockStatus()
            {
                GemId = gemId,
                LockStatus = status
            });

            if (PetGemInfoDic.ContainsKey(gemId))
            {
                PetGemInfoDic[gemId].gem.GemLockStatus = status;
            }
            PetGemLockChange?.Invoke(status);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }
        public async void PetGemStarUp(string gemId, List<string> materialsList)
        {
            RepeatedField<GemStarUp> aaa = new RepeatedField<GemStarUp>();

            aaa.Add(new GemStarUp() { UpGemId = gemId, MaterialGem = new RepeatedField<string>() { materialsList } });

            var response = await MessageSendHelper.CsPetgemstarup(new CS_PetGemStarUp()
            {
                Gem = aaa
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetGemStarUpDate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }

        }
        public async void PetGemOneKeyStarUp(RepeatedField<GemStarUp> gemStarUps)
        {
            var response = await MessageSendHelper.CsPetgemstarup(new CS_PetGemStarUp()
            {
                Gem = gemStarUps
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetGemStarUpDate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        [MessageHandler(MessageId.SC_PetGemGet)]
        private void SC_PetGemGet(SC_PetGemGet respones)
        {
            if (respones.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var list = new List<PetGemInfo>();
                foreach (var item in respones.Gem)
                {
                    var petGemInfo = new PetGemInfo(item);
                    petGemInfo.isNewGet = true;
                    if (!PetGemInfoDic.ContainsKey(petGemInfo.gem.Id))
                    {
                        PetGemInfoDic.Add(petGemInfo.gem.Id, petGemInfo);
                        var tempKey = new RarityStar() { rarity = petGemInfo.Rarity, star = petGemInfo.Star };
                        if (!OwnRarityStarDic.ContainsKey(tempKey))
                        {
                            OwnRarityStarDic[tempKey] = new List<PetGemInfo>();
                        }
                        OwnRarityStarDic[tempKey].Add(petGemInfo);
                    }
                    list.Add(petGemInfo);
                }
                if (respones.Finish == 1)
                {
                    OnPetGemAdd?.Invoke(list);
                }
            }
            else
            {
                TipsView.ShowTipsView(respones.Result.RetCode_, respones.Result.Params);
            }
        }

        [MessageHandler(MessageId.SC_PetGemRemove)]
        private void SC_PetGemRemove(SC_PetGemRemove respones)
        {
            if (respones.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var list = new List<PetGemInfo>();
                foreach (var item in respones.RemoveId)
                {
                    if (PetGemInfoDic.TryGetValue(item, out PetGemInfo removePetGem))
                    {
                        list.Add(removePetGem);
                        var tempKey = new RarityStar() { rarity = removePetGem.Rarity, star = removePetGem.Star };
                        if (OwnRarityStarDic.ContainsKey(tempKey))
                        {
                            var rrr = OwnRarityStarDic[tempKey].FirstOrDefault(s => s.Id == removePetGem.Id);
                            if (rrr != null)
                            {
                                OwnRarityStarDic[tempKey].Remove(rrr);
                            }
                        }
                        PetGemInfoDic.Remove(item);
                    }
                }
                OnPetGemRemove?.Invoke(list);
            }
            else
            {
                TipsView.ShowTipsView(respones.Result.RetCode_, respones.Result.Params);
            }
        }

        [MessageHandler(MessageId.SC_PetGemUpdate)]
        private void SC_PetGemUpdate(SC_PetGemUpdate respones)
        {
            if (respones.GemUpdate != null)
            {
                foreach (var item in respones.GemUpdate)
                {
                    if (PetGemInfoDic.ContainsKey(item.Id))
                    {
                        ///记录旧的品质 星级
                        var oldRarity = PetGemInfoDic[item.Id].Rarity;
                        var oldStar = PetGemInfoDic[item.Id].Star;

                        //更新数据
                        PetGemInfoDic[item.Id].Update(item);

                        var CurPetGemInfo = PetGemInfoDic[item.Id];
                        //星级 或者品质改变了
                        if (CurPetGemInfo.Rarity != oldRarity || CurPetGemInfo.Star != oldStar)
                        {
                            var OldKey = new RarityStar() { rarity = oldRarity, star = oldStar };
                            //先把之前品质星级的dic移除
                            if (OwnRarityStarDic.ContainsKey(OldKey))
                            {
                                var tempPetInfo = OwnRarityStarDic[OldKey].FirstOrDefault(s => s.Id == CurPetGemInfo.Id);
                                if (tempPetInfo != null)
                                {
                                    OwnRarityStarDic[OldKey].Remove(tempPetInfo);
                                }
                            }
                            //然后添加新的品质星级的dic
                            var newKey = new RarityStar() { rarity = CurPetGemInfo.Rarity, star = CurPetGemInfo.Star };
                            if (!OwnRarityStarDic.ContainsKey(newKey))
                            {
                                OwnRarityStarDic[newKey] = new List<PetGemInfo>();
                            }
                            OwnRarityStarDic[newKey].Add(CurPetGemInfo);
                        }
                    }
                }
                OnPetGemUpDate?.Invoke();

            }
        }
    }
}
