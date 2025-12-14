using System;

namespace ETHotfix
{
    /// <summary>
    /// 战斗失败建议引导
    /// </summary>
    public class PetFightSettleView_SuggestionItem : UIControllerBase, IUIPool<PetFightSettleView.SuggestionItemInfo>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("SuggestionItem")]
        public ButtonEx SuggestionItem_ButtonEx;
        [UIFieldInit("SuggestionItem")]
        public SimpleRaycast SuggestionItem_SimpleRaycast;
        

        public Action<PetFightSettleView.BackStateEnum> OnClickGo;
        private PetFightSettleView.SuggestionItemInfo data;

        protected override void OnAwake()
        {
            SuggestionItem_ButtonEx.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            OnClickGo?.Invoke(data.OpenBackState);
        }

        public void PoolSetData(PetFightSettleView.SuggestionItemInfo data)
        {
            this.data = data;
            Icon.SetSprite(data.Icon);
            Name.text = GameDocument.Instance.StrLib[data.Name];
        }
    }
}