using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MainLineKeyNodeController : UIControllerBase
    {
        [UIFieldInit("MainLineKeyNodeController")]
        public SimpleRaycast MainLineKeyNodeController_SimpleRaycast;
        [UIFieldInit("MainLineKeyNodeController")]
        public ButtonEx MainLineKeyNodeController_ButtonEx;

        [UISerializable]
        public int KeyNodeConfigId;
        protected override void OnAwake()
        {
            MainLineKeyNodeController_ButtonEx.onClick.Add(() =>
            {
                if (KeyNodeConfigId<=GameDocument.Instance.MainLineManager.CurKeyNodeId)
                {
                    var config = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(KeyNodeConfigId);
                    if (config != null)
                    {

                        GameDocument.Instance.UIManager.ShowUI<MainLinePlotTaskView>().SetData(config.mainlinemissionid, config.id);
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[9707]);
                }

            });

        }

        protected override void OnShow()
        {
        }
    }
}
