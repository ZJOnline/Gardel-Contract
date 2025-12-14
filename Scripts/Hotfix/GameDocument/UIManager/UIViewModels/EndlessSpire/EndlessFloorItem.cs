using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using FightLogic_Hotfix.Scripts.LogicObject;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class EndlessFloorItem : UIControllerBase,
        IUIUpdator,
        ILoopListItem<EndlessFloorItemData>,
        IHeedCallUI
    {
        [UIFieldInit("challengeBtn")]
        public UnityEngine.UI.Image challengeBtn_Image;
        [UIFieldInit("challengeBtn")]
        public ButtonEx challengeBtn_ButtonEx;
        [UIFieldInit("monster")]
        public UnityEngine.UI.RawImage monster_RawImage;
        [UIFieldInit("monster")]
        public ETHotfix.EndlessMonsterMove monster_EndlessMonsterMove;
        [UIFieldInit("monster")]
        public ButtonEx monster_ButtonEx;
        [UIFieldInit("monster")]
        public Coffee.UIExtensions.UIFlip monster_UIFlip;
        [UIFieldInit("floorNumber")]
        public GameClass.UI.LocalizationText floorNumber;
        [UIFieldInit("leftPos")]
        public UnityEngine.GameObject leftPos;
        [UIFieldInit("rightPos")]
        public UnityEngine.GameObject rightPos;
        [UIFieldInit("effectAnimation")]
        public UnityEngine.Animation effectAnimation;
        [UIFieldInit("IconBtn")]
        public ButtonEx IconBtn_ButtonEx;
        [UIFieldInit("IconBtn")]
        public SimpleRaycast IconBtn_SimpleRaycast;
        [UIFieldInit("LockPanle")]
        public UnityEngine.UI.Image LockPanle;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;


        EndlessFloorItemData data;
        EndlessSpireManager manager;
        List<RewardView> rewardViews;


        protected override void OnAwake()
        {
            manager = GameDocument.Instance.EndlessSpireManager;
            challengeBtn_ButtonEx.onClick.Add(() =>
            {
                var ui = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
                ui.SetData(Proto.BattleSubTypeEnum.BsteEndlessSpire, manager.FightMakeById(manager.EndlessSpireByLv(data.floorIndex).monsterteamid).id, data.floorIndex.ToString());
            });
            monster_ButtonEx.onClick.Add(() =>
            {
                var ui = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
                ui.SetDataWithDisable(Proto.BattleSubTypeEnum.BsteEndlessSpire, manager.FightMakeById(manager.EndlessSpireByLv(data.floorIndex).monsterteamid).id, data.floorIndex == data.selfIndex, data.floorIndex.ToString());
            });
            IconBtn_ButtonEx.onClick.Add(() =>
            {
                var ui = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
                ui.SetDataWithDisable(Proto.BattleSubTypeEnum.BsteEndlessSpire, manager.FightMakeById(manager.EndlessSpireByLv(data.floorIndex).monsterteamid).id, data.floorIndex == data.selfIndex, data.floorIndex.ToString());
            });

        }
        protected override void OnHide()
        {
        }
        public void SetData(EndlessFloorItemData itemData)
        {
            int currentLvl = GameDocument.Instance.PlayerManager.PlayerLv;
            data = itemData;
            floorNumber.text = data.floorIndex.ToString() + GameDocument.Instance.StrLib[706];
            rewardViews = GameDocument.Instance.FightConfigManager.GetWinRewards(manager.EndlessSpireByLv(data.floorIndex).monsterteamid);

            EndlessSpireConfig cfg = manager.EndlessSpireByLv(data.floorIndex);
            if (cfg != null)
            {
                LockPanle.gameObject.SetActive(cfg.lvlimit > currentLvl);
                LockText.text = string.Format(GameDocument.Instance.StrLib[1785], cfg.lvlimit);
                var sprireConfig1 = cfg.monsterteamid;
                if (GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(sprireConfig1) != null)
                {
                    if (data.floorIndex >= data.selfIndex)
                    {
                        if (cfg.lvlimit <= currentLvl)
                        {
                            var fightCfg = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(sprireConfig1);
                            monster_RawImage.ShowUIModel(fightCfg.petCfgId,fightCfg.petEvolutionLvl);
                            monster_RawImage.SetUIModelAnimation(AnimationName.Walk);
                            monster_RawImage.gameObject.SetActive(true);
                        }
                        else
                        {
                            monster_RawImage.gameObject.SetActive(false);
                        }
                        if (data.floorIndex % 2 == 0)
                        {
                            monster_EndlessMonsterMove.SetPos(leftPos.transform.localPosition.x, rightPos.transform.localPosition.x);
                        }
                        else
                        {
                            monster_EndlessMonsterMove.SetPos(rightPos.transform.localPosition.x, leftPos.transform.localPosition.x);
                        }
                        CloseDoor();
                    }
                    else
                    {
                        monster_RawImage.gameObject.SetActive(false);
                        OpenDoor();
                    }
                }
            }
            challengeBtn_ButtonEx.gameObject.SetActive(cfg.lvlimit <= currentLvl && itemData.selfIndex == data.floorIndex);
        }
        float awaitTime = 1f;



        public async void PlayOpenDoor(int index)
        {
            if (data.floorIndex == index)
            {
                CloseDoor();
                await awaitTime;
                effectAnimation.Play();
            }
        }
        private void OpenDoor()
        {
            effectAnimation.StopAnimationInLast();
        }
        private void CloseDoor()
        {
            effectAnimation.StopAnimationInFirst();
        }

        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                PlayOpenDoor(data.selfIndex);
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.EndlessFloorEnableChallengeButton };

        public IPointerClickHandler InterableUI => challengeBtn_ButtonEx;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.EndlessFloorEnableChallengeButton)
            {
                return challengeBtn_ButtonEx.gameObject.activeSelf;
            }

            return false;
        }
    }
    public class EndlessFloorItemData
    {
        /// <summary>
        /// 楼层
        /// </summary>
        public int floorIndex;
        /// <summary>
        /// 自己所在的楼层（即还没挑战过的最小关卡）
        /// </summary>
        public int selfIndex;
    }
}