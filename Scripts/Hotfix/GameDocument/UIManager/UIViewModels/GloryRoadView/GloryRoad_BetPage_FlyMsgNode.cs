using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class GloryRoad_BetPage_FlyMsgNode : UIControllerBase
    {
        static readonly Color FLYMSG_COLOR_SELF = "#22ff11ff".ToColor();

        [UIFieldInit("MsgStartPos")]
        public RectTransform MsgStartPos;
        [UIFieldInit("FlyMsgTemplate")]
        public GameObject FlyMsgTemplate;

        Queue<GloryRoad_FlyMsgItem> m_runtimeItemPool = new Queue<GloryRoad_FlyMsgItem>();
        List<List<GloryRoad_FlyMsgItem>> m_runtimeFlyingItem = new List<List<GloryRoad_FlyMsgItem>>();

        protected override void OnAwake()
        {
            FlyMsgTemplate.SetActiveEx(false);
            EventManager.Regist(HotfixEventId.OnGloryRoadBettingMsgFlyOut, OnFlyMsgOut);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnGloryRoadBettingMsgFlyOut, OnFlyMsgOut);
        }

        protected async override void OnShow()
        {
            EventManager.Regist(HotfixEventId.OnGloryRoadBettingMsgReceived, OnFlyMsgReceived);
            foreach (var item in GameDocument.Instance.GloryRoadManager.BettingManul.DequeueCacheChatMsg())
            {
                await 1f;
                if (gameObject == null || !gameObject.activeInHierarchy) return;
                BeginFlyMsg(item.ToString(), item.PlayerId == GameDocument.Instance.PlayerManager.PlayerId);
            }
        }
        List<GloryRoad_FlyMsgItem> tempList = new List<GloryRoad_FlyMsgItem>();
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnGloryRoadBettingMsgReceived, OnFlyMsgReceived);
            tempList.Clear();
            foreach (var list in m_runtimeFlyingItem)
            {
                foreach (var item in list)
                {
                    tempList.Add(item);
                }
            }
            foreach (var item in tempList)
            {
                item.StopAnimation();
                OnFlyMsgOut(item);
            }
        }

        private void OnFlyMsgReceived(object newContent_obj)
        {
            if (newContent_obj is GloryBettingManul.BettingChatMsg newContent)
            {
                BeginFlyMsg(newContent.ToString(), newContent.PlayerId == GameDocument.Instance.PlayerManager.PlayerId);
            }
        }

        private void OnFlyMsgOut(object flyMsg_obj)
        {
            if (flyMsg_obj is GloryRoad_FlyMsgItem flyItem)
            {
                flyItem.gameObject.SetActiveEx(false);
                foreach (var list in m_runtimeFlyingItem)
                    list.Remove(flyItem);
                m_runtimeItemPool.Enqueue(flyItem);
            }
        }

        private void BeginFlyMsg(string content, bool selfMsg)
        {
            if (gameObject == null) return;

            GloryRoad_FlyMsgItem newItem = null;
            if (m_runtimeItemPool.Count == 0)
            {
                var go = GameObject.Instantiate(FlyMsgTemplate, gameObject.transform);
                newItem = AddMissingController<GloryRoad_FlyMsgItem>(go);
            }
            else
            {
                newItem = m_runtimeItemPool.Dequeue();
            }

            newItem.gameObject.SetActiveEx(true);
            var pos = MsgStartPos.position;
            newItem.SetContent(content, pos, selfMsg ? FLYMSG_COLOR_SELF : Color.white);
            var width = newItem.maskItem.HostRectTrans.rect.width;
            int i = 0;
            for (; i < m_runtimeFlyingItem.Count; i++)
            {
                var list = m_runtimeFlyingItem[i];

                if (list.Count == 0) break;

                var flyingItem = list[list.Count - 1];
                if (MsgStartPos.localPosition.x - (flyingItem.gameObject.transform.localPosition.x + flyingItem.Bg.rectTransform.rect.width) > 10)
                {
                    break;
                }
            }
            newItem.SetYOffset(-i * 40);
            while (m_runtimeFlyingItem.Count <= i) m_runtimeFlyingItem.Add(new List<GloryRoad_FlyMsgItem>());
            m_runtimeFlyingItem[i].Add(newItem);
        }
    }
}
