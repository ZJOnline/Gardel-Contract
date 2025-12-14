using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public class ExchangeGoldManager : GameDocManagerBase
    {
        MultiKeyDictionary<GoldExchange> goldExchanges;
        MultiKeyDictionary<VIPConfig> vIPConfigs;
        public StrLib strLib;
        public event System.Action UpdateExchange;
        public PlayerManager PlayerManager
        {
            get { return GameDoc.PlayerManager; }
        }

        public int FreeCountMax;
        private double eachTimegold
        {
            get
            {
                return PlayerManager.ExchangeGold.OutputRate / (double)GameDoc.GameConfig.mainlineonhookrefreash;
            }
        }

        protected override void OnInit()
        {
            base.OnInit();
            strLib = GameDoc.StrLib;
            goldExchanges = GameDoc.ExcelLoader.GetExcelData<GoldExchange>();
            vIPConfigs = GameDoc.ExcelLoader.GetExcelData<VIPConfig>();
            FreeCountMax = GetExFreeCount();

        }
        bool isRecv = true;
        public void ReqGoldExchange(bool mul)
        {
            if (isRecv)
            {
                MessageSendHelper.Send(new CS_GoldExchange() { IsMultiple = mul });
                isRecv = false;
            }
        }
        [MessageHandler(MessageId.SC_GoldExchange)]
        public void OnGoldExchange(SC_GoldExchange respones)
        {
            if (respones.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PlayerManager.ExchangeGold = respones.NewInfo;
                TipsView.ShowTipsView(strLib[948]);
                UpdateExchange?.Invoke();
                isRecv = true;
            }
            else
            {
                TipsView.ShowTipsView(respones.RetCode.RetCode_, respones.RetCode.Params);
                isRecv = true;
            }
        }
        [MessageHandler(MessageId.SC_RefreshGoldExchangeInfo)]
        public void OnGoldExchange(SC_RefreshGoldExchangeInfo respones)
        {
            PlayerManager.ExchangeGold = respones.NewInfo;
            UpdateExchange?.Invoke();
        }
        public int GetMaxVip()
        {
            int maxLevel = 0;
            foreach (VIPConfig config in vIPConfigs)
            {
                if (maxLevel < config.id)
                {
                    maxLevel = config.id;
                }
            }
            return maxLevel;
        }
        public GoldExchange GetExConfig(int exCount)
        {
            GoldExchange goldExchange = null;
            foreach (GoldExchange it in goldExchanges)
            {
                if (it.exchangetimes == exCount + 1)
                {
                    return it;
                }
                goldExchange = it;
            }
            return goldExchange;
        }


        public int GetExFreeCount()
        {
            return goldExchanges.Where(s => s.exneeddiamond == 0).Count();
        }


        /// <summary>
        /// 获得兑换金币
        /// </summary>
        /// <param name="vipLevel"></param>
        /// <param name="exCount"></param>
        /// <returns></returns>
        public long GetGoldExNumber(bool isMultiple)
        {
            GoldExchange exConfig = GetExConfig(PlayerManager.ExchangeGold.GoldExTimes);
            float multipleNumber = isMultiple ? exConfig.multiplenumber / PropertyUtil.PROPERTY_RATE : 1;
            float addtion = 1f;
            if (exConfig.vipaddtion)
            {
                addtion = 1 + (PlayerManager.VipAddition.glodexaddtion / 100f);
            }
            long number = (long)(addtion * exConfig.time * eachTimegold * multipleNumber);
            Debug.Log($"({addtion} * {exConfig.time} * {PlayerManager.ExchangeGold.OutputRate} / (float){GameDoc.GameConfig.mainlineonhookrefreash} * {multipleNumber} = {number})");
            return number;
        }
        /// <summary>
        /// 兑换消耗
        /// </summary>
        /// <returns></returns>
        public int GetExConsume(bool isMultiple)
        {
            GoldExchange exConfig = GetExConfig(PlayerManager.ExchangeGold.GoldExTimes);
            return isMultiple ? exConfig.multipleexneeddiamond : exConfig.exneeddiamond;
        }
        public override void Reset()
        {
            isRecv = true;
        }
    }
}
