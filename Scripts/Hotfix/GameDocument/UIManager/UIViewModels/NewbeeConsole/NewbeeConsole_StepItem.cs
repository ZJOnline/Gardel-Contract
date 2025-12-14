using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class NewbeeConsole_StepItem : UIControllerBase
    {
        [UIFieldInit("IsOver")]
        public GameObject IsOverGo;
        [UIFieldInit("IsExecuting")]
        public GameObject IsExecutingGo;
        [UIFieldInit("StepNodeName")]
        public Text StepNodeName;
        [UIFieldInit("BehaviourSetNode")]
        public RectTransform BehaviourSetNode;
        [UIFieldInit("BehaviourItem")]
        public GameObject BehaviourItemTemplate;

        public NewBeeGuideStep Datacontext { get; private set; }

        List<NewbeeConsole_BehaviourItem> m_runtimeItemList = new List<NewbeeConsole_BehaviourItem>();

        protected override void OnAwake()
        {
            BehaviourItemTemplate.SetActive(false);
        }

        public void SetData(NewBeeGuideStep dataContext)
        {
            Datacontext = dataContext;
            SetView();
        }

        private void SetView()
        {
            StepNodeName.text = Datacontext.Name;
            IsExecutingGo.SetActive(Datacontext.IsExecuting);
            IsOverGo.SetActive(Datacontext.IsFinished);

            SetBehaviourList();
        }

        private void SetBehaviourList()
        {
            foreach (var itemUi in m_runtimeItemList)
                itemUi.Dispose();
            m_runtimeItemList.Clear();

            foreach (var behaviour in Datacontext.BehaviourSet)
            {
                var go = GameObject.Instantiate(BehaviourItemTemplate, BehaviourSetNode);
                go.SetActive(true);
                var itemUI = AddMissingController<NewbeeConsole_BehaviourItem>(go);
                itemUI.SetData(behaviour);
                m_runtimeItemList.Add(itemUI);
            }
        }
    }
}
