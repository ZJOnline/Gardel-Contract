using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using GPCommon;
using Spine.Unity;

namespace ETHotfix
{
    [UIViewModel("MistCallBossView", EnumUIType.Window)]
    public partial class MistCallBossView : UIViewModelBase
    {
        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;
        private PlayerUnit m_localPlayer;
        private PlayerUnit LocalPlayer
        {
            get { return m_localPlayer; }
            set
            {
                m_localPlayer = value;
            }
        }
        private UIEffectObject spineObject;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            close_ButtonEx.onClick.Add(Hide);

            Btn_Call_ButtonEx.onClick.Add(() =>
            {
                MistBattleEnvironment.Instance.EventInvoker.SummonHiddenEvil();
            });

            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                MistBattleEnvironment.Instance.EventInvoker.EnterHiddenEvilBattle();
            });
        }

        protected override void OnShow()
        {
            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;
            EventManager.Regist(EventId.HiddenEvilIdChange, HiddenEvilIdChange);
            EventManager.Regist(EventId.HiddenEvilExpireTimeChange, HiddenEvilIdChange);
            HiddenEvilIdChange();
        }

        private void HiddenEvilIdChange()
        {
            var id = MistBattleEnvironment.Instance.LocalPlayer.HiddenEvilId;
            if(id <= 0)
            {
                ShowEmptyNode();
            }
            else
            {
                ShowMonsterNode(id);
            }
        }

        private void ShowEmptyNode()
        {
            MonsterNodeBG.gameObject.SetActive(false);
            EmptyNodeBG.gameObject.SetActive(true);

            var tip = string.Empty;
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(GameDocument.Instance.ContestArenaManager.LvGrade);
            if (cfg.mist_callbossreductiontip > 0)
            {
                tip = GameDocument.Instance.StrLib[cfg.mist_callbossreductiontip];
            }
            vipTip.text = tip;

            Btn_Call_ButtonEx.interactable = LocalPlayer.CanSummonEvil;
        }

        private void ShowMonsterNode(int id)
        {
            MonsterNodeBG.gameObject.SetActive(true);
            EmptyNodeBG.gameObject.SetActive(false);

            var JewelryConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistJewelryConfig>()["id"][id];
            if (JewelryConfig != null)
            {
                Name.text = GameDocument.Instance.StrLib[JewelryConfig.monstername];
                Desc.text = GameDocument.Instance.StrLib[JewelryConfig.monsterdesc];
                List<RewardView> Items = new List<RewardView>();
                for (int i = 0; i < JewelryConfig.reward.Count; i++)
                {
                    if (JewelryConfig.reward[i].Count == 2)
                    {
                        var itemId = JewelryConfig.reward[i][0];
                        var itemNum = JewelryConfig.reward[i][1];
                        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][itemId];
                        if (conf != null)
                        {
                            Items.Add(new RewardView(conf.rewardtype, conf.rewardid, itemNum));
                        }
                    }
                }

                List<RewardView> costStamina = new List<RewardView>();
                costStamina.Add(new RewardView(RewardTypeEnum.RteMistStamina, 0, JewelryConfig.needstamina));
                Costgrid_UIControlPool.UpdateList<RewardView, ConsumeBar>(costStamina);
                RewardNode_UIControlPool.UpdateList<RewardView, CommItem>(Items);
                var endTime = CommonTools.TimestampToDateTime(MistBattleEnvironment.Instance.LocalPlayer.HiddenEvilExpireTime);
                var timeSpan = endTime - CommonTools.ServerTime;
                ExpireTime_RemainTimeCounter.gameObject.SetActive(timeSpan.TotalSeconds > 0);
                if (timeSpan.TotalSeconds > 0)
                {
                    ExpireTime_RemainTimeCounter.StartCount((int)timeSpan.TotalSeconds);
                }
                if (string.IsNullOrEmpty(JewelryConfig.monsterprefab))
                {
                    return;
                }

                if (spineObject != null)
                {
                    ReleaseUIEffect(spineObject);
                    spineObject = null;
                }
                spineObject = CreateUIEffect(JewelryConfig.monsterprefab, MonsterTf.transform);
                spineObject.gameObject.transform.localPosition = Vector3.zero;
                SkeletonGraphic skeletonGraphic = spineObject.gameObject.GetComponent<SkeletonGraphic>();
                if (skeletonGraphic.SkeletonData.FindAnimation("born") != null)
                {
                    skeletonGraphic.AnimationState.SetAnimation(0, "born", false);
                }
                else if (skeletonGraphic.SkeletonData.FindAnimation("bron") != null)
                {
                    skeletonGraphic.AnimationState.SetAnimation(0, "bron", false);
                }
                skeletonGraphic.AnimationState.AddAnimation(0, "idle", true, 0);
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.HiddenEvilExpireTimeChange, HiddenEvilIdChange);
            EventManager.UnRegist(EventId.HiddenEvilIdChange, HiddenEvilIdChange);
        }
    }
}
