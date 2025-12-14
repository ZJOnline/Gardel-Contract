using ETHotfix.PetUtils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using Google.Protobuf.Collections;
using Google.Protobuf;

namespace ETHotfix
{
    public enum RarityColorEnum
    {
        Green = 1,
        Blue,
        Purple,
        Orange,
        Red
    }
    public interface IPetAlltemItemDataContext
    {
        PetInfo petinfo { get; }
        int isLoock { get; }
        bool isPetPitchOn { get; set; }
        bool isBgShow { get; }
    }
    public interface IPetItemDataContext
    {
        string Name { get; }
        string PetIdx { get; set; }
        int PetRarity { get; }
        PetInfo PetInfo { get; }
        PetType PetType { get; }

    }
    public class BasePet : IBasePet
    {
        public int Id { get; set; }

        public int Rarity { get; set; }
    }
    public interface IBasePet
    {
        /// <summary>
        /// 配置id
        /// </summary>
        int Id { get; }
        /// <summary>
        /// 品质
        /// </summary>
        int Rarity { get; }
    }
    /// <summary>
    /// 通用数据中的等级
    /// </summary>
    public interface ICommonLevel
    {
        /// <summary>
        /// 等级
        /// </summary>
        int Level { get; }
    }
    /// <summary>
    /// 评级
    /// </summary>
    public interface IBlessLvl
    {
        int BlessLvl { get; }
    }
    public interface IPetDisplay : IBasePet, ICommonLevel
    {
        /// <summary>
        /// 实例id
        /// </summary>
        string InsId { get; }
        /// <summary>
        /// 觉醒总等级
        /// </summary>
        int UpLvl { get; }
        /// <summary>
        /// 战斗力
        /// </summary>
        long Ability { get; }
        /// <summary>
        /// 宠物类型
        /// </summary>
        int PetType { get; }
        /// <summary>
        /// 虚空宝石
        /// </summary>
        int GemCfgId { get; }
        /// <summary>
        /// 宝石Id
        /// </summary>
        string GemId { get; }
        string Name { get; }
        /// <summary>
        /// 配置
        /// </summary>
        PetBaseProperties PetConfig { get; }
        /// <summary>
        /// 各个觉醒属性
        /// </summary>
        Dictionary<int, int> UpPropertys { get; }
        /// <summary>
        /// 包含觉醒等级的名字
        /// </summary>
        string NameWithEvolveLvl { get; }
        bool IsPrepare(int TeamNum);
        /// <summary>
        /// 进化等级
        /// </summary>
        int EvolveLv { get; }

    }
    public interface IPetProperty
    {
        Dictionary<int, long> SumProperty { get; }
    }
    public interface IPetWithProperty : IPetDisplay, IPetProperty
    {
    }
    public class PetInfo : IPetWithProperty
    {
        public Pet petProto;
        private PetBaseProperties petConfig;
        private Dictionary<int, PrepareStateEnum> TeamState = new Dictionary<int, PrepareStateEnum>();
        public PetBaseProperties PetConfig => petConfig;
        public string InsId => petProto.Id;

        public int Id => petConfig.petid;

        public int Level => petProto.PetLvl;

        public int PetType => PetConfig.pettype;

        public int Rarity => petProto.PetRarity;

        public int Class => PetConfig.petclass;

        /// <summary>
        /// 数值模板
        /// </summary>
        public int PropertyModel => PetConfig.propertymodel;



        public long Ability
        {
            get
            {
                if (IsMap || !IsAddExtraBonusFight)//图鉴不需要神器战力加成，背包里的宠物需要神器加成
                {
                    return petProto.Ability;
                }
                else
                {
                    return petProto.Ability + GameDocument.Instance.PlayerManager.ExtraBonusFight;
                }
            }
        }

        public string Name => petConfig != null ? GameDocument.Instance.StrLib[petConfig.petname] : string.Empty;
        /// <summary>
        /// 包含进化等级的名字
        /// </summary>
        public string NameWithEvolveLvl => Name.AddEvolveLvString(EvolveLv).SetPetNameByQuality(Rarity);
        /// <summary>
        /// 包含觉醒等级的名字(不含颜色)
        /// </summary>
        public string NameWithUpLvlWithOutColor => Name.AddEvolveLvString(EvolveLv);
        public int UpLvl => petProto.PetUpLvl;

        public int GemCfgId
        {
            get
            {
                return PetTools.GetPetGemCfgIdByInsId(GemId);
            }
        }

        public string GemId => petProto.GemId;
        public Dictionary<int, int> UpPropertys
        {
            get
            {
                UpdateUpPropertys();
                return upPropertys;
            }
        }
        private Dictionary<int, int> upPropertys = new Dictionary<int, int>();

        public bool IsMap { get; private set; } = false;
        public bool IsAddExtraBonusFight { get; private set; } = true;
        public int EvolveLv => petProto.EvolveLv;

        public PetInfo()
        {

        }
        public void SetCfg(PetBaseProperties config)
        {
            petConfig = config;
        }

        public void UpdateUpPropertys()
        {
            PetAwakeUpCalculator.GetAwakeUpLvlsDic(petProto, upPropertys);
        }

        public void UpdateProto(Pet Proto)
        {
            petProto = Proto;
            UpdateUpPropertys();

        }
        public PetInfo(PetBaseProperties config, int rarity = -1)
        {
            petConfig = config;
            petProto = new Pet();
            petProto.PetUpLvl = 1;
            petProto.PetBookId = petConfig.petid;
            petProto.PetLvl = 1;
            if (rarity != -1)
            {
                petProto.PetRarity = rarity;
            }
            else
            {
                petProto.PetRarity = config.startrarity;
            }
        }
        /// <summary>
        /// 构造服务器的宠物出生数据等级为1，觉醒等级为0，品质为初始品质,进化等级为0
        /// </summary>
        /// <param name="petid"></param>
        /// <param name="bookid"></param>
        public PetInfo(string petid, int bookid, int rarity, int level = 1)
        {
            IsMap = false;
            petProto = new Pet();
            petConfig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(bookid);
            petProto.PetUpLvl = 0;
            petProto.PetLvl = level;
            petProto.PetRarity = rarity;
            petProto.Id = petid;
            petProto.PetBookId = bookid;
            petProto.Awake = new RepeatedField<PetAwake>();
            foreach (var it in GameDocument.Instance.PetViewManager.PetAwakenLogic.MaxAwakeLvlDic)
            {
                if (it.Key.x == 1000)//只放基础属性，不放加成属性
                    continue;
                if (it.Key.y == petConfig.propertymodel)
                {
                    petProto.Awake.Add(new PetAwake() { Type = it.Key.x, Level = 0 });
                }
            }
            UpdateUpPropertys();
            Dictionary<int, double> newPropety = PropertyTool.GetSumPropety(null, PetConfig.petid, petProto.PetLvl, petProto.PetRarity, UpPropertys, GemCfgId, true, false, false);//这里不需要全部属性
            petProto.PetProperty = new PetProperties();
            petProto.PetProperty.Property = new RepeatedField<PetPropertyEntity>();
            foreach (var it in newPropety)
            {
                PetPropertyEntity property = new PetPropertyEntity() { PropertyType = it.Key };
                petProto.PetProperty.Property.Add(property);
                property.PropertyValue = (int)it.Value;
            }
            var addFightNumber = GetAddFihtNumber();
            double ability = FightPowerUtils.GetFightingValue(petConfig.petid, petProto.PetLvl, petProto.PetRarity, petProto.EvolveLv, UpPropertys, null, GemCfgId, false, false, addFightNumber.x, addFightNumber.y);

            petProto.Ability = ((long)ability).ToVirtualAbilityNumber();
        }
        public const string mapPrefix = "map_";
        public void SetMap()
        {
            IsMap = true;
            petProto.PetUpLvl = petConfig.maxuplvl;
            petProto.PetLvl = petConfig.maxrarity.GetPetMaxLvlByRarity();
            petProto.PetRarity = petConfig.maxrarity;
            petProto.Id = mapPrefix + PetConfig.petid;
            petProto.Awake = new RepeatedField<PetAwake>();
            if (GameDocument.Instance.PetViewManager.EvolveAgent.MaxEvolveLvllDic.TryGetValue(petConfig.petid, out int evolveLv))
            {
                petProto.EvolveLv = evolveLv;
            }
            foreach (var it in GameDocument.Instance.PetViewManager.PetAwakenLogic.MaxAwakeLvlDic)
            {
                if (it.Key.y == petConfig.propertymodel)
                {
                    petProto.Awake.Add(new PetAwake() { Type = it.Key.x, Level = it.Value });
                }
            }
            foreach (var it in petProto.Awake)
            {
                var awakeConfig = GameDocument.Instance.PetViewManager.PetAwakenLogic.GetAwakeCfg(it.Type, it.Level, petConfig.propertymodel);
                foreach (var s in awakeConfig.properties)
                {
                    if (s[0] == it.Type)
                    {
                        it.PropertyAddition = s[1];
                    }
                }
            }
            var allAwakeConfig = GameDocument.Instance.PetViewManager.PetAwakenLogic.GetAwakeCfg((int)PetProperty.AllMainProp, petProto.PetUpLvl, petConfig.propertymodel);
            if (allAwakeConfig == null)
            {
                Debug.LogError($"策划大大配置异常 在PetAwakenConfig表中未找到awakeType:{(int)PetProperty.AllMainProp} upLvl:{petProto.PetUpLvl} orientation： {petConfig.propertymodel}");
            }
            else
            {
                foreach (var it in allAwakeConfig.properties)
                {
                    var awake = petProto.Awake.FirstOrDefault((s) => s.Type == it[0]);
                    if (awake != null)
                        awake.PropertyAddition += it[1];
                }
            }
            CalculationAndCreateProperty();
        }
        public PetInfo(Pet Proto)
        {
            var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(Proto.PetBookId);
            if (config != null)
            {
                petProto = Proto;
                petConfig = config;
            }
            PetAwakeUpCalculator.GetAwakeUpLvlsDic(petProto, upPropertys);
        }

        public PetInfo(Pet Proto, PetBaseProperties config)
        {
            petProto = Proto;
            petConfig = config;
            UpdateUpPropertys();
        }
        //设置备战状态
        //几个小队几个状态
        public void SetPrepareState(int TeamNum, PrepareStateEnum stateEnum)
        {
            if (TeamState.ContainsKey(TeamNum))
            {
                TeamState[TeamNum] = stateEnum;
            }
            else
            {
                TeamState.Add(TeamNum, stateEnum);
            }
        }
        public bool IsPrepare(int TeamNum)
        {
            if (TeamState.ContainsKey(TeamNum))
            {
                return TeamState[TeamNum] == PrepareStateEnum.InPrepare;
            }
            return false;
        }
        /// <summary>
        /// 客户端计算属性并且创建没有的字段
        ///  <param name="isUseArtifact">是否使用神器属性</param>
        /// </summary>
        public void CalculationAndCreateProperty()
        {
            UpdateUpPropertys();
            RuneManager runeManager = GameDocument.Instance.RuneManager;
            List<Rune> runes = runeManager.PetRuneInfo.Count > 0 ? runeManager.PetSortRunes.Where((it) => it.rune.RunePet == InsId).Select(it => it.rune).ToList() : null;
            Dictionary<int, double> newPropety = PropertyTool.GetSumPropety(runes, PetConfig.petid, petProto.PetLvl, petProto.PetRarity, UpPropertys, GemCfgId, true, false, false);//这里不需要全部属性
            if (petProto.PetProperty == null)
                petProto.PetProperty = new PetProperties();
            if (petProto.PetProperty.Property == null)
                petProto.PetProperty.Property = new RepeatedField<PetPropertyEntity>();
            foreach (var it in newPropety)
            {
                PetPropertyEntity property = petProto.PetProperty.Property.FirstOrDefault((s) => s.PropertyType == it.Key);
                if (property == null)
                {
                    property = new PetPropertyEntity() { PropertyType = it.Key };
                    petProto.PetProperty.Property.Add(property);
                }
                property.PropertyValue = (int)it.Value;
            }
            int fixAdd = 0;
            int fixLvlAdd = 0;
            if (!IsMap)
            {
                var addFightNumber = GetAddFihtNumber();
                fixAdd = addFightNumber.x;
                fixLvlAdd = addFightNumber.y;
            }
            double ability = FightPowerUtils.GetFightingValue(petConfig.petid, petProto.PetLvl, petProto.PetRarity, petProto.EvolveLv, UpPropertys, runes, GemCfgId, false, false, fixAdd, fixLvlAdd);

            petProto.Ability = ((long)ability).ToVirtualAbilityNumber();
        }
        /// <summary>
        /// 模拟升级
        /// </summary>
        /// <param name="lvl"></param>
        public void SimulationLvl(int lvl)
        {
            petProto.PetLvl = lvl;
            CalculationAndCreateProperty();
        }
        /// <summary>
        /// 将元数据复制到目标数据中
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public void CopyTo(PetInfo target)
        {
            target.petConfig = petConfig;
            if (target.petProto == null)
            {
                target.petProto = new Pet();
            }
            target.IsMap = IsMap;
            target.petProto.PetRarity = Rarity;
            target.petProto.Ability = petProto.Ability;
            target.petProto.CommentCount = petProto.CommentCount;
            target.petProto.Id = petProto.Id;
            target.petProto.OneKeyEquipType = petProto.OneKeyEquipType;
            target.petProto.PetAliveStatus = petProto.PetAliveStatus;
            target.petProto.PetBookId = petProto.PetBookId;
            target.petProto.PetChangeStatus = petProto.PetChangeStatus;
            target.petProto.PetLockStatus = petProto.PetLockStatus;
            target.petProto.PetLvl = petProto.PetLvl;
            target.petProto.PetMineStatus = petProto.PetMineStatus;
            target.petProto.PetMissionStatus = petProto.PetMissionStatus;
            target.petProto.PetTeamStatus = petProto.PetTeamStatus;
            target.petProto.PetUpLvl = petProto.PetUpLvl;
            target.petProto.Source = petProto.Source;
            target.petProto.VoidStoneId = petProto.VoidStoneId;
            target.petProto.GemId = petProto.GemId;
            target.petProto.EvolveLv = petProto.EvolveLv;
            if (target.petProto.Awake == null)
            {
                target.petProto.Awake = new RepeatedField<PetAwake>();
            }
            else
            {
                target.petProto.Awake.Clear();
            }
            foreach (var it in petProto.Awake)
            {
                target.petProto.Awake.Add(new PetAwake() { CurExp = it.CurExp, Level = it.Level, PropertyAddition = it.PropertyAddition, Type = it.Type });
            }
            if (target.petProto.PetProperty == null)
                target.petProto.PetProperty = new PetProperties();
            if (target.petProto.PetProperty.Property == null)
                target.petProto.PetProperty.Property = new RepeatedField<PetPropertyEntity>();

            foreach (var it in target.petProto.PetProperty.Property)
            {//现将目标设置为0，然后赋值
                it.PropertyValue = 0;
            }
            foreach (var it in petProto.PetProperty.Property)
            {
                var property = target.petProto.PetProperty.Property.FirstOrDefault((s) => s.PropertyType == it.PropertyType);
                if (property == null)
                {
                    target.petProto.PetProperty.Property.Add(new PetPropertyEntity() { PropertyType = it.PropertyType, PropertyValue = it.PropertyValue });
                }
                else
                {
                    property.PropertyValue = it.PropertyValue;
                }
            }
            upPropertys.Clear();
            foreach (var it in target.upPropertys)
            {
                upPropertys.Add(it.Key, it.Value);
            }
        }
        Dictionary<int, long> properties = new Dictionary<int, long>();
        /// <summary>
        /// 获得全部属性包含神器
        /// </summary>
        public Dictionary<int, long> SumProperty
        {
            get
            {
                PropertyTool.RestAsAllPropertys(properties);
                foreach (var it in petProto.PetProperty.Property)
                {
                    properties[it.PropertyType] = it.PropertyValue;
                }
                if (IsAddExtraBonusFight)
                {
                    foreach (var it in GameDocument.Instance.PlayerManager.ExtraBonusProperties)
                    {
                        int key = it.Key;
                        //if (!properties.ContainsKey(key))
                        //{
                        //    properties.Add(key, 0);
                        //}
                        properties[key] += (long)it.Value;
                    }
                }
                return properties;
            }
        }


        /// <summary>
        /// 是否加额外战力加成
        /// </summary>
        /// <param name="enable"></param>
        public void SetAddExtraBonusFight(bool enable)
        {
            IsAddExtraBonusFight = enable;
        }

        private Vector2Int GetLinkFightNumber()
        {
            if (EvolveLv <= 0)//没有触发链接条件
                return default;
            int fixAdd = 0;
            int fixLvlAdd = 0;
            //链接战力加成
            var petMapManager = GameDocument.Instance.PetMapManager;
            foreach (var id in petProto.ActiveLink)
            {
                if (petMapManager.TryGetLinkCfg(id, out var cfg))
                {
                    bool isUnLockAll = true;
                    int index = 0;
                    int petIndex = 0;
                    foreach (var petId in cfg.needpet)
                    {
                        if (petId != Id)
                        {
                            bool isUnlock = GameDocument.Instance.PetViewManager.HasPetEvolveLvByBookId(petId);
                            if (!isUnlock)
                            {
                                isUnLockAll = false;
                                break;
                            }
                        }
                        else
                        {
                            petIndex = index;
                        }
                        index++;
                    }
                    if (isUnLockAll)
                    {
                        fixLvlAdd += cfg.lvlfightfactor[petIndex];
                        fixAdd += cfg.fixfight[petIndex];
                    }
                }
            }
            return new Vector2Int(fixAdd, fixLvlAdd);
        }

        /// <summary>
        /// 获取宠物加成战力
        /// </summary>
        /// <returns></returns>
        public Vector2Int GetAddFihtNumber()
        {
            if (IsMap)
                return default;
            return GetLinkFightNumber();

        }
    }

    public class PetLeaveData : IPetAlltemItemDataContext
    {
        public PetInfo petinfo { get; set; }

        public int isLoock { get; set; }

        public bool isPetPitchOn { get; set; }

        public bool isBgShow { get; set; }
    }

    public class PetDebrisInfo
    {
        public ETHotfix.Proto.PetFragment petDebrisProto;
        public Excel.PetFragmentConfig petDebrisConfig;

        public event Action OnPetFragmentCountChanged;
        public PetType PetType { get; private set; }
        public void RaisePetCountChange()
        {
            OnPetFragmentCountChanged?.Invoke();
        }
        public PetDebrisInfo(ETHotfix.Proto.PetFragment Proto, Excel.PetFragmentConfig config)
        {
            petDebrisProto = Proto;
            petDebrisConfig = config;
            PetType = (PetType)config.debristype;
        }
    }

    public class PetDisplay : IPetDisplay
    {
        public PetDisplayInfo disPlayInfo;
        public PetBaseProperties petConfig;
        public string petName;
        int upLvl;
        private Dictionary<int, int> upLvlDic = new Dictionary<int, int>();
        public PetDisplay(PetDisplayInfo disPlayInfo)
        {
            var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(disPlayInfo.PetBookId);
            if (config != null)
            {
                this.disPlayInfo = disPlayInfo;
                petConfig = config;
                petName = GameDocument.Instance.StrLib[petConfig.petname];
            }
        }
        public PetDisplay(int bookId, int Lvl, int rarity, int upLvl = 0, int petEvolveLv = 0, string insId = null, long ability = 0)
        {
            insId = insId == null ? string.Empty : insId;
            PetDisplayInfo disPlayInfo = new PetDisplayInfo
            {
                PetBookId = bookId,
                PetLevel = Lvl,
                PetRarity = rarity,
                PetIdx = insId,
                PetAbility = ability,
                PetEvolveLv = petEvolveLv
            };
            var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(disPlayInfo.PetBookId);
            if (config != null)
            {
                this.disPlayInfo = disPlayInfo;
                petConfig = config;
                petName = GameDocument.Instance.StrLib[petConfig.petname];
            }
            this.upLvl = upLvl;

        }
        public string InsId => disPlayInfo.PetIdx;

        public int Id => disPlayInfo.PetBookId;

        public int Level => disPlayInfo.PetLevel;

        public long Ability => disPlayInfo.PetAbility;

        public int AwakeLevel => 0;

        public int PetType => petConfig.pettype;

        public int Rarity => disPlayInfo.PetRarity;

        public PetBaseProperties PetConfig => petConfig;

        public string Name => petName;

        public int UpLvl => upLvl;

        public int GemCfgId => 0;

        public Dictionary<int, int> UpPropertys => upLvlDic;

        public string GemId => string.Empty;

        public string NameWithEvolveLvl => Name.AddEvolveLvString(EvolveLv).SetPetNameByQuality(Rarity);

        public int EvolveLv => disPlayInfo.PetEvolveLv;

        bool IPetDisplay.IsPrepare(int TeamNum)
        {
            return false;
        }
    }
    /// <summary>
    /// 目前只实现了BattlePetData,pet的构造函数，其他的需要自己添加
    /// </summary>
    public class PetWithPropertyInfo : IPetWithProperty
    {
        public virtual string InsId { get; private set; }

        public virtual int Level { get; private set; }

        public virtual int UpLvl { get; private set; }

        public virtual long Ability { get; private set; }

        public virtual int PetType { get; private set; }

        public virtual int GemCfgId { get; private set; }

        public virtual string GemId { get; private set; }

        public virtual string Name { get; private set; }

        public virtual PetBaseProperties PetConfig { get; private set; }

        public virtual Dictionary<int, int> UpPropertys { get; private set; }

        public virtual int Id { get; private set; }

        public virtual int Rarity { get; private set; }


        public virtual Dictionary<int, long> SumProperty { get => sumProperty; }

        private Dictionary<int, long> sumProperty;
        public string NameWithEvolveLvl => Name.AddEvolveLvString(EvolveLv).SetPetNameByQuality(Rarity);

        public int EvolveLv { get; private set; }

        public virtual bool IsPrepare(int TeamNum)
        {
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="petGemId"></param>
        public PetWithPropertyInfo(BattlePetData data, int petGemId = 0)
        {
            var sumProperty = new Dictionary<int, long>();
            for (int i = 0; i < data.PropDict.Keys.Count; i++)
            {
                sumProperty.Add((int)data.PropDict.Keys[i], data.PropDict.Values[i]);
            }
            SetData(data.PetId, data.PetLevel, data.Awake, data.Ability, petGemId, data.PetCfgId, data.PetRarity, data.EvolveLv, sumProperty);
        }
        public PetWithPropertyInfo(Pet data, int petGemId = 0)
        {
            var sumProperty = new Dictionary<int, long>();
            foreach (var item in data.PetProperty.Property)
            {
                sumProperty.Add(item.PropertyType, item.PropertyValue);
            }
            SetData(data.Id, data.PetLvl, data.PetUpLvl, data.Ability, petGemId, data.PetBookId, data.PetRarity, data.EvolveLv, sumProperty);
        }
        public PetWithPropertyInfo()
        {

        }
        public void SetCfgById(int cfgId)
        {
            var monsterCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterConfig>()["id"][cfgId];
            PetConfig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(monsterCfg.petcfgid);
            if (PetConfig != null)
            {
                PetType = PetConfig.pettype;
                Name = GameDocument.Instance.StrLib[PetConfig.petname];
                Id = PetConfig.petid;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="petLevel"></param>
        /// <param name="upLvl"></param>
        /// <param name="ability"></param>
        /// <param name="gemCfgId"></param>
        /// <param name="petcfgid"></param>
        /// <param name="petRarity"></param>
        /// <param name="sumProperty">属性</param>
        public void SetData(string petId, int petLevel, int upLvl, long ability, int gemCfgId, int petcfgid, int petRarity, int petEvolveLv, Dictionary<int, long> sumProperty)
        {
            InsId = petId;
            Level = petLevel;
            UpLvl = upLvl;
            Ability = ability;
            GemCfgId = gemCfgId;
            EvolveLv = petEvolveLv;
            if (gemCfgId > 0)
            {
                GemId = gemCfgId.ToString();
            }
            else
            {
                GemId = string.Empty;
            }
            SetCfgById(petcfgid);
            Rarity = petRarity;
            this.sumProperty = sumProperty;
        }
    }
    /// <summary>
    /// 宠物通用数据 包含碎片，宠物，图鉴
    /// </summary>
    public class PetCommonData
    {
        public PetBagPage BagPageType { get; }
        public string insId;
        public PetType PetType
        {
            get
            {
                switch (BagPageType)
                {
                    case PetBagPage.PetBag:
                        return (PetType)GetPetInfo().PetType;
                    case PetBagPage.Map:
                        return (PetType)GetPetInfo().PetType;
                    case PetBagPage.Debris:
                        return (PetType)GetPetDebrisInfo().PetType;
                }
                return default;
            }
        }
        public PetCommonData(PetBagPage petBagPage, string insIndex)
        {
            BagPageType = petBagPage;
            this.insId = insIndex;
        }
        public PetDebrisInfo GetPetDebrisInfo()
        {
            return GameDocument.Instance.PetViewManager.GetPetbrisInfo(insId);
        }
        public PetInfo GetPetInfo()
        {
            PetInfo info = null;
            switch (BagPageType)
            {
                case PetBagPage.PetBag:
                    GameDocument.Instance.PetViewManager.PetDataInfoDic.TryGetValue(insId, out info);
                    break;
                case PetBagPage.Map:
                    GameDocument.Instance.PetMapManager.PetMapDic.TryGetValue(insId, out info);
                    break;
            }
            return info;
        }
    }

    public struct LevelData : ICommonLevel
    {
        public int Level { get; set; }
    }
}