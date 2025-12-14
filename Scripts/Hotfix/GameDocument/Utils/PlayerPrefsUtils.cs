using UnityEngine;
using System.Collections;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using GPPlatform;
using ETModel;

namespace ETHotfix
{
    public static class PlayerPrefsUtils
    {
        private static StringBuilder stringBuilder = new StringBuilder();

        #region  Key

        /// <summary>
        /// cg
        /// </summary>
        public const string CgPlayedKey = "CgPlayed";
        /// <summary>
        /// 段位结算提示
        /// </summary>
        public const string ArenaShowDanSetKey = "ArenaShowDanSet";
        /// <summary>
        /// 竞技场段位记录
        /// </summary>
        public const string ArenaDanKey = "ArenaDanKey";
        public const string OpenLeagueMatchKey = "OpenLeagueMatchKey";
        /// <summary>
        /// 第一次一键合成宠物
        /// </summary>
        public const string FirstOneKeyComposePetKey = "FirstOneKeyComposePetKey";
        public const string Activity = "Activity";
        /// <summary>
        /// 进入无尽尖塔时的玩家等级
        /// </summary>
        public const string InEndlessPlayerLvl = "InEndlessPlayerLvl";
        /// <summary>
        /// 符文密藏
        /// </summary>
        public const string RuneTreasure = "RuneTreasure";
        public const string OneStr = "1";
        public const string ZeroStr = "0";
        public const char VerticalSplitChar = '|';
        public const char CommaSplitChar = ',';

        public const string ForeignInvasion = "ForeignInvasioneKey";

        public const string EndlessAutoFight = "EndlessAutoFight";

        public const string BattleLoseFlag = "BattleLoseFlag";

        public const string JumpFightFlag = "JumpFightFlag";

        public const string GloryRoadAdFlag = "GloryRoadAdFlag";

        public const string MistForestOpenFlag = "MistForestOpenFlag";
        /// <summary>
        /// 荣耀之路竞猜记录
        /// </summary>
        public const string GloryRoadBetingRecord = "GloryRoadBetingRecord";
        private static string current//当前账号标识
        {
            get => GameDocument.Instance.LoginManager.accountInfo.UserId + "_" + LoginManager.ServerIndex;
        }

        private static string AccountKey { get => GameDocument.Instance.LoginManager.UrlStr + Application.dataPath + "Account"; }
        private static string PassWordKey { get => GameDocument.Instance.LoginManager.UrlStr + Application.dataPath + "Password"; }
        private static string UserChooseLoginKey { get => GameDocument.Instance.LoginManager.UrlStr + Application.dataPath + "UserChooseLogin"; }

        private static string StoryrecordKey { get => current + "Storyrecord"; }

        public const string IsAreanJumpBatlle = "IsAreanJumpBatlle";

        public static string AutoFightSwitch = "AutoFightSwitch";

        private static string PrivacyKey = "PrivacyKey";
        /// <summary>
        /// 特权荣誉等级记录
        /// </summary>
        public const string CrossArenaVipLvl = "CrossArenaVipLvl";
        #endregion



        #region 其他

        public static void SetStoryrecord(string value)
        {
            PlayerPrefs.SetString(StoryrecordKey, value);
        }
        public static void SetAaccount(string value)
        {
            PlayerPrefs.SetString(AccountKey, value);
        }
        public static void SetPassWord(string value)
        {
            PlayerPrefs.SetString(PassWordKey, value);
        }

        public static void SetUserLoginType(int value)
        {
            PlayerPrefs.SetInt(UserChooseLoginKey, value);
        }

        public static int GetUserLoginType()
        {
           return PlayerPrefs.GetInt(UserChooseLoginKey);
        }


        public static void SetPrivacy(int value)
        {
            PlayerPrefs.SetInt(PrivacyKey, value);
        }

        public static int GetPrivacy()
        {
            return PlayerPrefs.GetInt(PrivacyKey);
        }

        public static string GetAaccount()
        {
            Debug.Log("GetAaccountKey:" + AccountKey);
            return PlayerPrefs.GetString(AccountKey);
        }
        public static string GetPassWord()
        {
            return PlayerPrefs.GetString(PassWordKey);
        }

        public static string GetStoryrecord()
        {
            return PlayerPrefs.GetString(StoryrecordKey);
        }
        #endregion

        #region Api
        public static string GetKey(string key)
        {
            return current + key;
        }
        #region 基础方法
        public static string GetString(string name)
        {
            string key = GetKey(name);
            if (PlayerPrefs.HasKey(key))
            {
                return PlayerPrefs.GetString(key);
            }
            return null;
        }
        public static void SetString(string name, string value)
        {
            string key = GetKey(name);
            PlayerPrefs.SetString(key, value);
        }
        /// <summary>
        /// 返回值-1表示没该键
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static int GetInt(string name)
        {
            string key = GetKey(name);
            if (PlayerPrefs.HasKey(key))
            {
                return PlayerPrefs.GetInt(key);
            }
            return -1;
        }
        public static void SetInt(string name, int value)
        {
            string key = GetKey(name);
            PlayerPrefs.SetInt(key, value);
        }
        #endregion

        #region 主要用于存储集合

        public static void AddVale(string name, string value)
        {
            string oldVaue = GetString(name);
            if (!HasValue(name, value))
            {
                if (!string.IsNullOrEmpty(oldVaue))
                {
                    SetString(name, $"{oldVaue},{value}");
                }
                else
                {
                    SetString(name, value);
                }
            }
        }
        public static void DeleteValue(string name, string value)
        {
            string oldVaue = GetString(name);
            if (!string.IsNullOrEmpty(oldVaue))
            {
                SetString(name, oldVaue.Replace($",{value}", string.Empty));
            }
        }
        public static bool HasValue(string name, string value)
        {
            string oldVaue = GetString(name);
            if (string.IsNullOrEmpty(oldVaue))
                return false;
            foreach (var it in oldVaue.Split(CommaSplitChar))
            {
                if (string.IsNullOrEmpty(it))
                {
                    continue;
                }
                if (it == value)
                {
                    return true;
                }
            }
            return false;
        }
        public static List<string> GetStringList(string name)
        {
            string str = GetString(name);
            return string.IsNullOrEmpty(str) ? new List<string>() : str.Split(CommaSplitChar).ToList();
        }
        public static void SetStringList(string name, List<string> values)
        {
            if (values.Count == 0)
            {
                SetString(name, CommaSplitChar.ToString());
            }
            else
            {
                string str = values[0];
                for (int i = 1; i < values.Count; i++)
                {
                    str += CommaSplitChar + values[i];
                }
                SetString(name, str);
            }
        }
        #endregion

        #region  设置bool值，内部通过数字实现       
        public static void SetBool(string name, bool isTrue)
        {
            int value = isTrue ? 1 : 0;//1表示true 0表示false
            SetInt(name, value);
        }
        public static bool GetBool(string name, bool defaultValue = false)
        {
            int value = GetInt(name);
            if (value == -1)
            {
                return defaultValue;
            }
            return value == 1 ? true : false;
        }
        #endregion

        #endregion
    }

}