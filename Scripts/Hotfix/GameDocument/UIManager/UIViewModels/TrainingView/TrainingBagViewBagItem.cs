using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;

namespace ETHotfix
{
    public class TrainingBagViewBagItem : UIControllerBase,IUIPool<TrainBagItemData>
    {
        [UIFieldInit("Itembg")]
        public SimpleRaycast Itembg;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("CommItemWithName")]
        public ETHotfix.CommItemWithName CommItemWithName;
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("UseButton")]
        public CImage UseButton_Image;
        [UIFieldInit("UseButton")]
        public ButtonEx UseButton_ButtonEx;
        [UIFieldInit("DisableImage")]
        public CImage DisableImage_Image;
        [UIFieldInit("DisableImage")]
        public ButtonEx DisableImage_ButtonEx;
        [UIFieldInit("DisableImage")]
        public Coffee.UIExtensions.UIGradient DisableImage_UIGradient;


        private TrainBagItemData data;

        public Action<TrainingBagViewBagItem,TrainBagItemData> OnUseItem;
        public Action<TrainingBagViewBagItem,TrainBagItemData> OnCancelItem;

        private TrainingManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            
            BgImage_ButtonEx.onClick.AddListener(OnClickToggle);
            DisableImage_ButtonEx.onClick.AddListener(OnClickDisable);
            // CancelButton_ButtonEx.onClick.Add(OnClickCancel);
        }
        
        public void PoolSetData(TrainBagItemData data)
        {
            this.data = data;
            
            Toggle.gameObject.SetActiveEx(data.ItemData.Type == 0);
            UseButton_ButtonEx.gameObject.SetActiveEx(data.ItemData.Type != 0);
            
            RewardView view = new RewardView(RewardTypeEnum.RteTrain, data.ItemData.ItemId, data.ItemData.Num);
            CommItemWithName.SetData(view);
            SetEnable(true);
            
            if (data.ItemData.Type == 0)
            {
                bool isDiffId;
                var isUsed = mgr.IsUseItemOfBag(data, out isDiffId);
                SetUseStatus(isUsed);
                if (!isUsed && mgr.IsFullUseItems())
                {
                    SetEnable(false);
                }
                else
                {
                    SetEnable(!isDiffId);
                }
            }
        }

        public void SetUseStatus(bool isUse)
        {
            Toggle.isOn = isUse;
            // CancelButton_ButtonEx.gameObject.SetActiveEx(isUse);
            // UseButton_ButtonEx.gameObject.SetActiveEx(!isUse);
        }

        public void SetEnable(bool isEnable)
        {
            DisableImage_ButtonEx.gameObject.SetActiveEx(!isEnable);
        }

        private void OnClickToggle()
        {
            if (Toggle.isOn)
            {
                OnClickCancel();
            }
            else
            {
                OnClickUse();
            }
        }

        private void OnClickDisable()
        {
            if (mgr.IsFullUseItems())
            {
                TipsView.ShowTipsView(1001419);
                return;
            }
            TipsView.ShowTipsView(9493);
        }
        private void OnClickCancel()
        {
            if (data.ItemData.Type == 0)
            {
                SetUseStatus(false);
            }
            OnCancelItem?.Invoke(this,data);
        }
        
        private void OnClickUse()
        {
            //魔灵 buff 宝箱
            if (data.ItemData.Type == 0)
            {
                SetUseStatus(true);
            }
            OnUseItem?.Invoke(this,data);         
        }        
    }
}