using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    public class PlanViewPlanItem : UIControllerBase, ILoopListItem<NoticeInfo>
    {
        //[UIFieldInit("Btn_BlueSmall")]
        //public UnityEngine.UI.Image Btn_BlueSmall_Image;
        //[UIFieldInit("Btn_BlueSmall")]
        //public ButtonEx Btn_BlueSmall_ButtonEx;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Text Time;

        private NoticeInfo noticeInfo;

        [UIFieldInit("rewardpool")]
        public ETHotfix.UIControlPool rewardpool;


        protected override void OnAwake()
        {
            //Btn_BlueSmall_ButtonEx.onClick.Add(() => {
            //    GameDocument.Instance.ActivityManager.SetActivitySetting(null,Page.Notice, noticeInfo);
            //    GameDocument.Instance.UIManager.ShowUI<ActivityView>();
            //   // GameDocument.Instance.ActivityManager.SetDefaultSetting();
            //});
        }
        public void SetData(NoticeInfo data)
        {
           // Times_LocalizationText.gameObject.SetActive(false);
            Time.gameObject.SetActive(false);
            if (data!=null)
            {
                Time.gameObject.SetActive(data.Type == ActivityNoticeEnum.AnePicture);
                noticeInfo = data;
                Name.text = data.Name;
                Desc.text = GameDocument.Instance.StrLib[3300];
                if (data.Type == ActivityNoticeEnum.AnePicture)
                {
                    if (data.GraphicData!=null)
                    {
                        //var reward = data.GraphicData.Rewards.OrderByDescending(s => s.quality).Take(3);
                        //foreach (var item in reward)
                        //{
                        //    Desc.text += item.Name+"¡¢";
                        //}
                        Desc.text = data.GraphicData.Des;
                        rewardpool.UpdateList<RewardView,CommItem>(data.GraphicData.Rewards);
                        Time.text = data.GraphicData.Time;
                    }


                }
                else if (data.Type == ActivityNoticeEnum.AnePlainText)
                {
                    if (data.PlainTextData != null)
                    {
                        //var reward = data.PlainTextData.Rewards.OrderByDescending(s => s.quality).Take(3);
                        //foreach (var item in reward)
                        //{
                        //    Desc.text += item.Name + "¡¢";
                        //}
                        Desc.text = data.PlainTextData.Content;
                        rewardpool.UpdateList<RewardView, CommItem>(data.PlainTextData.Rewards);
                    }
                }
            }
        }



    }
}
