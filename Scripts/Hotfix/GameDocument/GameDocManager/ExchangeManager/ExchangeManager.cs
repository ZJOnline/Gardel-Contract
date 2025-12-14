using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 管理兑换相关数据结构
    /// </summary>
    public class ExchangeManager : GameDocManagerBase
    {
        public Dictionary<RewardTypeEnum, List<ExchangeItem>> ExchangeableItemDict = new Dictionary<RewardTypeEnum, List<ExchangeItem>>();

        private bool _isInit = false;
        public async ETTask InitExchangeItems()
        {
            if (!_isInit)
            {
                //初始化钻石
                ExchangeableItemDict[RewardTypeEnum.RteDiamond] = new List<ExchangeItem>() { new ExchangeItem_Diamond() };
                //初始化金币
                ExchangeableItemDict[RewardTypeEnum.RteGold] = new List<ExchangeItem>() { new ExchangeItem_Gold() };
                //初始化点券
                ExchangeableItemDict[RewardTypeEnum.RteCoupon] = new List<ExchangeItem>() { new ExchangeItem_Coupon() };
                //初始化背包道具
                ExchangeableItemDict[RewardTypeEnum.RteItem] = new List<ExchangeItem>();
                foreach (Item itemCfg in GameDoc.ExcelLoader.GetExcelData<Item>())
                {
                    ExchangeableItemDict[RewardTypeEnum.RteItem].Add(new ExchangeItem_Item(itemCfg.id));
                }
                _isInit = true;
            }

            //初始化宠物
            ExchangeableItemDict[RewardTypeEnum.RtePet] = new List<ExchangeItem>();
            foreach (var pet in GameDoc.PetViewManager.PetDataInfoDic)
            {
                ExchangeableItemDict[RewardTypeEnum.RtePet].Add(new ExchangeItem_Pet(pet.Value.petProto.Id));
            }
            await Awaiters.NextFrame;

            //初始化宠物碎片
            if (ExchangeableItemDict.TryGetValue(RewardTypeEnum.RtePetFragment, out List<ExchangeItem> fragmentList))
            {
                for (int i = 0, count = fragmentList.Count; i < count; i++)
                {
                    var item = fragmentList[i];
                    item.Dispose();
                }
                fragmentList.Clear();
            }
            ExchangeableItemDict[RewardTypeEnum.RtePetFragment] = new List<ExchangeItem>();
            foreach (var petFrag in GameDoc.PetViewManager.PetDebrisInfoDic)
            {
                ExchangeableItemDict[RewardTypeEnum.RtePetFragment].Add(new ExchangeItem_PetFragment(petFrag.Value));
            }
            await Awaiters.NextFrame;

            //初始化宠物符文
            ExchangeableItemDict[RewardTypeEnum.RteRune] = new List<ExchangeItem>();
            foreach (var rune in GameDoc.RuneManager.PetRuneInfo)
            {
                ExchangeableItemDict[RewardTypeEnum.RteRune].Add(new ExchangeItem_PetRune(rune.rune.Id));
            }
            await Awaiters.NextFrame;
        }

        private void PetViewManager_AddPetRune(List<PetRuneInfo> list)
        {
            foreach (var obj in list)
            {
                ExchangeableItemDict[RewardTypeEnum.RteRune].Add(new ExchangeItem_PetRune(obj.rune.Id));
            }
        }

        private void PetViewManager_RemovePetRune(List<PetRuneInfo> list)
        {
            var runeItems = ExchangeableItemDict[RewardTypeEnum.RteRune];

            for (int i = 0; i < runeItems.Count; i++)
            {
                if (runeItems[i] is ExchangeItem_PetRune ExchangeRune)
                {
                    if (list.Contains(ExchangeRune.PetRune))
                    {
                        runeItems.RemoveAt(i);
                        ExchangeRune.Dispose();
                        i--;
                    }
                }
            }
        }

        private void PetViewManager_OnPetFragmentAdd(PetDebrisInfo obj)
        {
            ExchangeableItemDict[RewardTypeEnum.RtePetFragment].Add(new ExchangeItem_PetFragment(obj));
        }

        private void PetViewManager_OnRemvoeFragment(PetDebrisInfo obj)
        {
            var fragItems = ExchangeableItemDict[RewardTypeEnum.RtePetFragment];

            for (int i = 0; i < fragItems.Count; i++)
            {
                if (fragItems[i] is ExchangeItem_PetFragment ExchangeFrag)
                {
                    if (ExchangeFrag.FragmentObj == obj)
                    {
                        fragItems.RemoveAt(i);
                        ExchangeFrag.Dispose();
                        i--;
                    }
                }
            }
        }

        private void PetViewManager_OnNewPetAdd(List<PetInfo> obj)
        {
            foreach (var it in obj)
            {
                ExchangeableItemDict[RewardTypeEnum.RtePet].Add(new ExchangeItem_Pet(it.petProto.Id));
            }
        }

        private void PetViewManager_RemovePetAction(List<PetInfo> list)
        {
            var petItems = ExchangeableItemDict[RewardTypeEnum.RtePet];

            for (int i = 0; i < petItems.Count; i++)
            {
                if (petItems[i] is ExchangeItem_Pet ExchangePet)
                {
                    if (list.Contains(ExchangePet.PetInfo))
                    {
                        petItems.RemoveAt(i);
                        ExchangePet.Dispose();
                        i--;
                    }
                }
            }
        }

        protected override void OnInit()
        {
            GameDoc.PetViewManager.OnNewPetAdd += PetViewManager_OnNewPetAdd;
            GameDoc.PetViewManager.RemovePetAction += PetViewManager_RemovePetAction;
            GameDoc.PetViewManager.OnRemoveFragment += PetViewManager_OnRemvoeFragment;
            GameDoc.PetViewManager.OnPetFragmentAdd += PetViewManager_OnPetFragmentAdd;
            GameDoc.RuneManager.RemovePetRune += PetViewManager_RemovePetRune;
            GameDoc.RuneManager.AddPetRune += PetViewManager_AddPetRune;
        }

        public override void Reset()
        {
        }
    }

    /// <summary>
    /// 觉醒等级筛选器
    /// </summary>
    public interface IExchangeFilter_AwakeLevel
    {
        int AwakeLevel { get; set; }
    }
    /// <summary>
    /// ID筛选器
    /// </summary>
    public interface IExchangeFilter_ID
    {
        int ID { get; set; }
    }
    /// <summary>
    /// 等级筛选器
    /// </summary>
    public interface IExchangeFilter_Level
    {
        int Level { get; set; }
    }

    /// <summary>
    /// 种族筛选器
    /// </summary>
    public interface IExchangeFilter_RaceType
    {
        int RaceType { get; set; }
    }

    /// <summary>
    /// 星级筛选器
    /// </summary>
    public interface IExchangeFilter_StarLevel
    {
        int StarLevel { get; set; }
    }
    /// <summary>
    /// 品质筛选器
    /// </summary>
    public interface IExchangeFilter_Quality
    {
        int Quality { get; set; }
    }
    /// <summary>
    /// 职业筛选器
    /// </summary>
    public interface IExchangeFilter_Class
    {
        int Class { get; set; }
    }
}
