using System;
using System.Threading.Tasks;
using GPPlatform;
using UnityEngine;

namespace GPPlatform
{
    public class BindIdCardResult
    {
        public bool CancelBind;
        public string IdCard;
        public string RealName;
    }

    public interface IAntiAddictHandler
    {
        Task<BindIdCardResult> StartBindIdCard();

        //void ShowBindCardTip(AntiBindIdCard.Output result);
        Task ShowBindCardTip(AntiBindIdCard.Output result);
        // 弹窗确认为游客模式 14453
        Task ShowAntiAddictTouristBox();

        // 弹窗确会收到防沉迷影响 14454
        Task ShowAntiAddictEffectBox();

        Task ShowAntiAddictTipst(int code, string tips);
    }

    public static class AntiAddictController
    {
        public enum RetCode
        {
            Success,
            Fail,
            CantPurchase, // 未绑定身份信息或未满8岁不得支付
            BeyondSinglePurchaseLimit16, // 单次充值金额不足
            BeyondMonthPurchaseLimit16, // 月累计充值金额不足
            BeyondSinglePurchaseLimit18, // 单次充值金额不足
            BeyondMonthPurchaseLimit18 // 月累计充值金额不足
        }


        public static int AntiInfoRetCode;
        public static string AntiInfoRetDesc;

        public static IAntiAddictHandler AntiAddictHandler;

        private static string UserId => SDKManager.AccountInfo.UserId;

#if ENABLE_ANTI_ADDICT
        public static bool Enabled = true;
#else
        public static bool Enabled = false;
#endif

        /// <summary>
        /// 环游者平台防沉迷信息，使用前需刷新
        /// </summary>
        private static GetAntiInfo.AntiInfo _hyzAntiInfo;

        /// <summary>
        /// 登录时候防沉迷流程
        /// </summary>
        public static async Task<GetAntiInfo.Output> StartAntiAddictFlow()
        {
            var request = new GetAntiInfo.Output();
            request.RetCode = PlatformAPISetting.SuccessRetCode;
            request.fcmStatus = 0;
            if (!Enabled) return request;

            TAB_BEGINANTICHECK:
            // 初始刷新
            request = await Refresh();
            if (!request.IsSuccess())
            {
                return request;
            }
            if (request.state == 5)
            {
                request.retCode = -1;
                return request;
            }

            //取消游客逻辑
            #region 以前的逻辑
            //switch (request.identity)
            //{
            //    case 0:
            //        {
            //            if (request.state == 0 || request.state == 1)
            //            {
            //                //可以进入游戏
            //                return request;
            //            }
            //            else
            //            {
            //                //需要绑定
            //                goto TAB_BINDIDCARD;
            //            }
            //        }
            //    case 1:
            //        {
            //            //游客身份，提示
            //            await AntiAddictHandler.ShowAntiAddictTouristBox();
            //            return request;
            //        }
            //    case 2:
            //        {
            //            if (request.state == 0 || request.state == 1)
            //            {
            //                //未成年可以进入游戏，但给个提示
            //                await AntiAddictHandler.ShowAntiAddictEffectBox();
            //                return request;
            //            }
            //            else
            //            {
            //                //需要绑定
            //                goto TAB_BINDIDCARD;
            //            }
            //        }
            //}
            #endregion

            if (request.state == 0 || request.state == 1)
            {   //可以进入游戏
                return request;
            }
            else
            {   //需要绑定
                goto TAB_BINDIDCARD;
            }

        //开始绑定流程
        TAB_BINDIDCARD:
            //while (true)
            //{
            // 等待用户输入
            var input = await AntiAddictHandler.StartBindIdCard();
            if (input.CancelBind)
            {
                //不做任何处理
                request.retCode = -1;
                return request;
            }

            // Todo: 防沉迷SDK校验
            var result = await PlatformInterface.AntiBindIdCard(UserId, input.IdCard, input.RealName);
            await AntiAddictHandler.ShowBindCardTip(result);
            if (result.retCode == 616)//重新登录
            {
                request.retCode = -1;
                request.fcmStatus = 5;
                return request;
            }
            else
            {
                goto TAB_BEGINANTICHECK;
            }
            //}
        }

        /// <summary>
        /// 防沉迷信息刷新
        /// </summary>
        public static async Task<GetAntiInfo.Output> Refresh()
        {
            var request = new GetAntiInfo.Output();
            request.RetCode = PlatformAPISetting.SuccessRetCode;
            request.fcmStatus = 0;
            if (!Enabled) return request;

            var result = await PlatformInterface.GetAntiInfo(UserId);
            if (result.IsSuccess())
            {
                if (result.antiInfo != null)
                {
                    _hyzAntiInfo = result.antiInfo;

                    if (_hyzAntiInfo.antiUnderageInfo != null && _hyzAntiInfo.antiUnderageInfo.underageEnable == 0)
                    {
                        Enabled = false;
                        Debug.Log("StartAntiAddictFlow:Enabled = false, from remote setting!");
                    }
                    if (_hyzAntiInfo.antiTouristsInfo != null && _hyzAntiInfo.antiTouristsInfo.isTourists == 1)
                    {
                        TouristsRegisterExtension.isTourists = true;
                    }
                    else
                    {
                        TouristsRegisterExtension.isTourists = false;
                    }
                }
                return result;
            }
            else
            {
                //Debug.LogError("AntiAddictRefreshFailed!");
                return result;
            }
        }


        /// <summary>
        /// 是否已经绑定身份状态
        /// </summary>
        public static bool HasBindIdCard()
        {
            return _hyzAntiInfo!=null&&_hyzAntiInfo.antiUnderageInfo != null && _hyzAntiInfo.antiUnderageInfo.isBindIdCard == 1;
        }

        /// <summary>
        /// 是否收到防沉迷系统影响，一般需要提示一下
        /// </summary>
        public static bool HasUnderageEffect()
        {
            if (!Enabled) return false;

            // 目前只能用充值payAgeFlag来判断
            return _hyzAntiInfo.antiPayInfo == null || _hyzAntiInfo.antiPayInfo.payAgeFlag != 4;
        }

        /// <summary>
        /// 防沉迷绑定身份证
        /// </summary>
        /// <param name="idCard">身份证</param>
        /// <param name="realName">真实姓名</param>
        public static async Task<bool> AntiBindIdCard(string idCard, string realName)
        {
            var result = await PlatformInterface.AntiBindIdCard(UserId, idCard, realName);
            return result.IsSuccess();
        }

        /// <summary>
        /// 能否购买，是否开启支付相关功能
        /// </summary>
        /// <returns></returns>
        public static RetCode CanPurchase()
        {
            if (!Enabled) return RetCode.Success;

            if (_hyzAntiInfo.antiPayInfo == null || _hyzAntiInfo.antiPayInfo.canPay != 1)
            {
                return RetCode.CantPurchase;
            }

            return RetCode.Success;
        }

        /// <summary>
        /// 能否购买指定人民币数额商品
        /// </summary>
        /// <returns></returns>
        public static RetCode CanPurchaseThisItem(float rmb)
        {
            var payRetCode = CanPurchase();
            if (payRetCode != RetCode.Success || Enabled == false)
            {
                return payRetCode;
            }

            if (_hyzAntiInfo.antiPayInfo.payLock == 1)
            {
                if (rmb > _hyzAntiInfo.antiPayInfo.singlePay)
                {
                    if (_hyzAntiInfo.antiPayInfo.payAgeFlag == 2 ||
                        _hyzAntiInfo.antiPayInfo.payAgeFlag == 1) //未满16
                    {
                        return RetCode.BeyondSinglePurchaseLimit16;
                    }
                    return RetCode.BeyondSinglePurchaseLimit18;
                }

                if (_hyzAntiInfo.antiPayInfo.paySum + rmb > _hyzAntiInfo.antiPayInfo.limitPay)
                {
                    if (_hyzAntiInfo.antiPayInfo.payAgeFlag == 2 ||
                        _hyzAntiInfo.antiPayInfo.payAgeFlag == 1) //未满16
                    {
                        return RetCode.BeyondMonthPurchaseLimit16;
                    }
                    return RetCode.BeyondMonthPurchaseLimit18;
                }
            }

            return RetCode.Success;
        }
    }
}