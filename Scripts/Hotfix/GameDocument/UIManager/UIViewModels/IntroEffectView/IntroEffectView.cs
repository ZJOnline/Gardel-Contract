using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("IntroEffectView", EnumUIType.Window)]
    public partial class IntroEffectView : UIViewModelBase, IUIUpdator
    {
        Queue<string> clipNames = new Queue<string>();
        bool m_enableHide => clipNames.Count == 0 && (effect_ani == null || !effect_ani.isPlaying);
        private UIEffectObject m_effect;
        private Animation effect_ani;

        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            LocalText_LocalizationText.gameObject.SetActiveEx(false);
        }

        public void SetEffectPrefab(string prefabName, List<string> clipNamePlayQueue)
        {
            if (m_effect != null)
                m_effect.gameObject.SetActiveEx(false);
            ReleaseUIEffect(m_effect);
            m_effect = null;

            clipNames = new Queue<string>(clipNamePlayQueue);

            m_effect = CreateUIEffect(prefabName, Root.transform);
            effect_ani = m_effect.gameObject.GetComponent<Animation>();
            effect_ani.Stop();
            PlayAnimation();
        }

        protected override void OnClickMask()
        {
            if (m_enableHide)
                base.OnClickMask();
            else
                PlayAnimation();
        }

        private void PlayAnimation()
        {
            if (effect_ani != null && effect_ani.isPlaying) return;

            if (clipNames.Count > 0)
            {
                var aniName = clipNames.Dequeue();
                if (effect_ani != null)
                {
                    effect_ani.Play(aniName);
                }
            }
        }

        protected override void OnHide()
        {
            if (m_effect != null)
                m_effect.gameObject.SetActiveEx(false);
            ReleaseUIEffect(m_effect);
            m_effect = null;
            clipNames = null;
        }

        public void OnUpdate()
        {
            if (m_enableHide && !LocalText_LocalizationText.gameObject.activeSelf)
            {
                LocalText_LocalizationText.gameObject.SetActiveEx(true);
            }
        }
    }
}
