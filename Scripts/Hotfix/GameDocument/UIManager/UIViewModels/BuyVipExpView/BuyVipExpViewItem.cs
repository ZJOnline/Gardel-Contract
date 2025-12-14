using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class BuyVipExpViewItem : UIControllerBase, ILoopListItem<BuyVipConfig>
    {
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("GoBtn")]
        public UnityEngine.UI.Image GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;
        [UIFieldInit("GoBtnText")]
        public UnityEngine.UI.Text GoBtnText;

        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon; 

        private BuyVipConfig buyVipConfig;
        public void SetData(BuyVipConfig data)
        {
            buyVipConfig = data;
            Desc.text = GameDocument.Instance.StrLib[data.desc];
            var tips = TargetManager.GetLockTip((TargetView)data.missiontype);
            var config = GameDocument.Instance.TargetManager.FindTargetResConfigById((TargetView)data.missiontype);
            if (config != null)
            {
                Icon.SetSprite(config.res, true);
            }

            LockText.text = tips;
            LockText.gameObject.SetActive(!string.Empty.Equals(tips));
            GoBtnText.gameObject.SetActive(string.Empty.Equals(tips));
            GoBtn_ButtonEx.interactable = string.Empty.Equals(tips);
        }

        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView((TargetView)buyVipConfig.missiontype, () => { GameDocument.Instance.UIManager.GetUIViewModel<BuyVipExpView>().Hide(); });
                //GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)buyVipConfig.missiontype, () => { GameDocument.Instance.UIManager.GetUIViewModel<BuyVipExpView>().Hide(); });
            });
        }


    }
}
