using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TrainingReportView", EnumUIType.Window)]
    public partial class TrainingReportView : UIViewModelBase
    {
        GameDocument GameDoc => GameDocument.Instance;

        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);
        }

        protected override void OnShow()
        {

        }

        public void Init(TrainMapReport data)
        {
            int borderId = GameDocument.Instance.PlayerManager.AvatarBorderId;
            if (borderId <= 0) borderId = GameDocument.Instance.PlayerManager.DefaultBorderId;
            var conf_border = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][borderId];
            ImageBorder.SetSprite(conf_border != null ? conf_border.borderres : null);
            var conf_head = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][GameDocument.Instance.PlayerManager.AvatarId];
            ImageHead.SetSprite(conf_head != null ? conf_head.icon : null);

            ImageGrade.gameObject.SetActive(false);
            switch (data.ReportCard)
            {
                case 1:
                    GradeSpine.AnimationState.SetAnimation(0, "S", false);
                    GradeSpine.gameObject.SetActive(true);
                    //ImageGrade.SetSprite(UISpriteLoader.TrainingView._xly_cjd_s);
                    //ImageGrade.gameObject.SetActive(true);
                    break;
                case 2:
                    GradeSpine.AnimationState.SetAnimation(0, "A", false);
                    GradeSpine.gameObject.SetActive(true);
                    //ImageGrade.SetSprite(UISpriteLoader.TrainingView._xly_cjd_a);
                    //ImageGrade.gameObject.SetActive(true);
                    break;
                case 3:
                    GradeSpine.AnimationState.SetAnimation(0, "B", false);
                    GradeSpine.gameObject.SetActive(true);
                    //ImageGrade.SetSprite(UISpriteLoader.TrainingView._xly_cjd_b);
                    //ImageGrade.gameObject.SetActive(true);
                    break;
                //case 4:
                //    ImageGrade.SetSprite(UISpriteLoader.TrainingView._xly_cjd_c);
                //    ImageGrade.gameObject.SetActive(true);
                //    break;
                default:
                    GradeSpine.gameObject.SetActive(false);
                    ImageGrade.gameObject.SetActive(false);
                    break;
            }
            TextTitle.text = string.Format(GameDocument.Instance.StrLib[16008]/*"训练营第{0}层成绩单"*/, data.MapId);
            TextName.text = GameDocument.Instance.StrLib[16018] + GameDoc.PlayerManager.PlayerName;
            //TextNum.text = GameDocument.Instance.StrLib[9476] + GameDocument.Instance.PlayerManager.PlayerId;/*data.Playerid;*/
            TextDate.text = GameDocument.Instance.StrLib[16019] + CommonTools.TimestampToDateTime(data.Time).ToString("yyyy.MM.dd");
            TextTip.text = string.Format(GameDocument.Instance.StrLib[9478]/*"最终通过了{0}的关卡，超越了{1}的学员！"*/, (data.Per / 10000f).ToPercentStr(), (data.Better / 1000f).ToPercentStr());
            //float p = data.Per / 10000f;
            //TextPro_LocalizationTextEx.text = p.ToPercentStr();
            //ImagePro.fillAmount = p;
            //StartPower.text = data.JoinPower.ToKMString();
            //EndPower.text = data.EndPower.ToKMString();
            StartPowerObj.ShowAnim(data.JoinPower, 0);
            EndPowerObj.ShowAnim(data.EndPower, data.ReportCard);

            ScoreGet.text = data.Score.ToString();
            Rank.text = data.ScoreRank.ToString();

            List<RewardView> list = new List<RewardView>();
            for (int i = 0; i < data.Reward.Count; i++)
            {
                list.Add(new RewardView(data.Reward[i]));
            }
            ScrollView_LoopListView.UpdateList<RewardView, CommItem>(this, list);
        }
    }
}
