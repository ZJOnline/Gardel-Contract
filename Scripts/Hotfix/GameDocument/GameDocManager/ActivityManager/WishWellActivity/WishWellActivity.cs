using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public class WishWellActivity : Activity, IRequestableActivity
    {
        public override string Name => GameDocument.Instance.StrLib[2950];
        private Dictionary<int, WishData> m_wishesByDay = new Dictionary<int, WishData>();

        /// <summary> 获取最后一个愿望的开启时间 </summary>
        public long MaxOpenTime
        {
            get
            {
                long res = 0;
                foreach (var wishData in m_wishesByDay.Values)
                {
                    var temp = wishData.OpenWishTime.DateTimeToTimestamp();
                    res = res >= temp ? res : temp;
                }

                return res;
            }
        }

        /// <summary> 获取最前一个愿望的开启时间 </summary>
        public long MinOpenTime
        {
            get
            {
                long res = 0;
                foreach (var wishData in m_wishesByDay.Values)
                {
                    var temp = wishData.OpenWishTime.DateTimeToTimestamp();
                    if (res == 0)
                        res = temp;
                    else
                        res = res >= temp ? temp : res;
                }

                return res;
            }
        }

        /// <summary> 许愿池功能开放等级 </summary>
        public int NeedLevel => GameDocument.Instance.GameConfig.wishwellneedlv;

        /// <summary> 指示是否需要弹出许愿池提示 </summary>
        public bool NeedPopBanner
        {
            get
            {
                if (GameDocument.Instance.GameConfig.wishwellbannerpoplevel > GameDocument.Instance.PlayerManager.PlayerLv) return false;
                if (NeedLevel > GameDocument.Instance.PlayerManager.PlayerLv) return false;
                if (!HasWishCanOption()) return false;

                var lastPopTime = CommonTools.TimestampToDateTime(long.Parse(PlayerPrefsTool.WishBannerUI_PopTime.GetValue()));
                if ((DateTime.Now - lastPopTime).TotalDays < 1) return false;

                return true;
            }
        }

        public WishWellActivity(ClientActivity activityData)
            : base(activityData)
        {
            foreach (Excel.WishWellConfig conf in GameDocument.Instance.ExcelLoader.GetExcelData<Excel.WishWellConfig>())
            {
                WishData wishObj = new WishData(conf);

                m_wishesByDay.Add(conf.claimday, wishObj);
            }

            MessageDispatcher.AddListener(MessageId.SC_WishWellUpdate, OnReceivedWishWellUpdate);
        }

        /// <summary> 从所有愿望重获取一个可领取或可许愿的愿望 </summary>
        /// <returns></returns>
        public WishData GetTargetWish()
        {
            WishData targetWish = null;
            foreach (var wish in m_wishesByDay.Values)
            {
                if (wish.IsClaimd) continue;

                if (wish.NeedRemedyClaim || wish.NeedRemedySelectWish) continue;

                targetWish = wish; break;
            }

            return targetWish;
        }

        private void OnReceivedWishWellUpdate(object obj)
        {
            if (obj is SC_WishWellUpdate msg)
            {
                //更新愿望数据
                foreach (var wishItem in msg.Wish)
                {
                    foreach (var wish in m_wishesByDay.Values)
                    {
                        if (wish.WishIndex == wishItem.WishIndex)
                            wish.Update(wishItem);
                    }
                }
                //更新活动时间信息
                UpdateActivityCycleInfo(msg.TimeInfo);

            }
        }

        public async ETTask RequestServerData()
        {
            CS_GetWishWellInfo request = new CS_GetWishWellInfo();
            var response = await MessageSendHelper.CsGetwishwellinfo(request);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //更新愿望数据
                foreach (var wishItem in response.WishList)
                {
                    foreach (var wish in m_wishesByDay.Values)
                    {
                        if (wish.WishIndex == wishItem.WishIndex)
                            wish.Update(wishItem);
                    }
                }
            }
        }

        public WishData GetWishDataByDay(int day)
        {
            return m_wishesByDay[day];
        }

        public IEnumerable<WishData> GetAllWishItem()
        {
            return m_wishesByDay.Values;
        }

        /// <summary> 指示是否有愿望可以许愿或者领取 </summary>
        /// <returns></returns>
        public bool HasWishCanOption()
        {
            foreach (var wish in m_wishesByDay.Values)
            {
                var state = WishFSM.CalcCurrentWish(wish);
                if (state == UIStateEnum.WaitClaim || state == UIStateEnum.WaitSelectWish)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
