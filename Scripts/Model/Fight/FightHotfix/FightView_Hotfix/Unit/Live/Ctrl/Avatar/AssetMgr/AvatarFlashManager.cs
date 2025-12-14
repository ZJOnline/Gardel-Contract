using System.Collections.Generic;
using UnityEngine;

public struct AvatarMainFlashType
{
    public const int Buff = 1;
    public const int UIModel = 2;
    public const int SkillSelect = 3;
    public const int Die = 4;
}

public struct AvatarFlashType
{
    #region buff变色
    public const int Ice = 1;
    public const int Poison = 2;
    public const int Fire = 3;
    public const int Berserker = 4;
    #endregion

    #region buff其他效果
    public const int Petrify = 101;
    public const int FadeOut = 102;
    #endregion

    #region 其他
    public const int BrightZ = 1001;
    #endregion

    #region 技能选中
    public const int SkillSelectSelf = 10001;
    public const int SkillSelectEnemy = 10002;
    #endregion
}

public static class AvatarFlashManager
{
    public static readonly Vector4 Color_Ice = new Vector4(0.282f, 0.576f, 0.984f, 1.35f);//冰
    public static readonly Vector4 Color_Poison = new Vector4(0.00f, 0.639f, 0.059f, 1.20f);//毒
    public static readonly Vector4 Color_Fire = new Vector4(0.839f, 0.314f, 0.161f, 1.03f);//火
    public static readonly Vector4 Color_Berserker = new Vector4(1.00f, 0.00f, 0.00f, 0.10f);//狂暴
    public static readonly Vector4 Color_SkillSelectSelf = new Vector4(0.59f, 0.98f, 0.25f, 1f);//技能选择己方
    public static readonly Vector4 Color_SkillSelectEnemy = new Vector4(0.96f, 0.33f, 0.22f, 1f);//技能选择敌方

    public static Vector4 GetFlashColor(int type)
    {
        switch (type)
        {
            case AvatarFlashType.Poison:
                return Color_Poison;
            case AvatarFlashType.Fire:
                return Color_Fire;
            case AvatarFlashType.Ice:
                return Color_Ice;
            case AvatarFlashType.Berserker:
                return Color_Berserker;
            case AvatarFlashType.SkillSelectSelf:
                return Color_SkillSelectSelf;
            case AvatarFlashType.SkillSelectEnemy:
                return Color_SkillSelectEnemy;
            default:
                return new Vector4(0, 0, 0, 0);
        }
    }

    public static int SortFlashWrap(AvatarFlashWrap a, AvatarFlashWrap b)
    {
        return a.MainType.CompareTo(b.MainType);
    }

    private static Dictionary<int, Stack<AvatarFlashWrap>> m_DictFactory = new Dictionary<int, Stack<AvatarFlashWrap>>();

    public static AvatarFlashWrap Get(int mainType, int type)
    {
        AvatarFlashWrap t;
        Stack<AvatarFlashWrap> factory;
        if (!m_DictFactory.TryGetValue(type, out factory))
        {
            factory = new Stack<AvatarFlashWrap>();
            m_DictFactory.Add(type, factory);
        }
        if (factory.Count > 0)
        {
            t = factory.Pop();
        }
        else
        {
            Instance(type, out t);
            if (t != null)
            {
                t.MainType = mainType;
                t.FlashType = type;
            }
        }
        return t;
    }

    private static void Instance(int type, out AvatarFlashWrap t)
    {
        t = null;
        switch (type)
        {
            case AvatarFlashType.Poison:
            case AvatarFlashType.Fire:
            case AvatarFlashType.Ice:
            case AvatarFlashType.Berserker:
            case AvatarFlashType.SkillSelectSelf:
            case AvatarFlashType.SkillSelectEnemy:
                t = new AvatarFlash_Buff();
                break;
            case AvatarFlashType.Petrify:
                t = new AvatarFlash_Petrify();
                break;
            case AvatarFlashType.FadeOut:
                t = new AvatarFlash_FadeOut();
                break;
            case AvatarFlashType.BrightZ:
                t = new AvatarFlash_BrightZ();
                break;
            default:
                t = null;
                break;
        }
    }

    public static void Dispose(AvatarFlashWrap t)
    {
        Stack<AvatarFlashWrap> factory;
        if (!m_DictFactory.TryGetValue(t.FlashType, out factory))
        {
            factory = new Stack<AvatarFlashWrap>();
            m_DictFactory.Add(t.FlashType, factory);
        }
        t.Dispose();
        factory.Push(t);
    }
}
