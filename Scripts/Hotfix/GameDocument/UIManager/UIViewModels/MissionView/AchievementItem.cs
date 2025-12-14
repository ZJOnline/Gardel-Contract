using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class AchievementItem : UIControllerBase, ILoopListItem<AchievementInfo>
    {
        [UIFieldInit("GoBtn")]
        public Button GoBtn;

        [UIFieldInit("ReceiveBtn")]
        public Button ReceiveBtn;

        [UIFieldInit("Receive")]
        public GameObject Receive;

        [UIFieldInit("Num")]
        public Text Num;

        [UIFieldInit("progressImage")]
        public Image progressImage;

        [UIFieldInit("ReceiveImage")]
        public GameObject ReceiveImage;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("CommItem")]
        public CommItem commItem;

        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;

        [UIFieldInit("LockText")]
        public Text LockText;

        [UIFieldInit("MissionItem")]
        public CanvasGroup ItemCanvas;

        public Action<AchievementItem> action;
        public Action<AchievementItem> goaction;
        public AchievementInfo info;
        protected override void OnAwake()
        {
            ReceiveBtn.onClick.Add(() => { action?.Invoke(this); });
            GoBtn.onClick.Add(() => { goaction?.Invoke(this); });
        }
        public void SetData(AchievementInfo data)
        {
            if (data != null)
            {
                info = data;
               // Num.text = $"({data.Progress}/{data.Count})";
                if (data.Status== MissionStatusEnum.MseFinished)
                {
                    Num.text = $"<color=#0cff25>({data.Progress}/{data.Count})</color>";
                }
                else
                {
                    Num.text = $"<color=#ffffff>(<color=#e60202>{data.Progress}</color>/{data.Count})</color>";
                }
                progressImage.fillAmount = data.Progress * 1.0f / data.Count;
                if (data.achievementConfig.addtiomcondition != 0)
                {
                    Name.text = string.Format(GameDocument.Instance.StrLib[data.achievementConfig.desc],data.Count,data.achievementConfig.addtiomcondition);
                }
                else
                {
                    Name.text = string.Format(GameDocument.Instance.StrLib[data.achievementConfig.desc], data.Count);
                }

                var config = GameDocument.Instance.FightConfigManager.GetRewardConfig(data.RewardId);
                if (config != null)
                {
                    var rewards = CommonTools.GetRewardView(config.showreward);
                    if (commItem != null && rewards.Count > 0)
                    {
                        commItem.SetRewardView(rewards[0]);
                    }
                }
                ReceiveBtn.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinished);
                GoBtn.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseUnFinished);
                Receive.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim);
                ReceiveImage.gameObject.SetActive(false);
                ItemCanvas.alpha = data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim ? 0.5f : 1f;

                var tips = GameDocument.Instance.MissionManager.MissionTips((TargetTypeEnum)info.achievementConfig.type);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.text = string.Empty.Equals(tips) ? GameDocument.Instance.StrLib[171] : GameDocument.Instance.StrLib[3003];
                GoBtn.interactable = string.Empty.Equals(tips);
            }
        }
    }

}

