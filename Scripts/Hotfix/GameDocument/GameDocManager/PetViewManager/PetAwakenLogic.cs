using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public class PetAwakenLogic
    {

        //宠物觉醒
        public delegate void OnPetAwakenUpdateHandle(int petUpLvl, string id);
        public event OnPetAwakenUpdateHandle OnPetAwakenUpdate;

        //宠物觉醒是否成功
        public delegate void OnPetAwakenFailingHandle(bool isSucceeds);
        public OnPetAwakenFailingHandle OnPetAwaken;


        public Dictionary<Vector3Int, PetAwakenConfig> PetAwakeUpProperties { get => petAwakeUpProperties; }
        private Dictionary<Vector3Int, PetAwakenConfig> petAwakeUpProperties;
        private MultiKeyDictionary<PetAwakenConfig> PetLvlUpPropertiesConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetAwakenConfig>();
        private MultiKeyDictionary<ItemPetAwakeExpConfig> ItemPetAwakeExpConfigs => itemPetAwakeExpConfigs;
        private MultiKeyDictionary<ItemPetAwakeExpConfig> itemPetAwakeExpConfigs;
        private Dictionary<int, List<ItemPetAwakeExpConfig>> ItemPetAwakeExpTypeDic = new Dictionary<int, List<ItemPetAwakeExpConfig>>();
        public HashSet<int> PetAwakeItemIds = new HashSet<int>();

        public Dictionary<Vector2Int, int> MaxAwakeLvlDic = new Dictionary<Vector2Int, int>();
        PetViewManager petViewManager;
        /// <summary>
        /// 一共有几个类型
        /// </summary>
        public const int SumAwakeType = 3;
        public void Init(PetViewManager host)
        {
            petViewManager = host;
            petAwakeUpProperties = new Dictionary<Vector3Int, PetAwakenConfig>();
            InitAwakenCfg();
        }

        /// <summary>
        /// 初始化觉醒配置
        /// </summary>
        /// <returns></returns>
        public void InitAwakenCfg()
        {
            petAwakeUpProperties.Clear();
            MaxAwakeLvlDic.Clear();

            var list = PetLvlUpPropertiesConfig.ToList();
            foreach (var data in list)
            {
                var key = new Vector3Int() { x = data.awaketype, y = data.orientation, z = data.uplvl };
                Vector2Int item = new Vector2Int() { x = data.awaketype, y = data.orientation };
                if (!MaxAwakeLvlDic.ContainsKey(item))
                {
                    MaxAwakeLvlDic.Add(item, data.uplvl);
                }
                if (MaxAwakeLvlDic[item] < data.uplvl)
                {
                    MaxAwakeLvlDic[item] = data.uplvl;
                }

                if (!petAwakeUpProperties.ContainsKey(key))
                    petAwakeUpProperties.Add(key, data);
            }
            itemPetAwakeExpConfigs = GameDocument.Instance.ExcelLoader.GetExcelData<ItemPetAwakeExpConfig>();
            foreach (ItemPetAwakeExpConfig item in itemPetAwakeExpConfigs)
            {
                if (!ItemPetAwakeExpTypeDic.ContainsKey(item.propertytype))
                {
                    ItemPetAwakeExpTypeDic.Add(item.propertytype, new List<ItemPetAwakeExpConfig>());
                }
                ItemPetAwakeExpTypeDic[item.propertytype].Add(item);
                PetAwakeItemIds.Add(item.itemid);
            }
        }
        public PetAwakenConfig GetAwakeCfgByBookId(int awkeType, int upLvl, int bookId)
        {
            var petCfg = petViewManager.FindPetCfgByBookId(bookId);
            if (petCfg != null)
            {
                Vector3Int key = new Vector3Int() { x = awkeType, y = petCfg.propertymodel, z = upLvl };
                if (PetAwakeUpProperties.ContainsKey(key))
                {
                    return PetAwakeUpProperties[key];
                }
                else
                {
                    Debug.LogError($"not find  awakeTyp:{key.x} orientation:{key.y} uplvl:{key.z} in PetAwakenConfig");
                }
            }
            return null;
        }
        public PetAwakenConfig GetAwakeCfg(int awkeType, int upLvl, int propertyModel)
        {
            Vector3Int key = new Vector3Int() { x = awkeType, y = propertyModel, z = upLvl };
            if (PetAwakeUpProperties.ContainsKey(key))
            {
                return PetAwakeUpProperties[key];
            }
            else
            {
                Debug.LogError($"not find awakeTyp:{key.x} orientation:{key.y} uplvl:{key.z} in PetAwakenConfig");
            }
            return null;
        }
        public int GetAwakeMaxLvl(int awakeType, int orientation)
        {
            Vector2Int intintKey = new Vector2Int() { x = awakeType, y = orientation };
            if (MaxAwakeLvlDic.ContainsKey(intintKey))
            {
                return MaxAwakeLvlDic[intintKey];
            }
            return 0;
        }
        public List<ItemPetAwakeExpConfig> GetItemPetAwakeExpConfigsByType(int type)
        {
            if (ItemPetAwakeExpTypeDic.TryGetValue(type, out var list))
                return list;
            return null;
        }

        public bool EnoughBreachRes(PetInfo petInfo, bool showLackResTip = false)
        {
            var allAwakeConfig = GetAwakeCfg((int)PetProperty.AllMainProp, petInfo.petProto.PetUpLvl, petInfo.PetConfig.propertymodel);
            bool enoughResRes = false;
            if (showLackResTip)
            {
                enoughResRes = ResUtil.TryUseResNotShowTips(allAwakeConfig.upconsume);
            }
            else
            {
                enoughResRes = ResUtil.EnoughRes(allAwakeConfig.upconsume);
            }
            if (!enoughResRes)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 属性是否能升级
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="awaken"></param>
        public bool CanBreachByProperty(PetInfo petInfo)
        {
            var pet = petInfo.petProto;
            int num = 0;
            int upLvl = petInfo.UpLvl;
            foreach (var item in pet.Awake)
            {
                if (item.Level > upLvl)
                {
                    num++;
                }
            }
            return num >= SumAwakeType;
        }

        /// <summary>
        /// 判断是否能突破觉醒
        /// </summary>
        /// <param name="pet"></param>
        /// <returns></returns>
        public bool CanBreach(PetInfo petInfo)
        {
            if (!CanBreachByProperty(petInfo))
            {
                return false;
            }
            else//判断材料
            {
                if (!EnoughBreachRes(petInfo))
                {
                    return false;
                }
            }
            return true;
        }

        public async ETTask ReqPetAwakeUp(int type, string petid, RepeatedField<AwakeItem> awakeItems)
        {
            var response = await MessageSendHelper.CsPetawakeup(new CS_PetAwakeUp() { Type = type, PetId = petid, Material = awakeItems });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
            OnPetAwakenUpdate?.Invoke(petViewManager.FindPetInfoByIdx(petid).petProto.PetUpLvl, petid);
        }


        public void OnPetAwakeLvlUp(SC_PetLvlUp response)
        {
            if (response.PetUpResult != RetCodeEnum.RceSuccess) { OnPetAwaken?.Invoke(false); return; }
            //TipsView.ShowTipsView(GameDocument.Instance.StrLib[911]);//宠物觉醒成功
            OnPetAwakenUpdate?.Invoke(petViewManager.FindPetInfoByIdx(response.PetId).petProto.PetUpLvl, response.PetId);
            OnPetAwaken?.Invoke(true);
        }
    }
}
