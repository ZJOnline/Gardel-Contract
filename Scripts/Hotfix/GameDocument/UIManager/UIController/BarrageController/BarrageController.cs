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
    /// <summary>
    /// 表情弹幕
    /// </summary>
    public class BarrageExpressionData
    {
        public bool SelfMsg { get; }
        public string SpriteName { get; }
        public BarrageExpressionData( string spriteName, bool isSelf)
        {
            SpriteName = spriteName;
            SelfMsg = isSelf;
        }
    }
    public class BarrageMsgData
    {
        public string Content;
        public bool SelfMsg;
        public bool IsDirty;
        public BarrageMsgData(string content, bool isSelf)
        {
            Content = content;
            SelfMsg = isSelf;
        }
    }

    public partial class BarrageController : UIControllerBase, IUILateUpdator
    {

        static readonly Color FLYMSG_COLOR_SELF = "#22ff11ff".ToColor();

        [UIFieldInit("MsgStartPos")]
        public RectTransform MsgStartPos;
        [UIFieldInit("FlyMsgTemplate")]
        public GameObject FlyMsgTemplate;
        /// <summary>
        /// 最大行数
        /// </summary>
        [UISerializable]
        public int MaxLineCount = 10;
        [UISerializable]
        public int CacheCount = 4;
        /// <summary>
        /// 多长时间显示缓存数据
        /// </summary>
        [UISerializable]
        public float ShowCacheInterval = 0.2f;



        Queue<BarrageController_FlyMsgItem> m_runtimeItemPool = new Queue<BarrageController_FlyMsgItem>();
        List<List<BarrageController_FlyMsgItem>> m_runtimeFlyingItem = new List<List<BarrageController_FlyMsgItem>>();
        Queue<BarrageMsgData> m_cachMsg = new Queue<BarrageMsgData>();
        Queue<BarrageMsgData> m_importantMsg = new Queue<BarrageMsgData>();

        float lastFlyMsgTime;

        protected override void OnAwake()
        {
            FlyMsgTemplate.SetActiveEx(false);
            EventManager.Regist(HotfixEventId.BarrageMsgFlyOut, OnFlyMsgOut);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.BarrageMsgFlyOut, OnFlyMsgOut);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.BarrageMsgReceived, OnFlyMsgReceived);
        }
        /// <summary>
        /// 显示缓存记录
        /// </summary>
        public async void ShowCacheMsg(List<BarrageMsgData> msgDatas)
        {
            foreach (var item in msgDatas)
            {
                await 1f;
                if (gameObject == null || !gameObject.activeInHierarchy) return;
                BeginFlyMsg(item);
            }
        }

        List<BarrageController_FlyMsgItem> tempList = new List<BarrageController_FlyMsgItem>();
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.BarrageMsgReceived, OnFlyMsgReceived);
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
            if (newContent_obj is BarrageMsgData newContent)
            {
                BeginFlyMsg(newContent);
            }
        }

        private void OnFlyMsgOut(object flyMsg_obj)
        {
            if (flyMsg_obj is BarrageController_FlyMsgItem flyItem)
            {
                flyItem.gameObject.SetActiveEx(false);
                foreach (var list in m_runtimeFlyingItem)
                    list.Remove(flyItem);
                m_runtimeItemPool.Enqueue(flyItem);
            }
        }

        private bool BeginFlyMsg(BarrageMsgData data)
        {
            if (gameObject == null) return false;

            if (!data.IsDirty)
                lastFlyMsgTime = Time.time;
            string content = data.Content;
            bool selfMsg = data.SelfMsg;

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
            if (i > MaxLineCount)//超出最大显示的行数
            {
                if (!data.IsDirty)//超出最大显示，先缓存然后再显示
                {
                    data.IsDirty = true;
                    if (data.SelfMsg)
                    {
                        m_importantMsg.Enqueue(data);
                    }
                    else
                    {
                        if (m_cachMsg.Count >= CacheCount)
                        {
                            m_cachMsg.Dequeue();
                        }
                        m_cachMsg.Enqueue(data);
                    }
                }

                return false;
            }


            BarrageController_FlyMsgItem newItem = null;
            if (m_runtimeItemPool.Count == 0)
            {
                var go = GameObject.Instantiate(FlyMsgTemplate, gameObject.transform);
                newItem = AddMissingController<BarrageController_FlyMsgItem>(go);
            }
            else
            {
                newItem = m_runtimeItemPool.Dequeue();
            }

            newItem.gameObject.SetActiveEx(true);
            var pos = MsgStartPos.position;
            newItem.SetContent(content, pos, selfMsg ? FLYMSG_COLOR_SELF : Color.white);


            newItem.SetYOffset(-i * 40);
            while (m_runtimeFlyingItem.Count <= i) m_runtimeFlyingItem.Add(new List<BarrageController_FlyMsgItem>());
            m_runtimeFlyingItem[i].Add(newItem);
            return true;
        }

        public void OnLateUpdate()
        {
            if (m_importantMsg.Count > 0)
            {
                for (int i = 0; i < m_importantMsg.Count; i++)
                {
                    if (BeginFlyMsg(m_importantMsg.Peek()))
                    {
                        m_importantMsg.Dequeue();
                    }
                }
            }
            if (m_cachMsg.Count > 0 && Time.time - lastFlyMsgTime >= ShowCacheInterval)
            {
                for (int i = 0; i < m_cachMsg.Count; i++)
                {
                    if (BeginFlyMsg(m_cachMsg.Peek()))
                    {
                        m_cachMsg.Dequeue();
                    }
                }
                lastFlyMsgTime = Time.time;
            }
            //if (Input.GetKeyDown(KeyCode.A))
            //{
            //    string str = string.Empty;
            //    int count = UnityEngine.Random.Range(3, 20);
            //    while (count-- > 0) str += "o";
            //    EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(str, false));
            //}
            //if (Input.GetKeyDown(KeyCode.B))
            //{
            //    string str = string.Empty;
            //    int count = UnityEngine.Random.Range(3, 18);
            //    while (count-- > 0) str += "o";
            //    EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(str, true));
            //}
        }
    }
}