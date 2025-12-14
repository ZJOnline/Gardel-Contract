using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MissInfoItemUI : UIControllerBase,ILoopListItem<iMissInfoItem>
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

        public Action<iMissInfoItem> action;
        public Action<iMissInfoItem> goaction;
        private iMissInfoItem info;

        protected override void OnAwake()
        {
            ReceiveBtn_ButtonEx.onClick.Add(() => { action?.Invoke(info); });
        }
        public void SetData(iMissInfoItem data)
        {

            if (data != null)
            {
                info = data;
                if (data.Setp == data.MaxStep)
                {
                    Num_Text.text = $"<color=#0cff25>({data.Setp}/{data.MaxStep})</color>";
                }
                else
                {
                    Num_Text.text = $"<color=#ffffff>(<color=#e60202>{data.Setp}</color>/{data.MaxStep})</color>";
                }
                progressImage.fillAmount = data.Setp * 1.0f / data.MaxStep;
                Name_Text.text = string.Format(GameDocument.Instance.StrLib[data.Describ], data.MaxStep);
                if (CommItem != null && data.rewards.Count > 0)
                {
                    CommItem.SetRewardView(data.rewards[0]);
                }
                Btn_BlueSmall_ButtonEx.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseUnFinished);
                ReceiveBtn_ButtonEx.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseFinished);
                Receive.gameObject.SetActive(data.MissionStatus == Proto.MissionStatusEnum.MseFinishedAndClaim);
                MissionItem.alpha = data.MissionStatus == Proto.MissionStatusEnum.MseFinishedAndClaim ? 0.5f : 1f;
            }
        }
    }
}
