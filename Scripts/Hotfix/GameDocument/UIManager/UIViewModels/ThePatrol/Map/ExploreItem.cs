using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System.Linq;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using DG.Tweening;
using System;

namespace ETHotfix
{
    public class ExploreItem : UIControllerBase, IPatrolAnimationPoint, IPoolLoader
    {

        PatrolContentPoint patrolContentPoint;

        //事件类型
        public PatrolMapEnum type;
        //位置
        public PatrolPoint Location;

        public bool isCurrent = false;
        private PatrolManager manager;
        private EndlessSpireManager endlessSprireManager;

        private float time;
        private PatrolPoint savePoint;
        public System.Action<ExploreItem> ClickAction;
        public bool isStart = false;
        protected override void OnAwake()
        {
            ThePatrolMapView view = GameDocument.Instance.UIManager.GetUIViewModel<ThePatrolMapView>();
            if (view != null)
                poolItem = view.UIPoolItem;
            manager = GameDocument.Instance.PatrolManager;
            endlessSprireManager = GameDocument.Instance.EndlessSpireManager;
        }
        protected override void OnShow()
        {
            RecoveryCommItem();
        }
        public void Rest()
        {
            Location = null;
            isCurrent = false;
        }
        protected override void OnHide()
        {
            Rest();
            HardReleaseItems();
        }
        public void InitInfo(PatrolPoint point)
        {
            HardReleaseItems();
            type = point.MapEnum;
            Location = point;
            gameObject.name = "(" + point.X + "" + point.Y + ")";
            isShow = false;
            if (type != PatrolMapEnum.Path)
            {
                isStart = point.Equal(manager.PatrolMap[0][0]);
                if (isStart)
                {
                    if (patrolContentPoint == null)
                    {
                        LoadItem();
                    }
                    patrolContentPoint.InitStartPoint(point);
                }
                else if (manager.IsAlwaysShow(point))
                {
                    if (patrolContentPoint == null)
                    {
                        LoadItem();
                    }
                    patrolContentPoint.InitAlaysShowPoint(point);
                }
            }


        }

        public void LoadItem()
        {
            HardReleaseItems();
            patrolContentPoint = poolItem.CreateItem<PatrolContentPoint>(this, gameObject.transform);
            patrolContentPoint.ClickAction = OnClick;
            patrolContentPoint.SetExploreItem(this);
        }
        private void OnClick()
        {
            if (!manager.IsClearance)//界面能够
            {
                savePoint = Location;
                if (!isCurrent)
                {
                    ClickAction?.Invoke(this);
                }
            }
        }

        /// <summary>
        /// 已经探索过
        /// </summary>
        public void UpdateExploreState()
        {
            patrolContentPoint?.UpdateExploreState();
        }
        public void SetShow(bool istrue, bool playAnimation = false)
        {
            isShow = istrue;
            if (isShow)
            {
                if (patrolContentPoint == null)
                {
                    LoadItem();
                }
                patrolContentPoint?.Show();
                patrolContentPoint?.ShowPoint(Location);
            }
            else
            {
                HardReleaseItems();
            }
            patrolContentPoint?.SetShow(istrue, playAnimation);
        }
        public bool IsShow()
        {
            return isShow;
        }
        private bool isShow = false;
        public async void TriggerEvent()
        {
            if (Location.Explored == 0)
            {
                switch (type)
                {
                    case Proto.PatrolMapEnum.Start:
                        await manager.PatrolPointChange(Location);
                        break;
                    case Proto.PatrolMapEnum.Treasure:
                        List<int> treasureGreedConfig = manager.GetTreasureGreedConfig(Location.TreasureGreedConfig);
                        {
                            int greedValue = manager.GetGreedValue();
                            if (treasureGreedConfig[0] == -1 || greedValue >= treasureGreedConfig[0] && greedValue <= treasureGreedConfig[1])
                            {
                                await manager.PatrolTreasure(Location, false);
                            }
                            else
                            {

                                var consume = GameDocument.Instance.GameConfig.resopeningtreasure;
                                MessageBox.Invoke(GameDocument.Instance.StrLib[1606], string.Format(GameDocument.Instance.StrLib[1605], treasureGreedConfig[0], treasureGreedConfig[1]), MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, new RewardView(consume), async (isOk) =>
                                {
                                    if (isOk == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                    {
                                        if (ResUtil.TryUseResNotShowTip(consume))
                                        {
                                            await manager.PatrolTreasure(Location, true);
                                        }
                                    }
                                }, GameDocument.Instance.StrLib[1607]);
                            }
                        }
                        break;
                    case Proto.PatrolMapEnum.Explore:
                        GameDocument.Instance.UIManager.ShowUI<ExploreEventView>().LoadExploreEventViewData(Location);
                        break;
                    case Proto.PatrolMapEnum.Bastard:
                        GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetPatrolData(type, Location.FightMakeId, Location.X.ToString(), Location.Y.ToString());
                        break;
                    case Proto.PatrolMapEnum.Boss:
                        if (manager.PlayerStatus.ObtainBossKey)
                        {
                            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetPatrolData(type, Location.FightMakeId, Location.X.ToString(), Location.Y.ToString());
                        }
                        else
                        {
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[1610]);
                        }
                        break;
                    case PatrolMapEnum.Chamber:
                        var view = GameDocument.Instance.UIManager.ShowUI<PatrolGetPetView>(); 
                        view.SetPetInfos(Location, Location.PetList, manager.Chamber);
                        view.ClickSureCallback = (eventIdx) =>
                        {
                            manager.RequestPatrolChamber(Location, eventIdx);
                        };
                        break;
                    case PatrolMapEnum.TravelingSalesman:
                        if (Location != null)//关闭商店窗口时播放移动动画触发事件同时播放飞入动画
                            manager.PatrolTrigger(Location);
                        break;
                    case PatrolMapEnum.BossKey:
                        manager.PatrolTrigger(Location);
                        break;
                    default:
                        Debug.LogError("未处理的类型："+ type);
                        break;
                }
            }
        }
        private void TaskSucceed()
        {
        }
        public void SetCurrentPoint(bool istrue)
        {
            isCurrent = istrue;
        }
        Vector3 initAnimationScale = new Vector3(0.5f, 0.5f, 0.5f);
        float initAnimationDuration = 0.5f;
        private UIPoolItem poolItem;
        public PatrolPointItem patrolPointItem => patrolContentPoint?.patrolPointItem;

        //public void PlayShow(System.Action onfinsh)
        //{
        //    gameObject.transform.localScale = initAnimationScale;
        //    gameObject.transform.DOScale(Vector3.one, initAnimationDuration).OnCompleteEx(onfinsh);
        //}

        public void PlayMoveAnimation()
        {
            patrolContentPoint?.PlayMoveAnimation();
        }

        public async ETTask PlayShowAnimation()
        {
            if (patrolContentPoint != null)
                await patrolContentPoint.PlayShowAnimation();
        }
        public async ETTask PlayBossKeyAnimation()
        {
            if (patrolContentPoint != null)
                await patrolContentPoint.PlayBossKeyAnimation();
        }
        public void HidePoint()
        {
            isShow = false;
            HardReleaseItems();
        }

        public void ShowPoint()
        {
            if (patrolContentPoint == null)
            {
                LoadItem();
            }
            patrolContentPoint?.Show();
            patrolContentPoint?.ShowPoint(Location);
            isShow = true;
        }

        public void RecoveryCommItem()
        {
            patrolContentPoint?.RecoveryCommItem();
        }
        //没时间做暂时不回收
        public void HardReleaseItems()
        {
            patrolContentPoint?.Hide();
            //if (gameObject.gameObject.transform.childCount > 0)
            //    poolItem.ReleaseChildren(gameObject.transform, this);
            //patrolContentPoint = null;
        }
    }

    public enum Patrol
    {
        Combat,
        Explore,
        Award,
        Null
    }
}