using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using System.Linq;
using ETModel;

namespace ETHotfix
{
    public static class ResUtil
    {
        static int ShowInsufficientPlayerLvl => GameDocument.Instance.GameConfig.showinsufficientplayerlvl;
        private static PlayerManager playerManager
        {
            get => GameDocument.Instance.PlayerManager;
        }
        private static BagManager bagManager
        {
            get => GameDocument.Instance.BagManager;
        }

        private static PetGemManager petGemManager
        {
            get => GameDocument.Instance.PetGemManager;
        }
        /// <summary>
        /// 是否有足够的资源
        /// </summary>
        /// <returns></returns>
        public static bool EnoughRes(RewardView upconsume)
        {
            return EnoughRes((int)upconsume.Type, upconsume.Id, upconsume.Num);
        }
        /// <summary>
        /// 是否有足够的资源
        /// </summary>
        /// <returns></returns>
        public static bool EnoughRes(List<int> upconsume)
        {
            return EnoughRes(upconsume[0], upconsume[1], upconsume[2]);
        }
        public static bool EnoughRes(List<long> upconsume)
        {
            return EnoughRes((int)upconsume[0], (int)upconsume[1], upconsume[2]);
        }
        /// <summary>
        /// 资源列表是否充足
        /// </summary>
        /// <param name="listList"></param>
        /// <returns></returns>
        public static bool EnoughRes(List<List<int>> listList)
        {
            foreach (var list in listList)
            {
                if (!EnoughRes(list))
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 资源列表是否充足
        /// </summary>
        /// <param name="listList"></param>
        /// <returns></returns>
        public static bool EnoughRes(List<List<long>> listList)
        {
            foreach (var list in listList)
            {
                if (!EnoughRes(list))
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 是否有足够的资源
        /// </summary>
        /// <returns></returns>
        public static bool EnoughRes(int type, int id, long count)
        {
            if (count == 0)
                return true;
            return GetCurResNumber(type, id) >= count;
        }
        public static long GetCurResNumber(RewardView rewardView)
        {
            return GetCurResNumber((int)rewardView.Type, rewardView.Id);
        }
        ///获得对应资源的数量
        public static long GetCurResNumber(List<int> upconsume)
        {
            return GetCurResNumber(upconsume[0], upconsume[1]);
        }
        ///获得对应资源的数量
        public static long GetCurResNumber(List<long> upconsume)
        {
            return GetCurResNumber((int)upconsume[0], (int)upconsume[1]);
        }
        ///获得对应资源的数量
        public static long GetCurResNumber(int type, int id)
        {
            RewardTypeEnum rewardType = (RewardTypeEnum)type;//资源类型
            switch (rewardType)
            {
                case RewardTypeEnum.RteGold:
                    return playerManager.Gold;
                case RewardTypeEnum.RteDiamond:
                    return playerManager.Diamond;
                case RewardTypeEnum.RteItem:
                    return bagManager.GetItemNumber(id);
                case RewardTypeEnum.RteCoupon:
                    return playerManager.Coupon;
                case RewardTypeEnum.RteHolyWater:
                    return playerManager.HolyWater;
                case RewardTypeEnum.RteMistStamina:
                    return GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerStamina;
            }
            return 0;
        }
        public static string GetResName(List<int> upconsume)
        {
            return GetResName((RewardTypeEnum)upconsume[0], upconsume[1]);
        }
        public static string GetResName(RewardTypeEnum rewardType, int id = 0)
        {
            int strId = GetResNameId(rewardType, id);
            return strId == 0 ? string.Empty : GameDocument.Instance.StrLib[strId];
        }
        public static int GetResNameId(RewardTypeEnum rewardType, int id = 0)
        {
            switch (rewardType)
            {
                case RewardTypeEnum.RteNull:
                    return 0;
                case RewardTypeEnum.RteGold:
                    return 201000;
                case RewardTypeEnum.RteDiamond:
                    return 201001;
                case RewardTypeEnum.RteItem:
                    Excel.Item item = bagManager.GetBagItemConfigById(id);//物品id
                    return item.name;
                case RewardTypeEnum.RteCoupon:
                    return 201002;
                case RewardTypeEnum.RteHolyWater:
                    return 3966;
                case RewardTypeEnum.RteApocalypseBlessing:
                    return 4030;
                default:
                    var cfg = RewardView.GetRewardTypeConfig((int)rewardType);
                    if (cfg == null)
                    {
                        Debug.LogError($"{rewardType} 未在RewardTypeConfig里配置");
                    }
                    else
                    {
                        return cfg.name;
                    }
                    break;
            }
            return 0;
        }
        /// <summary>
        /// 获取"10/1000"格式的字符串(包含颜色)
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public static string GetCurrentOfSumRes(this List<int> consume)
        {
            return consume[2].TargetColorByConCom(GetCurResNumber(consume));
        }

        public static bool TryUseResNotShowTips(List<List<long>> consumeCfgs, Action showLackTip = null)
        {
            bool isConditon = true;
            foreach (var it in consumeCfgs)
            {
                if (!TryUseResNotShowTip(it, showLackTip))
                {
                    isConditon = false;
                    break;
                }
            }
            return isConditon;
        }
        public static bool TryUseResNotShowTips(List<List<int>> consumeCfgs, Action showLackTip = null)
        {
            bool isConditon = true;
            foreach (var it in consumeCfgs)
            {
                if (!TryUseResNotShowTip(it, showLackTip))
                {
                    isConditon = false;
                    break;
                }
            }
            return isConditon;
        }
        /// <summary>
        /// 根据消耗的配置列表[type,id,count] 不足提示前往到对应功能
        /// </summary>
        /// <param name="consumeCfg"></param>
        /// <returns></returns>
        public static bool TryUseResNotShowTip(List<long> consumeCfg, Action showLackTip = null)
        {
            return TryUseResNotShowTip((int)consumeCfg[0], (int)consumeCfg[1], consumeCfg[2], showLackTip);
        }
        /// <summary>
        /// 根据消耗的配置列表[type,id,count] 不足提示前往到对应功能
        /// </summary>
        /// <param name="consumeCfg"></param>
        /// <returns></returns>
        public static bool TryUseResNotShowTip(List<int> consumeCfg, Action showLackTip = null)
        {
            return TryUseResNotShowTip(consumeCfg[0], consumeCfg[1], consumeCfg[2], showLackTip);
        }
        /// <summary> 
        /// 根据消耗的 type,id,count 不足提示前往对应功能（目前只支持金币，钻石，点券，物品，碎片）
        /// </summary>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static bool TryUseResNotShowTip(int type, int id, long count, Action showLackTip = null)
        {
            bool enough = EnoughRes(type, id, count);
            if (!enough)
            {
                if (showLackTip == null)
                {
                    if (GameDocument.Instance.PlayerManager.PlayerLv < ShowInsufficientPlayerLvl)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2744]);
                    }
                    else
                    {
                        switch ((RewardTypeEnum)type)
                        {
                            case RewardTypeEnum.RteGold:
                                GameDocument.Instance.UIManager.ShowUI<InsufficientView>().SetData(type, 0);
                                //GoldLack();
                                break;
                            case RewardTypeEnum.RteDiamond:
                                DiamondLack();
                                break;
                            case RewardTypeEnum.RteCoupon:
                                CouponLack();
                                break;
                            case RewardTypeEnum.RteHolyWater:

                                LackRteHolyWater();
                                break;
                            case RewardTypeEnum.RteMistStamina:
                                TargetManager.GoToView(TargetView.BuyMistStamia);
                                break;
                            default:
                                {
                                    if (GameDocument.Instance.TargetManager.GoConfigExist(type, id))
                                    {
                                        GameDocument.Instance.UIManager.ShowUI<InsufficientView>().SetData(type, id);
                                    }
                                    else
                                    {
                                        Debug.Log("配置表GoConfig未找到");
                                        if (type == (int)(RewardTypeEnum.RteItem))
                                        {
                                            ItemLack(id);
                                        }
                                        else
                                        {
                                            //TipsView.ShowTipsView("配置表GoConfig未找到");
                                        }
                                    }
                                }
                                break;
                                //case RewardTypeEnum.RteItem:
                                //    ItemLack(id);
                                //    break;
                                //case RewardTypeEnum.RtePetFragment:
                                //    break;
                        }
                    }
                }
                else
                {
                    showLackTip.Invoke();
                }
            }
            return enough;
        }
        /// <summary>
        /// 金币不足
        /// </summary>
        public static void GoldLack()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1059], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    TargetManager.GoToView(TargetView.ExchangeGold);
                }
            }, GameDocument.Instance.StrLib[171]);
            AudioManager.PlaySound(7);
        }
        /// <summary>
        /// 钻石不足
        /// </summary>
        public static void DiamondLack()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[10072], MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            else
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1058], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        TargetManager.GoToView(TargetView.BuyDimaond);
                    }
                }, GameDocument.Instance.StrLib[171]);
            }
            AudioManager.PlaySound(7);
        }
        /// <summary>
        /// 点券不足
        /// </summary>
        public static void CouponLack()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)//充值屏蔽
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[8], GameDocument.Instance.StrLib[1072], MessageBox.MessageBoxStyleFlag.BTN_OK);
                return;
            }
            MessageBox.Invoke(GameDocument.Instance.StrLib[8], GameDocument.Instance.StrLib[950], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    TargetManager.GoToView(TargetView.Recharge);
                }
            }, GameDocument.Instance.StrLib[171]);
            AudioManager.PlaySound(7);
        }
        public static void LackRteHolyWater()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[8422]);
            AudioManager.PlaySound(7);
        }
        public static void ItemLack(int id = 0)
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[10062]);
            AudioManager.PlaySound(7);
        }
        public static void FragmentLack(int id = 0)
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[100388]);
            AudioManager.PlaySound(7);
        }
        public static void GoToInsufficientView(int type, int id)
        {

        }

        public struct NeedRes
        {
            /// <summary>
            /// 资源是否充足
            /// </summary>
            public bool IsEnoughRes;
            /// <summary>
            /// 需要物品的数量
            /// </summary>
            public long ItemCount;
            /// <summary>
            /// 需要替戴资源的数量
            /// </summary>
            public long ReplaceResCount;
        }
        /// <summary>
        ///   返回需要的资源，不足时用钻石资源来填充
        /// </summary>
        /// <param name="drawCardCount"></param>
        /// <param name="itemId"></param>
        /// <param name="diamondPrice">使用钻石的价格</param>
        /// <param name="isFirstUseItem"></param>
        /// <param name="replaceResDiscount"></param>
        /// <returns></returns>
        public static NeedRes GetNeedReplaceDaimondRes(int drawCardCount, int itemId, int diamondPrice, bool isFirstUseItem, bool isOnlyUseReplaceRes, int replaceResDiscount = 100)
        {
            return GetNeedReplaceRes(drawCardCount, itemId, (int)RewardTypeEnum.RteDiamond, 0, diamondPrice, isFirstUseItem, isOnlyUseReplaceRes, replaceResDiscount);
        }
        /// <summary>
        ///  返回需要的资源，不足时用替换资源来填充
        /// </summary>
        /// <param name="drawCard">抽卡数量</param>
        /// <param name="itemId">抽卡需要物品id</param>
        /// <param name="replaceResType">替换资源类型</param>
        /// <param name="replaceResId">替换资源id</param>
        /// <param name="replaceResPrice">替换资源单价</param>
        /// <param name="isShowItemInLack">是否不足时显示物品</param>
        /// <param name="isOnlyUseReplaceRes">是否只使用替换资源</param>
        /// <param name="replaceResDiscount">代替资源的折扣</param>
        /// <returns>（钻石，物品） 钻石为-1表示使用钻石补偿也不足</returns>
        public static NeedRes GetNeedReplaceRes(int drawCardCount, int itemId, int replaceResType, int replaceResId, int replaceResPrice, bool isShowItemInLack, bool isOnlyUseReplaceRes, int replaceResDiscount = 100)
        {
            if (drawCardCount <= 0)
            {
                Debug.LogError("传入参数有误");
                return new NeedRes();
            }

            //需要物品的总数量
            long itemSum = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            ///需要替换资源数量
            long needReplaceResCount = 0;
            //需要物品数量
            long needItemCount = itemSum;
            bool isEnough = true;

            if (isOnlyUseReplaceRes)//特殊处理只使用替代资源
            {
                needReplaceResCount = (int)(drawCardCount * replaceResPrice * replaceResDiscount / 100f);
                isEnough = EnoughRes(replaceResType, replaceResId, needReplaceResCount);
                return new NeedRes() { IsEnoughRes = isEnough, ItemCount = 0, ReplaceResCount = needReplaceResCount };
            }

            if (itemSum >= drawCardCount)//物品数量充足
            {
                needItemCount = drawCardCount;
                needReplaceResCount = 0;
                isEnough = true;
            }
            else
            {//物品数量不足，尝试需要替换资源
                needReplaceResCount = (int)((drawCardCount - itemSum) * replaceResPrice * replaceResDiscount / 100f);

                if (!EnoughRes(replaceResType, replaceResId, needReplaceResCount))//替换资源也不足时
                {
                    if (isShowItemInLack)
                    {//优先显示物品
                        needItemCount = drawCardCount;
                        needReplaceResCount = 0;
                    }
                    isEnough = false;
                }
            }
            return new NeedRes() { IsEnoughRes = isEnough, ItemCount = needItemCount, ReplaceResCount = needReplaceResCount };

        }
        const string textIconFromat = "::{0}::";
        public static string GetResNameWithColor(RewardTypeEnum type, int id)
        {
            var detail = RewardView.GetDetailData(type, id);
            return GameDocument.Instance.StrLib[detail.NameId].SetNameByQuality(detail.Quality);
        }
        public static string GetResNameWithColor(int type, int id)
        {
            var detail = RewardView.GetDetailData((RewardTypeEnum)type, id);
            return GameDocument.Instance.StrLib[detail.NameId].SetNameByQuality(detail.Quality);
        }

        public static string GetTextResIcon(RewardTypeEnum type, int id)
        {
            var detail = RewardView.GetDetailData((RewardTypeEnum)type, id);
            return string.Format(textIconFromat, detail.Icon);
        }
        public static string GetTextResIcon(int type, int id)
        {
            return GetTextResIcon((RewardTypeEnum)type, id);
        }
        public static string GetTextResIcon(List<int> list)
        {
            return GetTextResIcon((RewardTypeEnum)list[0], list[1]);
        }

        public static string GetTextResIconWithNumber(RewardTypeEnum type, int id, int number)
        {
            var detail = RewardView.GetDetailData((RewardTypeEnum)type, id);
            return string.Format(textIconFromat, detail.Icon) + number;
        }
        public static string GetTextResIconWithNumber(List<int> list)
        {
            return GetTextResIconWithNumber((RewardTypeEnum)list[0], list[1], list[2]);
        }
        /// <summary>
        /// 资源相加
        /// </summary>
        /// <param name="sumConsume"></param>
        /// <param name="consume2"></param>
        public static void AddRess(this List<List<int>> sumConsume, List<List<int>> consume2)
        {
            if (consume2 == null)
                return;
            foreach (var it in consume2)
            {
                var consume = sumConsume.FirstOrDefault((s) => (s[0] == it[0] && s[1] == it[1]));
                if (consume != null)
                {
                    consume[2] += it[2];
                }
                else
                {
                    List<int> list = new List<int>();
                    foreach (var s in it)
                    {
                        list.Add(s);
                    }
                    sumConsume.Add(list);
                }
            }
        }
        /// <summary>
        /// 资源相减
        /// </summary>
        /// <param name="sumConsume"></param>
        /// <param name="consume2"></param>
        public static void RemoveRess(this List<List<int>> sumConsume, List<List<int>> consume2)
        {
            if (consume2 == null)
                return;
            foreach (var it in consume2)
            {
                var consume = sumConsume.FirstOrDefault((s) => (s[0] == it[0] && s[1] == it[1]));
                if (consume != null)
                {
                    consume[2] -= it[2];
                    //if (consume[2] == 0)
                    //{
                    //    sumConsume.Remove(consume);
                    //}
                }
            }
        }
        /// <summary>
        /// 资源重置
        /// </summary>
        /// <param name="sumConsume"></param>
        /// <param name="consume2"></param>
        public static void RestRes(this List<List<int>> sumConsume)
        {
            if (sumConsume == null)
                return;
            foreach (var it in sumConsume)
            {
                it[2] = 0;
            }
        }
        public static void AddResByList(Dictionary<Vector2Int, int> dic, List<List<int>> resList)
        {
            foreach (List<int> it in resList)
            {
                var key = GetKeyValue(it, out int value);

                if (!dic.ContainsKey(key))
                    dic.Add(key, 0);
                dic[key] += value;
            }
        }
        public static Vector2Int GetKeyValue(List<int> res, out int value)
        {
            value = res[2];
            return new Vector2Int(res[0], res[1]);
        }
    }
}
