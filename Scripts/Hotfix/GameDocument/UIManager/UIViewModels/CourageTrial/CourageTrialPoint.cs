using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;
using ETModel;
using System;
using ETHotfix.UI;

namespace ETHotfix
{
    public enum PointState
    {
        NotPass,
        Passed,
        WillChallenge
    }
    public interface ICourageTrialPoint
    {
        void SetSate(PointState state);
        void PlayNextEffect(float time);
    }
    public class CourageTrialPoint : UIControllerBase, ICourageTrialPoint, IHeedCallUI
    {
        [UIFieldInit("PassedFlag")]
        public UnityEngine.UI.Image PassedFlag;
        [UIFieldInit("NotPassFlag")]
        public UnityEngine.UI.Image NotPassFlag;
        [UIFieldInit("NextTag")]
        public UnityEngine.GameObject NextTag;
        [UIFieldInit("NextArrow")]
        public UnityEngine.GameObject NextArrow;
        [UIFieldInit("nextEffect")]
        public UnityEngine.GameObject nextEffect;
        [UIFieldInit("PassedText")]
        public GameClass.UI.LocalizationText PassedText;
        [UIFieldInit("NotPassText")]
        public UnityEngine.UI.Text NotPassText;


        Excel.BraveChallengePoint cfg;

        public PointState State { get; private set; }
        private float arrowY = 85f;
        float duration = 0.5f;
        int id;
        RectTransform rectTransform;
        public System.Action<int> ChoesAction;
        public Vector2 Pos
        {
            get { return rectTransform.position; }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.TheCourageTrialViewOnePoint };

        public IPointerClickHandler InterableUI => gameObject.GetComponent<EventTrigger>();

        protected override void OnAwake()
        {
            rectTransform = gameObject.GetComponent<RectTransform>();
            gameObject.GetComponent<Graphic>().AddListener(EventTriggerType.PointerClick, OnChoesDiffculty);
        }

        private void OnChoesDiffculty(BaseEventData obj)
        {
            ChoesAction?.Invoke(id);
        }

        public void Init(int id, PointState state = PointState.NotPass)
        {
            this.State = state;
            this.id = id;
            int index = GameDocument.Instance.CourageTrialManager.FightPointIndexDic[id];
            cfg = GameDocument.Instance.CourageTrialManager.GetChallengePointCfg(id);
            PassedText.text = GameDocument.Instance.StrLib[534];
            NotPassText.text = GameDocument.Instance.StrLib[cfg.nodename];
            UpdateSate();
        }
        public void SetSate(PointState state)
        {
            this.State = state;
            UpdateSate();
        }
        public void UpdateSate()
        {
            switch (State)
            {
                case PointState.Passed:
                    PassedFlag.gameObject.SetActive(true);
                    NotPassFlag.gameObject.SetActive(false);
                    NextArrow.gameObject.SetActive(false);
                    NextTag.SetActive(false);
                    PassedFlag.SetSprite(GameDocument.Instance.StrImgeLib[cfg.smallicon], true);
                    break;
                case PointState.NotPass:
                    PassedFlag.gameObject.SetActive(false);
                    NotPassFlag.gameObject.SetActive(true);
                    NextArrow.gameObject.SetActive(false);
                    NextTag.SetActive(false);
                    NotPassFlag.SetSprite(GameDocument.Instance.StrImgeLib[cfg.smallicon], true);
                    break;
                case PointState.WillChallenge:
                    PassedFlag.gameObject.SetActive(false);
                    NotPassFlag.gameObject.SetActive(true);
                    NextArrow.gameObject.SetActive(true);
                    NextTag.SetActive(true);
                    NotPassFlag.SetSprite(GameDocument.Instance.StrImgeLib[cfg.bigicon], true);
                    break;
            }
        }
        public float effectTime = 1f;
        Coroutine coroutine;
        private UIEffectObject effect;

        public void PlayNextEffect(float time)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            coroutine = StartCoroutine(PlayNextEffectIe(time));
        }
        IEnumerator PlayNextEffectIe(float time)
        {
            NotPassFlag.gameObject.SetActive(false);
            yield return new WaitForSeconds(time);
            CreateEffect();
            yield return new WaitForSeconds(effectTime);
            nextEffect.SetActive(false);
            NotPassFlag.gameObject.SetActive(true);
        }
        string effectName;
        public void CreateEffect()
        {
            if (effect != null && effectName != GameDocument.Instance.StrImgeLib[cfg.effect])
            {
                ReleaseUIEffect(effect);
            }
            if (effect == null || effectName != GameDocument.Instance.StrImgeLib[cfg.effect])
            {
                effectName = GameDocument.Instance.StrImgeLib[cfg.effect];
                effect = CreateUIEffect(effectName, nextEffect.transform);
                effect.gameObject.transform.localPosition = Vector3.zero;
            }
        }
        protected override void OnHide()
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.TheCourageTrialViewOnePoint)
            {
                return State == PointState.WillChallenge;
            }
            return false;
        }
    }
}