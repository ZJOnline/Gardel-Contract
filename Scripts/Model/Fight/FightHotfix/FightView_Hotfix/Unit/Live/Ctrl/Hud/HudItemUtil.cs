using ETHotfix;
using GameCore.Utils;
using UnityEngine;

public enum HudItemType
{
    Hp,
    FinalSkillCD,
    Mark,
}

public class HudItemUtil
{
    public static bool IsShowFightHud { get; private set; }
    private static GameObject _hudRootGo;
    public static GameObject GetHudRoot()
    {
        if (_hudRootGo == null)
        {
            _hudRootGo = CreateCanvas(-10, "HudCanvas");
        }
        return _hudRootGo;
    }

    public static void ShowHudRoot(bool isShow)
    {
        GetHudRoot().SetActive(isShow);
    }

    private static GameObject _fightHudRootGo;
    public static GameObject GetFightHudRoot()
    {
        if (_fightHudRootGo == null)
        {
            _fightHudRootGo = CreateCanvas(-20, "FightHudCanvas");
            IsShowFightHud = true;
        }
        return _fightHudRootGo;
    }

    public static void ShowFightHudRoot(bool isShow)
    {
        GetFightHudRoot().SetActive(isShow);
        IsShowFightHud = isShow;
        if (!isShow)
        {
            FightHudManager.Instance.Dispose();
        }
    }

    private static GameObject CreateCanvas(int order, string name)
    {
        var go = GameObjectUtil.AddChild(FightViewer.UIRoot);
        Canvas hudRootCanvas = go.AddComponent<Canvas>();
        hudRootCanvas.overrideSorting = true;
        hudRootCanvas.sortingOrder = -10;
        hudRootCanvas.pixelPerfect = true;
#if UNITY_EDITOR
        go.name = name;
#endif
        return go;
    }

    public static string GetPrefabPath(HudItemType hudItemType)
    {
        switch (hudItemType)
        {
            case HudItemType.Hp:
                return "HudItemHp";
            case HudItemType.FinalSkillCD:
                return "HudItemFinalSkillCD";
            case HudItemType.Mark:
                return "HudItemMark";
        }
        return "";
    }

    public static BaseHudItem CreateHudItem(HudItemType hudItemType)
    {
        switch (hudItemType)
        {
            case HudItemType.Hp:
                return new HudItemHp();
            case HudItemType.FinalSkillCD:
                return new HudItemFinalSkillCD();
            case HudItemType.Mark:
                return new HudItemMark();
        }
        return null;
    }
}
