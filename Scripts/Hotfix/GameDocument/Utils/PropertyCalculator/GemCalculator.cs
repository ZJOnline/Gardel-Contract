using ETHotfix.Proto;
using Excel;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 宝石战力计算
    /// </summary>
    public class GemCalculator : IPropertyCalculator
    {
        private static GemCalculator ins;
        public static GemCalculator Ins
        {
            get
            {
                if (ins == null)
                {
                    ins = new GemCalculator();
                }
                return ins;
            }
        }

        Dictionary<int, double> propertys = new Dictionary<int, double>();
        public Dictionary<int, double> Propertys => propertys;
        public void SetData(int gemConfigId)
        {
            PropertyTool.RestAsAllPropertys(propertys);
            GetGemProperties(gemConfigId, propertys);
        }
        public static void GetGemProperties(int gemConfigId, Dictionary<int, double> propertys)
        {
            var petGemConfig = GameDocument.Instance.PetGemManager.FindPetGemConfigById(gemConfigId);
            var advancesConfig = GameDocument.Instance.PetGemManager.FindPetGemConfigAdvancesConfigByStar($"{petGemConfig.rarity}{petGemConfig.gemtype}{petGemConfig.star}");
            foreach (var it in petGemConfig.baseproperties)
            {
                if (!propertys.ContainsKey(it[0]))
                {
                    propertys.Add(it[0], 0);
                }
                propertys[it[0]] += it[1];
            }
            foreach (var it in advancesConfig.advanceproperties)
            {
                if (!propertys.ContainsKey(it[0]))
                {
                    propertys.Add(it[0], 0);
                }
                propertys[it[0]] += it[1];
            }
        }
    }
}
