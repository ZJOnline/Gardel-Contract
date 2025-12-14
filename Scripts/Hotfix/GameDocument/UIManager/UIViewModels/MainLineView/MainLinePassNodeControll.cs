using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MainLinePassNodeControll : UIControllerBase
    {
        [UIFieldInit("root")]
        public UnityEngine.GameObject root;

        [UISerializable]
        public int MainLineId;
        protected override void OnAwake()
        {

        }
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MainlineStageClearByUI, Change);
            Change();
        }
        private void Change()
        {
            root.gameObject.SetActive(GameDocument.Instance.MainLineManager.IsNodePassByNodeId(MainLineId));
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MainlineStageClearByUI, Change);
        }
    }
}
