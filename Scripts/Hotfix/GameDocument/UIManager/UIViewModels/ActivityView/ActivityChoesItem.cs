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
using GPCommon;

namespace ETHotfix
{
    public partial class ActivityChoesItem : UIControllerBase
    {
        public enum ChoeType
        {
            Activity,
            Notice
        }
        [UIFieldInit("FocusEffect")]
        private GameObject FocusEffect;
        [UIFieldInit("Name1")]
        private Text Name1;
        [UIFieldInit("Name2")]
        private Text Name2;
        [UIFieldInit("ActivityChoesItem")]
        public Toggle toggle;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        public object data { get; private set; }
        public System.Action<ActivityChoesItem, ChoeType, object> ChoesAction;
        private ChoeType type;
        private GPCommon.Timer focusEffectTimer;
        private IShowActivityWithEffectLabel m_effectActivity;

        protected override void OnAwake()
        {
            base.OnAwake();
            toggle.onValueChanged.Add(OnValueChange);
        }

        private void OnValueChange(bool obj)
        {
            if (obj)
            {
                if (data != null)
                {
                    ChoesAction?.Invoke(this, type, data);
                }
            }
        }
        public void SetInfo(object data)
        {
            toggle.isOn = false;
            this.data = data;

            focusEffectTimer.TryKill();
            focusEffectTimer = null;
            FocusEffect.SetActive(false);

            switch (data)
            {
                case Activity activity:
                    Name1.text = activity.Name;
                    Name2.text = activity.Name;
                    type = ChoeType.Activity;
                    string nodeName = string.Empty;
                    switch (activity.ActivityPageType)
                    {
                        case EnumClientActivityTabType.EcattIndependent:
                            nodeName = RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF;
                            break;
                        case EnumClientActivityTabType.EcattRecharge:
                            nodeName = string.Empty;
                            break;
                        case EnumClientActivityTabType.EcattExciting:
                            nodeName = RedTreeNodeName.ACTIVITYWONDERFULINS_LEAF;
                            break;
                        case EnumClientActivityTabType.EcattPolling:
                            nodeName = RedTreeNodeName.ACTIVITYPOLLINS_LEAF;
                            break;
                        case EnumClientActivityTabType.EcattNormal:
                            nodeName = RedTreeNodeName.ACTIVITYNORMALINS_LEAF;
                            break;
                        case EnumClientActivityTabType.EcattWelfare:
                            nodeName = RedTreeNodeName.ACTIVITYWELFAREINS_LEAF;
                            break;
                    }
                    if (activity is TimeLimitInstanceActivity)
                        comRedPoint.SetPoint(RedTreeNodeName.TIMELIMIT);
                    else
                    {
                        comRedPoint.SetPoint(nodeName, activity.ID.ToString());
                    }

                    if (activity is IShowActivityWithEffectLabel effectActivity)
                    {
                        m_effectActivity = effectActivity;
                        UpdateFocusEffectState();
                        focusEffectTimer = GPCommon.Timer.EndlessRepeat(1, UpdateFocusEffectState);
                    }
                    break;
                case NoticeInfo notice:
                    Name1.text = notice.Name;
                    Name2.text = notice.Name;
                    type = ChoeType.Notice;
                    comRedPoint.SetPoint(RedTreeNodeName.ACTIVITYNOTICE_LEAF, notice.ID.ToString());
                    break;
            }
            gameObject.SetActive(true);
        }

        private void UpdateFocusEffectState()
        {
            if (m_effectActivity != null)
                FocusEffect.SetActive(m_effectActivity.EnableEffect);
        }

        public void Selected()
        {
            toggle.isOn = true;
            if (!gameObject.activeInHierarchy)
            {
                if (data != null)
                    ChoesAction?.Invoke(this, type, data);
            }

        }

        protected override void OnDispose()
        {
            focusEffectTimer.TryKill();
            focusEffectTimer = null;
        }
    }
}