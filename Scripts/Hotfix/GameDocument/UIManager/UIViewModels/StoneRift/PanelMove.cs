using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class PanelMove : UIControllerBase
    {
        [UIFieldInit("Panel")]
        public DG.Tweening.DOTweenAnimation Panel_DOTweenAnimation;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("Reverse")]
        public UnityEngine.UI.Image Reverse;

        [UISerializable]
        public bool IsonInit;

        protected override void OnAwake()
        {
            Toggle.onValueChanged.Add(OnToggleChange);
            if (Toggle.isOn == IsonInit)
            {
                OnToggleChange(IsonInit);
            }
            else
            {
                Toggle.isOn = IsonInit;
            }
        }

        protected override void OnShow()
        {

        }

        private void OnToggleChange(bool ison)
        {
            Reverse.gameObject.SetActive(!ison);
            if (ison)
            {
                Panel_DOTweenAnimation.DOPlayBackwards();
            }
            else
            {
                Panel_DOTweenAnimation.DORestart();
            }
        }
    }
}
