using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class QualifyingTaskItem : UIControllerBase,ILoopListItem<iMissInfoItem>
    {
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("progressImage")]
        public CImage progressImage;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num_Text;
        [UIFieldInit("Num")]
        public UnityEngine.UI.ContentSizeFitter Num_ContentSizeFitter;
        [UIFieldInit("Receive")]
        public CImage Receive;
        [UIFieldInit("ReceiveBtn")]
        public CImage ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("GoBtn")]
        public CImage GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("ReceiveImage")]
        public CImage ReceiveImage;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;
        [UIFieldInit("MissionItem")]
        public UnityEngine.CanvasGroup MissionItem;

        private iMissInfoItem info;

        public Action<iMissInfoItem> ReceiveAction;
        public Action<TargetTypeEnum> GoAction;
        public void SetData(iMissInfoItem data)
        {
            if (data != null)
            {
                info = data;

                if (data.MissionStatus == Proto.MissionStatusEnum.MseFinished)
                {
                    Num_Text.text = $"{data.MaxStep}/{data.MaxStep}".ColoredByUse(ByUseColor.Sufficient);
                }
                else
                {
                    Num_Text.text = $"{data.Setp.ColoredByUse(ByUseColor.Insufficient)}/{data.MaxStep}";
                }

                progressImage.fillAmount = data.Setp * 1.0f / data.MaxStep;
                Name_Text.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep);

                if (CommItem != null && data.rewards.Count > 0)
                {
                    CommItem.SetRewardView(data.rewards[0]);
                }
                ReceiveBtn_ButtonEx.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseFinished);
                GoBtn_ButtonEx.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseUnFinished && data.MissionTargetType != TargetTypeEnum.TteFinishedDailyMission);
                Receive.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseFinishedAndClaim);
                ReceiveImage.gameObject.SetActive(false);
                var tips = GameDocument.Instance.MissionManager.MissionTips(info.MissionTargetType);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.gameObject.SetActive(string.Empty.Equals(tips));
                GoBtn_ButtonEx.interactable = string.Empty.Equals(tips);
            }
        }

        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.Add(() => 
            {
                GoAction?.Invoke(info.MissionTargetType);
            });
            ReceiveBtn_ButtonEx.onClick.Add(() => 
            {
                ReceiveAction?.Invoke(info);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
