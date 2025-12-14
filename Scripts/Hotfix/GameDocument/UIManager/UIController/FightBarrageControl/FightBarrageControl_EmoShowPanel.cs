/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/2 11:07:42
* 文件名：EmoShowPanel
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FightBarrageControl_Emo
    {
        private float m_StartTime;
        private CImage m_Emo;
        public FightBarrageControl_Emo(CImage emo)
        {
            m_Emo = emo;
            HideEmo();
        }
        public void SetEmo(string icon)
        {
            m_StartTime = Time.time;
            m_Emo.SetSprite(icon);
            m_Emo.gameObject.SetActive(true);
        }
        public bool IsDisplay(float currentTime, float displayTime)
        {
            return (currentTime - m_StartTime <= displayTime);
        }
        public void HideEmo()
        {
            m_Emo.gameObject.SetActive(false);
        }
    }
    /// <summary>
    /// 战斗表情展示
    /// </summary>
    public class FightBarrageControl_EmoShowPanel : UIControllerBase, IUILateUpdator
    {
        [UIFieldInit("emos")]
        public List<CImage> emos;

        float emoDisplayTime = 10;
        Queue<FightBarrageControl_Emo> emoPool = new Queue<FightBarrageControl_Emo>();
        Queue<FightBarrageControl_Emo> emoDisplays = new Queue<FightBarrageControl_Emo>();
        protected override void OnAwake()
        {
            foreach (var item in emos)
            {
                emoPool.Enqueue(new FightBarrageControl_Emo(item));
            }
        }
        protected override void OnShow()
        {   
            EventManager.Regist(HotfixEventId.BarrageExpressionMsgReceived, OnFlyMsgReceived);
        }

        private void ClearDisplayEmo()
        {
            while (emoDisplays.Count > 0)
            {
                var emo = emoDisplays.Dequeue();
                emo.HideEmo();
                emoPool.Enqueue(emo);
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.BarrageExpressionMsgReceived, OnFlyMsgReceived);
            ClearDisplayEmo();

        }
        private void OnFlyMsgReceived(object newContent_obj)
        {
            if (newContent_obj is BarrageExpressionData newContent)
            {
                AddEmo(newContent.SpriteName,newContent.SelfMsg);
            }
        }

        /// <summary>
        /// 添加表情
        /// </summary>
        public void AddEmo(string emo, bool self)
        {
            if (emoPool.Count > 0)
            {
                var fightEmo = emoPool.Dequeue();
                fightEmo.SetEmo(emo);
                emoDisplays.Enqueue(fightEmo);
            }
            else if (self)
            {
                var fightEmo = emoDisplays.Dequeue();
                fightEmo.SetEmo(emo);
                emoDisplays.Enqueue(fightEmo);
            }
        }

        public void OnLateUpdate()
        {
            float currentTime = Time.time;
            while (emoDisplays.Count > 0 && (!emoDisplays.Peek().IsDisplay(currentTime, emoDisplayTime)))
            {
                var emo = emoDisplays.Dequeue();
                emo.HideEmo();
                emoPool.Enqueue(emo);
            }
        }
    }
}