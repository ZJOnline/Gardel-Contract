using ETModel;
using ETModel.Proto;
using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager.MistRule
{
    public abstract class MistRule
    {
        public GameDocument GameDoc => GameDocument.Instance;
        protected MistBattleManager Manager => GameDoc.MistBattleManager;

        public MistLootPack LootPack = new MistLootPack();
        public Dictionary<int, int> GoodsTimesDic = new Dictionary<int, int>();

        public abstract EnumMistRuleKind RuleType { get; }
        public abstract void Init();
        public abstract void Unloaded();
        public abstract void Loaded();
        public virtual int RuleName => 32; //默认迷雾胜利

        public virtual int HelpTip => 0;
        public virtual int ExitTip => 2492;

        public MistRule()
        {
            _initMessageDispatcher();
        }

        public virtual void Reset()
        {
            LootPack.Reset();
            GoodsTimesDic.Clear();
        }

        private void _initMessageDispatcher()
        {
            MessageDispatcher.AddListener(MessageId.SC_UpdateMistLootPackInfo, OnReceivedUpdateMistLootPackInfo);
            MessageDispatcher.AddListener(MessageId.SC_UpdateMistCarryInfo, OnReceivedUpdateMistCarryInfo);
            MessageDispatcher.AddListener(MessageId.SC_MistMazeBuyGoodsTimes, OnReceiveMistMazeBuyGoodsTimes);

            //子类GetMethods拿不到基类的方法   
            var handlerAttType = typeof(MessageHandlerAttribute);
            var type = GetType();
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                foreach (var att in method.GetCustomAttributes(handlerAttType, true))
                {
                    if (att is MessageHandlerAttribute msgHandlerAtt)
                    {
                        Action<object> action = (msgObj) =>
                        {
                            method.Invoke(this, new object[] { msgObj });
                        };

                        MessageDispatcher.AddListener(msgHandlerAtt.MsgId, action);
                    }
                }
            }
        }

        public virtual async ETTask UpdateRequest()
        {
            await MessageSendHelper.CsUpdatemistlootpackinfo(new CS_UpdateMistLootPackInfo { Rule = RuleType });
            await MessageSendHelper.CsUpdatemistcarryinfo(new CS_UpdateMistCarryInfo { Rule = RuleType });
            MessageSendHelper.SendById(MessageId.CS_MistMazeBuyGoodsTimes);//这个消息通用的商店购买上线
        }

        public virtual void ReceiveRoomInfoPostHandler() { }


        public void OnReceivedUpdateMistLootPackInfo(object msg_obj)
        {
            if (msg_obj is SC_UpdateMistLootPackInfo msg)
            {
                if (msg.Rule != RuleType) return;

                if (msg.FullUpdate)
                    LootPack.FullUpdateItemInfo(msg.ItemDict);
                else
                    LootPack.UpdateItemInfo(msg.ItemDict);
            }
            EventManager.Dispatch(HotfixEventId.MistLootPackChanged);
        }


        void OnReceiveMistMazeBuyGoodsTimes(object msgObj)
        {
            if (msgObj is SC_MistMazeBuyGoodsTimes msg)
            {
                if (msg.MazeBuyGoodsTimes != null)
                {
                    for (int i = 0; i < msg.MazeBuyGoodsTimes.GoodsId.count; i++)
                    {
                        if (!GoodsTimesDic.ContainsKey(msg.MazeBuyGoodsTimes.GoodsId[i]))
                        {
                            GoodsTimesDic.Add(msg.MazeBuyGoodsTimes.GoodsId[i], msg.MazeBuyGoodsTimes.BuyTimes[i]);
                        }
                        else
                        {
                            GoodsTimesDic[msg.MazeBuyGoodsTimes.GoodsId[i]] = msg.MazeBuyGoodsTimes.BuyTimes[i];
                        }
                    }
                    EventManager.Dispatch(HotfixEventId.MistShopGoodsTimesChanged);
                }
            }
        }


        protected void OnReceivedUpdateMistCarryInfo(object msg_obj)
        {
            if (msg_obj is SC_UpdateMistCarryInfo msg)
            {
                if (msg.Rule != RuleType) return;
                if (msg.FullUpdate)
                {
                    LootPack.FullUpdateCarryInfo(msg.CarryInfoDict);
                }
                else
                    LootPack.UpdateCarryInfo(msg.CarryInfoDict);
            }
            EventManager.Dispatch(HotfixEventId.MistLootPackChanged);
        }



        /// <summary> 每日免费进入次数 </summary>
        public int DailyFreeEntryCount
        {
            get => GameDocument.Instance.MistBattleManager.RuleLoader.UniversalRule.GetDailyFreeEntryCount(RuleType);
        }
    }
}
