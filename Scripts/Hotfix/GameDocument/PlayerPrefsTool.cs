using System;
using ETHotfix;
using ETHotfix.GameManager;
using GameClass;
using GPCommon;
using UnityEngine;

public static class PlayerPrefsTool
{
    #region Pref
    /// <summary> serverIndex </summary>
    public static readonly Pref<string> SERVER_INDEX = new Pref<string>("serverIndex", string.Empty);
    /// <summary> 语言切换 </summary>
    public static readonly Pref<int> OVERRIDE_LANGUAGE = new Pref<int>("overrideLanguage", -1);
    /// <summary> 音乐开关 </summary>
    public static readonly Pref<int> MUSIC_ON = new Pref<int>("musicon", 1);
    /// <summary> 音效开关 </summary>
    public static readonly Pref<int> Sound_ON = new Pref<int>("sounfon", 1);
    /// <summary> 屏幕适配模式(0:自适应 1：刘海 2：正常) </summary>
    public static readonly Pref<int> ScreenMatch = new Pref<int>("CutoffRange", 0);
    /// <summary> pve战斗速度 </summary>
    public static readonly Pref<float> FIGHT_SPEED = new Pref<float>("FIGHT_SPEED", 1);
    /// <summary> 可重置红点配置 </summary>
    public static readonly Pref<string> REDNODE_RESETABLE_CONFIG = new Pref<string>("RedNodeResetableConfig", null);
    /// <summary> 显示击杀boss信息 </summary>
    public static readonly Pref<int> KILLBOSSINFO = new Pref<int>("killbossinfo", 1);
    /// <summary> 推送开关/// </summary>
    public static readonly Pref<int> PushSetting = new Pref<int>("pushsetting", 1);
    /// <summary> 上一次许愿池bannerUI弹出的时间戳 </summary>
    public static readonly Pref<string> WishBannerUI_PopTime = new Pref<string>("WishBannerUI_PopTime", "0");
    #endregion Pref



    #region PrefByUserAndServer
    /// <summary> 上一次无尽尖塔是否胜利 </summary>
    public static readonly PrefByUserAndServer<bool> IsEndlessSpireWin = new PrefByUserAndServer<bool>("IsEndlessSpireWin", true);
    /// <summary> 自动战斗开关 </summary>
    public static readonly PrefByUserAndServer<int> AUTO_FIGHT = new PrefByUserAndServer<int>("AutoFight", 0);
    #endregion PrefByUserAndServer

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
    }

    public class PrefBase<T>
    {
        protected readonly string KeyName;
        protected readonly T DefaultValue;

        public PrefBase(string keyName, T defaultValue)
        {
            KeyName = keyName;
            DefaultValue = defaultValue;
        }

        protected void SetValue(string key, T NewValue)
        {
            if (NewValue is string)
            {
                PlayerPrefs.SetString(key, NewValue as string);
            }
            else if (NewValue is int)
            {
                PlayerPrefs.SetInt(key, (int)(object)NewValue);
            }
            else if (NewValue is float)
            {
                PlayerPrefs.SetFloat(key, (float)(object)NewValue);
            }
            else if (NewValue is bool)
            {
                PlayerPrefs.SetInt(key, (bool)(object)NewValue ? 1 : 0);
            }
            else
            {
                Debug.LogError("PlayerPrefsTool" + typeof(T).Name + " is not support");
            }
        }

        protected T GetValue(string key)
        {
            if (typeof(T) == typeof(string))
            {
                return (T)(object)(PlayerPrefs.GetString(key, (string)(object)DefaultValue));
            }
            else if (typeof(T) == typeof(int))
            {
                return (T)(object)(PlayerPrefs.GetInt(key, (int)(object)DefaultValue));
            }
            else if (typeof(T) == typeof(float))
            {
                return (T)(object)(PlayerPrefs.GetFloat(key, (float)(object)DefaultValue));
            }
            else if (typeof(T) == typeof(bool))
            {
                return (T)(object)(PlayerPrefs.GetInt(key, (bool)(object)DefaultValue ? 1 : 0) == 1);
            }
            else
            {
                Debug.LogError("PlayerPrefsTool" + typeof(T).Name + " is not support");
                return default(T);
            }
        }
    }

    public class Pref<T> : PrefBase<T>
    {
        public Pref(string keyName, T defaultValue) : base(keyName, defaultValue)
        {
        }

        public virtual void SetValue(T NewValue)
        {
            SetValue(KeyName, NewValue);
        }

        public virtual T GetValue()
        {
            return GetValue(KeyName);
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(KeyName);
        }
    }


    /// <summary>
    /// 只能在登陆后使用
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PrefByUserAndServer<T> : PrefBase<T>
    {
        private string Prefix => GameDocument.Instance.LoginManager.accountInfo.UserId + "_" + LoginManager.ServerIndex;

        public PrefByUserAndServer(string keyName, T defaultValue) : base(keyName, defaultValue)
        {

        }

        public void SetValue(T NewValue)
        {
            SetValue(GetKey(), NewValue);
        }

        public T GetValue()
        {
            return GetValue(GetKey());
        }

        private string GetKey()
        {
            return Prefix + KeyName;
        }
    }
}

