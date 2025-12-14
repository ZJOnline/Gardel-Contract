using ETHotfix.Proto;
using Excel;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 宠物觉醒类属性计算器
    /// </summary>
    public class PetAwakeUpCalculator : IPropertyCalculator
    {
        private static PetAwakeUpCalculator ins;
        public static PetAwakeUpCalculator Ins
        {
            get
            {
                if (ins == null)
                {
                    ins = new PetAwakeUpCalculator();
                }
                return ins;
            }
        }
        Dictionary<int, double> propertys = new Dictionary<int, double>();
        public Dictionary<int, double> Propertys
        {
            get
            {
                return propertys;
            }
        }
        public void SetData(Dictionary<int, int> upPropertys)
        {
            PropertyTool.RestAsAllPropertys(propertys);
            if (upPropertys != null)
            {
                foreach (var item in upPropertys)
                {
                    propertys[item.Key] = item.Value;
                }
            }
        }
        public static Dictionary<int, int> GetAwakeUpLvlsDic(Pet pet, Dictionary<int, int> awakeUpLvlsDic)
        {
            PropertyTool.RestAsAllPropertys(awakeUpLvlsDic);
            awakeUpLvlsDic.Clear();
            RepeatedField<PetAwake> petAwakes = pet.Awake;
            foreach (var it in petAwakes)
            {
                awakeUpLvlsDic[it.Type] = it.PropertyAddition;
            }
            List<List<int>> list = GameDocument.Instance.PetViewManager.PetAwakenLogic.GetAwakeCfgByBookId((int)PetProperty.AllMainProp, pet.PetUpLvl, pet.PetBookId).properties;
            foreach (var it in list)
            {
                if (awakeUpLvlsDic.ContainsKey(it[0]))
                {
                    awakeUpLvlsDic[it[0]] += it[1];
                }
                else
                {
                    awakeUpLvlsDic.Add(it[0], it[1]);
                }
            }
            return awakeUpLvlsDic;
        }
        public static int GetAwakeBaseProperty(Pet pet, PetProperty propertyType)
        {
            RepeatedField<PetAwake> petAwakes = pet.Awake;
            foreach (var it in petAwakes)
            {
                if (it.Type == (int)propertyType)
                {
                    return it.PropertyAddition;
                }
            }
            return 0;
        }
    }
}
