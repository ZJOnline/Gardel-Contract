using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using Timer = GPCommon.Timer;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class TrainingViewPoint : UIControllerBase,IHeedCallUI
    {
        [UIFieldInit("BossStatus")]
        public UnityEngine.GameObject BossStatus;
        [UIFieldInit("BoxStatus")]
        public UnityEngine.GameObject BoxStatus;
        [UIFieldInit("BuffStatus")]
        public UnityEngine.GameObject BuffStatus;
        [UIFieldInit("HelpStatus")]
        public UnityEngine.GameObject HelpStatus;
        [UIFieldInit("IdText")]
        public UnityEngine.UI.Text IdText_Text;
        [UIFieldInit("IdText")]
        public Coffee.UIExtensions.UIShadow IdText_UIShadow;
        [UIFieldInit("Stars")]
        public CImage Stars_Image;
        [UIFieldInit("Stars")]
        public UnityEngine.UI.HorizontalLayoutGroup Stars_HorizontalLayoutGroup;
        [UIFieldInit("WishShopStatus")]
        public UnityEngine.GameObject WishShopStatus;
        [UIFieldInit("ClickBtn")]
        public SimpleRaycast ClickBtn_SimpleRaycast;
        [UIFieldInit("ClickBtn")]
        public ButtonEx ClickBtn_ButtonEx;
        [UIFieldInit("WishCardStatus")]
        public UnityEngine.GameObject WishCardStatus;
        [UIFieldInit("MonsterStatus")]
        public ShakeBehaviour MonsterStatus;
        [UIFieldInit("RewardPos")]
        public UnityEngine.GameObject RewardPos;
        [UIFieldInit("BossRawImage")]
        public UnityEngine.UI.RawImage BossRawImage_RawImage;
        [UIFieldInit("BossRawImage")]
        public Coffee.UIExtensions.UIFlip BossRawImage_UIFlip;
        [UIFieldInit("BossRewardPos")]
        public UnityEngine.GameObject BossRewardPos;
        [UIFieldInit("BossSayPos")]
        public UnityEngine.GameObject BossSayPos;
        [UIFieldInit("BgImage")]
        public CImage BgImage;
        [UIFieldInit("NpcEventStatus")]
        public UnityEngine.GameObject NpcEventStatus;
        [UIFieldInit("BloodBossStatus")]
        public UnityEngine.GameObject BloodBossStatus;
        [UIFieldInit("BloodBossScoreText")]
        public RollNumberText BloodBossScoreText_RollNumberText;
        [UIFieldInit("BloodBossScoreText")]
        public UnityEngine.Animation BloodBossScoreText_Animation;
        [UIFieldInit("BloodBossRawImage")]
        public UnityEngine.UI.RawImage BloodBossRawImage_RawImage;
        [UIFieldInit("BloodBossRawImage")]
        public Coffee.UIExtensions.UIFlip BloodBossRawImage_UIFlip;
        [UIFieldInit("TopFireVFX")]
        public UnityEngine.GameObject TopFireVFX;
        [UIFieldInit("BottomFireVFX")]
        public UnityEngine.GameObject BottomFireVFX;
        [UIFieldInit("StarImages")]
        public List<CImage> StarImages;
        [UIFieldInit("BuffCommItem")]
        public ETHotfix.CommItem BuffCommItem;
        [UIFieldInit("HelpHeadImage")]
        public CImage HelpHeadImage;
        [UIFieldInit("ForkRoadStatus")]
        public UnityEngine.GameObject ForkRoadStatus;
        [UIFieldInit("WishCardStatusTimeLimit")]
        public UnityEngine.GameObject WishCardStatusTimeLimit;
        [UIFieldInit("BgVFX")]
        public UnityEngine.GameObject BgVFX;
        [UIFieldInit("BloodScorePos1")]
        public UnityEngine.GameObject BloodScorePos1;
        [UIFieldInit("BloodScorePos2")]
        public UnityEngine.GameObject BloodScorePos2;
        [UIFieldInit("BloodBestScore")]
        public CImage BloodBestScore;


        private TrainingManager mgr;
        private int starCount;
        private int starMaxCount;
        public TrainingPointType PointType => (TrainingPointType) cfgInfo.type;
        public int PointId => originCfg?.pointid ?? 0;
        public int MapId => originCfg?.mapid ?? 0;
        public bool IsChangePoint => originCfg.pointid != cfgInfo.pointid;
        public bool IsPassPoint { private set;get; }
        public bool IsNextPoint { private set; get; }

        private TrainingPoint cfgInfo;
        private TrainingPoint originCfg;
        public TrainingPointCfgData PointCfgData { get; private set; }
        // private TrainingView trainingView => GameDocument.Instance.UIManager.GetUIViewShowing<TrainingView>();
        public TrainingView MainView { set; get; }
        public TrainingPointReward RewardShow { set; get; }
        private TrainingPointBossSay sayDlg;

        private Timer dlgTimer;
        /// <summary>
        /// 2星、3星单独台子点
        /// </summary>
        public TrainingViewPoint BossPointView;

        public bool IsBossExtend { private set;get; }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.TrainingViewPointOnePoint };

        public IPointerClickHandler InterableUI => ClickBtn_ButtonEx;

        private bool isPlayAnimHitting;
        private int modelAnimPetCfgId;
        private Dictionary<TrainingPointType, GameObject> goTypeDict = new Dictionary<TrainingPointType, GameObject>();
        private RewardView buffRewardView;
        private int buffRewardId;
        private bool isBranchWayHide;
        private TrainingMonsterHead monsterHead;
        private UIEffectObject ui_xlc_qhzs_001;
        private UIEffectObject ui_xlc_qhzs_002;
        private UIEffectObject ui_xlc_jizhong_001;
        private UIEffectObject ui_xlc_dianwei_001;
        private bool isBranchWayOK;
        private bool isInfo;

        public Action<TrainingViewPoint> OnClickPoint;
        public Action<TrainingViewPoint> OnCreateBossPoint;
        private int currBossScore;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            goTypeDict.Add(TrainingPointType.NormalMonster,MonsterStatus.gameObject);
            goTypeDict.Add(TrainingPointType.AdvanceMonster,MonsterStatus.gameObject);
            goTypeDict.Add(TrainingPointType.BossMonster,BossStatus);
            goTypeDict.Add(TrainingPointType.Buff,BuffStatus);
            goTypeDict.Add(TrainingPointType.Pet,HelpStatus);
            goTypeDict.Add(TrainingPointType.Box,BoxStatus);
            // goTypeDict.Add(TrainingPointType.Empty,gameObject);
            goTypeDict.Add(TrainingPointType.WishShop, WishCardStatusTimeLimit);
            goTypeDict.Add(TrainingPointType.WishCard,WishCardStatus);
            goTypeDict.Add(TrainingPointType.WelfareShop,WishShopStatus);
            goTypeDict.Add(TrainingPointType.NpcEvent,NpcEventStatus);
            goTypeDict.Add(TrainingPointType.BloodBoss,BloodBossStatus);
            goTypeDict.Add(TrainingPointType.ForkRoad,ForkRoadStatus);
            
            ClickBtn_ButtonEx.onClick.Add(OnClickBg);
        }

        // protected override void OnShow()
        // {
            // if (modelAnimPetCfgId != 0)
            // {
            //     if (PointType == TrainingPointType.BloodBoss)
            //     {
            //         BloodBossRawImage_RawImage.ShowUIModel(modelAnimPetCfgId);
            //     }else if (PointType == TrainingPointType.BossMonster)
            //     {
            //         BossRawImage_RawImage.ShowUIModel(modelAnimPetCfgId);
            //     }
            // }
            //
            // if (!IsPassPoint)
            // {
            //     RewardShow?.gameObject.SetActiveEx(true);
            // }
            // IsNextPoint = false;
            // SetNextStatus(false);
        // }

        public void BranchWayHide()
        {
            isBranchWayHide = true;
            // SetHide();
        }
        // public void SetShow()
        // {
        //     if (IsPassPoint && IsBossExtend)
        //     {
        //         gameObject.SetActiveEx(false);
        //         return;
        //     }
        //     gameObject.SetActiveEx(!isBranchWayHide);
        // }
        
        // public void SetHide()
        // {
        //     gameObject.SetActiveEx(false);
        // }
        
        public void RefreshUI()
        {
            if (isPlayAnimHitting)
            {
                return;
            }
            SetShowPoint();
            // if (BossPointView != null)
            // {
            //     BossPointView.SetShowPoint();
            // }
        }

        private RewardView GetFirstRewardView()
        {
            var rewardid = cfgInfo.awards.ElementAtOrDefault(0);
            if (buffRewardView != null && buffRewardId == rewardid)
            {
                return buffRewardView;
            }

            var rwcfg = LogicConfigManager.Instance.RewardConfig_rewardid[rewardid];
            if (rwcfg == null)
            {
                Debug.LogError($"PointId:{PointId} => {rewardid} of the RewardConfig not found!");
                return null;
            }

            if (rwcfg.showreward.Count == 0)
            {
                Debug.LogError($"PointId:{PointId} => RewardConfig id = {rewardid},showreward.count = 0!");
                return null;
            }

            if (buffRewardView == null)
            {
                buffRewardView = new RewardView(rwcfg.showreward[0]);
            }
            else
            {
                buffRewardView.SetView(rwcfg.showreward[0]);
            }

            buffRewardId = rewardid;          
            return buffRewardView;
        }
        private int GetFightMakeId()
        {
            List<int> fightmakeids = cfgInfo.fightmakeid;
            if (fightmakeids.Count == 0)
            {
                Debug.LogError($"PointId:{PointId} => {cfgInfo.pointid} TrainingPoint.fightmakeid error!");
                return 0;
            }
            var times = mgr.GetPassPointTimes(PointId);
            var fightIdx = fightmakeids.Count > times ? times : fightmakeids.Count - 1;
            // var rewardIdx = cfgInfo.awards.Count > times ? times : cfgInfo.awards.Count - 1; 
            var fightMakeId = fightmakeids[fightIdx];
            return fightMakeId;
        }

        private async void AddRewardShow(List<RewardView> rewards,Transform transPos)
        {
            if (rewards.Count == 0)
            {
                RewardShowRelease();
                return;
            }

            if (RewardShow == null)
            {
                RewardShow = MainView.PoolGetPointReward();
            }
            RewardShow.gameObject.SetActiveEx(true);
            RewardShow.SetData(rewards, PointType, PointId);
            RewardShow.gameObject.transform.position = transPos.position;
            await Awaiters.NextFrame;
            if (RewardShow != null)
            {
                RewardShow.gameObject.transform.position = transPos.position;
            }
        }
        
        private void SetMonsterInfo()
        {
            if (IsPassPoint)
            {
                RewardShowRelease();
                return;
            }

            if (monsterHead == null)
            {
                monsterHead = CreateChildController<TrainingMonsterHead>(AssetList.TrainingMonsterHead, MonsterStatus.transform);
                if (PointType == TrainingPointType.NormalMonster)
                {
                    monsterHead.gameObject.transform.localScale = new Vector3(0.8f, 0.8f);
                }
                else
                {
                    monsterHead.gameObject.transform.localScale = Vector2.one;
                }
                
            }
            monsterHead.SetData(GetFightMakeId(),PointType);
            // var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(GetFightMakeId());
            // if (petData == null)
            // {
            //     return;
            // }
            //
            // var petconfig = LogicConfigManager.Instance.PetBaseProperties_petid[petData.petCfgId];
            // if (petconfig == null)
            // {
            //     return;
            // }
            //
            // MonsterHead_Image.SetSprite(petconfig.petres);
            // MonsterHead_CircleImageSetter.RefreshCircleShader();
            
            var rwdId = cfgInfo.awards.ElementAtOrDefault(0);
            RewardConfig rwd = LogicConfigManager.Instance.RewardConfig_rewardid[rwdId];
            if (rwd == null)
            {
                // Debug.LogError($"TrainingPoint pointid:{ConfigId} .RewardConfig not found id:{rwdId}");
                RewardShowRelease();
                return;
            }

            List<RewardView> rewards = new List<RewardView>();
            for (int i = 0; i < rwd.showreward.Count; i++)
            {
                var rawData = rwd.showreward[i];
                if (rawData.Count < 3)
                {
                    Debug.LogError($"RewardConfig.id={rwdId} 奖励配置错误");
                    continue;
                }
                var rv = new RewardView(rawData);
                if (rv.Quality > 4) //紫色以上显示
                {
                    rewards.Add(rv);
                    if (rewards.Count >= 3)
                    {
                        break;
                    }
                }
            }

            AddRewardShow(rewards,RewardPos.transform);
        }
        
        private void SetBloodBossInfo()
        {
            var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(GetFightMakeId());
            if (petData == null)
            {
                return;
            }

            if (!IsPassPoint)
            {
                BloodBossRawImage_RawImage.gameObject.SetActiveEx(true);
                if (modelAnimPetCfgId == 0)
                {
                    BloodBossRawImage_RawImage.ShowUIModel(petData.petCfgId);
                    modelAnimPetCfgId = petData.petCfgId;
                }
                // BloodBossRawImage_RawImage.ShowUIModel(petData.petCfgId);
                BloodBossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Idle);
                BloodBestScore.transform.position = BloodScorePos1.transform.position;
            }
            else
            {
                BloodBossRawImage_RawImage.gameObject.SetActiveEx(false);
                BloodBestScore.transform.position = BloodScorePos2.transform.position;
            }

            BossRollScore(-1,!isInfo);
            // var bossInfo = mgr.GetBloodBossInfo(PointId);
            // BloodBossScoreText_RollNumberText.SetNumber(bossInfo?.Jifen ?? 0, null);
            // BloodBossScoreText.text = bossInfo != null ? bossInfo.Jifen.ToString() : "0";            
        }

        public void BossRollScore(int score, bool isRoll=true)
        {
            if (isRoll)
            {
                BloodBossScoreText_Animation.Play();
            }
            
            BloodBossScoreText_RollNumberText.IsPlayRoll = isRoll;
            if (score == -1)
            {
                var bossInfo = mgr.GetBloodBossInfo(PointId);
                currBossScore = bossInfo?.Jifen ?? 0;
                BloodBossScoreText_RollNumberText.SetNumber(currBossScore, null);
            }
            else
            {
                BloodBossScoreText_RollNumberText.SetNumber(score, null);
                currBossScore = score;
            }
        }
        
        private void SetBuffItemInfo()
        {
            var rewardId = cfgInfo.awards.ElementAtOrDefault(0);
            if (rewardId == 0)
            {
                Debug.LogError($"PointId:{PointId} => awards.count = 0");
                return;
            }
            if (buffRewardView != null && rewardId == buffRewardId)
            {
                return;
            }

            buffRewardView = GetFirstRewardView();
            if (buffRewardView != null)
            {
                BuffCommItem.SetRewardView(buffRewardView);
            }
        }
        
        private void SetBossInfo()
        {
            if (IsPassPoint && !isPlayAnimHitting)
            {
                RewardShowRelease();
                return;
            }
            
            var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(GetFightMakeId());
            if (petData == null)
            {
                return;
            }

            if (modelAnimPetCfgId == 0)
            {
                BossRawImage_RawImage.ShowUIModel(petData.petCfgId);
                modelAnimPetCfgId = petData.petCfgId;
                BossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Idle);
            }
            List<RewardView> rewards = new List<RewardView>();
            for (int i = 0; i < 3; i++)
            {            
                var rwdId = cfgInfo.awards.ElementAtOrDefault(i);
                RewardConfig rwd = LogicConfigManager.Instance.RewardConfig_rewardid[rwdId];
                if (rwd == null)
                {
                    Debug.LogError($"TrainingPoint pointid:{PointId}. RewardConfig not found id:{rwdId}");
                    RewardShowRelease();
                    continue;
                }

                if (rwd.showreward.Count == 0)
                {
                    Debug.LogError($"RewardConfig id:{rwdId} showreward.count=0");
                    continue;
                }
                var rawData = rwd.showreward[0];
                var rv = new RewardView(rawData);
                rewards.Add(rv);
            }
            
            AddRewardShow(rewards,BossRewardPos.transform);
        }

        public void PlayActionAnim(TrainingPointSayAction sayAction)
        {
            var sayId = PointCfgData.GetSayId(sayAction); 
            if (sayId > 0)
            {
                ShowBossSayText(sayId);
            }
            if(PointType == TrainingPointType.BossMonster)
            {
                BloodBossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Action);
            }
            else if (PointType == TrainingPointType.BloodBoss)
            {
                BossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Action);
            }
        }

        public void PlayHitAnim()
        {
            if (gameObject.activeSelf == false)
            {
                OnTimerHit();                
                return;
            }
            var times = mgr.GetPassPointTimes(PointId);
            if (times > 1 && BossPointView != null)//boss 2星执行
            {
                BossPointView.PlayHitAnim();
                return;
            }
            if(PointType == TrainingPointType.BossMonster)
            {
                BossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Hit);
            }
            else if (PointType == TrainingPointType.BloodBoss)
            {
                BloodBossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Hit);
            }
            else
            {
                MonsterStatus.Shake();
                if (ui_xlc_jizhong_001 == null)
                {
                    ui_xlc_jizhong_001 = CreateUIEffect(UIEffectloader.ui_xlc_jizhong_001, TopFireVFX.transform);
                }
            }

            Timer_DelayAction(1,OnTimerHit);
        }

        private void OnTimerHit()
        {
            if (ui_xlc_jizhong_001 != null)
            {
                ReleaseUIEffect(ui_xlc_jizhong_001);
                ui_xlc_jizhong_001 = null;
            }
            isPlayAnimHitting = false;
            // BossPointView?.RefreshUI();
            // RefreshUI();
            
            if(PointType == TrainingPointType.BossMonster)
            {
                BossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Idle);
            }
            else if (PointType == TrainingPointType.BloodBoss)
            {
                BloodBossRawImage_RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Idle);
            }            
        }
        
        public void ReadyStarAction()
        {
            var times = mgr.GetPassPointTimes(PointId);
            switch (times)
            {
                case 0:
                    ReadyNext1StarAction();
                    break;
                case 1:
                    ReadyNext2StarAction();
                    break;
                case 2:
                    ReadyNext3StarAction();
                    break;
            }
        }
        public void ReadyNext1StarAction()
        {
            PlayActionAnim(TrainingPointSayAction.Say1StarAction);
            // BossRawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Action);
        }

        public void ReadyNext2StarAction()
        {
            PlayActionAnim(TrainingPointSayAction.Say2StarAction);
        }
        
        public void ReadyNext3StarAction()
        {
            PlayActionAnim(TrainingPointSayAction.Say3StarAction);
        }
        /// <summary>
        /// 羁绊变身后处理
        /// </summary>
        public void ChangePointAction()
        {
            // var rdmGroupId = pointCfgData.GetSayId(TrainingPointSayAction.ChangePointAction);
            // if (rdmGroupId > 0)
            // {
            //     ShowBossSayText(rdmGroupId);
            // }            
            PlayActionAnim(TrainingPointSayAction.ChangePointAction);
        }
        
        private void ShowBossSayText(int sayRandomId)
        {
            var stringId = LogicConfigManager.Instance.StringResRandom_groupid[sayRandomId].randomstring.RandomItem();
            var text = GameDocument.Instance.StrLib[stringId];
            if (sayDlg == null)
            {
                sayDlg = CreateChildController<TrainingPointBossSay>(AssetList.TrainingPointBossSay, BossSayPos.transform);
            }
            sayDlg.gameObject.SetActiveEx(true);
            sayDlg.SetText(text);

            dlgTimer?.TryKill();
            dlgTimer = Timer_DelayAction(TrainingManager.MONSTER_DIALOG_DURATION, OnTimerCloseSayDlg);
        }

        private void OnTimerCloseSayDlg()
        {
            sayDlg?.gameObject.SetActiveEx(false);
        }

        private void SetChangePoint()
        {
            int changePointId = mgr.GetChangedPointId(PointId);
            if (changePointId == 0)
            {
                return;
            }

            var cfg = mgr.GetConfigPoint(MapId, changePointId);
            if (cfg == null)
            {
                Debug.LogError("变身失败 未找到pointId=" + changePointId);
            }
            else
            {
                cfgInfo = cfg;
            }
        }
        
        private void SetShowPoint()
        {
            SetChangePoint();
            SetPointName();
            SetShowStatus();
            SetStars();
            CheckChangePointStatus();
            if (IsPassPoint || IsNextPoint)
            {
                SetUnlockStatus();
            }
            else
            {
                SetLockStatus();
            }

            CheckShowUIEffect();
            isInfo = false;
        }

        private void CheckShowUIEffect()
        {
            var times = mgr.GetPassPointTimes(PointId);
            if (IsPassPoint || !IsChangePoint && !(PointType.IsBoss() && (times > 0 && times < 3)))
            {
                if (ui_xlc_qhzs_001 != null)
                {
                    ReleaseUIEffect(ui_xlc_qhzs_001);
                    ui_xlc_qhzs_001 = null;
                }

                if (ui_xlc_qhzs_002 != null)
                {
                    ReleaseUIEffect(ui_xlc_qhzs_002);
                    ui_xlc_qhzs_002 = null;
                }

                return;
            }

            if (ui_xlc_qhzs_001 == null)
            {
                ui_xlc_qhzs_001 = CreateUIEffect(UIEffectloader.ui_xlc_qhzs_001, TopFireVFX.transform);
                ui_xlc_qhzs_001.gameObject.SetActiveEx(false);
                Timer_DelayActionNextFrame(OnEffectNextFrame);
            }

            if (PointType.IsBoss() && times == 2)
            {
                if (ui_xlc_qhzs_002 == null)
                {
                    ui_xlc_qhzs_002 = CreateUIEffect(UIEffectloader.ui_xlc_qhzs_002, BottomFireVFX.transform);
                    ui_xlc_qhzs_002.gameObject.SetActiveEx(false);
                    Timer_DelayActionNextFrame(OnEffectNextFrame);
                }
            }
        }

        private void OnEffectNextFrame()
        {
            ui_xlc_qhzs_001?.gameObject.SetActiveEx(true);
            ui_xlc_qhzs_002?.gameObject.SetActiveEx(true);
        }

        private void CheckChangePointStatus()
        {
            if (!IsChangePoint)
            {
                return;
            }
            if (PointCfgData.WhoCpPointId == mgr.TrainInfo.CurrPos && !IsPassPoint)
            {
                ChangePointAction();
            }
        }
        private void SetShowStatus()
        {
            foreach (var go in goTypeDict)
            {
                if (go.Key != PointType)
                {
                    go.Value.SetActiveEx(false);
                }
            }

            if (goTypeDict.TryGetValue(PointType, out GameObject pointGo))
            {
                pointGo.gameObject.SetActiveEx(true);
            }
            
            RewardShow?.gameObject.SetActiveEx(false);
            
            var times = mgr.GetPassPointTimes(PointId);
            IsPassPoint = mgr.IsCurrentPassPath(PointId);
            IsNextPoint = mgr.CanNextPoint(PointId);
            isPlayAnimHitting = PointType.IsMonster() && mgr.IsChangeTimesLastPointId(PointId);
            var isShowStatus = !IsPassPoint;
            ClickBtn_ButtonEx.gameObject.SetActiveEx(true);
            switch (PointType)
            {
                case TrainingPointType.Buff:
                    ClickBtn_ButtonEx.gameObject.SetActiveEx(IsPassPoint || IsNextPoint);
                    SetBuffItemInfo();
                    break;
                case TrainingPointType.NormalMonster:
                case TrainingPointType.AdvanceMonster:
                    SetMonsterInfo();
                    break;
                case TrainingPointType.BloodBoss:
                    isShowStatus = true;
                    var maxTimes = cfgInfo.bloodmonster[1];
                    
                    if (IsPassPoint)
                    {
                        IsNextPoint = maxTimes <= 0 || (times >= 1 && times < maxTimes);
                        IsPassPoint = !(maxTimes <= 0) || maxTimes > 0 && times >= maxTimes;
                    }

                    SetBloodBossInfo();
                    break;
                case TrainingPointType.BossMonster:
                    if (!IsBossExtend)
                    {
                        IsPassPoint = times >= 1;
                        CreateBossPoint(times >= cfgInfo.fightmakeid.Count);
                        if (isPlayAnimHitting)
                        {
                            isPlayAnimHitting = times == 1;
                        }
                    }
                    else
                    {
                        IsPassPoint = times >= cfgInfo.fightmakeid.Count;
                        if (isPlayAnimHitting)
                        {
                            isPlayAnimHitting = times > 1;
                        }                        
                    }
                    if (!IsNextPoint)
                    {
                        IsNextPoint = times >= 1 && times < cfgInfo.fightmakeid.Count;
                    }

                    isShowStatus = !IsPassPoint;
                    SetBossInfo();
                    break;
            }

            goTypeDict.TryGetValue(PointType, out GameObject typeStatusGo);
            isShowStatus = isPlayAnimHitting || isShowStatus;
            typeStatusGo?.SetActiveEx(isShowStatus);
            SetNextStatus(IsNextPoint && BossPointView == null);
        }
        
        private void SetStars()
        {
            if (PointType != TrainingPointType.BossMonster || IsPassPoint)
            {
                Stars_Image.gameObject.SetActiveEx(false);
                return;
            }
            Stars_Image.gameObject.SetActiveEx(true);

            starCount = mgr.GetPassPointTimes(PointId) + 1;
            for (int i = 0; i < StarImages.Count; i++)
            {
                var starImg = StarImages[i];
                starImg.gameObject.SetActiveEx(i < starCount);
            }               
        }

        private async void OnClickBg()
        {
            if (!CanNextPoint())
            {
                NextPointTips();
                return;
            }

            BranchWayMsgBox();
            await Awaiters.Until(() => isBranchWayOK);
            
            OnClickPoint?.Invoke(this);
            // trainingView.OnClickViewPoint(this);
        }

        private void BranchWayMsgBox()
        {
            isBranchWayOK = true;
            if (!IsPassPoint && cfgInfo.pointgroup > 0 && !mgr.IsSelectBranchWayByGroupId(cfgInfo.pointgroup))
            {
                isBranchWayOK = false;
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], 
                    GameDocument.Instance.StrLib[9445],
                    MessageBox.MessageBoxStyleFlag.BTN_OK|MessageBox.MessageBoxStyleFlag.BTN_CANCEL, 
                    style =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            isBranchWayOK = true;
                        }
                    },
                    GameDocument.Instance.StrLib[1],
                    GameDocument.Instance.StrLib[2]);
            }
        }
        
        // private bool IsMonsterType()
        // {
        //     return PointType == TrainingPointType.BossMonster ||
        //            PointType == TrainingPointType.NormalMonster ||
        //            PointType == TrainingPointType.AdvanceMonster;
        // }

        private void NextPointTips()
        {
            if (PointType.IsMonster())
            {
                ReadyFight(false);
                return;
            }
            var precondition = mgr.GetPointPrecondition(PointId);
            if (precondition != null) //前置点通关情况
            {
                var prePointId = precondition[0];
                var prePointPassTimes = precondition[1];
                TipsView.ShowTipsView(9419, prePointPassTimes, prePointId);
                return;
            }
            switch (PointType)
            {
                // case TrainingPointType.NormalMonster:
                // case TrainingPointType.AdvanceMonster:
                // case TrainingPointType.BossMonster:
                //     ReadyFight(false);
                //     break;
                // case TrainingPointType.Box:
                //     break;
                // case TrainingPointType.Buff:
                //     break;
                case TrainingPointType.Pet:
                    TipsView.ShowTipsView(9458);
                    break; 
                case TrainingPointType.WelfareShop:
                    TipsView.ShowTipsView(9457);
                    break;
                case TrainingPointType.WishShop:
                    TipsView.ShowTipsView(9456);
                    break;
                case TrainingPointType.WishCard:
                    TipsView.ShowTipsView(9455);
                    break;
                case TrainingPointType.Box:
                    TipsView.ShowTipsView(9468);
                    break;
                default:
                    TipsView.ShowTipsView(9412);
                    break;
            }            
        }
        
        public void Execute()
        {
            // if (ResetStatus.gameObject.activeSelf)
            // {
            //     mgr.ReqTrainReset(configId,true);
            //     return;
            // }
            
            // bool isMsgBoxOK = true;
            // if (!IsPassPoint && cfgInfo.pointgroup > 0 && !mgr.IsSelectBranchWayByGroupId(cfgInfo.pointgroup))
            // {
            //     isMsgBoxOK = false;
            //     MessageBox.Invoke(GameDocument.Instance.StrLib[333], 
            //         GameDocument.Instance.StrLib[9445],
            //         MessageBox.MessageBoxStyleFlag.BTN_OK|MessageBox.MessageBoxStyleFlag.BTN_CANCEL, 
            //         style =>
            //         {
            //             if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
            //             {
            //                 isMsgBoxOK = true;
            //             }
            //         },
            //         GameDocument.Instance.StrLib[1],
            //         GameDocument.Instance.StrLib[2]);                
            //     // return;
            // }
            //
            // await Awaiters.Until(() => isMsgBoxOK);
            
            if (IsPassPoint && BossPointView != null)
            {
                return;
            }
            
            if (IsPassPoint && !IsBossExtend)
            {
                mgr.ReqTrainGoing(PointId);
                // TipsView.ShowTipsView(9413);
                return;
            }
            
            if (!IsNextPoint)
            {
                NextPointTips();
                // TipsView.ShowTipsView(9412);
                return;
            }
            
            mgr.SetLastOptionPointId(PointId);
            if (PointType.IsMonster())
            {
                ReadyFight();
            }else if (PointType == TrainingPointType.Pet)
            {
                mgr.ReqTrainHelpPetInfos(PointId, 0, OnHelpPetInfos);
            }
            else
            {
                mgr.ReqTrainGoing(PointId);
            }
        }
        
        private void OnHelpPetInfos(PatrolChamber petInfo)
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PatrolGetPetView>(); 
            view.SetPetInfos(petInfo);
            view.ClickSureCallback = (eventIdx) =>
            {
                mgr.ReqTrainGoing(PointId,(int)eventIdx);
            };
        }

        private List<List<int>> GetRewardList()
        {
            var times = mgr.GetPassPointTimes(PointId);
            var rewardId = -1;
            if (cfgInfo.awards.Count > times)
            {
                rewardId = cfgInfo.awards[times];
            }

            List<List<int>> showRewards = null;
            if (rewardId > -1)
            {
                RewardConfig rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardId];
                if (rewardConfig == null)
                {
                    Debug.LogError($"TrainingViewPoint PointId={cfgInfo.pointid} RewardConfig.rewardid={rewardId} not found");
                    return null;
                }
                showRewards = rewardConfig.showreward;
            }
            else
            {
                showRewards = new List<List<int>>();
            }

            return showRewards;
        }

        
        private void ReadyFightShowText(int cpPointId,int changePointId, out string cpTips,out string cpTipsBox)
        {
            var cpPointData = mgr.GetPointData(cpPointId);
            var cpChangePointData = mgr.GetPointData(changePointId);
            cpTipsBox = string.Empty;
            cpTips = string.Empty;
            string ret = string.Empty;
            var isCpMonster = cpPointData.PointType.IsMonster();
            var isCpChangeMonster = cpChangePointData.PointType.IsMonster();
            var cpName = GameDocument.Instance.StrLib[cpPointData.PointCfg.name];
            if (DebugConsole.HasSetup)
            {
                cpName = $"{cpPointId} {cpName}";
            }
            if (isCpMonster && isCpChangeMonster)
            {
                if (cpPointData.PointCfg.fightmakeid.Count == 0)
                {
                    Debug.LogError($"训练营羁绊点:{cpPointId} fightmakeid.count=0");
                    return;
                }
                if (cpChangePointData.PointCfg.fightmakeid.Count == 0)
                {
                    Debug.LogError($"训练营羁绊变化点:{changePointId} fightmakeid.count=0");
                    return;
                }
                
                var cpPower = FightPowerUtils.GetFightMakeSumFight(cpPointData.PointCfg.fightmakeid[0]);
                var cpChangePower = FightPowerUtils.GetFightMakeSumFight(cpChangePointData.PointCfg.fightmakeid[0]);
                if (cpChangePower - cpPower > 0)
                {
                    ret = GameDocument.Instance.StrLib[9459].Format(cpName);
                    cpTipsBox = GameDocument.Instance.StrLib[9494].Format(cpName);
                }
                else
                {
                    ret = GameDocument.Instance.StrLib[9460].Format(cpName);                    
                    cpTipsBox = GameDocument.Instance.StrLib[9495].Format(cpName);
                }
            }else if (isCpMonster && !isCpChangeMonster)
            {
                ret = GameDocument.Instance.StrLib[9461].Format(cpName); 
                cpTipsBox = GameDocument.Instance.StrLib[9496].Format(cpName);
            }
            else if (!isCpMonster && isCpChangeMonster)
            {
                ret = GameDocument.Instance.StrLib[9462].Format(cpName);                 
                cpTipsBox = GameDocument.Instance.StrLib[9497].Format(cpName);
            }

            cpTips = ret;
        }
        
        private async void ReadyFight(bool isFight=true)
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneTraining1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9420], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队
                    var view = GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>();
                    view.SetData(BattleSubTypeEnum.BsteTraining);
                    // var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    // view.SetEnterType(BattleSubTypeEnum.BsteTraining, TeamTypeEnum.TteTraining);
                    // view.UseMainLineBestTeam();
                });
                return;
            }

            var bagResponse = await mgr.ReqWishCardBag(null); 
            // var itemResponse = await mgr.
            var fightMakeId = GetFightMakeId();
            var showRewards = GetRewardList();

            // var wishQualityCount = TrainingUtil.GetWishCardQualityCountByIds(bagResponse.Id);
            string cpTips = string.Empty;
            string cpTipsBox = string.Empty;
            if (PointCfgData.CpChangePointId > 0 && !mgr.IsCurrentPassPath(PointCfgData.CpPointId))
            {
                ReadyFightShowText(PointCfgData.CpPointId, PointCfgData.CpChangePointId,out cpTips,out cpTipsBox);
            }
            var fightView = GameDocument.Instance.UIManager.ShowUI<TrainingReadyFightNewView>();
            fightView.SetData(BattleSubTypeEnum.BsteTraining,fightMakeId,showRewards,MapId.ToString(),PointId.ToString());
            fightView.SetTrainingData(cpTips,cpTipsBox,isFight);
        }

        private void SetPointName()
        {
            var strname = GameDocument.Instance.StrLib[originCfg.name];

            if (DebugConsole.HasSetup)
            {
                IdText_Text.text = $"{cfgInfo.pointid} {strname}";
            }
            else
            {
                IdText_Text.text = strname;
            }            
        }
        
        public void SetInfo(TrainingPointCfgData pointCfgData,bool isBossExtend = false)
        {
            isInfo = true;
            isBranchWayHide = false;
            if (PointId != pointCfgData.PointCfg.pointid)//清理Pool数据
            {
                Clear();
            }
            this.IsBossExtend = isBossExtend;
            this.PointCfgData = pointCfgData;
            originCfg = pointCfgData.PointCfg;
            cfgInfo = pointCfgData.PointCfg;
            RefreshUI();            
        }

        public void SetNextStatus(bool isShow)
        {
            if (ui_xlc_dianwei_001 == null)
            {
                ui_xlc_dianwei_001 = CreateUIEffect(UIEffectloader.ui_xlc_dianwei_001, BgVFX.transform);
            }
            ui_xlc_dianwei_001.gameObject.SetActiveEx(isShow);
            // ResetStatus.gameObject.SetActiveEx(isShow);
        }

        private void CreateBossPoint(bool isPassAll)
        {
            if (!IsPassPoint || isPassAll)
            {
                BossPointView?.gameObject.SetActiveEx(false);
                return;
            }

            if (BossPointView != null)
            {
                return;
            }
            OnCreateBossPoint?.Invoke(this);
            SetBossPosition();
            // BossPointView = trainingView.CreateBossPointExtend(PointCfgData);
            // var localPos = gameObject.transform.localPosition;
            // localPos.y += TrainingView.POINT_SIZE.y + 20;
            // BossPointView.gameObject.transform.localPosition = localPos;
        }

        public bool CanNextPoint()
        {
            if (!(IsPassPoint|| (!IsPassPoint && IsBossExtend)|| IsNextPoint))
            {
                return false;
            }

            return true;
        }

        public void SetUnlockStatus()
        {
            BgImage.SetSprite(UISpriteLoader.TrainingView._icon_cj_taizi);
        }

        public void SetLockStatus()
        {
            BgImage.SetSprite(UISpriteLoader.TrainingView._icon_cj_taizi_suo);
        }

        public void SetBossPosition()
        {
            var localPos = gameObject.transform.localPosition;
            localPos.y += TrainingConst.POINT_SIZE.y + 20;
            BossPointView.gameObject.transform.localPosition = localPos;              
        }

        private void Clear()
        {
            dlgTimer?.TryKill();
            dlgTimer = null;
            // MainView.PoolRelease(RewardShow);
            // RewardShow = null;
            sayDlg?.Dispose();
            sayDlg = null;
            IsPassPoint = false;
            IsNextPoint = false;
            IsBossExtend = false; 
            // monsterHead?.gameObject.SetActiveEx(false);
        }

        private void ClearBoss()
        {
            if (modelAnimPetCfgId !=0 )
            {
                BloodBossRawImage_RawImage.RemoveUIModel();
                BossRawImage_RawImage.RemoveUIModel();
                modelAnimPetCfgId = 0;
            }
        }
        protected override void OnHide()
        {
            dlgTimer?.TryKill();
            dlgTimer = null;
            RewardShowRelease();
            sayDlg?.gameObject.SetActiveEx(false);
            // monsterHead?.gameObject.SetActiveEx(false);
            // BossPointView = null;
            ClearBoss();
            
            if (ui_xlc_jizhong_001 != null)
            {
                ReleaseUIEffect(ui_xlc_jizhong_001);
                ui_xlc_jizhong_001 = null;
            }
            if (ui_xlc_qhzs_001 != null)
            {
                ReleaseUIEffect(ui_xlc_qhzs_001);
                ui_xlc_qhzs_001 = null;
            }
            if (ui_xlc_qhzs_002 != null)
            {
                ReleaseUIEffect(ui_xlc_qhzs_002);
                ui_xlc_qhzs_002 = null;
            }
            if (ui_xlc_dianwei_001 != null)
            {
                ReleaseUIEffect(ui_xlc_dianwei_001);
                ui_xlc_dianwei_001 = null;
            }
        }

        protected override void OnDispose()
        {
            goTypeDict.Clear();
        }

        private void RewardShowRelease()
        {
            if (RewardShow != null)
            {
                MainView.PoolWillRelease(RewardShow);
                RewardShow = null;
            }            
        }
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.TrainingViewPointOnePoint)
            {
                return PointId == 1002;
            }
            return false;
        }
    }
}
