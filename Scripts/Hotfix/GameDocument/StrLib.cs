using Excel;
using ExcelModelBase;
using GameClass;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ETHotfix
{
    public class StrLib
    {
        public static readonly Regex PATTERN = new Regex(@"#PlayerName|#GameName|#MistBuffLife\(\d+\)|#Str\(\d+\)");

        Dictionary<int, string> m_strDict = new Dictionary<int, string>();
        HashSet<int> m_handledStr = new HashSet<int>();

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

        public static int ConvertLanguageToPlatformLanguage(EnumGameLanguage launguage)
        {
            // 0 简体 1 英文 2 繁体 3 日文 4 韩文
            switch (launguage)
            {
                case EnumGameLanguage.English:
                    return 1;
                case EnumGameLanguage.SChinese:
                    return 0;
                case EnumGameLanguage.TChinese:
                    return 2;
                default:
                    return 1;
            }
        }

        public EnumGameLanguage Language { get; private set; }
        /// <summary>
        /// 根据当前语言,读取多语言表中的字符串资源,重复调用有效(Reload)
        /// </summary>
        /// <param name="excelMetaData">只能是多语言表对象(StringRes)</param>
        public void LoadStringResource(List<StringRes> stringList, EnumGameLanguage language)
        {
            if (m_strDict.Count != 0 && Language == language && Application.isPlaying)
                return;
            Language = language;
            m_strDict.Clear();
            m_handledStr.Clear();

            switch (language)
            {
                case EnumGameLanguage.English:
                    for (int i = 0, count = stringList.Count; i < count; i++)
                    {
                        var configItem = stringList[i];
                        m_strDict.Add(configItem.id, configItem.content_en);
                    }
                    break;
                case EnumGameLanguage.SChinese:
                    for (int i = 0, count = stringList.Count; i < count; i++)
                    {
                        var configItem = stringList[i];
                        m_strDict.Add(configItem.id, configItem.content_cn);
                    }
                    break;
                case EnumGameLanguage.TChinese:
                    for (int i = 0, count = stringList.Count; i < count; i++)
                    {
                        var configItem = stringList[i];
                        m_strDict.Add(configItem.id, configItem.content_tw);
                    }
                    break;
                default:
                    for (int i = 0, count = stringList.Count; i < count; i++)
                    {
                        var configItem = stringList[i];
                        m_strDict.Add(configItem.id, configItem.content_en);
                    }
                    break;
            }

            if (Application.isPlaying)
                Debug.Log(
                    $"<color=#00ff00>已加载字符串资源,当前语言为[{language}],字符串资源总计{m_strDict.Count}个</color>");
        }

        /// <summary>
        /// 重载的下标运算符,传入字符串ID
        /// </summary>
        /// <param name="key">多语言表中字符串的ID</param>
        /// <returns></returns>
        public string this[int key]
        {
            get
            {
                if (m_strDict.ContainsKey(key))
                {
                    HandlePatternString(key);
                    return m_strDict[key];
                }
                else
                {
                    var nullRes = $"STR_{key}";
                    m_strDict.Add(key, nullRes);
                    return nullRes;
                }
            }
        }

        private void HandlePatternString(int key)
        {
            if (m_handledStr.Contains(key))
                return;

            var str = m_strDict[key];
            if (string.IsNullOrEmpty(str)) return;

            str = PATTERN.Replace(str, MatchHandle);
            m_handledStr.Add(key);
            m_strDict[key] = str;
        }

        private string MatchHandle(Match match)
        {
            if (match.Value == "#PlayerName")
            {
                return match.Result(GameDocument.Instance.PlayerManager.PlayerName);
            }
            else if (match.Value == "#GameName")
            {
                return match.Result(VersionManager.BuildConfig.ProductName);
            }
            else if (match.Value.Contains("#MistBuffLife("))
            {
                var temp = match.Value.Replace("#MistBuffLife(", string.Empty).Replace(")", string.Empty);
                int.TryParse(temp, out int buffId);
                var buffConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBuffConfig>()["id"][buffId];
                if (buffConf == null) return string.Empty;

                if (buffConf.lifetime % 1000 == 0)
                    return match.Result($"{buffConf.lifetime / 1000}");
                else if (buffConf.lifetime % 100 == 0)
                    return match.Result($"{buffConf.lifetime.NetInt2Flaot():0.0}");
                else if (buffConf.lifetime % 10 == 0)
                    return match.Result($"{buffConf.lifetime.NetInt2Flaot():0.00}");
                else
                    return match.Result($"{buffConf.lifetime.NetInt2Flaot():0.000}");
            }
            else if (match.Value.Contains("#Str("))
            {
                var temp = match.Value.Replace("#Str(", string.Empty).Replace(")", string.Empty);
                int.TryParse(temp, out int strId);

                return match.Result(this[strId]);
            }

            return string.Empty;
        }

        public bool isCost(int key)
        {
            return m_strDict.ContainsKey(key);
        }

        public Dictionary<int, string> GetDictionary()
        {
            return m_strDict;
        }
    }

    public class StrImgeLib
    {
        private DictionGetter<StringResImage> _strResImageConfigs;
        public StrImgeLib()
        {
            _strResImageConfigs = GameDocument.Instance.ExcelLoader.GetExcelData<StringResImage>()["id"];
        }
        public string this[int key]
        {
            get
            {
                var config = _strResImageConfigs[key];
                if (config != null)
                {
                    return config.imagename;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
}

