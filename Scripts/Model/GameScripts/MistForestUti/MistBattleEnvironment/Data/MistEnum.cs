using System;

namespace GameClass
{
    public enum EnumErrorOp
    {
        /// <summary> boss等待状态无法进入传送门 </summary>
        EntryBuilding_BossWaiting_NoEnter,
        /// <summary> 道具栏位已满 </summary>
        ItemBagIsFull,
        /// <summary> 触碰到安全区域_在携带BOSS水晶时 </summary>
        NotAllowedEnterSafeRegion_WaitBoss,
        /// <summary> 安全区域内不可以切换模式 </summary>
        NotAllowedSwitchModeInSafeRegion,
        /// <summary> 安全区域内不可以使用道具 </summary>
        NotAllowedUseItemInSafeRegion,
        /// <summary> 传送门关卡未解锁 </summary>
        [Obsolete("迷雾森林关卡解锁功能已移除")] NotUnlockLevel,
        /// <summary> 不可传送回安全区域(被控制) </summary>
        NotAllowedTransformBackToSafeRegionByUnderControll,
        /// <summary> 不可传送回安全区域(持有boss钥匙) </summary>
        NotAllowedTransformBackToSafeRegionByBossKey,
        /// <summary> 不可传送回安全区域(通缉状态) </summary>
        NotAllowedTransfomBackToSafeRegionByBeWanted,
        /// <summary> 触碰到安全区域_在对决模式CD中 </summary>
        NotAllowedEnterSafeRegion_InAttackMode,
        /// <summary> 不可从对决模式下切换到其他模式 </summary>
        NotAllowedCancelAttackMode,
        /// <summary> 道具已经达到背包拾取上限 </summary>
        LootPackLimited,
        /// <summary>携带封魔水晶下不可退出迷雾森林</summary>
        NotAllowedExitByBossKey,
        /// <summary>活动开始前不能离开安全区</summary>
        NotAllowedExitSafeRegion_ActivityNotStart,
        /// <summary>惩罚时间内不能离开安全区</summary>
        NotAllowedExitSafeRegion_Penalty,
        /// <summary>玩家在读条期间宝箱刷新</summary>
        CollectFailedBecauseOfUnitDead,
        /// <summary>碰触未解锁自选宝箱提示</summary>
        TouchUnlockSelfChooseBoxTip,
        /// <summary>碰触未解锁封印宝箱提示</summary>
        TouchUnlockSealBoxTip,
        /// <summary>碰触未解锁解密宝箱提示</summary>
        TouchUnlockDecipheringBoxTip,
        /// <summary>碰触未解锁法阵宝箱提示</summary>
        TouchUnlockMagicCircleBoxTip,
        /// <summary>不能触碰二阶段无敌状态的骷髅王</summary>
        NotAllowedTouchInvincibleSkeletonKing,
        /// <summary>体力不足</summary>
        StaminaNotEnough,
    }

    public enum MistMoveControlEnum
    {
        None,
        MovePad,
        MouseLine,
        MouseAStar,
    }
}