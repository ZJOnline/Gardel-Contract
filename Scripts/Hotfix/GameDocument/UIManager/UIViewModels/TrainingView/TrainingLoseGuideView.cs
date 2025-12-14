using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 战斗失败提升引导-废弃
    /// </summary>
    [UIViewModel("TrainingLoseGuideView", EnumUIType.Window)]
    public partial class TrainingLoseGuideView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            ShopGoBtn_ButtonEx.onClick.AddListener(OnClickShopGo);
            PetGoBtn_ButtonEx.onClick.AddListener(OnClickPetGo);
        }

        private void OnClickPetGo()
        {
            Hide();
            GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
        }

        private void OnClickShopGo()
        {
            Hide();
            GameDocument.Instance.UIManager.ShowUI<TrainingViewShop>();
        }
    }
}