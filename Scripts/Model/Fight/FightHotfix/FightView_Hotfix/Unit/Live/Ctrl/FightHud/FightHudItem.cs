using Excel;
using GameCore.Utils;
using System.Collections.Generic;
using System.Text;
using UnityEngine;



public abstract class FightHudItem
{
    private FightHudItemMono _mono;
    protected FightHudDataBase _data;
    private GameObject _go;
    protected FightHud _fightHudConfig;
    protected static StringBuilder _sb = new StringBuilder();

    public FightHudItem(GameObject go, GameObject parent)
    {
        _go = go;
        _mono = go.GetComponent<FightHudItemMono>();
        _mono.SetCallBack(Remove);
        GameObjectUtil.AttachChild(parent, _go);
    }

    private void Show(bool isShow)
    {
        _mono.enabled = isShow;
    }

    public void SetData(FightHudDataBase data, Vector2 initPos)
    {
        _data = data;
        _fightHudConfig = FightHudManager.Instance.GetFightHudConfig(data.playerType, data.hudType);
        _mono.SetPos(initPos + new Vector2(0, _fightHudConfig.offsety));
        SetText(_data);
        Show(true);
        Tween();
    }


    public void Remove()
    {
        Show(false);
        FightHudManager.Instance.Reclaim(this);
    }

    protected void SetText(string content)
    {
        _mono.text.text = content;
    }

    protected string GetWordByLanguage(FightHud fightHudConfig)
    {
        var language = LocalizationUtil.GameLanguage;
        switch (language)
        {
            case GameClass.EnumGameLanguage.SChinese:
                return fightHudConfig.word;
            case GameClass.EnumGameLanguage.TChinese:
                return fightHudConfig.wordt;
            case GameClass.EnumGameLanguage.English:
                return fightHudConfig.worden;
            default:
                return fightHudConfig.word;
        }
    }

    protected abstract void SetText(FightHudDataBase data);
    protected void Tween()
    {
        _mono.PlayAnimation(GetAnimationName(_data.config.animationstyle));
    }


    public void Dispose()
    {
        GameObject.Destroy(_go);
        _go = null;
        _mono = null;
        _data = null;
        _fightHudConfig = null;
    }

    public FightHudTextStyle TextStyle => _data.textStyle;




    private static Dictionary<int, string> _animationNameDic = new Dictionary<int, string>();
    private static string GetAnimationName(int animationStyle)
    {
        if (!_animationNameDic.TryGetValue(animationStyle, out string animationName))
        {
            animationName = $"fight_hud_{animationStyle}";
            _animationNameDic[animationStyle] = animationName;
        }
        return animationName;
    }
}
