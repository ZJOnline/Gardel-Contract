using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 常用itemID
/// </summary>
public enum ItemIDEnum
{
    /// <summary>
    /// 初级召唤卷
    /// </summary>
    PrimaryCallReel = 1004,
    /// <summary>
    /// 高级召唤卷
    /// </summary>
    AdvancedCallReel = 1005,
    /// <summary>
    /// 远古契约
    /// </summary>
    AncientContract = 1006,
    /// <summary>
    /// 远古精华
    /// </summary>
    AncientEssence = 1007,
    /// <summary>
    /// 时光卷轴
    /// </summary>
    ScrollTime = 1011,
    /// <summary>
    /// 委托卷轴
    /// </summary>
    ScrollDelegate = 1012,
    /// <summary>
    /// 秘境卷
    /// </summary>
    MiJingJuan = 1010,
    /// <summary>
    /// 生命石（升级所需物品id）
    /// </summary>
    LifeStone = 1014,
    /// <summary>
    /// 觉醒石（觉醒所需物品id）
    /// </summary>
    AwakStone = 1019,
    /// <summary>
    /// 灵魂石（升星所需物品id）
    /// </summary>
    SoulStone = 1018,
    /// <summary>
    /// 契约石（宠物商店购买物品所需资源id）
    /// </summary>
    ContractStone = 1020,
    /// <summary>
    /// 竞技场门票
    /// </summary>
    ArenaTicket = 1101,
    /// <summary>
    /// 符文经验工具
    /// </summary>
    RuneExp = 1113,
    /// <summary>
    /// 高级符文经验工具
    /// </summary>
    HighRuneExp = 1114,
    /// <summary>
    /// 高级功勋
    /// </summary>
    AdvancedFeats = 1210,
    /// <summary>
    /// 竞技币
    /// </summary>
    ArenaMoney = 1116,

    /// <summary>
    /// 精炼石
    /// </summary>
    GemStone = 1125,

    /// <summary>
    /// 符石
    /// </summary>
    RuneStone = 1127,
    //神器碎片
    Artifact1 = 1157,
    Artifact2 = 1158,
    Artifact3 = 1159,
    Artifact4 = 1160,
    Artifact5 = 1161,
    Artifact6 = 1162,
    /// <summary>
    /// 契约之誓
    /// </summary>
    OathContract = 1187,
    /// <summary>
    /// 神魔之石
    /// </summary>
    GhostStone = 1192,
    /// <summary>
    /// 符文密藏钥匙
    /// </summary>
    RuneTreasureKey = 1193,
    /// <summary>
    /// 迷宫碎图
    /// </summary>
    MazeBrokenPicture = 1200,
    /// <summary>
    /// 抓鬼入场票
    /// </summary>
    MistGhostBusterticket = 1199,
    /// <summary>
    /// 迷雾森林代币
    /// </summary>
    MistToken = 1211,
    /// <summary>
    /// 风暴之钥
    /// </summary>
    BossTowerKey = 1212,
    /// <summary>
    /// 契约者试炼重置道具
    /// </summary>
    ResetCourageTrial = 1213,
    /// <summary>
    /// 上古神庙钥匙
    /// </summary>
    AncientTempleKey = 1222,
    /// <summary>
    /// 星元
    /// </summary>
    StarrySkyMeta = 63010,
}
public static class ItemParamName
{
    public const string mustRandom = "mustRandom";
    public const string onHookGold = "onHookGold";
    public const string onHookLifeStone = "onHookLifeStone";
    public const string lvReward = "lvReward";
    public const string chooseReward = "chooseReward";
    public const string blindBox = "blindBox";
    public const string TrainBuff = "trainbuff";
    public const string TrainPet = "trainpet";
    public const string TrainBox = "trainbox";
    public const string TrainCard = "traincard";

}