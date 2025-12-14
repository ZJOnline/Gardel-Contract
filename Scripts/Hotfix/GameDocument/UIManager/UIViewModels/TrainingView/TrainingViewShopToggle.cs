using System;
using ETHotfix.Proto;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TrainingViewShopToggle : UIControllerBase
    {
        [UIFieldInit("toggle")]
        CommToggle toggle;
        [UIFieldInit("comRedPoint")]
        RedPoint comRedPoint;

        public int ToggleType { get; private set; }
        protected override void OnAwake()
        {

        }
        protected override void OnShow()
        {

        }
        public void SetData(int titleStrId,int tabIdx,Action<object, bool> ChoesShop, ToggleGroup toggleGroup)
        {
            ToggleType = tabIdx;
            toggle.SetInfoByText(GameDocument.Instance.StrLib[titleStrId], ToggleType, ChoesShop, toggleGroup);
        }

        public void SetPoint(string nodeName,string insObj)
        {
            comRedPoint.SetPoint(nodeName, insObj);
        }

        public void ChoesIt()
        {
            toggle.ChoesIt();
        }
    }
}