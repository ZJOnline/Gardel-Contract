using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public class NewbeeGuide
    {
        private List<NewBeeGuideStep> m_allSteps = new List<NewBeeGuideStep>();
        public NewBeeGuideStep CurrentStep { get; private set; }

        public int NbGuideStepId { get; private set; }
        public bool IsComplete { get; private set; }
        public string PrefabName { get; private set; }
        public bool HasBeenCompleteInServer;

        public List<NewBeeGuideStep> AllSteps => m_allSteps;

        public NewbeeGuide(GameObject newbeePrefab, int newbeeGuideId)
        {
            NbGuideStepId = newbeeGuideId;
            PrefabName = newbeePrefab.name;
            foreach (var stepConfig in newbeePrefab.GetComponentsInChildren<NewBeeGuideStepConfig>())
            {
                m_allSteps.Add(NewBeeGuideStep.Parse(stepConfig));
            }
        }

        public void Start()
        {
            startNewbeeGuide();
        }

        public void Dispose()
        {
            foreach (var step in m_allSteps)
            {
                step.Dispose();
            }
            m_allSteps.Clear();
        }

        private void startNewbeeGuide()
        {
            if (m_allSteps.Count > 0)
            {
                CurrentStep = m_allSteps[0];
                CurrentStep.HostNewBeeGuide = this;
                CurrentStep.Execute(false);
            }
            else
            {
                ForceComplete();
            }
        }


        public void Update()
        {
            if (IsComplete) return;

            if (CurrentStep != null && CurrentStep.IsFinished)
            {
                if (!CurrentStep.IsKeep)
                {
                    CurrentStep.Dispose();
                    var NextIndex = m_allSteps.IndexOf(CurrentStep);
                    if (m_allSteps.Count > ++NextIndex)
                    {
                        CurrentStep = m_allSteps[NextIndex];
                        CurrentStep.HostNewBeeGuide = this;
                        CurrentStep.Execute(false);
                    }
                    else
                    {
                        CurrentStep = null;
                        ForceComplete();
                    }
                }
                else
                {
                    CurrentStep.Rest();
                    var NextIndex = m_allSteps.IndexOf(CurrentStep);
                    CurrentStep = m_allSteps.Count > ++NextIndex ? m_allSteps[NextIndex] : m_allSteps[0];
                    CurrentStep.HostNewBeeGuide = this;
                    CurrentStep.Execute(false);
                }

            }
        }

        public void ForceComplete()
        {
            IsComplete = true;

            if (CurrentStep != null) CurrentStep.Dispose();
        }

        public async void ForceSkip()
        {
            if (CurrentStep != null) CurrentStep.Dispose();

            foreach (var step in m_allSteps)
            {
                if (step.SkipStep)
                {
                    step.HostNewBeeGuide = this;
                    await step.Execute(true);
                }
            }

            ForceComplete();
        }
    }
}
