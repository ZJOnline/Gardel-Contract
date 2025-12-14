using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class MissionViewItem : UIControllerBase, ILoopListItem<DailyMissionInfo>
    {
        [UIFieldInit("Desc")]
        public Text Desc;

        [UIFieldInit("GoBtn")]
        public Button GoBtn;

        [UIFieldInit("ReceiveBtn")]
        public Button ReceiveBtn;

        [UIFieldInit("Receive")]
        public GameObject Receive;

        [UIFieldInit("ReceiveImage")]
        public GameObject ReceiveImage;

        [UIFieldInit("Num")]
        public Text Num;

        [UIFieldInit("progressImage")]
        public Image progressImage;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("CommItem")]
        public CommItem commItem;
        [UIFieldInit("FeatCommItem")]
        public CommItem FeatCommItem;

        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;

        [UIFieldInit("LockText")]
        public Text LockText;

        [UIFieldInit("MissionItem")]
        public CanvasGroup ItemCanvas;

        public Action<DailyMissionInfo> action;
        public Action<DailyMissionInfo> goaction;
        private DailyMissionInfo info;

        protected override void OnAwake()
        {
            ReceiveBtn.onClick.Add(() => { action?.Invoke(info); });
            GoBtn.onClick.Add(() => { goaction?.Invoke(info); });
        }
        public void SetData(DailyMissionInfo data)
        {
           
            if (data != null)
            {
                info = data;
                if (data.Progress == data.TargetCount)
                {
                    Num.text = $"<color=#0cff25>({data.Progress}/{data.TargetCount})</color>";
                }
                else
                {
                    Num.text = $"<color=#ffffff>(<color=#e60202>{data.Progress}</color>/{data.TargetCount})</color>";
                }
                progressImage.fillAmount = data.Progress * 1.0f / data.TargetCount;
                Name.text = string.Format(GameDocument.Instance.StrLib[data.MissionDes], data.TargetCount);
                if (Desc!=null)
                {
                    Desc.gameObject.SetActive(data.MissionDes2 != 0);
                    Desc.text = GameDocument.Instance.StrLib[data.MissionDes2];
                }
                var rewards = CommonTools.GetRewardView(data.MissionFinishRewards);
                if (FeatCommItem != null)
                {
                    if (data.FeatBonus != null)
                    {
                        FeatCommItem.gameObject.SetActive(true);
                        FeatCommItem.SetData(data.FeatBonus);
                    }
                    else
                    {
                        FeatCommItem.gameObject.SetActive(false);
                    }
                }
                if (commItem != null && rewards.Count > 0)
                {
                    commItem.SetRewardView(rewards[0]);
                }
                ReceiveBtn.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinished);
                GoBtn.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseUnFinished && data.MissionTargetType != TargetTypeEnum.TteFinishedDailyMission);
                Receive.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim);
                ReceiveImage.gameObject.SetActive(false);
                ItemCanvas.alpha = data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim ? 0.5f : 1f;

                var tips = GameDocument.Instance.MissionManager.MissionTips(info.MissionTargetType);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.text = string.Empty.Equals(tips) ? GameDocument.Instance.StrLib[171] : GameDocument.Instance.StrLib[3003];
                GoBtn.interactable = string.Empty.Equals(tips);
            }
        }
    }

}

