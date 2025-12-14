using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using UnityEditor;
using ETHotfix.GameManager;
using System.Linq;
using ETHotfix.Proto;
using UnityEngine.UI;
using System;
using DG.Tweening;
using static ETHotfix.UIControllerBase;
using ETHotfix.PetUtils;
using GPCommon;

namespace ETHotfix
{

    [UIViewModel("ThePatrolMapView", EnumUIType.Page)]
    public partial class ThePatrolMapView : UIViewModelBase, GameClass.UI.IRevertableUI
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Patrol;
        private Dictionary<int, List<ExploreItemData>> patrolMapLocation;
        private ExploreItem[][] expPloreItemList = new ExploreItem[column][];
        private List<ExploreItem> explored;
        private List<int> buffItemList;

        private PatrolManager manager;


        private Vector3 targetPosition;
        private RectTransform flagPosition;
        private int exploreCount = 0;
        private const string ZERO = "0";
        float lineWidth = 8f;
        List<PatrolPoint> needMoveItems = new List<PatrolPoint>();
        List<PatrolPointItem> needMovePointItems = new List<PatrolPointItem>();



        List<LineItem> lines = new List<LineItem>();
        bool IsMapInit
        {
            get => manager.PatrolMap != null && manager.PatrolMap.Count > 0;
        }

        bool isCreateMap = false;
        /// <summary>
        /// 记录上一次点(服务器中的)
        /// </summary>
        private PatrolPoint lastServerPatrolPoint = new PatrolPoint() { X = -1, Y = -1 };
        /// <summary>
        /// 记录上次移动的到的点（用来记录移动）
        /// </summary>
        private static PatrolPoint lastMovePatrolPoint;
        /// <summary>
        /// 移动完成后需要触发的item
        /// </summary>
        ExploreItem needTriggerItem;

        ExploreItem currentItem;
        GameObject linePosPrefab;
        PatrolSearchEvent needFlyPatrolEvent;
        public List<int> needFlyBuffs = new List<int>();
        public List<Reward> needFlyTreasureAwards = new List<Reward>();
        public List<PetInfo> needFlyPets = new List<PetInfo>();
        public class LineItem
        {
            public GameObject point1;
            public GameObject point2;
            public PatrolLine line;
        }
        public const string flagMoveClip = "ui_flag_01";
        public const string flagHideClip = "ui_flagHide";
        public const string flagShowClip = "ui_flagShow";

        public const string IsShowPatrolStartAnimation = "IsShowPatrolStartAnimation";
        private void OverPatrol()
        {
            exploreCount = 0;
            explored.Clear();
            foreach (var it in lines)
            {
                it.line.gameObject.SetActive(false);
            }
            lines.Clear();
            currentItem = null;
            //ShowAwardView.Invoke(manager.PlayerStatus.Reward.ToList(),()=>Hide(),);
            this.Hide();
        }
        private void OnInitPatrolMap()
        {
            controlMask.gameObject.SetActive(false);
            Debug.Log("OnInitPatrolMap");
            foreach (var arry in expPloreItemList)
            {
                foreach (var it in arry)
                {
                    if (it != null)
                        it.SetShow(false);
                }
            }
            MapUpdate();
        }

        protected override void OnAwake()
        {
            UIPoolItem.GetPrfabNameFunc = OnGetPrefabName;
            PatrolAwardFlyView.FlyEnd = OnPetFlyEnd;
            manager = GameDocument.Instance.PatrolManager;
            patrolMapLocation = new Dictionary<int, List<ExploreItemData>>();
            explored = new List<ExploreItem>();

            buffItemList = new List<int>();

            flagPosition = flag.GetComponent<RectTransform>();
            flag_animation = flag.transform.GetChild(0).GetComponent<Animation>();
            InitMoveAnimation();

            back_ButtonEx.onClick.Add(() =>
            {
                explored.Clear();
                this.Hide();
            });
            overExplore_ButtonEx.onClick.Add(() =>
            {
                if (manager.IsClearance)
                {
                    manager.PatrolFinish();
                }
                else
                {
                    if (manager.PlayerStatus.Reward.ToList().Count > 0)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[925], string.Format(GameDocument.Instance.StrLib[980], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10), MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                        {
                            if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                ShowAwardView.Invoke(manager.GetHalfAwards(), () => { manager.PatrolFinish(); GetResEffectView.Invok(manager.GetHalfAwards()); }, GameDocument.Instance.StrLib[607], GameDocument.Instance.StrLib[1065]);
                                ShowAwardView.DisableClickMask();
                            }
                        });
                    }
                    else
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[925], GameDocument.Instance.StrLib[1102], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            manager.PatrolFinish();
                        }
                    });
                    }
                }
            });
            buffBtn_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<PatrolBuffInfoView>().SetBuff(buffItemList));
            rewardBtn_ButtonEx.onClick.Add(() => ShowAwardView.Invoke(manager.GetRewards(), null, GameDocument.Instance.StrLib[986], GameDocument.Instance.StrLib[1]));
            petdBtn_ButtonEx.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>();
                view.SetData(BattleSubTypeEnum.BstePatrol);
            });
            goldCurrencyBar.SetType(GameManager.MoneyType.Gold);
            diamondCurrencyBar.SetType(GameManager.MoneyType.Diamond);
            controlMask.gameObject.SetActive(true);//重置蒙版
            MapInstance();
            shopBtn_ButtonEx.onClick.Add(OnShowShop);
        }

        private void OnShowShop()
        {
            GameDocument.Instance.UIManager.ShowUI<PatrolShopView>();
        }

        private void OnPetFlyEnd(PatrolFlyType flyType)
        {
            if (flyType == PatrolFlyType.Pet)
                GameDocument.Instance.PatrolManager.FindNewForeignAid();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.FightManager.TosMonsterDifficulty(EnumFunction.Patrol);
            manager.GetBuffAction += LoadGetBuffView;
            manager.PatrolTreasureHandles += PatrolTreasure;
            manager.PatrolPointChangeHandles += OnMove;
            manager.PatrolFinishHandles += OverPatrol;
            manager.PatrolMapHandles += OnInitPatrolMap;
            manager.PatrolExploreHandles += PatrolExplore;
            manager.NeedShowAwards += OnNeedShowAwards;
            manager.patroBeDefeated += OnBeDefeated;
            manager.PatrolChamberAction += OnPatrolChamber;
            manager.PatrolTriggerHandle += OnPatrolTrigger;
            manager.MissionInitAction += Manager_MissionInitAction;
            manager.MissionUpdate += Manager_MissionUpdate;
            manager.CombatResultAction += Manager_CombatResultAction;
            if (isCreateMap)
            {
                if (!IsMapInit)//当地图重置时，重新生成地图
                {
                    GameDocument.Instance.PatrolManager.PatrolInit();
                }
                else
                {
                    MapUpdate();
                }
            }
            PatrolAwardFlyView.Open();
            flag_animation.enabled = false;// flag_animation 播放的bug需要开关一次。。。。
            flag_animation.enabled = true;
            GameDocument.Instance.PatrolManager.ReqPatrolMissionSwitch(false);
        }

        private void OnPatrolChamber(Pet pet)
        {
            needFlyPets.Clear();
            needFlyPets.Add(new PetInfo(pet));
            //PatrolAwardFlyView.InvokPet(new List<PetInfo> { new PetInfo(pet) });
        }

        protected override void OnHide()
        {
            controlMask.gameObject.SetActive(false);//重置蒙版
            manager.GetBuffAction -= LoadGetBuffView;
            manager.PatrolTreasureHandles -= PatrolTreasure;
            manager.PatrolFinishHandles -= OverPatrol;
            manager.PatrolPointChangeHandles -= OnMove;
            manager.PatrolMapHandles -= OnInitPatrolMap;
            manager.PatrolExploreHandles -= PatrolExplore;
            manager.NeedShowAwards -= OnNeedShowAwards;
            manager.patroBeDefeated -= OnBeDefeated;
            manager.PatrolChamberAction -= OnPatrolChamber;
            manager.PatrolTriggerHandle -= OnPatrolTrigger;
            manager.MissionInitAction -= Manager_MissionInitAction;
            manager.MissionUpdate -= Manager_MissionUpdate;
            manager.CombatResultAction -= Manager_CombatResultAction;
            CleanData();
            PatrolAwardFlyView.Close();
            GameDocument.Instance.PatrolManager.ReqPatrolMissionSwitch(true);
        }



        private async void Manager_CombatResultAction()
        {
            Buff(manager.PlayerStatus.Status.ToList());
            ExploredDegree();
            ThePatrolData();
            manager.LastBattlePatroPoint.X = -1;
            await CommonTools.AwaitUIShowAndHide<PetFightSettleView>();
            Combat();
            if (manager.IsNeedRequestDisplayReward)
            {
                manager.PatrolDisplayRewardRequest();
            }
        }

        private bool ResetPatrol()
        {
            if (manager.IsReset)
            {
                MessageBox.Invoke("虚空秘境重置", "当前虚空秘境已刷新，请退出重进", MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {
                    explored.Clear();
                    this.Hide();
                    manager.AlreadyReset();
                });
                return true;
            }
            return false;
        }
        private void Manager_MissionUpdate()
        {
            ThePatrolData();
        }

        private void Manager_MissionInitAction()
        {
            ThePatrolData();
        }

        private void OnBeDefeated()
        {
            ThePatrolData();
        }

        void CleanData()
        {
            needTriggerItem = null;
            currentItem = null;
        }

        public void JustShowFlyFightAwards()
        {
            if (manager.needShowReard.Count > 0)
            {
                PatrolAwardFlyView.InvokReward(new List<Reward>(manager.needShowReard));
                manager.needShowReard.Clear();
            }
        }
        public async void JustShowFlyBuffs()
        {
            if (needFlyBuffs.Count > 0)
            {
                PatrolAwardFlyView.InvokBuff(needFlyPatrolEvent, new List<int>(needFlyBuffs));
                needFlyBuffs.Clear();
            }
        }
        public async void JustShowFlyPets()
        {
            if (needFlyPets.Count > 0)
            {
                PatrolAwardFlyView.InvokPet(new List<PetInfo>(needFlyPets));
                needFlyPets.Clear();
                await 1.1f;
                GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.FOREIGNAID_LEAF);
            }
        }
        private void OnNeedShowAwards()
        {
            if (manager.needShowReard.Count > 0)
            {
                //ShowAwardView.Invoke(manager.needShowReard, () =>
                //{
                //    //恭喜获得 确定
                //    //通关奖励 领取并退出
                //}, GameDocument.Instance.StrLib[1064], GameDocument.Instance.StrLib[1]);
                //ShowAwardView.DisableClickMask();
                GameDocument.Instance.UIManager.GetUIViewModel<CommGetView>().HideAction = () =>
                {
                    PatrolAwardFlyView.InvokReward(manager.needShowReard);
                    manager.needShowReard.Clear();
                };
            }
        }

        #region movePoint
        float showItemInterval = 0.2f;
        private float moveTime = 0.45f;
        private float moveDelay = 0.2f;
        private float screenMoveTime = 1f;
        int startMoveFrame = 6;
        int endMoveFrame = 20;
        Animation flag_animation;

        private void InitMoveAnimation()
        {
            AnimationClip clip = flag_animation.GetClip("ui_flag_01");
            moveDelay = (1f / clip.frameRate) * startMoveFrame;
            moveTime = (1f / clip.frameRate) * (endMoveFrame - startMoveFrame);
            screenMoveTime = clip.length;
        }
        void ItemMoveToCenter(Transform item, float time = 0, float delayTime = 0, System.Action onfinsh = null)
        {
            if (item == null)
                return;
            //Debug.Log("ItemMoveToCenter==>>>>>" + item.name);
            Vector3 localPos = MapContent_HorizontalLayoutGroup.transform.ParentMoveByChildScreenCenter(item);
            RectTransform rectrans = MapContent_HorizontalLayoutGroup.transform as RectTransform;
            if (time == 0)
            {
                MapContent_HorizontalLayoutGroup.transform.localPosition = localPos;
                onfinsh?.Invoke();
                return;
            }
            MapContent_HorizontalLayoutGroup.transform.DOLocalMove(localPos, time).SetDelay(delayTime).OnCompleteEx(() =>
            {
                onfinsh?.Invoke();
            });
        }
        #region 瞬移
        /// <summary>
        /// 是否瞬移
        /// </summary>
        bool isTeleporting = false;
        /// <summary>
        /// 最大移动的步数，超过该步数，变为瞬移
        /// </summary>
        const int maxMoveStep = 0;
        /// <summary>
        /// 瞬移时间
        /// </summary>
        float teleportingTime = 0.4f;
        #endregion

        private async ETTask MoveEnd(PatrolPoint location)
        {
            ///奖励飞入显示
            ExploreItem exploreItem = GetExploreItem(location);
            if (exploreItem == null)
                return;
            switch (exploreItem.Location.MapEnum)
            {
                case PatrolMapEnum.Bastard:
                case PatrolMapEnum.Boss:
                    JustShowFlyFightAwards();
                    break;
                case PatrolMapEnum.Chamber:
                    JustShowFlyPets();
                    break;
                case PatrolMapEnum.Explore:
                    JustShowFlyBuffs();
                    break;
                case PatrolMapEnum.BossKey:
                    if (isNeedPlayKeyAnimation)
                    {
                        isNeedPlayKeyAnimation = false;
                        PlayBossKeyAnimation(exploreItem);
                    }
                    break;
                case PatrolMapEnum.TravelingSalesman:
                    if (isNeedShowShop)
                    {
                        isNeedShowShop = false;
                        GameDocument.Instance.UIManager.ShowUI<PatrolShopView>();
                    }
                    break;
            }

            if (location.Explored == 1)
            {
                await PlayShowPoint(location);
                ExploredDegree();
            }
            Debug.Log("移动结束");
            controlMask.gameObject.SetActive(false);//移动结束 隐藏蒙版 恢复操作
            if (needTriggerItem != null)
            {
                needTriggerItem.TriggerEvent();
                needTriggerItem = null;
            }
            SetlastPatrolPoint();
        }

        private void OnMove(PatrolPoint location)
        {
            isTeleporting = false;
            needMoveItems = PatrolTools.FindPath(lastServerPatrolPoint, location);
            //Debug.Log("needMoveItems count==>>" + needMoveItems.Count);
            if (needMoveItems.Count > maxMoveStep)//瞬移只需要两个点
            {
                isTeleporting = true;
                needMovePointItems.Clear();
                needMovePointItems.Add(expPloreItemList[location.X][location.Y].patrolPointItem);
            }
            else
            {
                SetNeedMoveItems();
            }
            //Debug.Log("needMovePointItems count  ==>>" + needMovePointItems.Count);
            //foreach (var it in needMoveItems)
            //{
            //    Debug.Log($"point; {it.X}  {it.Y}");
            //}
            controlMask.gameObject.SetActive(true);//移动中 不能操作
            if (!isTeleporting)
            {
                StartMoveAnimation(async () =>
                {
                    await MoveEnd(location);
                });
            }
            else
            {
                DoTeleporting(async () =>
                {
                    await MoveEnd(location);
                });
            }

        }
        /// <summary>
        /// 瞬移
        /// </summary>
        async void DoTeleporting(System.Action onfinsh)
        {
            PatrolPointItem point = needMovePointItems[0];
            //旗帜移动
            targetPosition = flag.transform.parent.InverseTransformPoint(needMovePointItems[0].gameObject.transform.position);
            flag_animation.Play(flagHideClip);
            await teleportingTime;
            flag_animation.Play(flagShowClip);
            flag.transform.localPosition = targetPosition;

            SetCurrentPoint(point.exploreItem, true);
            currentItem = point.exploreItem;
            if (explored != null)
            {
                if (explored.FirstOrDefault(s => s.Location.X == point.exploreItem.Location.X && s.Location.Y == point.exploreItem.Location.Y) == null)
                {
                    explored.Add(point.exploreItem);
                }
            }
            if (lastMovePatrolPoint != null && !lastMovePatrolPoint.Equal(point.exploreItem.Location))
            {
                ExploreItem item2 = expPloreItemList[lastMovePatrolPoint.X][lastMovePatrolPoint.Y];
                if (item2 != null)
                {
                    SetCurrentPoint(item2, false);
                }
            }
            lastMovePatrolPoint = point.exploreItem.Location;
            ItemMoveToCenter(currentItem.gameObject.transform, screenMoveTime, 0, () =>
            {
                onfinsh?.Invoke();
            });


        }
        private void SetNeedMoveItems()
        {
            needMovePointItems.Clear();
            for (int i = 0; i < needMoveItems.Count; i++)
            {
                var exporeItem = expPloreItemList[needMoveItems[i].X][needMoveItems[i].Y];
                if (!needMoveItems[i].Equal(lastServerPatrolPoint))
                    needMovePointItems.Add(exporeItem.patrolPointItem);
                if (i < needMoveItems.Count - 1)
                {
                    LineItem lineItem = GetLineItem(exporeItem.gameObject, expPloreItemList[needMoveItems[i + 1].X][needMoveItems[i + 1].Y].gameObject);
                    needMovePointItems.AddRange(lineItem.line.GetPoints(expPloreItemList[needMoveItems[i + 1].X][needMoveItems[i + 1].Y].patrolPointItem.gameObject.transform.position - exporeItem.patrolPointItem.gameObject.transform.position));
                }
            }
        }
        /// <summary>
        /// 开始移动动画
        /// </summary>
        void StartMoveAnimation(System.Action onfinsh)
        {
            if (needMovePointItems.Count == 1)
            {//下个点为未探索过的点或者为初始化的点。不需要延迟
                MoveItem(needMovePointItems.First(), onfinsh, false);
                return;
            }

            MoveNextPoint(onfinsh);
        }
        void MoveNextPoint(System.Action onfinsh)
        {
            if (needMovePointItems.Count > 0)
            {
                MoveItem(needMovePointItems.First(), () =>
                {
                    needMovePointItems.RemoveAt(0);
                    MoveNextPoint(onfinsh);
                });
            }
            else
            {
                onfinsh?.Invoke();
            }
        }
        async void MoveItem(PatrolPointItem point, System.Action onfinsh, bool isAwait = true)
        {
            //旗帜移动
            targetPosition = flag.transform.parent.InverseTransformPoint(point.gameObject.transform.position);
            //Debug.Log(point.gameObject.name + "  postin=>>" + point.gameObject.transform.position);
            if (!isAwait)
            {
                flag.transform.localPosition = targetPosition;
            }
            else
            {
                if (flag.transform.localPosition != targetPosition)
                {
                    if (flag_animation.isPlaying)
                    {
                        flag_animation.Stop();
                    }
                    if (!isTeleporting)
                    {
                        flag_animation.Play(flagMoveClip);
                    }
                    else
                    {
                        if (needMovePointItems.Count == 2)//瞬移移动开始
                        {
                            flag_animation.Play(flagHideClip);
                        }
                    }
                    Debug.Log("isplaying " + flag_animation.isPlaying);
                    AudioManager.PlaySound(93);
                    flag.transform.DOLocalMove(targetPosition, moveTime).SetDelay(moveDelay).SetEase(Ease.Linear);
                    point.PlayMoveAnimation();
                }
            }
            if (point.exploreItem != null)
            {
                SetCurrentPoint(point.exploreItem, true);
                currentItem = point.exploreItem;
                if (explored != null)
                {
                    if (explored.FirstOrDefault(s => s.Location.X == point.exploreItem.Location.X && s.Location.Y == point.exploreItem.Location.Y) == null)
                    {
                        explored.Add(point.exploreItem);
                    }
                }
                if (lastMovePatrolPoint != null && !lastMovePatrolPoint.Equal(point.exploreItem.Location))
                {
                    ExploreItem item2 = expPloreItemList[lastMovePatrolPoint.X][lastMovePatrolPoint.Y];
                    if (item2 != null)
                    {
                        SetCurrentPoint(item2, false);
                    }
                }
                lastMovePatrolPoint = point.exploreItem.Location;


                if (isAwait)
                {
                    try
                    {
                        ItemMoveToCenter(currentItem.gameObject.transform, screenMoveTime, 0, () =>
                        {
                            onfinsh?.Invoke();
                        });
                    }
                    catch (Exception ex)
                    {
                        Debug.Log(ex);
                    }
                }
                else
                {
                    ItemMoveToCenter(currentItem.gameObject.transform, 0, 0, () =>
                    {
                        onfinsh?.Invoke();
                    });
                }
            }
            else
            {
                if (isAwait)
                {
                    await screenMoveTime;
                }
                onfinsh?.Invoke();
            }
        }


        private void SetCurrentPoint(ExploreItem exploreItem, bool istrue)
        {
            exploreItem.SetCurrentPoint(istrue);
        }
        private void SetlastPatrolPoint(PatrolPoint lastPoint = null)
        {
            PatrolPoint point = lastPoint == null ? manager.PlayerStatus.Location : lastPoint;
            lastServerPatrolPoint.X = point.X;
            lastServerPatrolPoint.Y = point.Y;
        }

        private void OnClickPoint(ExploreItem exploreItem)
        {
            if (ResetPatrol())
            {
                return;
            }
            TryMovePatrolPoint(exploreItem);
        }
        public async void TryMovePatrolPoint(ExploreItem exploreItem)
        {
            needMoveItems = PatrolTools.FindPath(lastServerPatrolPoint, exploreItem.Location);
            Debug.Log("SetNeedMoveItems");
            SetNeedMoveItems();
            if (exploreItem.Location.Explored == 0)
            {//未探索过需要移动到上一个点
                needTriggerItem = exploreItem;
                int eventPointCount = needMoveItems.Where((it) => it.MapEnum != PatrolMapEnum.Path).ToList().Count;
                if (eventPointCount == 2)//可以直接触发
                {
                    exploreItem.TriggerEvent();
                    needTriggerItem = null;
                }
                else if (eventPointCount > 2)
                {
                    needMoveItems.RemoveAt(needMoveItems.Count - 1);
                    SetNeedMoveItems();
                    await manager.PatrolPointChange(needMoveItems.Where((it) => it.MapEnum != PatrolMapEnum.Path).ToList().Last());//移动到上一个路径点
                }

            }
            else
            {
                await manager.PatrolPointChange(exploreItem.Location);
            }
        }


        #region  入场动画

        float joinMoveTime = 0.8f;
        float joinDelayTime = 0.5f;
        List<ExploreItem> needShowList = new List<ExploreItem>();
        /// <summary>
        /// 显示初始化入场动画 摄像头移动展示初始点、宝箱位置、BOSS位置，回到初始点之后，播放初始化动画“第一个关卡出现的动画”
        /// </summary>
        void ShowInitAnimation(System.Action onfinsh)
        {
            Debug.Log("showInitAnimation");
            needShowList.Clear();
            ExploreItem startItem = null;
            List<PatrolPoint> startPath = manager.PatrolMap.FirstOrDefault((it) => it.FirstOrDefault((item) => (item.MapEnum == PatrolMapEnum.Start)) != null); //开始点所在集合
            foreach (var array in expPloreItemList)
            {
                foreach (var it in array)
                {
                    if (it == null)
                        continue;
                    if (it.type == PatrolMapEnum.Treasure && it.Location.TreasureGreedConfig > 0)
                    {
                        needShowList.Add(it);
                    }
                    if (it.type == PatrolMapEnum.Boss)
                    {
                        needShowList.Add(it);
                    }
                    if (it.type == PatrolMapEnum.Start)
                    {
                        startItem = it;
                    }

                }
            }
            needShowList = needShowList.OrderBy((it) => it.Location.Y * 1000 - it.Location.X).ToList();
            needShowList.Add(startItem);
            needShowList.Insert(0, startItem);
            controlMask.gameObject.SetActive(true);//镜头动画中禁用操作
            MoveCamera(async () =>
            {
                manager.NeedDisplayInitEffect = false;
                await PlayShowPoint(startPath[0]);
                controlMask.gameObject.SetActive(false);
                onfinsh?.Invoke();
            });
        }
        public void MoveCamera(System.Action onfinsh)
        {
            if (needShowList.Count > 0)
            {
                //Debug.Log("move ==>>" + needShowList.Last().Location.X + "," + needShowList.Last().Location.Y);
                ItemMoveToCenter(needShowList.Last().gameObject.transform, joinMoveTime, joinDelayTime, () =>
                {
                    needShowList.RemoveAt(needShowList.Count - 1);
                    MoveCamera(onfinsh);
                });
            }
            else
            {
                onfinsh?.Invoke();
            }
        }
        #endregion

        #endregion


        #region Map
        List<GameObject> lineParents = new List<GameObject>();
        /// <summary>
        /// 每次生成的数量
        /// </summary>
        int createLineNumberEach = 2;
        /// <summary>
        /// 行数
        /// </summary>
        const int row = 6;
        /// <summary>
        /// 列数
        /// </summary>
        const int column = 13;
        /// <summary>
        /// 地图生成
        /// </summary>
        public async void MapInstance()
        {

            linePosPrefab = new GameObject();
            linePosPrefab.AddComponent<LayoutElement>().ignoreLayout = true;
            linePosPrefab.SetParent(gameObject.transform);
            linePosPrefab.transform.localScale = Vector3.one;
            linePosPrefab.transform.localPosition = Vector3.zero;
            int mapCount = row * column;
            exploreCount = 0;
            int createNumer = 0;
            int yMax = mapCount / column;
            int i = 0;
            for (int x = 0; x < column; x++)
            {
                expPloreItemList[x] = new ExploreItem[row];
            }
            for (int y = 0; y < yMax;)
            {
                if (createNumer < createLineNumberEach)
                {
                    var exploreItems = CreateChildController<PatrolExploreItems>(UIControllerBase.AssetList.PatrolExploreItems, exploreGroup.transform);


                    GameObject lineParent = exploreGroup.transform.AddInsChild(linePosPrefab);
                    lineParent.name = y.ToString();
                    lineParents.Add(lineParent);
                    exploreItems.gameObject.transform.SetAsFirstSibling();
                    lineParent.transform.SetAsFirstSibling();
                    exploreItems.SetLineIndex(y);
                    createNumer++;
                    for (int x = 0; x < column; x++)
                    {
                        var exploreItem = exploreItems.GetExploreItem(x);
                        if (i >= mapCount)
                        {
                            exploreItem.gameObject.SetActive(false);
                            continue;
                        }
                        if (!patrolMapLocation.ContainsKey(x))
                        {
                            patrolMapLocation.Add(x, new List<ExploreItemData>());
                        }
                        patrolMapLocation[x].Add(new ExploreItemData(y, exploreItem));
                        ExploreItemState(exploreItem, false);
                        exploreItem.ClickAction = OnClickPoint;
                        i++;
                    }
                    y++;
                }
                else
                {
                    await Awaiters.NextFrame;
                    createNumer = 0;
                }
            }

            isCreateMap = true;
            if (!IsMapInit)
            {
                GameDocument.Instance.PatrolManager.PatrolInit();
            }
            else
            {
                if (manager.IsNeedRequestDisplayReward)
                {
                    manager.PatrolDisplayRewardRequest();
                }
                //已经有地图数据则直接赋值
                OnInitPatrolMap();
            }

        }

        private void RefreshShopBtn()
        {
            shopAnimation.gameObject.SetActive((manager.PlayerStatus.SaleMan.Open && (manager.PlayerStatus.SaleMan.GoodsList.FirstOrDefault(it => !it.SaleOut) != null)));
        }

        private void StartMissionView()
        {
            if (manager.HasMission())
            {
                if (manager.NeedDisplayInitEffect)
                {
                    var cfg = manager.GetCurrentMissionConfig();
                    var missionByID = GameDocument.Instance.MissionManager.GetMissionByID(cfg.missionid);
                    if (missionByID != null)
                    {
                        int count = missionByID.targetcount;
                        GameDocument.Instance.UIManager.ShowUI<PetMissionMessageBox>().ShowTip(string.Format(GameDocument.Instance.StrLib[cfg.introduce], count), () =>
                        {
                            PatrolMissionItem.PlayShowEffect();
                        });
                    }
                    else
                    {
                        Debug.LogError($"策划大大，您的配置有问题，PatrolMission表中的id为{cfg.missionid} Mission表中未找到{cfg.missionid}");
                    }
                }
                else
                {
                    PatrolMissionItem.InitShow();
                }
            }
        }

        private async void MapUpdate()
        {
            RefreshShopBtn();

            manager.HasShowPoints.Clear();
            int lastX = manager.LastBattlePatroPoint.X;
            int lastY = manager.LastBattlePatroPoint.Y;
            //等待界面布局完成
            await 0.03f;
            Combat();
            explored.Clear();
            for (int x = 0; x < column; x++)
            {
                for (int y = 0; y < row; y++)
                {
                    expPloreItemList[x][y] = null;
                }
            }
            exploreCount = 0;
            for (int i = 0; i < manager.PatrolMap.Count; i++)
            {
                for (int j = 0; j < manager.PatrolMap[i].Count; j++)
                {

                    int xFront = manager.PatrolMap[i][j].X;
                    int yFront = manager.PatrolMap[i][j].Y;
                    if (j + 1 < manager.PatrolMap[i].Count)
                    {
                        int xRear = manager.PatrolMap[i][j + 1].X;
                        int yRear = manager.PatrolMap[i][j + 1].X;
                    }

                    ExploreItem exploreItemFront = patrolMapLocation[xFront].FirstOrDefault(s => s.y == yFront).exploreItem;
                    exploreItemFront.InitInfo(manager.PatrolMap[i][j]);
                    if (manager.PatrolMap[i][j].Explored == 1 && explored.FirstOrDefault(s => s.Location.X == manager.PatrolMap[i][j].X && s.Location.Y == manager.PatrolMap[i][j].Y) == null)
                    {
                        explored.Add(exploreItemFront);
                        ExploreItemState(exploreItemFront, true);
                    }
                    //获取可探索地图总量
                    if (expPloreItemList[exploreItemFront.Location.X][exploreItemFront.Location.Y] == null)
                    {
                        exploreCount++;
                        expPloreItemList[exploreItemFront.Location.X][exploreItemFront.Location.Y] = exploreItemFront;
                    }
                }
            }

            //LoadMap(manager.PlayerStatus.Location);

            Buff(manager.PlayerStatus.Status.ToList());
            ExploredDegree();
            ThePatrolData();


            if (lastX >= 0 && !(manager.PlayerStatus.Location.X == lastX && manager.PlayerStatus.Location.Y == lastY))//战斗出来移动旗帜和使棋子出现
            {
                for (int i = 0; i < explored.Count; i++)
                {
                    if (explored[i].Location.Equal(manager.PlayerStatus.Location))
                        continue;
                    LoadMap(explored[i].Location);
                }
                lastServerPatrolPoint.X = lastX;
                lastServerPatrolPoint.Y = lastY;
                MoveItem(expPloreItemList[lastServerPatrolPoint.X][lastServerPatrolPoint.Y].patrolPointItem, null, false);
                await 0.02f;
                OnMove(manager.PlayerStatus.Location);
                PatrolMissionItem.InitShow();
            }
            else
            {
                //显示已经探索过的地图
                if (manager.NeedDisplayInitEffect && PlayerPrefsUtils.GetString(IsShowPatrolStartAnimation) == null)
                {
                    PlayerPrefsUtils.SetString(IsShowPatrolStartAnimation, PlayerPrefsUtils.OneStr);
                    targetPosition = flag.transform.parent.InverseTransformPoint(expPloreItemList[manager.PlayerStatus.Location.X][manager.PlayerStatus.Location.Y].patrolPointItem.gameObject.transform.position);
                    flag.transform.localPosition = targetPosition;
                    ShowInitAnimation(() =>
                    {
                        for (int i = 0; i < explored.Count; i++)
                        {
                            LoadMap(explored[i].Location);
                        }
                        SetlastPatrolPoint();
                        StartMissionView();
                    });
                }
                else
                {
                    for (int i = 0; i < explored.Count; i++)
                    {
                        LoadMap(explored[i].Location);
                    }
                    SetlastPatrolPoint();
                    MoveItem(expPloreItemList[manager.PlayerStatus.Location.X][manager.PlayerStatus.Location.Y].patrolPointItem, null, false);
                    await 0.3f;
                    StartMissionView();
                }

            }
            manager.NeedDisplayInitEffect = false;
            manager.LastBattlePatroPoint.X = -1;
        }
        /// <summary>
        /// 加载map
        /// </summary>
        /// <param name="patroPoint"></param>
        private void LoadMap(PatrolPoint patroPoint)
        {
            int x = patroPoint.X;
            int y = patroPoint.Y;

            List<List<PatrolPoint>> patroPoints = new List<List<PatrolPoint>>();
            patroPoints = PatrolTools.MapMove(patroPoint);
            ExploreItem item = expPloreItemList[patroPoint.X][patroPoint.Y];
            if (item != null)
                item.UpdateExploreState();
            if (patroPoints != null)
            {
                foreach (var path in patroPoints)
                {
                    for (int i = 0; i < path.Count; i++)
                    {
                        if (i - 1 >= 0)
                        {
                            ExploreItem item1 = GetExploreItem(path[i - 1]);
                            ExploreItem item2 = GetExploreItem(path[i]);
                            if (item1 != null && item2 != null)
                            {
                                manager.HasShowPoints.Add(item2.Location);
                                ExploreItemState(item2, true);
                                Line(item1, item2);
                            }
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 播放显示点的出现动画
        /// </summary>
        public async ETTask PlayShowPoint(PatrolPoint patroPoint)
        {
            int x = patroPoint.X;
            int y = patroPoint.Y;

            List<List<PatrolPoint>> patroPoints = new List<List<PatrolPoint>>();

            patroPoints = PatrolTools.MapMove(patroPoint);
            ExploreItem item = expPloreItemList[patroPoint.X][patroPoint.Y];
            List<List<IPatrolAnimationPoint>> needShowPoints = new List<List<IPatrolAnimationPoint>>();
            if (item != null)
                item.UpdateExploreState();

            foreach (var path in patroPoints)
            {
                for (int i = 0; i < path.Count; i++)
                {
                    if (i - 1 >= 0)
                    {
                        ExploreItem item1 = GetExploreItem(path[i - 1]);
                        ExploreItem item2 = GetExploreItem(path[i]);
                        if (item1 != null && item2 != null)
                        {
                            bool isShow = item2.IsShow();
                            if (!isShow)//播放出现动画
                            {
                                needShowPoints.Add(new List<IPatrolAnimationPoint>());
                                LineItem lienItem = Line(item1, item2);
                                foreach (PatrolPointItem pointItem in lienItem.line.GetPoints(item2.gameObject.transform.position - item1.gameObject.transform.position))
                                {
                                    needShowPoints.Last().Add(pointItem);
                                }
                                needShowPoints.Last().Add(item2);
                                //ExploreItemState(item2, true);
                            }
                        }
                    }
                }
            }
            foreach (List<IPatrolAnimationPoint> list in needShowPoints)
            {
                foreach (IPatrolAnimationPoint it in list)
                {
                    if (it is ExploreItem exploreItem)
                    {
                        if (manager.IsAlwaysShow(((ExploreItem)it).Location))
                        {
                            continue;
                        }
                        manager.HasShowPoints.Add(exploreItem.Location);
                    }
                    it.HidePoint();
                }
            }
            if (needShowPoints.Count > 0)
            {
                for (int i = 0; i < needShowPoints.First().Count; i++)
                {
                    if (!GameDocument.Instance.UIManager.IsUIViewShowing<ThePatrolMapView>())
                        return;
                    await (showItemInterval * i);             
                    int j = 0;
                    foreach (List<IPatrolAnimationPoint> items in needShowPoints)
                    {
                        if (!GameDocument.Instance.UIManager.IsUIViewShowing<ThePatrolMapView>())
                            return;
                        j++;
                        items[i].ShowPoint();
                        if ((i + 1 == needShowPoints.First().Count) && (j == needShowPoints.Count))
                        {
                            if (items[i] is ExploreItem exploreItem)
                            {
                                if (manager.IsAlwaysShow(exploreItem.Location))
                                {
                                    exploreItem.SetShow(true);
                                    continue;
                                }
                            }
                            await items[i].PlayShowAnimation();

                        }
                        else
                        {
                            if (items[i] is ExploreItem exploreItem)
                            {
                                if (manager.IsAlwaysShow(((ExploreItem)items[i]).Location))
                                {
                                    exploreItem.SetShow(true);
                                    continue;
                                }
                            }
                            items[i].PlayShowAnimation();
                        }
                    }
                }
            }
        }
        public LineItem Line(ExploreItem item1, ExploreItem item2)
        {
            GameObject point1 = item1.gameObject;
            GameObject point2 = item2.gameObject;
            LineItem item = GetLineItem(point1, point2);
            if (item == null)
            {
                item = lines.FirstOrDefault((it) => !it.line.gameObject.activeSelf);
                if (item == null)//查找空闲的线 没有空闲的线，就生成
                {
                    item = new LineItem() { };
                    int index = item1.Location.Y > item2.Location.Y ? item2.Location.Y : item1.Location.Y;
                    PatrolLine patrolLine = CreateChildController<PatrolLine>("PatrolLine");
                    item.line = patrolLine;
                    DrawLineUtils.DrawLineByPrefab(point1.transform.position, point2.transform.position, lineParents[index].transform, item.line.gameObject);
                    lines.Add(item);
                }
                item.line.SetDir(point2.transform.position - point1.transform.position);
                item.point1 = point1;
                item.point2 = point2;
            }
            item.line.gameObject.SetActive(true);
            return item;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <returns></returns>
        public LineItem GetLineItem(GameObject point1, GameObject point2)
        {
            return lines.FirstOrDefault((it) => (it.point1 == point1 && it.point2 == point2) || (it.point1 == point2 && it.point2 == point1));
        }
        public ExploreItem GetExploreItem(PatrolPoint location)
        {
            ExploreItem item = expPloreItemList[location.X][location.Y];
            return item;

        }


        #endregion
        #region 探索触发
        /// <summary>
        /// 设置界面数值
        /// </summary>
        private void ThePatrolData()
        {
            if (manager.PatrolGreeddData(manager.GetGreedValue()) == null) { return; }
            getTreasure.text = $"{100 + (manager.PatrolGreeddData(manager.GetGreedValue()).earn + manager.RewardUp) / PropertyUtil.PROPERTY_PERSENT_RATE}%";
            lvl.text = $"{ manager.PatrolGreeddData(manager.GetGreedValue()).difficulty}%";
            int greedValueNum = manager.GetGreedValue();
            greedValue.text = greedValueNum.ToString();

            ui_tanlanzhi_01_Animation.gameObject.SetActiveEx(greedValueNum >= 100 && greedValueNum < 200);
            ui_tanlanzhi_02_Animation.gameObject.SetActiveEx(greedValueNum >= 200);
        }
        private void ExploreItemState(ExploreItem exploreItem, bool istrue)
        {
            exploreItem.SetShow(istrue);
        }
        /// <summary>
        /// 探索进度
        /// </summary>
        private void ExploredDegree()
        {
            float rate = (explored.Count - 1) / (float)(exploreCount - 1);
            exploreRate.text = (100 * rate).ToString("f2") + "%";
            ExploreSlider.value = (explored.Count - 1) / (float)(exploreCount - 1);
        }
        private void PatrolExplore(List<int> patrolBuffStatus)
        {
            Buff(patrolBuffStatus);
        }

        /// <summary>
        /// 战斗事件
        /// </summary>
        public void Combat()
        {
            if (manager.PlayerStatus.NowFailure == 1)
            {
                //不能复活时弹提示框
                if (manager.PlayerStatus.Failure > manager.PatrolConfig.reborntime)
                {
                    GameDocument.Instance.UIManager.ShowUI<ExploreFinishView>().ExploreFinish(ExploreOver.End);
                    return;
                }
                if (manager.PlayerStatus.FreeReborn <= 0)
                {//免费复活次数<=0时,需要购买时光卷轴
                    long number = 0;
                    var getItem = GameDocument.Instance.BagManager.GetItemByCfgId((int)ItemIDEnum.ScrollTime);
                    if (getItem != null)
                    {
                        number = getItem.Num;
                    }
                    if (number > 0)
                    {
                        GameDocument.Instance.UIManager.ShowUI<ExploreFinishView>().ExploreFinish(ExploreOver.UseScrollTime);
                    }
                    else
                    {
                        GameDocument.Instance.UIManager.ShowUI<ExploreFinishView>().ExploreFinish(ExploreOver.UseDiamond);
                    }
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<ExploreFinishView>().ExploreFinish(ExploreOver.FreeReborn);
                }
            }
        }

        /// <summary>
        /// Buff事件
        /// </summary>
        /// <param name="patrolBuffStatus"></param>
        private void LoadGetBuffView(PatrolSearchEvent patrolEvent, int patrolBuffStatus)
        {
            needFlyBuffs.Clear();
            needFlyBuffs.Add(patrolBuffStatus);
            needFlyPatrolEvent = patrolEvent;
            //PatrolAwardFlyView.InvokBuff(patrolEvent, new List<int> { patrolBuffStatus });
            //MessageBox.Invoke(manager.GetPatrolEventName((int)patrolEvent), buffDesc, MessageBox.MessageBoxStyleFlag.BTN_OK);
            ThePatrolData();
        }
        /// <summary>
        /// 设置界面显示buff数据
        /// </summary>
        /// <param name="buffDesc"></param>
        public void Buff(List<int> patrolBuffStatus)
        {
            buffItemList.Clear();
            foreach (var item in patrolBuffStatus)
            {
                buffItemList.Add(item);
            }
        }

        /// <summary>
        /// 奖励事件，显示奖励
        /// </summary>
        /// <param name="rewardList"></param>
        private void PatrolTreasure()
        {
            ThePatrolData();
        }

        bool isNeedPlayKeyAnimation = false;
        bool isNeedShowShop = false;
        private void OnPatrolTrigger(PatrolPoint patrolPoint)
        {
            if (patrolPoint.MapEnum == PatrolMapEnum.BossKey)
            {
                //需要播放动画
                isNeedPlayKeyAnimation = true;
            }
            else if (patrolPoint.MapEnum == PatrolMapEnum.TravelingSalesman)
            {
                isNeedShowShop = true;
            }

        }
        /// <summary>
        /// 播放boss钥匙动画
        /// </summary>
        public void PlayBossKeyAnimation(ExploreItem exploreItem)
        {
            ExploreItem bossItem = null;
            foreach (var array in expPloreItemList)
            {
                foreach (var it in array)
                {
                    if (it == null)
                        continue;
                    if (it.type == PatrolMapEnum.Boss)
                    {
                        bossItem = it;
                    }
                }
            }
            if (bossItem == null)
                return;
            needShowList.Clear();

            needShowList.Add(bossItem);
            controlMask.gameObject.SetActive(true);//镜头动画中禁用操作
            MoveCamera(async () =>
            {
                await bossItem.PlayBossKeyAnimation();
                if (bossItem != null)
                {
                    needShowList.Clear();
                    needShowList.Add(exploreItem);
                    MoveCamera(null);
                }
            });
        }


        public void PlaySaleManAnimation()
        {
            shopAnimation.gameObject.SetActive(true);
            shopAnimation.Play();
        }
        #endregion


        /// <summary>
        /// ui池子
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        /// <returns></returns>
        private string OnGetPrefabName(Type type, object parameter)
        {
            if (type == typeof(PatrolContentPoint))
            {
                return AssetList.PatrolContentPoint;
            }
            else if (type == typeof(PatrolBossItem))
            {
                return AssetList.PatrolBossItem;
            }
            else if (type == typeof(PatrolStartlItem))
            {
                return AssetList.PatrolStartlItem;
            }
            else if (type == typeof(PatrolTreasureChestItem))
            {
                return AssetList.PatrolTreasureChestItem;
            }
            else if (type == typeof(PatrolNormalItem))
            {
                return AssetList.PatrolNormalItem;
            }
            return string.Empty;
        }

        public void RevertUI()
        {
            GameDocument.Instance.PatrolManager.ReqPatrolMissionSwitch(false);
        }
    }

    public class ExploreItemData
    {
        public int y;
        public ExploreItem exploreItem;

        public ExploreItemData(int locationY, ExploreItem exploreItems)
        {
            y = locationY;
            exploreItem = exploreItems;
        }
    }
}