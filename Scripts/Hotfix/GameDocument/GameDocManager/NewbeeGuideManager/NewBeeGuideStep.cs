using ETModel;
using GameClass;
using GPCommon;
using LitJson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ETHotfix
{
    public class NewBeeGuideStep
    {
        public List<GuideStepBehaviour> BehaviourSet { get; set; }
        public NewbeeGuide HostNewBeeGuide { get; set; }
        public bool IsFinished { get; private set; }
        public bool IsDispose { get; private set; }
        public bool IsExecuting { get; private set; }

        public bool SkipStep;

        public bool IsKeep;

        public string Name { get; set; }

        List<GPCommon.Timer> m_Timer = new List<GPCommon.Timer>();

        public NewBeeGuideStep()
        {
            BehaviourSet = new List<GuideStepBehaviour>();
        }

        public async ETTask Execute(bool forceExecuteSkipStep)
        {
            if (!SkipStep || forceExecuteSkipStep)
            {
                IsExecuting = true;

                foreach (var behaviour in BehaviourSet)
                {
                    if (behaviour.CompleteThisNewbeeOnServer)
                    {
                        GameDocument.Instance.NewbeeGuideManager.CompleteThisInServer(HostNewBeeGuide);
                    }
                    await behaviour.Execute(HostNewBeeGuide);
                    if (IsDispose) break;
                }
            }

            IsExecuting = false;
            IsFinished = true;
        }

        public void Dispose()
        {
            IsDispose = true;
            BehaviourSet.ForEach(b => b.Dispose());
        }

        public void Rest()
        {
            IsExecuting = false;
            IsFinished = false;
            IsDispose = false;
            BehaviourSet.ForEach(b => b.Rest());
        }

        public static NewBeeGuideStep Parse(NewBeeGuideStepConfig config)
        {
            NewBeeGuideStep stepInstance = null;
            try
            {
                stepInstance = JsonMapper.ToObject<NewBeeGuideStep>(config.GuideStepJsonStr);
                //stepInstance = Newtonsoft.Json.JsonConvert.DeserializeObject<NewBeeGuideStep>(config.GuideStepJsonStr);
                if (stepInstance == null)
                {
                    stepInstance = new NewBeeGuideStep();
                }
            }
            catch (Exception ex)
            {
                Debug.Log(ex);
                stepInstance = new NewBeeGuideStep();
            }

            return stepInstance;
        }

        public override string ToString()
        {
            var res = Newtonsoft.Json.JsonConvert.SerializeObject(this);
            return res;
        }
    }
}

