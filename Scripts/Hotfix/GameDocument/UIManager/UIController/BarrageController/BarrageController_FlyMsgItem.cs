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
using System.Collections;

namespace ETHotfix
{
    public partial class BarrageController_FlyMsgItem : UIControllerBase
    {
        [UIFieldInit("Text")]
        public Text Content;
        [UIFieldInit("Image")]
        public Image Bg;
        [UIFieldInit("MaskItem")]
        public MaskItem maskItem;
        [UISerializable]
        public float speed = 1.5f;

        private Coroutine m_ani;


        public void SetContent(string content, Vector3 startPos, Color textColor)
        {
            StopAnimation();

            Content.text = content;
            Content.color = textColor;
            Canvas.ForceUpdateCanvases();
            gameObject.transform.position = startPos;
            m_ani = StartCoroutine(flyAnimation());
        }

        public void SetYOffset(float yOffset)
        {
            var temp = gameObject.transform.localPosition;
            temp.y += yOffset;
            gameObject.transform.localPosition = temp;
        }

        public void StopAnimation()
        {
            maskItem.OnExitViewPort -= MaskItem_OnExitViewPort;

            if (m_ani != null)
            {
                StopCoroutine(m_ani);
                m_ani = null;
            }
        }

        IEnumerator flyAnimation()
        {
            yield return null; //下一帧开始监听maskItem的事件,避免初次位置触发OnExitViewPort
            maskItem.OnExitViewPort += MaskItem_OnExitViewPort;
            while (true)
            {
                gameObject.transform.localPosition += new Vector3(-1 * speed, 0, 0);
                yield return null;
            }
        }

        private void MaskItem_OnExitViewPort()
        {
            StopAnimation();
            EventManager.Dispatch(HotfixEventId.BarrageMsgFlyOut, this);
        }
    }
}