using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class AlienRequestItem : UIControllerBase, ILoopListItem<ActivityExchange>
    {
        [UIFieldInit("PetImage")]
        public RawImage PetShower;
        [UIFieldInit("StateIcon")]
        public Image StateIcon;
        [UIFieldInit("RequestMission")]
        public Button ClickButton;

        public ActivityExchange DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickItem);
        }

        private void OnClickItem()
        {
            GameDocument.Instance.UIManager.ShowUI<ExchangeItemUIView>().SetData(DataContext);
        }

        public void SetData(ActivityExchange data)
        {
            if (DataContext != null)
            {
                DataContext.OnExchangeDataUpdated -= UpdateStateIcon;
            }
            DataContext = data;
            DataContext.OnExchangeDataUpdated += UpdateStateIcon;

            foreach (var reward in DataContext.ExchangeTarget)
            {
                if (reward.Type == RewardTypeEnum.RtePet)
                {
                    PetShower.ShowUIModel(reward.Id);
                    break;
                }
                else if (reward.Type == RewardTypeEnum.RtePetFragment)
                {
                    var fragConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetFragmentConfig>()["id"][reward.Id];
                    if (fragConf != null)
                    {
                        PetShower.ShowUIModel(fragConf.petid);
                        break;
                    }
                }
            }

            //更新兑换任务完成状态
            UpdateStateIcon();
        }

        protected override void OnHide()
        {
            if (DataContext != null)
            {
                DataContext.OnExchangeDataUpdated -= UpdateStateIcon;
            }
        }

        private void UpdateStateIcon()
        {
            //更新兑换任务完成状态
            StateIcon.SetSprite(DataContext.State == MissionStatusEnum.MseFinishedAndClaim ?
                UISpriteLoader.Common._common_icon_gou :
                UISpriteLoader.AlienRequest._yzdqq_icon_gantanhao,
                true
                );
        }
    }
}
