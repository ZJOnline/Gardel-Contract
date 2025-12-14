using ETHotfix.PetUtils;
using ETHotfix.Proto;
using Excel;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace ETHotfix
{
    /// <summary>
    /// 单个符文属性不含战力
    /// </summary>
    public class SingleRuneCalculator : IPropertyCalculator
    {
        Dictionary<int, double> propertys = new Dictionary<int, double>();
        public Dictionary<int, double> Propertys
        {
            get
            {
                return propertys;
            }
        }

        public static Dictionary<int, double> GetRuneProperty(Rune rune, Dictionary<int, double> propertys, bool isCopy)
        {

            if (isCopy)
            {
                propertys = new Dictionary<int, double>();
            }
            if (rune == null)
            {
                return propertys;
            }
            var blessLvl = rune.GetRuneBlessLvl();
            float offerproperty = 1;
            if (blessLvl > 0)
            {
                var petRuneConfig = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
                var cfg = GameDocument.Instance.RuneManager.GetPetRuneBlessRatingCfg(petRuneConfig.runerarity, blessLvl);
                if (cfg != null)
                {
                    offerproperty = (cfg.offerproperty / PropertyUtil.PROPERTY_RATE);
                }
            }

            foreach (var it in rune.RuneBaseProperty.Property)
            {
                if (!propertys.ContainsKey(it.PropertyType))
                {
                    propertys[it.PropertyType] = 0;
                }
                propertys[it.PropertyType] += (int)(it.PropertyValue * offerproperty);
            }
            if (rune.RuneExProperty != null)
            {
                foreach (var it in rune.RuneExProperty.Property)
                {
                    if (!propertys.ContainsKey(it.PropertyType))
                    {
                        propertys[it.PropertyType] = 0;
                    }
                    propertys[it.PropertyType] += it.PropertyValue;
                }
            }
            return propertys;
        }

        public void SetData(Rune rune)
        {
            PropertyTool.RestAsAllPropertys(propertys);
            GetRuneProperty(rune,Propertys, false);
            return;
        }
    }
}
