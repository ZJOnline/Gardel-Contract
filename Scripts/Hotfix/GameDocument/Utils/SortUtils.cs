using ETHotfix.PetUtils;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public static class SortUtils
    {
        public static int PetMaxCount => GameDocument.Instance.PetViewManager.PetCfgSortList.Count;
        private static MaxValueCfg maxValueCfg;
        public static MaxValueCfg MaxValueCfg
        {
            get
            {
                if (maxValueCfg == null)
                {
                    maxValueCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MaxValueCfg>()["id"][1];
                }
                return maxValueCfg;
            }
        }
        #region 宠物排序规则
        /// <summary>
        /// 宠物通用的等级排序算法等级>品质>进化等级>核心>配置表顺序
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static long GetPetSortLvlWeight(this PetInfo s)
        {
            int petCount = GameDocument.Instance.PetViewManager.PetCfgSortList.Count;
            long sum =
                s.petProto.PetLvl * MaxValueCfg.petrarity * MaxValueCfg.petevolvelv * MaxValueCfg.petcore * petCount +
                s.Rarity * MaxValueCfg.petevolvelv * MaxValueCfg.petcore * petCount +
                s.EvolveLv * MaxValueCfg.petcore * petCount +
                s.PetConfig.petcore * petCount +
                GameDocument.Instance.PetViewManager.GetPetCfgWeight(s.PetConfig.petid);
            return sum;
        }
        /// <summary>
        /// 宠物通用的品质排序算法品质>进化等级>核心>等级>配置表顺序
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static long GetPetSortRarityWeight(this IPetDisplay s)
        {
            int petCount = PetMaxCount;
            long sum =
                s.Rarity * MaxValueCfg.petevolvelv * MaxValueCfg.petcore * MaxValueCfg.petlvl * petCount +
                s.EvolveLv * MaxValueCfg.petcore * MaxValueCfg.petlvl * petCount +
                s.PetConfig.petcore * MaxValueCfg.petlvl * petCount +
                s.Level * petCount +
                GameDocument.Instance.PetViewManager.GetPetCfgWeight(s.PetConfig.petid);
            // UnityEngine.Debug.Log($"petname:{s.Name} sum:{sum}= { s.Rarity * MaxValueCfg.petevolvelv * MaxValueCfg.petlvl * petCount}+ { s.EvolveLv * MaxValueCfg.petlvl * petCount}+{ s.Level * petCount}+{GameDocument.Instance.PetViewManager.GetPetCfgWeight(s.PetConfig.petid)}");
            return sum;
        }
        /// <summary>
        /// 品质>宠物类型>宠物id
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static long GetPetCfgSortWeight(this PetBaseProperties s)
        {

            long value = s.maxrarity * MaxValueCfg.pettype * MaxValueCfg.petmaxid +
                         (MaxValueCfg.pettype - s.pettype) * MaxValueCfg.petmaxid +
             s.petid;
            return value;
        }
        /// <summary>
        /// 核心魔灵>品质>宠物类型>宠物等级>宠物id
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static long GetPetMapSortWeight(this PetBaseProperties s)
        {
            long value = s.petcore * maxValueCfg.petrarity * MaxValueCfg.pettype * MaxValueCfg.petlvl * MaxValueCfg.petmaxid +
                         s.maxrarity * MaxValueCfg.pettype * MaxValueCfg.petlvl * MaxValueCfg.petmaxid +
                         (MaxValueCfg.petmaxid - s.pettype) * MaxValueCfg.petlvl * MaxValueCfg.petmaxid +
                          s.maxrarity.GetPetMaxLvlByRarity() * MaxValueCfg.petmaxid +
                          s.petid;
            return value;
        }
        #endregion
        #region ilrunetime下的排序算法，提不了适配器时暂时用这里的算法
        //public static void OrderByList<T>(this List<T> list, System.Func<T, long> getFunc)
        //{
        //    T temp;
        //    for (int i = 0; i < list.Count - 1; i++)
        //    {
        //        for (int j = 1; j < list.Count - i - 1; j++)
        //        {
        //            long n1 = 0;
        //            long n2 = 0;
        //            if (OrderTempdic.ContainsKey(j - 1))
        //            {
        //                n1 = OrderTempdic[j - 1];
        //            }
        //            else
        //            {
        //                n1 = getFunc(list[j - 1]);
        //                OrderTempdic.Add(j - 1, n1);
        //            }
        //            if (OrderTempdic.ContainsKey(j))
        //            {
        //                n2 = OrderTempdic[j];
        //            }
        //            else
        //            {
        //                n2 = getFunc(list[j]);
        //                OrderTempdic.Add(j, n1);
        //            }
        //            if (n1 > n2)
        //            {
        //                temp = list[j - 1];
        //                list[j - 1] = list[j];
        //                list[j] = temp;
        //            }
        //        }
        //    }
        //}
        static Dictionary<int, long> OrderTempdic = new Dictionary<int, long>();
        ///// <summary>
        ///// gc较少，数量多时耗时很高1000 对象耗时11秒，gc 67.4k
        ///// </summary>
        ///// <typeparam name="T"></typeparam>
        ///// <param name="list"></param>
        ///// <param name="getFunc"></param>
        //public static void OrderByDescendingList<T>(this List<T> list, System.Func<T, long> getFunc)
        //{
        //    OrderTempdic.Clear();
        //    T temp;
        //    for (int i = 0; i < list.Count - 1; i++)
        //    {
        //        for (int j = 1; j < list.Count - i - 1; j++)
        //        {
        //            long n1 = 0;
        //            long n2 = 0;
        //            if (OrderTempdic.ContainsKey(j - 1))
        //            {
        //                n1 = OrderTempdic[j - 1];
        //            }
        //            else
        //            {
        //                n1 = getFunc(list[j - 1]);
        //                OrderTempdic.Add(j - 1, n1);
        //            }
        //            if (OrderTempdic.ContainsKey(j))
        //            {
        //                n2 = OrderTempdic[j];
        //            }
        //            else
        //            {
        //                n2 = getFunc(list[j]);
        //                OrderTempdic.Add(j, n1);
        //            }
        //            if (n1 < n2)
        //            {
        //                temp = list[j - 1];
        //                list[j - 1] = list[j];
        //                list[j] = temp;
        //            }
        //        }
        //    }
        //}

        //public static void OrderByList<T>(this IList<T> list, System.Func<T, long> getFunc)
        //{
        //    QuickSortRelaxImproved(list, getFunc);
        //}
        //public static long GetOrderNumber<T>(int index, IList<T> data, System.Func<T, long> getFunc)
        //{
        //    long number = 0;
        //    if (OrderTempdic.ContainsKey(index))
        //    {
        //        number = OrderTempdic[index];
        //    }
        //    else
        //    {
        //        number = getFunc(data[index]);
        //        OrderTempdic.Add(index, number);
        //    }
        //    return number;
        //}
        ///// <summary>
        ///// 快速排序，数量多用这个
        ///// </summary>
        ///// <typeparam name="T"></typeparam>
        ///// <param name="data"></param>
        ///// <param name="getFunc"></param>
        //public static void QuickSortRelaxImproved<T>(this IList<T> data, System.Func<T, long> getFunc)
        //{
        //    if (data.Count <= 1)
        //        return;
        //    OrderTempdic.Clear();
        //    QuickSortRelaxImproved(data, 0, data.Count - 1, getFunc);
        //}
        //public static void QuickSortRelaxImproved<T>(IList<T> data, int low, int high, System.Func<T, long> getFunc)
        //{
        //    if (low >= high) return;
        //    //T temp = data[(low + high) / 2];
        //    int tempIndex = (low + high) / 2;
        //    int i = low - 1, j = high + 1;
        //    int index = (low + high) / 2;
        //    while (true)
        //    {

        //        //while (data[++i] < temp) ;
        //        //while (data[--j] > temp) ;
        //        //long orderNumber = GetOrderNumber(tempIndex, data, getFunc);
        //        while (true)
        //        {
        //            if (++i >= data.Count)
        //                break;
        //            if (GetOrderNumber(i, data, getFunc) <= GetOrderNumber(tempIndex, data, getFunc))
        //            {
        //                break;
        //            }
        //        }
        //        while (true)
        //        {
        //            if (--j < 0)
        //                break;
        //            if (GetOrderNumber(j, data, getFunc) <= GetOrderNumber(tempIndex, data, getFunc))
        //            {
        //                break;
        //            }
        //        }
        //        //while (GetOrderNumber(++i, data, getFunc) < orderNumber) ;
        //        //while (GetOrderNumber(--j, data, getFunc) > GetOrderNumber(tempIndex, data, getFunc)) ;
        //        if (i >= j) break;
        //        Swap(data, i, j);
        //        if (i == index) index = j;
        //        else if (j == index) index = i;
        //    }
        //    if (j == i)
        //    {
        //        QuickSortRelaxImproved(data, j + 1, high, getFunc);
        //        QuickSortRelaxImproved(data, low, i - 1, getFunc);
        //    }
        //    else //i-j==1
        //    {
        //        if (index >= i)
        //        {
        //            if (index != i)
        //                Swap(data, index, i);
        //            QuickSortRelaxImproved(data, i + 1, high, getFunc);
        //            QuickSortRelaxImproved(data, low, i - 1, getFunc);
        //        }
        //        else //index < i
        //        {
        //            if (index != j)
        //                Swap(data, index, j);
        //            QuickSortRelaxImproved(data, j + 1, high, getFunc);
        //            QuickSortRelaxImproved(data, low, j - 1, getFunc);
        //        }
        //    }
        //}

        private static void Swap<T>(IList<T> data, int index, int j)
        {
            T temp;
            temp = data[index];
            data[index] = data[j];
            data[j] = temp;
        }

        #endregion
        /// <summary>
        /// 品质>等级>配置权重
        /// </summary>
        /// <param name="petInfo"></param>
        /// <returns></returns>
        public static long GetPetAdvanceWeight(PetInfo petInfo,bool canAdvacne)
        {
            long number = 0;
            int petCount = PetMaxCount;
            if (canAdvacne)
            {
                number += MaxValueCfg.petrarity * MaxValueCfg.petevolvelv * MaxValueCfg.petcore * MaxValueCfg.petlvl * petCount + 1;
            }
            number += petInfo.GetPetSortRarityWeight();
            return number;
        }
        /// <summary>
        /// 二分插入,降序有序列表
        /// </summary>
        /// <returns></returns>
        public static void PetDesOrderByBinaryInsert(List<PetInfo> list, PetInfo data, long sortWeight, int startIndex, int endIndex)
        {
            if (endIndex < 0)
            {
                list.Add(data);
                return;
            }
            if ((sortWeight <= list[endIndex].GetPetSortRarityWeight()))
            {
                list.Insert(endIndex + 1, data);
                return;
            }
            else if (sortWeight >= list[startIndex].GetPetSortRarityWeight())
            {
                list.Insert(startIndex, data);
                return;
            }
            if ((endIndex - startIndex) / 2 <= 1)
            {
                for (int i = startIndex; i <= endIndex; i++)
                {
                    if (sortWeight > list[i].GetPetSortRarityWeight())
                    {
                        list.Insert(i, data);
                        return;
                    }
                }
                list.Insert(endIndex + 1, data);
                return;
            }
            else
            {
                int middle = startIndex + (endIndex - startIndex) / 2;
                int newStartIndex = startIndex;
                int newEndIndex = middle;
                if (sortWeight <= list[middle].GetPetSortRarityWeight())//比中间元素小，则可以从中间到最后区间排序插入 比中间个元素小，则可以从开始到到中间区间排序插入
                {
                    newStartIndex = middle;
                    newEndIndex = endIndex;
                }
                PetDesOrderByBinaryInsert(list, data, sortWeight, newStartIndex, newEndIndex);
            }
        }
        /// <summary>
        /// 二分插入,降序有序列表
        /// </summary>
        /// <returns></returns>
        public static void DesOrderByBinaryInsert<T>(List<T> list, T data, double sortWeight, int startIndex, int endIndex, Func<int, double> getWeightfunc)
        {

            if (endIndex < 0)
            {
                list.Add(data);
                return;
            }
            if (sortWeight <= getWeightfunc(endIndex))
            {
                list.Insert(endIndex + 1, data);
                return;
            }
            else if (sortWeight >= getWeightfunc(startIndex))
            {
                list.Insert(startIndex, data);
                return;
            }
            if ((endIndex - startIndex) / 2 <= 1)
            {
                for (int i = startIndex; i <= endIndex; i++)
                {
                    if (sortWeight > getWeightfunc(i))
                    {
                        list.Insert(i, data);
                        return;
                    }
                }
                list.Insert(endIndex + 1, data);
                return;
            }
            else
            {
                int middle = startIndex + (endIndex - startIndex) / 2;
                int newStartIndex = startIndex;
                int newEndIndex = middle;
                if (sortWeight <= getWeightfunc(middle))//比中间元素小，则可以从中间到最后区间排序插入 比中间个元素小，则可以从开始到到中间区间排序插入
                {
                    newStartIndex = middle;
                    newEndIndex = endIndex;
                }
                DesOrderByBinaryInsert(list, data, sortWeight, newStartIndex, newEndIndex, getWeightfunc);
            }
        }
    }
}
