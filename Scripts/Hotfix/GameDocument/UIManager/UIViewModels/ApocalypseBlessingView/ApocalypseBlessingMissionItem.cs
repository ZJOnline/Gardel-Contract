using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Linq;

namespace ETHotfix
{
    public class ApocalypseBlessingMissionItem : UIControllerBase, ILoopListResizableItem<IActivityMission>
    {
        [UIFieldInit("Item")]
        public RectTransform ItemRect;
        [UIFieldInit("Item")]
        public UnityEngine.UI.VerticalLayoutGroup Item_VerticalLayoutGroup;
        [UIFieldInit("Item")]
        public UnityEngine.UI.ContentSizeFitter Item_ContentSizeFitter;
        [UIFieldInit("Item")]
        public UnityEngine.UI.LayoutElement Item_LayoutElement;
        [UIFieldInit("BgImage")]
        public UnityEngine.UI.Image BgImage_Image;
        [UIFieldInit("BgImage")]
        public UnityEngine.UI.LayoutElement BgImage_LayoutElement;
        [UIFieldInit("Btn_Go")]
        public UnityEngine.UI.Image Btn_Go_Image;
        [UIFieldInit("Btn_Go")]
        public ButtonEx Btn_Go_ButtonEx;
        [UIFieldInit("Btn_Go")]
        public UnityEngine.UI.LayoutElement Btn_Go_LayoutElement;
        [UIFieldInit("BtnText")]
        public GameClass.UI.LocalizationText BtnText;
        [UIFieldInit("InfoText")]
        public GameClass.UI.LocalizationText InfoText_LocalizationText;
        [UIFieldInit("InfoText")]
        public UnityEngine.UI.ContentSizeFitter InfoText_ContentSizeFitter;
        [UIFieldInit("PointText")]
        public GameClass.UI.LocalizationText PointText_LocalizationText;
        [UIFieldInit("PointText")]
        public UnityEngine.UI.LayoutElement PointText_LayoutElement;
        [UIFieldInit("receiveNode")]
        public UnityEngine.UI.LayoutElement receiveNode;



        public event Action OnSizeChanged;

        private IActivityMission Curdata;
        public void SetData(IActivityMission data)
        {
            Curdata = data;
            string Numtips = string.Empty;
            if (data.Step == data.MaxStep)
            {
                Numtips = $"<color=#0cff25>({data.Step}/{data.MaxStep})</color>";
            }
            else
            {
                Numtips = $"<color=#ffffff>(<color=#e60202>{data.Step}</color>/{data.MaxStep})</color>";
            }

            receiveNode.gameObject.SetActive(data.State== MissionStatusEnum.MseFinishedAndClaim);

            var findIt = data.RewardList.FirstOrDefault(s => s.Type == RewardTypeEnum.RteApocalypseBlessing);
            long point = findIt != null ? findIt.Num : 0;
            PointText_LocalizationText.text = $"{GameDocument.Instance.StrLib[4030]}+{point}";
            InfoText_LocalizationText.text = string.Format(data.MissionDescrib, Numtips);
            Canvas.ForceUpdateCanvases();
            if (data.State != MissionStatusEnum.MseFinishedAndClaim)
            {
                Btn_Go_ButtonEx.gameObject.SetActive(true);
                   var tips = GameDocument.Instance.MissionManager.MissionTips((TargetTypeEnum)data.MissionType);
                BtnText.text = string.Empty.Equals(tips) ? GameDocument.Instance.StrLib[171] : tips;
                Btn_Go_ButtonEx.interactable = string.Empty.Equals(tips);
            }
            else
            {
                Btn_Go_ButtonEx.gameObject.SetActive(false);
                BtnText.text = GameDocument.Instance.StrLib[4033];
                Btn_Go_ButtonEx.interactable = false;
            }
            if (BgImage_Image.rectTransform.rect.height<80)
            {
                ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,80);
            }
            else
            {
                ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, BgImage_Image.rectTransform.rect.height);
            }

            OnSizeChanged?.Invoke();
        }

        protected override void OnAwake()
        {
            Btn_Go_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)Curdata.MissionType, () =>
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<ApocalypseBlessingView>();
                    if (view != null)
                    {
                        view.Hide();
                    }
                });

            });
        }

    }
}
