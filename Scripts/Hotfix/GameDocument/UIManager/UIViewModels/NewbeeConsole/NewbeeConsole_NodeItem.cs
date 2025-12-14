using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class NewbeeConsole_NodeItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("NodeID")]
        public Text NodeId;
        [UIFieldInit("NodeName")]
        public Text NodeName;
        [UIFieldInit("StepItem")]
        public GameObject StepItemTemplate;
        [UIFieldInit("Content")]
        public RectTransform StepItemNode;

        public NewbeeGuide Datacontext { get; private set; }

        private List<NewbeeConsole_StepItem> m_runtimeItem = new List<NewbeeConsole_StepItem>();

        protected override void OnAwake()
        {
            StepItemTemplate.gameObject.SetActive(false);
        }

        public void SetData(NewbeeGuide dataContext)
        {
            Datacontext = dataContext;
            SetView();
        }

        public void OnUpdate()
        {
            if (Datacontext.IsComplete) Dispose();
        }

        private void SetView()
        {
            NodeId.text = Datacontext.NbGuideStepId.ToString();
            NodeName.text = Datacontext.PrefabName;

            SetStepList();
        }

        private void SetStepList()
        {
            foreach (var itemUI in m_runtimeItem)
                itemUI.Dispose();
            m_runtimeItem.Clear();

            foreach (var item in Datacontext.AllSteps)
            {
                var go = GameObject.Instantiate(StepItemTemplate, StepItemNode);
                go.SetActive(true);
                var itemUI = AddMissingController<NewbeeConsole_StepItem>(go);
                itemUI.SetData(item);
                m_runtimeItem.Add(itemUI);
            }
        }
    }
}
