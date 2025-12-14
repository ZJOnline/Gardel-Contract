using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using UnityEngine.EventSystems;
using ETHotfix.UI;
using System;

namespace ETHotfix
{
    public class NewbeeUI_PointerController : UIControllerBase, IUILateUpdator
    {
        [UIFieldInit("DescribNode")]
        public Transform DescribNode;
        [UIFieldInit("DescribTxt")]
        public Text DescribTxt;
        [UIFieldInit("PointerNode")]
        public Transform PointerNode;
        [UIFieldInit("TargetBorder")]
        public RectTransform TargetBorder;
        [UIFieldInit("Halo")]
        public Transform HaloEffectNode;

        RectTransform Target;

        public Vector2 PointerOffset { get; private set; }
        public bool ForceWaitButtonClick { get; private set; }
        public bool ClickTarget { get; private set; }
        public Func<ETTask<GameObject>> TargetFinder { get; private set; }

        private Vector2 DescribOffset;

        private bool isClick;
        private float m_effectScale;
        private int m_audioId;
        private float m_delayAudio;
        private AudioSource m_playedAudio;

        public async ETTask SetTarget(
        Func<ETTask<GameObject>> targetFinder,
        bool clickTarget,
        int describTxt,
        int audioId,
        float delayAudioPlay,
        Vector2 describTxtOffset,
        float pointAngle,
        Vector2 pointerOffset,
        bool setMirror,
        bool forceWaitButtonClick,
        float effectScale
        )
        {
            m_audioId = audioId;
            m_delayAudio = delayAudioPlay;
            EventManager.Regist(HotfixEventId.OnClickPointerUIInvalidRegion, OnClickInvalidRegion);

            m_effectScale = effectScale;
            if (HaloEffectNode != null)
                HaloEffectNode.localScale = Vector3.one * effectScale;
            ForceWaitButtonClick = forceWaitButtonClick;
            ClickTarget = clickTarget;
            TargetFinder = targetFinder;
            var targetGo = await TargetFinder.Invoke();
            Target = targetGo.transform as RectTransform;
            if (gameObject == null) return;

            PointerNode.localScale = new Vector3(setMirror ? -1 : 1, 1, 1);
            PointerOffset = pointerOffset;

            //设置指示文本描述
            DescribNode.gameObject.SetActive(describTxt != 0);
            if (describTxt != 0)
            {
                DescribOffset = describTxtOffset;
                //设置文字
                DescribTxt.text = GameDocument.Instance.StrLib[describTxt];
            }
            //设置旋转角
            PointerNode.transform.localEulerAngles = new Vector3(0, 0, pointAngle);

            gameObject.SetActive(true);
            PlayAudio();
            UpdatePointerAndDescribPos();

            if (clickTarget && Target != null && ClickHandle(Target.gameObject))
            {
                await new WaitUntil(() => isClick);
            }
            else
            {
                await Awaiters.NextFrame;
                await new WaitUntil(() =>
                {
                    if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                });
            }

            m_playedAudio?.Stop();
            m_playedAudio = null;
            m_audioId = 0;
        }

        public async void PlayAudio()
        {
            if (m_delayAudio > 0)
                await m_delayAudio;

            if (m_playedAudio != null)
            {
                m_playedAudio.Stop();
                m_playedAudio = null;
            }

            if (m_audioId != 0 && gameObject.activeSelf)
            {
                m_playedAudio = AudioManager.PlaySound(m_audioId);
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnClickPointerUIInvalidRegion, OnClickInvalidRegion);
        }

        private async void OnClickInvalidRegion()
        {
            var effect = CreateUIEffect(UIEffectloader.ui_xsyd_tishiquan_02, gameObject.transform);
            effect.gameObject.transform.localScale = Vector3.one * m_effectScale;
            effect.gameObject.transform.position = PointerNode.position;
            await 1.5f;
            if (effect != null)
                ReleaseUIEffect(effect);
        }

        public void OnLateUpdate()
        {
            UpdatePointerAndDescribPos();
        }

        bool ClickHandle(GameObject clickHandler)
        {
            if (clickHandler != null)
            {
                var button = clickHandler.GetComponent<Button>();
                if (button != null)
                {
                    if (ForceWaitButtonClick)
                        button.onClick.AddOnce(() => isClick = true);
                    else
                    {
                        if (!button.interactable)
                            isClick = true;
                        else
                            button.onClick.AddOnce(() => isClick = true);
                    }

                    return true;
                }
                else
                {
                    var customHandler = clickHandler.GetComponent<NewbeePointerCustomHandler>();
                    if (customHandler != null)
                    {
                        EventTrigger.Entry entry = null;
                        entry = customHandler.AddListener(customHandler.listenType, (eventData) =>
                        {
                            customHandler.RemoveUIListener(entry);
                            isClick = true;
                        });
                        return true;
                    }
                    else
                    {
                        var ui = clickHandler.GetComponent<UIBehaviour>();
                        if (ui != null)
                        {
                            EventTrigger.Entry ClickEntry = null;
                            ClickEntry = ui.AddListener(EventTriggerType.PointerClick, (eventData) =>
                            {
                                ui.RemoveUIListener(ClickEntry);
                                isClick = true;
                            });
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        async void UpdatePointerAndDescribPos()
        {
            if (Target == null)
            {
                Hide();
                var go = await TargetFinder.Invoke();
                Target = go.transform as RectTransform;
                if (ClickTarget && Target != null)
                {
                    ClickHandle(Target.gameObject);
                }
                Show();
            }
            else
            {
                if (Target.gameObject.activeInHierarchy)
                {
                    gameObject.transform.localScale = Vector3.one;
                    //设置指针
                    PointerNode.transform.position = Target.position;
                    var localPos = PointerNode.transform.localPosition;
                    localPos.x -= Target.rect.width * (Target.pivot.x - 0.5f);
                    localPos.y -= Target.rect.height * (Target.pivot.y - 0.5f);
                    PointerNode.transform.localPosition = localPos;
                    PointerNode.transform.localPosition += (Vector3)PointerOffset;
                    //设置描述节点位置
                    DescribNode.transform.position = Target.position;
                    localPos = PointerNode.transform.localPosition;
                    localPos.x -= Target.rect.width * (Target.pivot.x - 0.5f);
                    localPos.y -= Target.rect.height * (Target.pivot.y - 0.5f);
                    DescribNode.transform.localPosition = localPos;
                    DescribNode.transform.localPosition += (Vector3)DescribOffset;

                    if (TargetBorder != null)
                    {
                        TargetBorder.position = Target.position;
                        TargetBorder.sizeDelta = Target.rect.size;
                    }
                }
                else
                {
                    gameObject.transform.localScale = Vector3.zero;
                }
            }
        }
    }
}
