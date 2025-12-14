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
    public class LimitLessAchiView_LayerBar : UIControllerBase
    {
        [UIFieldInit("LayerPointItemList")]
        public List<LimitLessAchiView_LayerBarItem> BarItemList;
        [UIFieldInit("BarProgress")]
        public Slider BarProgress;

        public void SetData(List<LLA_StepData.NodeData> stepNodeList)
        {
            int minLayer = int.MaxValue;
            int maxLayer = int.MinValue;
            //设置普通节点UI
            for(int i=0;i<BarItemList.Count;i++)
            {
                var stepNode = stepNodeList[i];
                minLayer = Mathf.Min(stepNode.LayerCount, minLayer);
                maxLayer = Mathf.Max(stepNode.LayerCount, maxLayer);
                BarItemList[i].SetData(stepNode);
            }

            //设置进度条
            int value=GameDocument.Instance.EndlessSpireManager.SaveSpireLv - minLayer;
            int maxValue = maxLayer - minLayer;
            value = Mathf.Clamp(value, 0, maxValue);
            BarProgress.maxValue = maxValue;
            BarProgress.value = value;
        }
    }
}
