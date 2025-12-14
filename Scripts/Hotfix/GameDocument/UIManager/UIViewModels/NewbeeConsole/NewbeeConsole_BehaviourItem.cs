using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Linq;

namespace ETHotfix
{
    public class NewbeeConsole_BehaviourItem : UIControllerBase, IUIUpdator
    {
        static readonly Array EnumGuideActionTypeArray = Enum.GetValues(typeof(EnumGuideActionType));

        static string[] s_EnumGuideActionTypeLabelNames;
        static string[] EnumGuideActionTypeLabelNames
        {
            get
            {
                if (s_EnumGuideActionTypeLabelNames == null)
                {
                    s_EnumGuideActionTypeLabelNames = EnumLabelEx.GetEnumText(typeof(EnumGuideActionType));
                }

                return s_EnumGuideActionTypeLabelNames;
            }
        }

        [UIFieldInit("Name")]
        public Text TypeTxt;
        [UIFieldInit("Executed")]
        public GameObject Executed;
        [UIFieldInit("Executing")]
        public GameObject Executing;

        public GuideStepBehaviour Datacontext { get; private set; }

        public void SetData(GuideStepBehaviour dataContext)
        {
            Datacontext = dataContext;
            SetView();
        }

        private void SetView()
        {
            var index = Array.IndexOf(EnumGuideActionTypeArray, Datacontext.ActionType);
            var name = EnumGuideActionTypeLabelNames[index];
            TypeTxt.text = name;
        }

        public void OnUpdate()
        {
            Executed.SetActive(Datacontext.Executed);
            Executing.SetActive(Datacontext.Executing);
        }
    }
}
