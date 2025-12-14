using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameClass;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using UnityEngine.EventSystems;
using Excel;
using System.Linq;

namespace ETHotfix
{
    public class PetFight_QuickChat : UIControllerBase
    {
        [UIFieldInit("ChatOption")]
        List<Button> ChatOptionList = new List<Button>();
        [UIFieldInit("OptionRoot")]
        GameObject OptionRoot;
        [UIFieldInit("ButtonOpen")]
        Toggle Switch;

        private TweenerCore<Vector3, Vector3, VectorOptions> ani;
        private bool m_isExpand;

        public delegate void OnClickQuickButtonHandle(int opIndex);
        public event OnClickQuickButtonHandle OnClickQuickButton;

        public bool IsExpand
        {
            get { return m_isExpand; }
            set
            {
                m_isExpand = value;
                ani?.Kill();

                ani = ILDotween.To(
                    () => OptionRoot.transform.localScale,
                    (x) => OptionRoot.transform.localScale = x,
                    value ? Vector3.one : Vector3.zero,
                    0.2f
                    ).SetEase(value ? Ease.OutBack : Ease.InBack);
            }
        }

        protected override void OnAwake()
        {
            IsExpand = false;

            Switch.onValueChanged.Add((isOn) =>
            {
                IsExpand = isOn;
            });

            for (int i = 0; i < ChatOptionList.Count; i++)
            {
                int index = i;
                ChatOptionList[i].onClick.Add(() =>
                {
                    OnClickQuickButton?.Invoke(index);
                    Switch.isOn = false;
                });
            }
        }
    }
}
