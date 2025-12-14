using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_NBTaskView : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("TaskDesc")]
        public UnityEngine.UI.Text TaskDesc;
        [UIFieldInit("root")]
        public UnityEngine.UI.HorizontalLayoutGroup root_HorizontalLayoutGroup;
        [UIFieldInit("root")]
        public CImage root_Image;
        [UIFieldInit("root")]
        public UnityEngine.UI.ContentSizeFitter root_ContentSizeFitter;
        [UIFieldInit("Button")]
        public UnityEngine.UI.Image Button_Image;
        [UIFieldInit("Button")]
        public UnityEngine.UI.Button Button_Button;


        protected override void OnAwake()
        {
            Button_Button.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistForestMinimapView>().ShowGuideEffect();
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETHotfix.HotfixEventId.MistMapNewbieTaskChanged, InitView);

            InitView();
        }

        private void InitView()
        {
            var data = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NewBieTaskData;
            bool hasData = data != null && data.CfgId != 0;
            root_Image.gameObject.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.HasAcceptedTask && hasData);
            Button_Button.gameObject.SetActive(false);
            if (hasData)
            {
                var config = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetMistNewbieTaskConfigById(data.CfgId);
                if (config != null)
                {
                    var mission = GameDocument.Instance.MissionManager.GetMissionByID(config.missionid);
                    TaskDesc.text = GameDocument.Instance.MissionManager.GetMissionDesc(config.missionid, data.Progress);
                    Button_Button.gameObject.SetActive(config.isshowguidebtn);
                }
            }
        }


        protected override void OnHide()
        {
            EventManager.UnRegist(ETHotfix.HotfixEventId.MistMapNewbieTaskChanged, InitView);
        }


        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistNbTaskView };

        public IPointerClickHandler InterableUI => Button_Button;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return heedCallType == EnumHeedCallTypeFlag.MistNbTaskView;
        }
    }
}
