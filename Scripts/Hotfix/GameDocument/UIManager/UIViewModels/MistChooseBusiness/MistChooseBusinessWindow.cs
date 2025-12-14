/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/29 10:44:44
* 文件名：MistChooseBusinessWindow
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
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
    /// <summary>
    /// 贪欲商人中途胜利失败界面
    /// </summary>
    [UIViewModel("MistChooseBusinessWindow", EnumUIType.Window)]
    public partial class MistChooseBusinessWindow : UIViewModelBase
    {
        long m_TargetId;
        const string cardImg = "mwsl_kapai_{0}";
        bool isDead = false;
        protected override void OnAwake()
        {
            bigBtn_ButtonEx.onClick.Add(OnChoesBig);
            smallBtn_ButtonEx.onClick.Add(OnChoesSmall);
            Btn_Close3.onClick.Add(Hide);
        }
        protected override void OnClickMask()
        {

        }
        private void OnChoesBig()
        {
            MistBattleEnvironment.Instance.EventInvoker.ChooseBusinessManResult(m_TargetId, 1);
            PlayEffect(true);
        }

        private void OnChoesSmall()
        {
            MistBattleEnvironment.Instance.EventInvoker.ChooseBusinessManResult(m_TargetId, 0);
            PlayEffect(false);
        }
        Coroutine cor;
        void PlayEffect(bool isBig)
        {
            if (cor != null)
            {
                StopCoroutine(cor);
            }
            cor = StartCoroutine(ShowEffect(isBig));
        }
        IEnumerator ShowEffect(bool isBig)
        {
            GameObject effect = null;
            if (isBig)
            {
                effect = bigEffect;
            }
            else
            {
                effect = smallEffect;
            }
            effect.gameObject.SetActive(false);
            yield return new WaitForFixedUpdate();
            effect.gameObject.SetActive(true);
        }
        protected override void OnShow()
        {
            bigEffect.gameObject.SetActive(false);
            smallEffect.gameObject.SetActive(false);
            EventManager.Regist(EventId.OnMistBusinessManDead, OnMistBusinessManDead);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistBusinessManDead, OnMistBusinessManDead);
            if (cor != null)
                StopCoroutine(cor);
            cor = null;
        }


        private void OnMistBusinessManDead(object obj)
        {
            long unityId = (long)obj;
            if (m_TargetId == unityId)
            {
                isDead = true;
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6501], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                {
                    Hide();
                });
            }
        }

        public void InitView(long targetId, int number)
        {
            isDead = false;
            m_TargetId = targetId;
            leftNumber.SetSprite(string.Format(cardImg, number));
            rightNumber.gameObject.SetActive(false);
            fanpai.StopAnimationInFirst();
        }
        public async void SetResult(SC_BusinessManResult msg, System.Action onfinsh)
        {
            rightNumber.gameObject.SetActive(true);
            rightNumber.SetSprite(string.Format(cardImg, msg.ResultDigit));
            fanpai.Play();
            Btn_Close3.gameObject.SetActive(false);
            await 1.5f;
            Hide();
            if (!isDead)
                onfinsh?.Invoke();
        }
    }
}