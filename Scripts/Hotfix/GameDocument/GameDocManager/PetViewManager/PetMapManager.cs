using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 图鉴manager
    /// </summary>
    public partial class PetMapManager : GameDocManagerBase
    {
        /// <summary>
        /// 图鉴更新
        /// </summary>
        public event Action UpdatePetCollectAction;
        /// <summary>
        /// 图鉴升级
        /// </summary>
        public event System.Action CollectionLvlUpAction;
        /// <summary>
        /// 收集经验
        /// </summary>
        public event Action CollectExpAction;

        public Dictionary<int, List<PetCommonData>> PetMaps = new Dictionary<int, List<PetCommonData>>();
        /// <summary>
        /// key: x petcore, y pettype
        /// </summary>
        private Dictionary<Vector2Int, List<PetInfo>> PetMapsByPetCoreAndType = new Dictionary<Vector2Int, List<PetInfo>>();

        //存储宠物图鉴信息
        public Dictionary<string, PetInfo> PetMapDic { get; private set; }

        public bool IsInit => isInit;

        #region 收集相关

        public int CollectedPetCount;
        public List<int> CollectedPets { get => collectedPets; }
        private List<int> collectedPets = new List<int>();
        public List<CollectionPetExp> CollectionPetExps { get; private set; } = new List<CollectionPetExp>();
        public int CollectLvl { get; private set; }
        public int CurExp { get; private set; }

        public List<ArtifactExp> ArtifactExps { get; private set; } = new List<ArtifactExp>();
        public List<LinkExp> LinkExps { get; private set; } = new List<LinkExp>();
        public List<int> UnlockLinks { get; private set; } = new List<int>();
        #endregion

        #region 配置
        public int MaxLvl { get; private set; }
        Dictionary<int, int> accumulativeExpDic = new Dictionary<int, int>();
        public MultiKeyDictionary<Excel.PetCollectLvCfg> PetCollectLvCfg { get; private set; }
        public bool IsMaxLvl => CollectLvl >= MaxLvl;

        List<Excel.PetCollectLvCfg> petCollectLvCfgList;
        public Excel.PetCollectLvCfg GetPetCollectConfigByLvl(int lvl)
        {
            return PetCollectLvCfg["lv"][lvl];
        }
        public Excel.PetCollectLvCfg GetCurrentCollectConfig()
        {
            return GetPetCollectConfigByLvl(CollectLvl);
        }

        private Dictionary<int, PetCoreConfig> m_PetCoreCfg = new Dictionary<int, PetCoreConfig>();
        public List<int> PetcoreIdList = new List<int>();
        Dictionary<int, LinkConfig> m_LinkConfigDic = new Dictionary<int, LinkConfig>();
        public Dictionary<int, LinkConfig> LinkConfigDic => m_LinkConfigDic;
        public List<LinkConfig> LinkCfgList { get; private set; } = new List<LinkConfig>();
        public Dictionary<int, List<LinkConfig>> PetLinkDic { get; } = new Dictionary<int, List<LinkConfig>>();
        #endregion

        #region 基类函数

        protected override void OnInit()
        {
            PetCollectLvCfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetCollectLvCfg>();
            petCollectLvCfgList = PetCollectLvCfg.ToList();
            int accumulativeExp = 0;
            foreach (var item in petCollectLvCfgList)
            {
                accumulativeExpDic.Add(item.lv, accumulativeExp);
                accumulativeExp += item.upexp;
            }
            MaxLvl = petCollectLvCfgList.Last().lv;
            var petCoreCfgs = GameDocument.Instance.ExcelLoader.GetExcelData<PetCoreConfig>();
            foreach (PetCoreConfig item in petCoreCfgs)
            {
                m_PetCoreCfg.Add(item.id, item);
                PetcoreIdList.Add(item.id);
            }
            PetcoreIdList = PetcoreIdList.OrderByDescending((s) => s).ToList();
            var linkcfgs = GameDocument.Instance.ExcelLoader.GetExcelData<LinkConfig>();
            foreach (LinkConfig linkCfg in linkcfgs)
            {
                m_LinkConfigDic.Add(linkCfg.id, linkCfg);
                LinkCfgList.Add(linkCfg);
                foreach (var petId in linkCfg.needpet)
                {
                    if (!PetLinkDic.ContainsKey(petId))
                    {
                        PetLinkDic.Add(petId, new List<LinkConfig>());
                    }
                    PetLinkDic[petId].Add(linkCfg);
                }
            }
        }

        public override void Reset()
        {
            collectedPets.Clear();
            CollectionPetExps.Clear();
            LinkExps.Clear();
            ArtifactExps.Clear();
            CollectLvl = 0;
            isInit = false;
        }
        #endregion
        #region 普通函数
        public void InitSetting()
        {
            InitPetMap();
        }

        private void AddPetMap(UnityEngine.Vector2Int key, PetInfo data)
        {
            if (!PetMapsByPetCoreAndType.ContainsKey(key))
            {
                PetMapsByPetCoreAndType.Add(key, new List<PetInfo>());
            }
            PetMapsByPetCoreAndType[key].Add(data);
        }

        void InitPetMap()
        {
            PetMapDic = new Dictionary<string, PetInfo>();
            PetMaps = new Dictionary<int, List<PetCommonData>>();
            foreach (var petType in Enum.GetValues(typeof(PetType)))
            {
                PetMaps.Add((int)petType, new List<PetCommonData>());
            }
            List<PetBaseProperties> sortList = GameDocument.Instance.PetViewManager.PetBasePropertyList.OrderByDescending(s => s.GetPetMapSortWeight()).ToList();

            for (int i = 0; i < sortList.Count; i++)
            {
                if (sortList[i].showmap == 1)
                {
                    PetInfo data = new PetInfo(sortList[i]);
                    data.SetMap();
                    PetMapDic.Add(data.InsId, data);
                    var pet = new PetCommonData(PetBagPage.Map, data.InsId);
                    PetMaps[(int)PetType.All].Add(pet);
                    PetMaps[data.PetType].Add(pet);
                    var allKey = new Vector2Int(data.PetConfig.petcore, (int)PetType.All);
                    AddPetMap(allKey, data);
                    var key = new Vector2Int(data.PetConfig.petcore, data.PetType);
                    AddPetMap(key, data);

                }
            }
        }
        /// <summary>
        /// 图鉴里是否没有该宠物
        /// </summary>
        /// <param name="fragmentId"></param>
        /// <returns></returns>
        public bool HasNotCollectedPet(int fragmentId)
        {
            PetFragmentConfig config = GameDocument.Instance.PetViewManager.PetDebrisFindById(fragmentId);
            if (config == null)
                return false;
            if (config.petid == 0)
            {
                return false;
            }
            bool isFindPet = collectedPets.FirstOrDefault((it) => it == config.petid) > 0;
            if (isFindPet)
            {
                return false;
            }
            return true;
        }

        public PetInfo FindPetMapByBookId(int petBookId)
        {
            string key = PetInfo.mapPrefix + petBookId;
            if (PetMapDic.ContainsKey(key))
                return PetMapDic[key];
            return null;
        }
        /// <summary>
        /// 获得能够升级的最大等级
        /// </summary>
        /// <returns></returns>
        public int TryGetLvlMaxUp(int currentLvl)
        {
            if (MaxLvl <= currentLvl)
            {
                return currentLvl;
            }
            var current = GetCurrentCollectConfig();
            var accumulativeExp = GetAccumulativeExp(currentLvl, CurExp);
            int lvl = currentLvl;
            for (int i = 0; i < petCollectLvCfgList.Count; i++)
            {
                int lv = petCollectLvCfgList[i].lv;
                if (accumulativeExp >= accumulativeExpDic[lv])
                {
                    lvl = lv;
                }
            }
            return lvl;
        }
        public int GetAccumulativeExp(int lvl, int currentExp = 0)
        {
            if (accumulativeExpDic.ContainsKey(lvl))
            {
                return accumulativeExpDic[lvl] + currentExp;
            }
            Debug.Log($"PetCollectLvCfg里未找到id为：{lvl}的配置");
            return 0;
        }
        public bool TryGetPetCoreConfig(int petCore, out PetCoreConfig config)
        {
            if (m_PetCoreCfg.TryGetValue(petCore, out config))
            {
                return true;
            }
            return false;
        }
        public List<PetInfo> GetPetListByPetCoreAndType(int petcore, int petType)
        {
            Vector2Int key = new Vector2Int(petcore, petType);
            return GetPetListByPetCoreAndType(key);
        }
        public List<PetInfo> GetPetListByPetCoreAndType(Vector2Int key)
        {
            if (PetMapsByPetCoreAndType.ContainsKey(key))
            {
                return PetMapsByPetCoreAndType[key];
            }
            return null;
        }
        public bool TryGetLinkCfg(int id, out LinkConfig config)
        {
            if (m_LinkConfigDic.TryGetValue(id, out config))
            {
                return true;
            }
            return false;
        }

        #endregion

        #region 协议

        public void PetCollectionRequest()
        {
            MessageSendHelper.SendById(MessageId.CS_CollectionInfo);
        }
        bool isInit = false;
        /// <summary>
        /// 图鉴初始化
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_CollectionInfo)]
        public void OnPetCollection(SC_CollectionInfo response)
        {
            isInit = true;
            collectedPets = response.CfgId.ToList();
            CollectionPetExps = response.CollectionExp.ToList();
            ArtifactExps = response.ArtifactExp.ToList();
            LinkExps = response.LinkExp.ToList();
            CollectLvl = response.CollectLv;
            CollectedPetCount = collectedPets.Count;
            CurExp = response.CurExp;
            UnlockLinks = response.CollectedLinkId.ToList();
            UpdatePetCollectAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_CollectionUpdate)]
        public void OnPetCollectionUpdate(SC_CollectionUpdate update)
        {
            foreach (var it in update.NewPetBookIds)
            {
                collectedPets.Add(it);
            }
            CollectedPetCount = update.Collection;
            CurExp = update.CurExp;
            CollectLvl = update.CollectLv;
            foreach (var id in update.LinkIds)
            {
                UnlockLinks.Add(id);
            }
            UpdatePetCollectAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_AddCollectionExp)]
        public void OnUpdatePetCollectionExp(SC_AddCollectionExp update)
        {
            foreach (var item in update.CollectionExp)
            {
                CollectionPetExps.Add(item);
            }
            foreach (var item in update.ArtifactExp)
            {
                var artifactExp = ArtifactExps.FirstOrDefault((s) => s.CfgId == item.CfgId);
                if (artifactExp != null)
                {
                    artifactExp.Exp = item.Exp;
                }
                else
                {
                    ArtifactExps.Add(item);
                }
            }
            foreach (var item in update.LinkExp)
            {
                LinkExps.Add(item);
            }
            UpdatePetCollectAction?.Invoke();
        }
        public async void ReqPetCollectionLvUp()
        {
            var response = await MessageSendHelper.CsCollectionlvup(new CS_CollectionLvUp());
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

                CollectionLvlUpAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        public async void ReqCollectPetCollectionExp(CollectionType collectionType)
        {
            var response = await MessageSendHelper.CsCollectcollectionexp(new CS_CollectCollectionExp() { CollectionType = collectionType });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                switch (collectionType)
                {
                    case CollectionType.CtArtifact:
                        ArtifactExps.Clear();
                        break;
                    case CollectionType.CtLink:
                        LinkExps.Clear();
                        break;
                    case CollectionType.CtPet:
                        CollectionPetExps.Clear();
                        break;
                }




                CollectLvl = response.CollectLv;
                CurExp = response.CurExp;

                CollectExpAction?.Invoke();
                UpdatePetCollectAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        #endregion
    }
}