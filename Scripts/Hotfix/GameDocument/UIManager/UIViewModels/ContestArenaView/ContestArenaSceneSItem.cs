using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ContestArenaSceneSItem : UIControllerBase
    {
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName;
        [UIFieldInit("LastAblity")]
        public UnityEngine.UI.Text LastAblity;
        [UIFieldInit("CurrentAblity")]
        public UnityEngine.UI.Text CurrentAblity;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetText(string name, float last, float current)
        {
            propertyName.text = name;
            LastAblity.text = last.ToString();
            CurrentAblity.text = current.ToString();
        }
    }
}
