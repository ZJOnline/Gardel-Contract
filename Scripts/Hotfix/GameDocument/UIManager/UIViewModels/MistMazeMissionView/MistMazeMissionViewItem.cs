using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistMazeMissionViewItem : UIControllerBase, ILoopListItem<DailyMissionInfo>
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
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("MissionItem")]
        public UnityEngine.CanvasGroup MissionItem;
        [UIFieldInit("Btn_BlueSmall")]
        public CImage Btn_BlueSmall_Image;
        [UIFieldInit("Btn_BlueSmall")]
        public ButtonEx Btn_BlueSmall_ButtonEx;

        public Action<DailyMissionInfo> action;
        public Action<DailyMissionInfo> goaction;
        private DailyMissionInfo info;

        protected override void OnAwake()
        {
            ReceiveBtn_ButtonEx.onClick.Add(() => { action?.Invoke(info); });
        }
        public void SetData(DailyMissionInfo data)
        {

            if (data != null)
            {
                info = data;
                if (data.Progress == data.TargetCount)
                {
                    Num_Text.text = $"<color=#0cff25>({data.Progress}/{data.TargetCount})</color>";
                }
                else
                {
                    Num_Text.text = $"<color=#ffffff>(<color=#e60202>{data.Progress}</color>/{data.TargetCount})</color>";
                }
                progressImage.fillAmount = data.Progress * 1.0f / data.TargetCount;
                Name_Text.text = string.Format(GameDocument.Instance.StrLib[data.MissionDes], data.TargetCount);
                var rewards = CommonTools.GetRewardView(data.MissionFinishRewards);
             
                if (CommItem != null && rewards.Count > 0)
                {
                    CommItem.SetRewardView(rewards[0]);
                }
                Btn_BlueSmall_ButtonEx.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseUnFinished);
                ReceiveBtn_ButtonEx.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinished);
                Receive.gameObject.SetActive(data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim);
                MissionItem.alpha = data.Status == Proto.MissionStatusEnum.MseFinishedAndClaim ? 0.5f : 1f;
            }
        }
    }
}
