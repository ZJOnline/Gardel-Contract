/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/2/21 17:28:13
* 文件名：DelayFrameTask
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{

    /// <summary>
    /// 帧任务状态
    /// </summary>
    public enum FrameTaskState
    {
        /// <summary>
        /// 任务结束
        /// </summary>
        End,
        /// <summary>
        /// 任务准备
        /// </summary>
        Ready,
        /// <summary>
        /// 任务进行中
        /// </summary>
        Ing
    }
    /// <summary>
    /// 帧延迟任务，流程：准备->经过延迟->执行任务中->任务结束
    /// </summary>
    public class DelayFrameTask
    {
        public event System.Action FinshAction;
        System.Action<int> DoTaskAction;
        /// <summary>
        /// x 最小idnex y最大index
        /// </summary>
        System.Func<Vector2Int> GetMinMaxIndex;
        int EnableNum;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="enableNum">启用最小数量</param>
        /// <param name="delayFrame">每次延迟多少帧执行</param>
        /// <param name="taskNumEachFrame">每帧执行任务次数</param>
        /// <param name="getMinMaxIndex">最大最小索引，不含最大值</param>
        /// <param name="dotask"></param>
        public DelayFrameTask(int enableNum, int delayFrame, int taskNumEachFrame, Func<Vector2Int> getMinMaxIndex, Action<int> dotask)
        {
            GetMinMaxIndex = getMinMaxIndex;
            DoTaskAction = dotask;
            DelayFrame = delayFrame;
            TaskNumEachFrame = taskNumEachFrame;
            EnableNum = enableNum;
        }
        private FrameTaskState state = FrameTaskState.End;
        public int TaskNumEachFrame = 100;
        /// <summary>
        /// 延迟执行帧数
        /// </summary>
        private int DelayFrame = 2;

        /// <summary>
        /// 刷新经过的帧数
        /// </summary>
        private int CurrentFrame = 0;
        /// <summary>
        /// 刷新数据当前的index
        /// </summary>
        private int currentTaskIndex = 0;

        private int MaxIndex;

        public FrameTaskState State
        {
            get => state;
            set
            {
                state = value;
                if (state == FrameTaskState.End)
                {
                    ResetProgress();
                }
            }
        }
        /// <summary>
        /// 任务第一步
        /// </summary>
        public void StartTask(int taskNumber = 1)
        {
            if (taskNumber < EnableNum)
            {
                PrepareTask();
                State = FrameTaskState.Ing;
                while (State != FrameTaskState.End)
                    DoTask();
                return;
            }
            State = FrameTaskState.Ready;
            ResetProgress();
        }
        /// <summary>
        /// 任务第二步 更新延迟帧
        /// </summary>
        /// <returns></returns>
        private FrameTaskState AddFrame()
        {
            if (State != FrameTaskState.End)
                CurrentFrame++;
            switch (State)
            {
                case FrameTaskState.End:
                    break;
                case FrameTaskState.Ready:
                    if (CurrentFrame >= DelayFrame)
                    {
                        State = FrameTaskState.Ing;
                    }
                    break;
                case FrameTaskState.Ing:
                    break;
                default:
                    break;
            }
            return State;
        }
        /// <summary>
        /// 任务第三步 延迟完成后
        /// </summary>
        /// <param name="maxIndex"></param>
        private void PrepareTask()
        {
            var minMax = GetMinMaxIndex.Invoke();
            currentTaskIndex = minMax.x;
            MaxIndex = minMax.y;
            //Debug.LogError("PrepareTask");
        }
        /// <summary>
        /// 任务第四步 执行任务
        /// </summary>
        /// <param name="getIndex"></param>
        private void DoTask()
        {
            int maxIndex = Mathf.Min(currentTaskIndex + TaskNumEachFrame, MaxIndex);
            for (; currentTaskIndex < maxIndex; currentTaskIndex++)
            {
                DoTaskAction?.Invoke(currentTaskIndex);
            }
            //Debug.LogError($"State {State} currentTaskIndex:{currentTaskIndex}");
            if (currentTaskIndex >= MaxIndex)
            {
                State = FrameTaskState.End;
                FinshAction?.Invoke();
                //Debug.LogError($"FrameTaskState end");
            }
        }

        private void ResetProgress()
        {
            CurrentFrame = 0;
            currentTaskIndex = 0;
        }
        public void UpdateTask()
        {
            if (State == FrameTaskState.Ing)
            {
                DoTask();
            }
            else
            {
                if (AddFrame() == FrameTaskState.Ing)
                {
                    PrepareTask();
                }

            }
        }
    }
}