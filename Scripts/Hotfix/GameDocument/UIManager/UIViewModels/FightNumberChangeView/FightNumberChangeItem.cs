using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class FightNumberChangeItem : UIControllerBase
    {
        [UIFieldInit("animation")]
        public UnityEngine.Animation animation_Animation;
        [UIFieldInit("animation")]
        public UnityEngine.UI.HorizontalLayoutGroup animation_HorizontalLayoutGroup;
        [UIFieldInit("animation")]
        public UnityEngine.UI.ContentSizeFitter animation_ContentSizeFitter;
        [UIFieldInit("addNumber")]
        public UnityEngine.UI.Text addNumber;
        [UIFieldInit("reduceNumber")]
        public UnityEngine.UI.Text reduceNumber;
        [UIFieldInit("typeImage")]
        public GameClass.UI.LocalizationImage typeImage;
        [UIFieldInit("lastNumber")]
        public Text lastNumber;

        [UISerializable]
        public float numberRollTime = 1f;
        [UISerializable]
        public string showClipName = "ui_fightChange_Show";
        [UISerializable]
        public string hideClipName = "ui_fightChange_Hide";
        bool isShowRollNumber = false;

        public System.Action<FightNumberChangeItem> PlayeEndAction;
        long m_oldNumber;
        long m_numberChange;
        RollNumber rollNumber = new RollNumber();
        float showTime;
        float hideTime;
        float rollNumberTime = 2f;

        protected override void OnAwake()
        {
            rollNumber.duration = numberRollTime;
            rollNumber.numberChange += OnRollNumber;
            AnimationEventUtil eventUtil = animation_Animation.AddAnimationEventUtil();
            eventUtil.PlayeEnd = OnAnimationEnd;
            foreach (AnimationState it in animation_Animation)
            {
                it.clip.AddPlayEndEvent();
            }
            showTime = animation_Animation.GetClip(showClipName).length + 1;
            hideTime = animation_Animation.GetClip(hideClipName).length + 1;
        }

        private void OnAnimationEnd(string obj)
        {
            if (obj == showClipName)
            {
                if (isShowRollNumber)
                {
                    long endNumber = m_oldNumber + m_numberChange;
                    rollNumber.isPlayRoll = true;
                    rollNumber.SetNumber(endNumber);
                    WaitAnimation(rollNumberTime, string.Empty);
                }
                else
                {
                    WaitAnimation(hideTime, hideClipName);
                    animation_Animation.Play(hideClipName);
                }
            }
            else
            {
                ResetIE();
                PlayeEndAction?.Invoke(this);
            }
        }
        async void OnRollNumber(long number)
        {
            long endNumber = m_oldNumber + m_numberChange;
            if (number == endNumber)
            {
                animation_Animation.Play(hideClipName);
                SetChangeNumber(0);
                lastNumber.text = endNumber.ToKMString();
                await 0.05f;
                if (TransObjUtil.IsGameObjectNull(gameObject))
                    return;
                reduceNumber.gameObject.SetActive(false);
                addNumber.gameObject.SetActive(false);
            }
            else
            {
                SetChangeNumber(endNumber - number);
                lastNumber.text = number.ToKMString();
            }
        }

        private void SetChangeNumber(long numberChange)
        {
            if (numberChange > 0)
            {
                addNumber.text = string.Format(GameDocument.Instance.StrLib[1680], Mathf.Abs(numberChange).ToKMString());
            }
            else if (numberChange < 0)
            {
                reduceNumber.text = string.Format(GameDocument.Instance.StrLib[1681], Mathf.Abs(numberChange).ToKMString());
            }
            else
            {
                reduceNumber.text = string.Format(GameDocument.Instance.StrLib[1681], ColorStringUtil.Zero);
                addNumber.text = string.Format(GameDocument.Instance.StrLib[1680], ColorStringUtil.Zero);
            }
        }

        public void PlayEffect(long numberChange, string typeImgName, long oldNumber)
        {
            m_numberChange = numberChange;
            m_oldNumber = oldNumber;
            reduceNumber.gameObject.SetActive(numberChange < 0);
            addNumber.gameObject.SetActive(numberChange >= 0);
            SetChangeNumber(numberChange);


            typeImage.SetSprite(typeImgName);
            isShowRollNumber = oldNumber > 0;
            lastNumber.gameObject.SetActive(isShowRollNumber);
            if (isShowRollNumber)
            {
                lastNumber.text = oldNumber.ToKMString();
                rollNumber.isPlayRoll = false;
                rollNumber.SetNumber(oldNumber);
            }
            animation_Animation.Play(showClipName);
            WaitAnimation(showTime, showClipName);
        }
        Coroutine cor;
        void ResetIE()
        {
            if (cor != null)
                StopCoroutine(cor);
            cor = null;
        }
        void WaitAnimation(float time, string clipName)
        {
            ResetIE();
            cor = StartCoroutine(WaitForIE(time, clipName));
        }
        IEnumerator WaitForIE(float time, string clipName)
        {
            yield return new WaitForSeconds(time);
            if (string.IsNullOrEmpty(clipName))
            {
                OnRollNumber(m_oldNumber + m_numberChange);
            }
            else
            {
                OnAnimationEnd(clipName);
            }
        }
        protected override void OnHide()
        {
            ResetIE();
        }

    }
}