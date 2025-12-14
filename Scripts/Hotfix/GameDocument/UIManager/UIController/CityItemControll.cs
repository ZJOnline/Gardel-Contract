using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class CityItemControll : UIControllerBase
    {
        [UIFieldInit("Button")]
        public CImage Button_Image;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;

        [UISerializable]
        public int DescId;
        [UISerializable]
        public int TitleId;
        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(TitleId, DescId);
            });
        }
    }
}
