using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    public class LimitLessAchiManager : GameDocManagerBase
    {
        /// <summary> 根据指定无尽尖塔层数查询指定阶段成就数据 </summary>
        /// <param name="layerCount"></param>
        /// <returns></returns>
        public LLA_StepData GetCurrentStep(int layerCount)
        {
            foreach (var step in StepDataList)
            {
                if (layerCount <= step.FinalNode.LayerCount)
                {
                    return step;
                }
            }

            return null;
        }

        /// <summary> 获取指定阶段成就的下一阶段成就数据(没有则返回null) </summary>
        /// <returns></returns>
        public LLA_StepData GetNextStep(LLA_StepData current)
        {
            var index = StepDataList.IndexOf(current) + 1;
            if (StepDataList.Count > index && index >= 0)
                return StepDataList[index];
            else
                return null;
        }

        /// <summary> 获取指定阶段成就的上一阶段成就数据(没有则返回null) </summary>
        public LLA_StepData GetLastStep(LLA_StepData current)
        {
            var index = StepDataList.IndexOf(current) - 1;
            if (StepDataList.Count > index && index >= 0)
                return StepDataList[index];
            else
                return null;
        }

        public List<LLA_StepData> StepDataList { get; private set; } = new List<LLA_StepData>();


        /// <summary>
        /// 获取第一个有奖励可以领取的节点,没有则返回null
        /// </summary>
        /// <returns></returns>
        public LLA_StepData GetFirstStepCanClaim()
        {
            var lastStep = GetCurrentStep(GameDoc.EndlessSpireManager.SaveSpireLv);
            foreach (var step in GameDocument.Instance.LimitLessAchiManager.StepDataList)
            {
                foreach (var node in step.StepNodeList)
                {
                    if (node.State == LLA_StepData.NodeState.Claimable)
                    {
                        return step;
                    }
                }

                if (step.FinalNode.State == LLA_StepData.NodeState.Claimable)
                {
                    return step;
                }

                if (step == lastStep) break;
            }

            return null;
        }

        protected override void OnInit()
        {
            foreach (Excel.EndlessAchivementConfig conf in GameDoc.ExcelLoader.GetExcelData<Excel.EndlessAchivementConfig>())
            {
                StepDataList.Add(new LLA_StepData(conf));
            }
        }

        public void UpdateDataFromServer(SC_ClaimEndlessSpireInfo response)
        {
            foreach (var data in response.AchiementInfo)
            {
                foreach (var step in StepDataList)
                {
                    if (step.StepID == data.StepId)
                    {
                        step.Update(data);
                        break;
                    }
                }
            }
        }

        void ResetStepData()
        {
            foreach (var step in StepDataList)
            {
                step.ResetState();
            }
        }

        public override void Reset()
        {
            ResetStepData();
        }
    }
}
