using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class PlanViewItem : UIControllerBase, ILoopListItem<PlanInfo>
    {
        [UIFieldInit("Btn_BlueSmall")]
        public UnityEngine.UI.Image Btn_BlueSmall_Image;
        [UIFieldInit("Btn_BlueSmall")]
        public ButtonEx Btn_BlueSmall_ButtonEx;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("TimesValue")]
        public UnityEngine.UI.Text TimesValue;
        [UIFieldInit("Times")]
        public GameClass.UI.LocalizationText Times_LocalizationText;
        [UIFieldInit("Times")]
        public UnityEngine.UI.ContentSizeFitter Times_ContentSizeFitter;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Text Time;
        [UIFieldInit("BtnText")]
        public UnityEngine.UI.Text BtnText;
        [UIFieldInit("getRes")]
        public GameClass.UI.LocalizationText getRes_LocalizationText;
        [UIFieldInit("getRes")]
        public UnityEngine.UI.ContentSizeFitter getRes_ContentSizeFitter;
        [UIFieldInit("progressSlider_1")]
        public UnityEngine.UI.Slider progressSlider_1;


        private PlanInfo planInfo;
        protected override void OnAwake()
        {
            Btn_BlueSmall_ButtonEx.onClick.Add(() =>
            {
                if (planInfo != null)
                {
                    if (planInfo.activity != null)
                    {
                        var a = planInfo.activity.IsLoopActivity ? Page.Polling : Page.Wonderful;
                        GameDocument.Instance.ActivityManager.ShowAcitivty(planInfo.activity);
                    }
                    else
                    {
                        var tips = TargetManager.GetLockTip(planInfo.target);
                        if (string.Empty.Equals(tips))
                        {
                            TargetManager.GoToView(planInfo.target);
                        }
                        else
                        {
                            TipsView.ShowTipsView(tips);
                        }

                    }
                }
            });

        }

        public void SetData(PlanInfo data)
        {
            planInfo = data;
            if (data != null)
            {
                if (data.isConfig)
                {
                    Name.text = GameDocument.Instance.StrLib[data.NameNumber];
                    Desc.text = GameDocument.Instance.StrLib[data.DescNumber];
                }
                else
                {
                    Name.text = data.Name;
                    Desc.text = data.desc;
                }

                Time.gameObject.SetActive(data.Type == 2);
                Times_LocalizationText.gameObject.SetActive((data.Type != 2 && data.target != TargetView.MiningArea));
                if (data.Type == 2)
                {
                    Time.text = data.Showtime;
                }
                else
                {
                    var curCount = GameDocument.Instance.TargetManager.GetCountByTargetView(planInfo.target, data.SubType);
                    TimesValue.text = curCount.ColorByCon(curCount >= 1);
                }

                if (data.Type == 2)
                {
                    Btn_BlueSmall_ButtonEx.interactable = data.state == Activity.EnumActivityState.Activiting;
                    switch (data.state)
                    {
                        case Activity.EnumActivityState.CommingSoon:
                            BtnText.text = GameDocument.Instance.StrLib[723];
                            break;
                        case Activity.EnumActivityState.Activiting:
                            BtnText.text = GameDocument.Instance.StrLib[722];
                            break;
                        case Activity.EnumActivityState.Overed:
                            BtnText.text = GameDocument.Instance.StrLib[724];
                            break;
                    }
                }
                else
                {
                    var tips = TargetManager.GetLockTip(data.target);
                    Btn_BlueSmall_ButtonEx.interactable = string.Empty.Equals(tips);
                    BtnText.text = string.Empty.Equals(tips) ? GameDocument.Instance.StrLib[722] : tips;
                }

                getRes_LocalizationText.gameObject.SetActive(data.target == TargetView.MiningArea);
                if (data.target == TargetView.MiningArea)
                {
                    progressSlider_1.value = GameDocument.Instance.TargetManager.allMinecraftResprogress();
                    if (data.Type == 2)
                    {
                        getRes_LocalizationText.gameObject.SetActive(data.Type == 2 && data.state == Activity.EnumActivityState.Activiting);
                        Time.gameObject.SetActive(data.Type == 2 && data.state != Activity.EnumActivityState.Activiting);
                    }
                }

            }
        }

        protected override void OnShow()
        {
        }
    }
}
