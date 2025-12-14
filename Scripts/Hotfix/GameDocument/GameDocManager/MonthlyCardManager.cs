using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.GameManager
{
    public class MonthlyCardManager : GameDocManagerBase, IRevertableManager
    {
        MultiKeyDictionary<MonthlyCardConfig> monthlyCardConfigs;
        public List<MonthCardInfo> MonthCardList;
        public event System.Action<int> BuyMonthCardAction;
        public event System.Action InitMonthCardAction;
        protected override void OnInit()
        {
            monthlyCardConfigs = GameDoc.ExcelLoader.GetExcelData<MonthlyCardConfig>();
        }
        public MonthlyCardConfig GetMothlyCardCfg(int type)
        {
            return monthlyCardConfigs["id"][type];
        }
        public override void Reset()
        {
            MonthCardList = null;
        }
        public async void RequestClaimMonthCard()
        {
            var response = await MessageSendHelper.CsClaimmonthcard(new CS_ClaimMonthCard() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                MonthCardList = response.MonthCardList.ToList();
                InitMonthCardAction?.Invoke();
            }
        }
        public async void RequestBuyMonthCard(int id)
        {
            var response = await MessageSendHelper.CsBuymonthcard(new CS_BuyMonthCard() { MonthType = id });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                MonthCardList[id - 1].RemainDays = response.RemainDays;
                BuyMonthCardAction?.Invoke(id);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        [MessageHandler(MessageId.SC_UpdateMonthCard)]
        public void OnScUpdateMonthCard(SC_UpdateMonthCard notify)
        {
            if (MonthCardList == null)
            {
                return;
            }
            foreach (var it in notify.CarList)
            {
                var item = MonthCardList.FirstOrDefault((s) => s.MonthCardId == it.CardId);
                if (item != null)
                {
                    item.RemainDays = it.RemainDays;
                }
            }
            InitMonthCardAction?.Invoke();
        }

        public void ClientModifyInfo(string productId)
        {
            foreach (var item in MonthCardList)
            {
                var monthlyCardConfig = GameDocument.Instance.MonthlyCardManager.GetMothlyCardCfg(item.MonthCardId);
                if (monthlyCardConfig != null)
                {
                    var temp = GameDocument.Instance.RechargeManager.FindProductIdConfigById(monthlyCardConfig.rechargeproductid);
                    if (temp!=null && productId.Equals(temp))
                    {
                        item.RemainDays = 29;
                        break;
                    }
                }
            }
            InitMonthCardAction?.Invoke();
        }

        #region 特权卡
        public Dictionary<int, PrivilegedCard> privilegeCardDic = new Dictionary<int, PrivilegedCard>();
        public Action action_UpdatePrivilegeCard;
        public async void Send_CS_ClaimPrivilegedCard()
        {
            var response = await MessageSendHelper.CsClaimprivilegedcard(new CS_ClaimPrivilegedCard() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                privilegeCardDic.Clear();
                PrivilegedCard card;
                for (int i = 0; i < response.PrivilegedCards.Count; i++)
                {
                    card = response.PrivilegedCards[i];
                    privilegeCardDic[card.CardId] = card;
                }
                action_UpdatePrivilegeCard?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_UpdatePrivilegedCard)]
        private void OnSC_UpdatePrivilegedCard(SC_UpdatePrivilegedCard request)
        {
            PrivilegedCard card;
            for (int i = 0; i < request.Card.Count; i++)
            {
                card = request.Card[i];
                privilegeCardDic[card.CardId] = card;
                GameDocument.Instance.PlayerManager.AddPrivilegeTimes(card.CardId);
            }
            action_UpdatePrivilegeCard?.Invoke();
        }

        public void RevertManager()
        {
            Send_CS_ClaimPrivilegedCard();
        }
        #endregion
    }
}