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
    public partial class PatrolMissionItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("Time")]
        public UnityEngine.UI.Text Time_Text;
        [UIFieldInit("Time")]
        public UnityEngine.UI.LayoutElement Time_LayoutElement;
        [UIFieldInit("Desc")]
        public GameClass.UI.LinkImageText Desc;
        [UIFieldInit("AwardAddtion")]
        public UnityEngine.UI.Text AwardAddtion;
        [UIFieldInit("Target")]
        public CImage Target_Image;
        [UIFieldInit("Target")]
        public UnityEngine.UI.HorizontalLayoutGroup Target_HorizontalLayoutGroup;
        [UIFieldInit("Target")]
        public UnityEngine.UI.ContentSizeFitter Target_ContentSizeFitter;
        [UIFieldInit("Target")]
        public UnityEngine.Animation Target_Animation;
        [UIFieldInit("TimeNode")]
        public UnityEngine.UI.LayoutElement TimeNode;
        [UIFieldInit("effect")]
        public UnityEngine.UI.LayoutElement effect;
        [UIFieldInit("FinshNode")]
        public UnityEngine.UI.LayoutElement FinshNode;
        [UIFieldInit("TimeOutNode")]
        public UnityEngine.UI.LayoutElement TimeOutNode;
        [UIFieldInit("Symbol")]
        public GameClass.UI.LinkImageText Symbol;




        public Vector2 endPos = new Vector2(0, -110.03f);
        RectTransform targetTransform;
        PatrolManager manager;
        bool needReq = true;
        bool hasInit = false;
        Color grayColor;
        Color normalColor;
        const string normalFormat = "#FFD9B0";
        const string grayFormat = "#d1d1d1";
        protected override void OnAwake()
        {
            grayColor = grayFormat.ToColor();
            normalColor = normalFormat.ToColor();
            targetTransform = (Target_Animation.gameObject.transform as RectTransform);
            manager = GameDocument.Instance.PatrolManager;
            Reset();

        }
        protected override void OnShow()
        {
            needReq = true;
            manager.MissionUpdate += Manager_MissionUpdate;
            manager.MissionInitAction += Manager_MissionInitAction;
        }

        protected override void OnHide()
        {
            manager.MissionUpdate -= Manager_MissionUpdate;
            manager.MissionInitAction -= Manager_MissionInitAction;
            Reset();
        }

        private void Reset()
        {
            effect.gameObject.SetActive(false);
            hasInit = false;
            Target_Animation.gameObject.SetActive(false);
            targetTransform.anchoredPosition = Vector2.zero;
        }

        public void InitShow()
        {
            hasInit = true;
            UpdateView();
        }

        private void Manager_MissionInitAction()
        {
            if (!hasInit)
                return;
            needReq = true;
            if (manager.NeedDisplayInitEffect)
            {
                Target_Animation.gameObject.SetActive(false);
            }
            else
            {
                Target_Animation.gameObject.SetActive(true);
                UpdateView();
            }
        }

        private void Manager_MissionUpdate()
        {
            UpdateView();
        }
        void UpdateView(bool needMove = false)
        {
            Target_Animation.gameObject.SetActive(false);
            targetTransform.anchoredPosition = Vector2.zero;
            if (manager.HasMission())
            {
                if (!hasInit)
                    return;
                Target_Animation.gameObject.SetActive(true);
                targetTransform.anchoredPosition = endPos;
                SetInfo();
                UpdateTime();
            }

        }
        /// <summary>
        /// 同步服务器时间间隔（单位毫秒）
        /// </summary>
        float updateServerInterval = 60f;

        private void SetGray()
        {
            Desc.supportRichText = false;
            AwardAddtion.supportRichText = false;
            Desc.color = grayColor;
            AwardAddtion.color = grayColor;
            Symbol.color = grayColor;
        }
        private void RecoverGray()
        {
            Desc.supportRichText = true;
            AwardAddtion.supportRichText = true;
            Desc.color = normalColor;
            AwardAddtion.color = normalColor;
            Symbol.color = normalColor;
        }


        private void UpdateTime()
        {
            TimeOutNode.gameObject.SetActive(false);
            TimeNode.gameObject.SetActive(false);
            RecoverGray();
            if (manager.HasMission())
            {
                if (manager.MissionEndTime > 0 && manager.TargetMission.Status == MissionStatusEnum.MseUnFinished)//限时任务
                {
                    TimeSpan timeSpan = TimeSpan.FromMilliseconds(manager.MissionEndTime - CommonTools.CurrentTimestamp);
                    Time_Text.text = timeSpan.ToAutoHourMinuteSecondString();
                    TimeNode.gameObject.SetActive(true);
                    if (timeSpan.TotalMilliseconds <= 0)
                    {
                        if ((CommonTools.CurrentTimestamp - manager.lastReqTime) >= updateServerInterval && needReq)//过期同步时间
                        {
                            needReq = false;
                            manager.ReqPatrolMissionSwitch(false);
                        }
                        else//已经同步还是过期则显示已过期
                        {
                            TimeOutNode.gameObject.SetActive(true);
                            effect.gameObject.SetActive(false);
                            TimeNode.gameObject.SetActive(false);
                            SetGray();
                        }
                    }
                }
            }
        }

        private void SetEffect()
        {
            if (manager.MissionEndTime > 0 && manager.TargetMission.Status == MissionStatusEnum.MseUnFinished)//限时任务
            {
                TimeSpan timeSpan = TimeSpan.FromMilliseconds(manager.MissionEndTime - CommonTools.CurrentTimestamp);
                if (timeSpan.TotalMilliseconds <= 0)
                {
                    if ((CommonTools.CurrentTimestamp - manager.lastReqTime) >= updateServerInterval && needReq)//过期同步时间
                    {
                    }
                    else//已经同步还是过期则显示已过期
                    {
                        effect.gameObject.SetActive(false);
                        return;
                    }
                }
            }
            effect.gameObject.SetActive(manager.TargetMission.Status != MissionStatusEnum.MseFinished);
        }

        private void SetInfo()
        {
            var patrolMissionCfg = manager.GetMissionConfig(manager.TargetMission.CfgId);
            var missionCfg = GameDocument.Instance.MissionManager.GetMissionByID(manager.TargetMission.CfgId);
            if (missionCfg == null)
            {
                Debug.LogError($"配置表中未找到id->{manager.TargetMission.CfgId}");
            }
            else
            {
                var strLib = GameDocument.Instance.StrLib[missionCfg.missiondesc];
                Desc.text = string.Format(strLib, manager.TargetMission.Progress, missionCfg.targetcount);
            }
            if (patrolMissionCfg != null)
                AwardAddtion.text = $"+{patrolMissionCfg.rewarduprate / 10}%";

            FinshNode.gameObject.SetActive((manager.TargetMission.Status == MissionStatusEnum.MseFinished || manager.TargetMission.Status == MissionStatusEnum.MseFinishedAndClaim));
            SetEffect();
            return;
        }

        public void PlayShowEffect()
        {
            hasInit = true;
            Target_Animation.gameObject.SetActive(true);
            targetTransform.anchoredPosition = Vector2.zero;
            Target_Animation.Play();
            SetInfo();

        }
        public void OnUpdate()
        {
            UpdateTime();
        }
    }
}