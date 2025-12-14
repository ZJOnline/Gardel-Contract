namespace ETHotfix
{
    public class NewbeeUI_Effect : UIControllerBase
    {
        private UIEffectObject _effect;
        public void SetEffect(string effectName)
        {
            _effect = CreateUIEffect(effectName, VisualRoot);
        }

        protected override void OnHide()
        {
            ReleaseUIEffect(_effect);
            base.OnHide();
        }
    }
}