using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using System.Collections.Generic;
using UnityEngine;

public enum FightHudTextStyle
{
    Hp = 1,//头顶飘血(文字+符号+数字）
    Attribute = 2,//身体飘属性变化（符号+文字）
}


public abstract class FightHudDataBase
{
    protected abstract void OnInit(FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType, params object[] datas);
    public FIGHT_HUD_PLAYER_TYPE playerType { private set; get; }
    public FIGHT_HUD_TYPE hudType { private set; get; }
    public FightHudTextStyle textStyle { private set; get; }
    public FightHud config { private set; get; }
    public void Init(FightHud config, FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        this.config = config;
        this.playerType = playerType;
        this.hudType = hudType;
        this.textStyle = (FightHudTextStyle)config.textstyle;
        OnInit(playerType, hudType, datas);
    }
}

public class FightHudManager
{
    private Dictionary<FightHudTextStyle, Stack<FightHudItem>> _stackDic = new Dictionary<FightHudTextStyle, Stack<FightHudItem>>();
    private List<FightHudItem> _activeList = new List<FightHudItem>();
    private Dictionary<string, int> _picToCodeDic = new Dictionary<string, int>();
    private Dictionary<string, string> _picToStringDic = new Dictionary<string, string>();
    private readonly int FIGHT_HUD_MAX_NUM;

    private static FightHudManager _instance;

    public static FightHudManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new FightHudManager();
            }
            return _instance;
        }
    }

    public FightHudManager()
    {
        var fightHudFontConfigs = LogicConfigManager.Instance.GetExcelData<FightHudFont>().ToList();
        foreach (var fightHudFontConfig in fightHudFontConfigs)
        {
            _picToCodeDic.Add(fightHudFontConfig.pic, fightHudFontConfig.code);
        }
        FIGHT_HUD_MAX_NUM = LogicConfigManager.Instance.GameConfig.fighthudmaxnum;
    }

    public FightHudItem Get(FightHudTextStyle style, GameObject parent)
    {
        FightHudItem item = PopFromPool(style) ?? Create(style, parent);
        _activeList.Add(item);
        if (_activeList.Count >= FIGHT_HUD_MAX_NUM)
        {
            var first = _activeList[0];
            first.Remove();
        }
        return item;
    }

    public void Reclaim(FightHudItem item)
    {
        _activeList.Remove(item);
        PushToPool(item);
    }

    private FightHudItem PopFromPool(FightHudTextStyle style)
    {
        if (_stackDic.TryGetValue(style, out Stack<FightHudItem> stack))
        {
            if (stack.Count > 0)
            {
                return stack.Pop();
            }
        }
        return null;
    }

    private void PushToPool(FightHudItem item)
    {
        if (!_stackDic.TryGetValue(item.TextStyle, out Stack<FightHudItem> stack))
        {
            stack = new Stack<FightHudItem>();
            _stackDic.Add(item.TextStyle, stack);
        }
        stack.Push(item);
    }

    public void Dispose()
    {
        foreach (var item in _activeList)
        {
            item.Dispose();
        }
        _activeList.Clear();
        foreach (var stack in _stackDic.Values)
        {
            foreach (var item in stack)
            {
                item.Dispose();
            }
        }
        _stackDic.Clear();
    }

    private FightHudItem Create(FightHudTextStyle style, GameObject parent)
    {
        GameObject prefab = ResourcesHelper.LoadSingleAsset("FightHudItem", AssetType.Misc) as GameObject;
        GameObject go = GameObject.Instantiate(prefab) as GameObject;
        switch (style)
        {
            case FightHudTextStyle.Hp:
                return new FightHudHpItem(go, parent);
            case FightHudTextStyle.Attribute:
                return new FightHudAttributeItem(go, parent);
        }
        return null;
    }

    public FightHudDataBase CreateHudData(FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        FightHud config = GetFightHudConfig(playerType, hudType);
        FightHudTextStyle textStyle = (FightHudTextStyle)config.textstyle;
        FightHudDataBase data = null;
        switch (textStyle)
        {
            case FightHudTextStyle.Hp:
                data = new FightHudHpData();
                break;
            case FightHudTextStyle.Attribute:
                data = new FightHudAttributeData();
                break;
        }
        if (data != null)
        {
            data.Init(config, playerType, hudType, datas);
        }
        return data;
    }

    public FightHud GetFightHudConfig(FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType)
    {
        int key = 10 * (int)hudType + (int)playerType;
        return LogicConfigManager.Instance.FightHud_type[key];
    }


    public string GetStringByPic(string pic)
    {
        if (!_picToStringDic.TryGetValue(pic, out string str))
        {
            if (_picToCodeDic.TryGetValue(pic, out int code))
            {
                str = char.ConvertFromUtf32(code);
                _picToStringDic.Add(pic, str);
                _picToCodeDic.Remove(pic);
            }
            else
            {
                Log.Error("无对应战斗飘字配置：" + pic);
                return string.Empty;
            }
        }
        return str;
    }
}
