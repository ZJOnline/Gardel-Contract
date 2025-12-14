using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class VersionTranslator : IVersionFlowTranslator
    {
        public static Dictionary<VersionFlowEnum_GameLanguage, string> Stringtable;
        public static EnumGameLanguage GameLanguageSetting;

        public string Translate(VersionFlowTextEnum e, params object[] p)
        {
            var currentLang = GetCurrentLanguage(GameLanguageSetting);

            if (Stringtable.TryGetValue(new VersionFlowEnum_GameLanguage { key1 = e, key2 = currentLang }, out string targetStr))
                return string.Format(targetStr, p);
            else
                return "unknown";
        }

        public static EnumGameLanguage ConvertSystemLanguageToSupported()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                    return EnumGameLanguage.SChinese;
                case SystemLanguage.ChineseTraditional:
                    return EnumGameLanguage.TChinese;
                default:
                    return EnumGameLanguage.English;
            }
        }

        public static EnumGameLanguage GetCurrentLanguage(EnumGameLanguage GameLanguageSetting)
        {
            int value = PlayerPrefs.GetInt("overrideLanguage", -1);
            if (value == -1)
            {
                if (GameLanguageSetting == EnumGameLanguage.Auto)
                    return ConvertSystemLanguageToSupported();
                else
                    return GameLanguageSetting;
            }
            else
            {
                return (EnumGameLanguage)value;
            }
        }
    }

    [Serializable]
    public struct VersionFlowEnum_GameLanguage
    {
        [SerializeField]
        public VersionFlowTextEnum key1;
        [SerializeField]
        public EnumGameLanguage key2;

        public override bool Equals(object obj)
        {
            return GetHashCode() == obj.GetHashCode();
        }

        public override int GetHashCode()
        {
            return $"{key1}{key2}".GetHashCode();
        }
    }
}
