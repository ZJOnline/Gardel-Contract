using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    public enum Rate
    {
        Atk,
        Def,
        Health
    }
    public enum PetInfoPageType
    {
        Property,
        Rune,
        Awaken,
        /// <summary>
        /// 宝石
        /// </summary>
        Gem,
        /// <summary>
        /// 共鸣
        /// </summary>
        Resonance,
    }
    public enum PetBagPage
    {
        /// <summary>
        /// 宠物背包
        /// </summary>
        PetBag,
        /// <summary>
        /// 宠物碎片
        /// </summary>
        Debris,
        /// <summary>
        /// 放生
        /// </summary>
        Leave,
        /// <summary>
        /// 图鉴
        /// </summary>
        Map,
        /// <summary>
        /// 宠物进阶
        /// </summary>
        PetAdvance,
        /// <summary>
        /// 解除
        /// </summary>
        Relieve
    }
    public enum PetType
    {
        All = 0,
        /// <summary>
        /// 自然
        /// </summary>
        Nature,
        /// <summary>
        /// 蛮荒
        /// </summary>
        Wild,
        /// <summary>
        /// 深渊
        /// </summary>
        Abyss,
        /// <summary>
        /// 地狱
        /// </summary>
        Hell
    }
    /// <summary>
    /// 宠物排序宏
    /// </summary>
    public enum SortPetEnum
    {
        Level,
        Quality
    }
    //public enum PetProperty {

    //    Null = 0,
    //    /// <summary>
    //    /// 攻击
    //    /// </summary>
    //    Attack =1,
    //    /// <summary>
    //    /// 防御
    //    /// </summary>
    //    Defensive,
    //    /// <summary>
    //    /// 生命
    //    /// </summary>
    //    Health,
    //    /// <summary>
    //    /// 暴击机率
    //    /// </summary>
    //    CriticalRate,
    //    /// <summary>
    //    /// 暴击伤害
    //    /// </summary>
    //    CriticalDamage,
    //    /// <summary>
    //    /// 效果命中
    //    /// </summary>
    //    Accuracy,
    //    /// <summary>
    //    /// 效果回避
    //    /// </summary>
    //    Miss,
    //    /// <summary>
    //    /// 移动速度
    //    /// </summary>
    //    Speed,
    //    /// <summary>
    //    /// 攻击速度
    //    /// </summary>
    //    AttackSpeed
    //}
}