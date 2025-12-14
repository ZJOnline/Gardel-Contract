using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix.GameManager
{
    public enum ActivityBtnId
    {
        Null,
        /// <summary>
        /// 成长基金
        /// </summary>
        GrowthFund
    }
    /// <summary>
    /// 包含使用活动作为前置条件的任务的活动
    /// </summary>
    public class PreconditionsByActivity : GeneralActivity, IPreconditionsByActivity
    {
        public PreconditionsByActivity(ClientActivity activityData) : base(activityData)
        {
        }
        public virtual ActivityBtnId ActivityBtnId { get; }
        public virtual bool IsContent { get; }
        public virtual List<string> Parameter { get; }
        public virtual Action<object> UpdatePreconditionsAction { get; set; }
    }
    /// <summary>
    /// 由活动作为前置条件
    /// </summary>
    public interface IPreconditionsByActivity
    {
        ActivityBtnId ActivityBtnId { get; }
        /// <summary>
        /// 前置条件是否满足
        /// </summary>
        bool IsContent { get; }
        /// <summary>
        /// 前置条件的参数
        /// </summary>
        List<string> Parameter { get; }
        /// <summary>
        /// 完成条件时间
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        System.Action<object> UpdatePreconditionsAction { get; set; }
    }
}