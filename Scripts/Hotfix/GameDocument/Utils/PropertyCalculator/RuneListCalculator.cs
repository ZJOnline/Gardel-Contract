using ETHotfix.PetUtils;
using ETHotfix.Proto;
using Excel;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 符文属性计算类
    /// </summary>
    public class RuneListCalculator : IPropertyCalculator
    {
        private static RuneListCalculator ins;
        public static RuneListCalculator Ins
        {
            get
            {
                if (ins == null)
                {
                    ins = new RuneListCalculator();
                }
                return ins;
            }
        }
        Dictionary<int, double> propertys = new Dictionary<int, double>();
        /// <summary>
        /// key 套件数 value 为套件数量
        /// </summary>
        Dictionary<int, int> suitCounts = new Dictionary<int, int>();
        Dictionary<int, Dictionary<int, double>> suiProperty = new Dictionary<int, Dictionary<int, double>>();
        List<SingleRuneCalculator> singleRunes = new List<SingleRuneCalculator>();
        public Dictionary<int, double> Propertys
        {
            get
            {
                return propertys;
            }
        }
        public void SetData(List<Rune> runes, bool isUseRuneSuit)
        {
            if (singleRunes.Count < runes.Count)
            {
                int count = runes.Count - singleRunes.Count;
                for (int i = 0; i < count; i++)
                {
                    singleRunes.Add(new SingleRuneCalculator());
                }
            }
            PropertyTool.RestAsAllPropertys(propertys);
            if (runes == null)
            {
                return;
            }
            for (int i = 0; i < singleRunes.Count; i++)
            {
                if (i < runes.Count)
                {
                    singleRunes[i].SetData(runes[i]);
                }
                else
                {
                    singleRunes[i].SetData(null);
                }
            }
            singleRunes.GetPropertys(ref propertys);
            if (!isUseRuneSuit)
            {
                return;
            }
            //套装数量
            suitCounts.Clear();
            suiProperty.Clear();
            for (int i = 0; i < runes.Count; i++)
            {
                var rune = runes[i];
                PetRuneSuitProperties suitProperties = GameDocument.Instance.RuneManager.PetRuneSuitById(GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId).runesuit);
                if (!suitCounts.ContainsKey(suitProperties.suitid))
                {
                    suitCounts[suitProperties.suitid] = 0;
                }
                suitCounts[suitProperties.suitid]++;
            }
            foreach (var it in suitCounts)
            {
                PetRuneSuitProperties suitProperties = GameDocument.Instance.RuneManager.PetRuneSuitById(it.Key);
                foreach (var suit in suitProperties.suitproperties) //类型 数值 套件数
                {
                    int count = suit[2];
                    if (it.Value >= count)
                    {//出现套装属性
                        int key = suit[0];
                        int value = suit[1];

                        if (!propertys.ContainsKey(key))
                        {
                            propertys[key] = 0;
                        }
                        propertys[key] += value;//属性加成
                    }
                }

            }
        }
    }
}
