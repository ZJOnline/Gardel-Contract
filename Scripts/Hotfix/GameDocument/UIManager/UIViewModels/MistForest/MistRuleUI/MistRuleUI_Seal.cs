using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_Seal : UIControllerBase
    {
        [UIFieldInit("root")]
        public UnityEngine.UI.VerticalLayoutGroup root_VerticalLayoutGroup;
        [UIFieldInit("root")]
        public ETHotfix.UIControlPool root_UIControlPool;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.ShowSealColumnButton, ShowOrHide);
            root_UIControlPool.UpdateList<int, MistRuleUI_SealItem>(GameDocument.Instance.GameConfig.mistorb,(item)=> 
            {
                item.action = ClickItem;
            }
            );
            root_UIControlPool.gameObject.SetActive(false);
        }

        private SealColumnUnit mistUnit;
        private void ShowOrHide(object arg1,object arg2)
        {
            bool isShow = (bool)arg1;
            root_UIControlPool.gameObject.SetActive(isShow);
            mistUnit = (SealColumnUnit)arg2;
        }

        private void ClickItem(int itemId)
        {
            if (mistUnit!=null)
            {
                if (mistUnit.IsLight)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8956]);
                }
                else
                {
                    GameDocument.Instance.MistBattleManager.MistEnv.EventInvoker.SubmitJewellery(mistUnit.UnitId, itemId);
                }
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.ShowSealColumnButton, ShowOrHide);
        }

    }
}
