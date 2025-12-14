using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ETHotfix.GameManager.ActivityExchange;

namespace ETHotfix.GameManager
{
    public abstract class ExchangeItem
    {
        public abstract RewardTypeEnum ItemType { get; }
        public abstract long ItemCount { get; }

        public event Action OnItemCountChanged;

        public bool IsVirtualItem => VirtualFllterSettings != null;
        public FilterSetting VirtualFllterSettings { get; private set; }

        protected void RaiseItemCountChange()
        {
            OnItemCountChanged?.Invoke();
        }

        public virtual void Dispose() { }

        public RewardView ConvertToRewardView()
        {
            switch (this)
            {
                case ExchangeItem_Diamond ddItem:
                    return new RewardView(ddItem.ItemType, 0, 0);
                case ExchangeItem_Gold gdItem:
                    return new RewardView(gdItem.ItemType, 0, 0);
                case ExchangeItem_Item imItem:
                    return new RewardView(imItem.ItemType, imItem.ID, 0);
                case ExchangeItem_Pet ptItem:
                    var reward = new RewardView(RewardTypeEnum.RtePet, ptItem.ID, 0);
                    reward.ExtraParameter = ptItem.PetInfo;
                    return reward;
                case ExchangeItem_PetFragment pfItem:
                    return new RewardView(pfItem.ItemType, pfItem.ID, 0);
                case ExchangeItem_PetRune prItem:
                    return new RewardView(prItem.ItemType, prItem.ID, 0);
            }

            return default;
        }

        public virtual bool IsMatch(Addition addition)
        {
            if (addition == null) return true;

            //容错操作，对小值和大值填反的情况进行交换
            if (addition.LowerLimit > addition.UpLimit)
            {
                var temp = addition.LowerLimit;

                addition.LowerLimit = addition.UpLimit;
                addition.UpLimit = temp;
            }

            switch (addition.AdditionType)
            {
                case AdditionEnumType.AetAwake:
                    if (this is IExchangeFilter_AwakeLevel alItem)
                    {
                        return alItem.AwakeLevel <= addition.UpLimit && alItem.AwakeLevel >= addition.LowerLimit;

                    }
                    break;
                case AdditionEnumType.AetId:
                    if (this is IExchangeFilter_ID idItem)
                    {
                        return (idItem.ID <= addition.UpLimit && idItem.ID >= addition.LowerLimit);
                    }
                    break;
                case AdditionEnumType.AetLevel:
                    if (this is IExchangeFilter_Level lvItem)
                    {
                        return (lvItem.Level <= addition.UpLimit && lvItem.Level >= addition.LowerLimit);
                    }
                    break;
                case AdditionEnumType.AetPetRace:
                    if (this is IExchangeFilter_RaceType rtItem)
                    {
                        return (rtItem.RaceType <= addition.UpLimit && rtItem.RaceType >= addition.LowerLimit);
                    }
                    break;
                case AdditionEnumType.AetQuality:
                    if (this is IExchangeFilter_Quality qItem)
                    {
                        return (qItem.Quality <= addition.UpLimit && qItem.Quality >= addition.LowerLimit);
                    }
                    break;
                //case AdditionEnumType.AetStar:
                //    if (this is IExchangeFilter_StarLevel slvlItem)
                //    {
                //        return (slvlItem.StarLevel <= addition.UpLimit && slvlItem.StarLevel >= addition.LowerLimit);
                //    }
                //    break;
                case AdditionEnumType.AetClass:
                    if (this is IExchangeFilter_Class cItem)
                    {
                        return (cItem.Class <= addition.UpLimit && cItem.Class >= addition.LowerLimit);
                    }
                    break;
            }

            return false;
        }

        public static ExchangeItem CreateFakeMatchItem(ApposeAddition addition, FilterSetting setting)
        {
            ExchangeItem exchangeItem = null;
            switch (addition.Type)
            {
                case RewardTypeEnum.RtePet:
                    exchangeItem = new ExchangeItem_Pet(null); break;
                case RewardTypeEnum.RteRune:
                    exchangeItem = new ExchangeItem_PetRune(null); break;
            }

            exchangeItem.VirtualFllterSettings = setting;
            foreach (var subAdd in addition.Addition)
            {
                MakeMatchInterfaceValue(exchangeItem, subAdd);
            }
            if (exchangeItem is ExchangeItem_Pet pet) pet.MakeFakePetInfo();
            if (exchangeItem is ExchangeItem_PetRune rune) rune.MakeFakeRuneInfo();

            return exchangeItem;
        }

        private static void MakeMatchInterfaceValue(ExchangeItem exchangeItem, Addition subAdd)
        {
            switch (subAdd.AdditionType)
            {
                case AdditionEnumType.AetAwake:
                    if (exchangeItem is IExchangeFilter_AwakeLevel alItem)
                    {
                        alItem.AwakeLevel = subAdd.LowerLimit;
                    }
                    break;
                case AdditionEnumType.AetId:
                    if (exchangeItem is IExchangeFilter_ID idItem)
                    {
                        idItem.ID = subAdd.LowerLimit;
                    }
                    break;
                case AdditionEnumType.AetLevel:
                    if (exchangeItem is IExchangeFilter_Level lvItem)
                    {
                        lvItem.Level = subAdd.LowerLimit;
                    }
                    break;
                case AdditionEnumType.AetPetRace:
                    if (exchangeItem is IExchangeFilter_RaceType rtItem)
                    {
                        rtItem.RaceType = subAdd.LowerLimit;
                    }
                    break;
                case AdditionEnumType.AetQuality:
                    if (exchangeItem is IExchangeFilter_Quality qItem)
                    {
                        qItem.Quality = subAdd.LowerLimit;
                    }
                    break;
                //case AdditionEnumType.AetStar:
                //    if (exchangeItem is IExchangeFilter_StarLevel slvlItem)
                //    {
                //        slvlItem.StarLevel = subAdd.LowerLimit;
                //    }
                //    break;
                case AdditionEnumType.AetClass:
                    if (exchangeItem is IExchangeFilter_Class cItem)
                    {
                        cItem.Class = subAdd.LowerLimit;
                    }
                    break;
            }
        }
    }
}
