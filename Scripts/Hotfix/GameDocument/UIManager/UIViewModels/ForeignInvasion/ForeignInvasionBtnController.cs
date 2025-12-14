using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ForeignInvasionBtnController : UIControllerBase
    {
        [UIFieldInit("ForeignInvasionTime")]
        public GameClass.UI.LocalizationText ForeignInvasionTime_LocalizationText;
        [UIFieldInit("ForeignInvasionTime")]
        public UnityEngine.UI.Outline ForeignInvasionTime_Outline;
        [UIFieldInit("ForeignInvasionTime")]
        public UnityEngine.UI.ContentSizeFitter ForeignInvasionTime_ContentSizeFitter;
        [UIFieldInit("ForeignInvasionTime")]
        public ETHotfix.RemainTimeCounter ForeignInvasionTime_RemainTimeCounter;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("Btn_Restore")]
        public UnityEngine.UI.Image Btn_Restore_Image;
        [UIFieldInit("Btn_Restore")]
        public ButtonEx Btn_Restore_ButtonEx;
        [UIFieldInit("StatusImage")]
        public UnityEngine.UI.Image StatusImage;
        [UIFieldInit("StatusText")]
        public GameClass.UI.LocalizationText StatusText;


        protected override void OnAwake()
        {
            Btn_Restore_ButtonEx.onClick.Add(() =>
            {
                bool isFull = false;
                foreach (var item in GameDocument.Instance.ForeignInvasionManager.BattlePets)
                {
                    if (item.RemainHpRate < 1000)
                    {
                        isFull = true;
                        break;
                    }
                }
                if (isFull == false)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1249]);
                }
                else
                {
                    var reward = GameDocument.Instance.ForeignInvasionManager.RestoreConsume();
                    if (reward.Num > 0)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[881], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, reward, (flag) =>
                        {
                            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.ForeignInvasionManager.RestoreHealth();
                            }
                        });
                    }
                    else
                    {
                        GameDocument.Instance.ForeignInvasionManager.RestoreHealth();
                    }
                }
            });

        }

        protected override void OnShow()
        {
            GameDocument.Instance.ForeignInvasionManager.OnForInvStatus += ForeignInvasionManager_OnForInvStatus;
            GameDocument.Instance.ForeignInvasionManager.OnRestoreChange += ForeignInvasionManager_OnRestoreChange;
            ForeignInvasionManager_OnForInvStatus(GameDocument.Instance.ForeignInvasionManager.CurStatusEnum);
        }

        private void ForeignInvasionManager_OnRestoreChange()
        {
            ForeignInvasionManager_OnForInvStatus(GameDocument.Instance.ForeignInvasionManager.CurStatusEnum);
        }

        private void ForeignInvasionManager_OnForInvStatus(NewForeignInvasionStatusEnum Status)
        {
            if (GameDocument.Instance.ForeignInvasionManager.StatusData.ContainsKey(Status))
            {
                var time = GameDocument.Instance.ForeignInvasionManager.StatusData[Status];
                ForeignInvasionTime_RemainTimeCounter.StartCount(time.EndTime - CommonTools.ServerTime);
            }
           // ForeignInvasionManager_OnForInvStatus(GameDocument.Instance.ForeignInvasionManager.CurStatusEnum);
            var reward = GameDocument.Instance.ForeignInvasionManager.RestoreConsume();
            if (reward!=null)
            {
                consumeBar_ConsumeBar.SetRewardView(reward);
            }
            Btn_Restore_ButtonEx.gameObject.SetActive(Status == NewForeignInvasionStatusEnum.NfiseOpen);
            consumeBar_ConsumeBar.gameObject.SetActive(reward != null&&reward.Num>0&&Status == NewForeignInvasionStatusEnum.NfiseOpen);
            StatusImage.gameObject.SetActive(Status == NewForeignInvasionStatusEnum.NfiseOpen || Status == NewForeignInvasionStatusEnum.NfiseSettle||
                Status == NewForeignInvasionStatusEnum.NfisePrepare);
            var tips = GameDocument.Instance.StrLib[879];
            if (Status == NewForeignInvasionStatusEnum.NfiseSettle)
            {
                tips = GameDocument.Instance.StrLib[880];
            }
            else if (Status == NewForeignInvasionStatusEnum.NfisePrepare)
            {
                tips = GameDocument.Instance.StrLib[3995];
            }
            StatusText.text = tips;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ForeignInvasionManager.OnForInvStatus -= ForeignInvasionManager_OnForInvStatus;
            GameDocument.Instance.ForeignInvasionManager.OnRestoreChange -= ForeignInvasionManager_OnRestoreChange;
        }
    }
}
