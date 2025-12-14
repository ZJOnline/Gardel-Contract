using ETHotfix.Proto;
using Excel;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 全局额外属性加成
    /// </summary>
    public class GlobalExtraCalculator : IPropertyCalculator
    {
        private static GlobalExtraCalculator ins;
        public static GlobalExtraCalculator Ins
        {
            get
            {
                if (ins == null)
                {
                    ins = new GlobalExtraCalculator();
                }
                return ins;
            }
        }
        public Dictionary<int, double> Propertys => GameDocument.Instance.PlayerManager.ExtraBonusProperties;

    }
}
