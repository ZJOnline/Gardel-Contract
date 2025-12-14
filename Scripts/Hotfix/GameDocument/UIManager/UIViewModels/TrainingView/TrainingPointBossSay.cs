namespace ETHotfix
{
    public class TrainingPointBossSay : UIControllerBase
    {
        [UIFieldInit("LocalTextEx")]
        public GameClass.UI.LocalizationTextEx LocalTextEx;
        
        public void SetText(string text)
        {
            LocalTextEx.text = text;
        }
    }
}