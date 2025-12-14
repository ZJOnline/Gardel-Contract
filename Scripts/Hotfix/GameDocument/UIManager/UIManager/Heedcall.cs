using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ETHotfix.UI
{
    public enum EnumHeedCallTypeFlag
    {
        [EnumLabel("宠物碎片可合成")]
        PetFragmentIsEnough = 1,
        [EnumLabel("宠物编队界面,可放入队伍的宠物")]
        PetCanSetToTeam = 2,
        [EnumLabel("主线剧情可进入关卡")]
        MainLineStageCanPlay = 4,
        [EnumLabel("宠物总览界面第一个宠物")]
        PetPackageMainUIFirstItem = 8,
        [EnumLabel("背包界面中的迷雾森林宝箱")]
        BagViewTreasureBox = 16,
        [EnumLabel("秘境探索初级试炼")]
        PatrolDifficultLowItem = 32,
        [EnumLabel("无尽尖塔可挑战按钮")]
        EndlessFloorEnableChallengeButton = 64,
        [EnumLabel("宠物战斗界面第一个可拖放宠物")]
        FirstPetItemCanDrag = 128,
        [EnumLabel("遗迹副本，神器按钮")]
        ResourceBattle_ArtifactBattle = 256,
        [EnumLabel("遗迹副本，神器关卡,第一关挑战按钮")]
        ResourceBattle_ArtifactBattle_FirstChallengeBtn = 512,
        [EnumLabel("宠物总览界面的古树精宠物")]
        PetPackageMainUITreeItem = 1024,
        [EnumLabel("宠物界面升级按钮")]
        PetViewUpLevelBtn = 2048,
        [EnumLabel("宠物界面符文界面一键装备按钮")]
        PetViewRune_OneKeyEquip = 4096,
        [EnumLabel("宠物编队界面,第一个宠物")]
        PrepareWar_FirstPet = 8192,
        [EnumLabel("战斗界面:技能按钮")]
        PetFightView_SkillBtn = 16384,
        [EnumLabel("成长轨迹:主线闯关")]
        GrowthTrackPassMainLine_RewardBtn = 32768,
        [EnumLabel("成长轨迹:第一个按钮")]
        GrowthTrack_FirstBtn = 65536,
        [EnumLabel("迷雾森林返回按钮")]
        MistRuleUI_BackBtn = 131072,
        [EnumLabel("主线关键节点任务目标（第一个）前往")]
        MainLineKeyNodeMissionGo = 131073,
        [EnumLabel("宠物符文界面第一个符文")]
        PetViewRuneItemOne = 131074,
        [EnumLabel("选中暗夜少女进阶")]
        PetAdvancedItembyNightGirl = 131075,
        [EnumLabel("选中进阶按钮")]
        PetAdvancedBtn = 131076,
        [EnumLabel("编队界面点击小火龙下阵")]
        LittleFireDragonDownBattle = 131077,
        [EnumLabel("编队界面沙暴上阵")]
        FlameWitchToTeam = 131078,
        [EnumLabel("选中队伍1中暗夜少女进阶")]
        PetAdvancedItembyNightGirlonTeam = 131079,
        [EnumLabel("打开主线关键节点任务")]
        MainLineKeyNodeMissionView = 131080,
        [EnumLabel("选中神器的第二个（天神之锤）")]
        ArtifactViewSelectArtifactIdTwo = 131081,
        [EnumLabel("选中技能的第二个")]
        PrepareWarViewSelectSkillIndexTwo = 131082,
        [EnumLabel("玩家技能界面选中雷霆万钧")]
        PlayerSkillViewSelectArtifactIdTwo = 131083,
        [EnumLabel("委托大厅接受委托")]
        PetDelegateMainViewAccept = 131084,
        [EnumLabel("委托大厅快速完成")]
        PetDelegateMainViewQuickComplet = 131085,
        [EnumLabel("委托大厅领取")]
        PetDelegateMainViewReceive = 131086,
        [EnumLabel("锲约者试炼可以攻打的点")]
        TheCourageTrialViewOnePoint = 131087,
        [EnumLabel("虚空秘境可以操作的点")]
        PatrolAwardFlyViewOnePoint = 131088,
        [EnumLabel("训练营Id为1002点位")]
        TrainingViewPointOnePoint = 131089,
        [EnumLabel("迷雾森林动态按钮")]
        MistRuleUIDynamicBtn = 131090,
        [EnumLabel("迷雾森林新手任务界面")]
        MistNbTaskView = 131091,
        [EnumLabel("迷雾森林新手指引")]
        MistTaskUnitGuider = 131092,
        [EnumLabel("迷雾森林小地图缩放按钮")]
        MistMiniMapZoomBtn = 131093,
        [EnumLabel("矿区科技树第一个")]
        StoneRiftSkillFirstOne = 131094,
        [EnumLabel("矿区自己已解锁的")]
        StoneRiftViewStoneRiftObject = 131095,
        [EnumLabel("迷雾森林小地图巡逻事件")]
        MistGuardMonsterEvent = 131096,
    }

    /// <summary>
    /// 实现这个接口的ControllerBase类可以响应UIManager的HeedCall方法,让Manager可以找到这个UI对象
    /// </summary>
    public interface IHeedCallUI
    {
        HashSet<EnumHeedCallTypeFlag> CanHeedtype { get; }
        /// <summary>
        /// 是否满足枚举描述的条件，满足将会成为检索对象
        /// </summary>
        /// <param name="heedCallType"></param>
        /// <returns></returns>
        bool CanHeedCall(EnumHeedCallTypeFlag heedCallType);
        IPointerClickHandler InterableUI { get; }
        GameObject gameObject { get; }
    }

    public class HeedcallModule
    {
        Dictionary<EnumHeedCallTypeFlag, List<IHeedCallUI>> m_heedcallDict = new Dictionary<EnumHeedCallTypeFlag, List<IHeedCallUI>>();
        readonly EnumHeedCallTypeFlag[] EnumHeedCallValues;

        public HeedcallModule()
        {
            var array = Enum.GetValues(typeof(EnumHeedCallTypeFlag));
            EnumHeedCallValues = new EnumHeedCallTypeFlag[array.Length];
            int index = 0;
            foreach (EnumHeedCallTypeFlag enumValue in array)
            {
                EnumHeedCallValues[index] = enumValue;
                index++;
            }
        }

        public void Reset()
        {
            m_heedcallDict.Clear();
        }

        public IHeedCallUI HeedMyCall(EnumHeedCallTypeFlag callType)
        {
            if (m_heedcallDict.TryGetValue(callType, out List<IHeedCallUI> callList))
            {
                for (int i = 0, count = callList.Count; i < count; i++)
                {
                    var heedcallUI = callList[i];
                    if (heedcallUI == null || heedcallUI.gameObject == null) continue;

                    if (heedcallUI.gameObject.activeInHierarchy && heedcallUI.CanHeedCall(callType))
                    {
                        return heedcallUI;
                    }
                }
            }

            return default;
        }

        public void RegistHeedCall(IHeedCallUI uiObject)
        {
            for (int i = 0, count = EnumHeedCallValues.Length; i < count; i++)
            {
                var enumValue = EnumHeedCallValues[i];
                //if (HasFlag(uiObject.CanHeedtype, enumValue))
                if (uiObject.CanHeedtype.Contains(enumValue))
                {
                    if (!m_heedcallDict.TryGetValue(enumValue, out List<IHeedCallUI> list))
                    {
                        list = new List<IHeedCallUI>();
                        m_heedcallDict.Add(enumValue, list);
                    }
                    list.Add(uiObject);
                }
            }
        }

        public void UnReistHeedCall(IHeedCallUI uiObject)
        {
            foreach (var heedcallList in m_heedcallDict.Values)
            {
                heedcallList.Remove(uiObject);
            }
        }

        public static bool HasFlag(EnumHeedCallTypeFlag enumValue, EnumHeedCallTypeFlag flag)
        {
            return (enumValue & flag) == flag;
        }
    }
}
