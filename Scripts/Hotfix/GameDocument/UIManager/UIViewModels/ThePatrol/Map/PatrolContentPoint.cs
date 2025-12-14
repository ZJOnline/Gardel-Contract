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
using DG.Tweening;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class PatrolContentPoint : UIControllerBase,IHeedCallUI
    {
        /// <summary>
        /// 格子
        /// </summary>
        [UIFieldInit("explore")]
        public UnityEngine.GameObject grid;
        /// <summary>
        /// icon加载器
        /// </summary>
        [UIFieldInit("loader")]
        public ETHotfix.PatrolIconItemLoader loader;
        /// <summary>
        /// 点主要用来播放动画
        /// </summary>
        [UIFieldInit("patrolPointItem")]
        public ETHotfix.PatrolPointItem patrolPointItem;
        [UIFieldInit("PatrolContentPoint")]
        public ButtonEx PatrolContentPoint_ButtonEx;
        [UIFieldInit("PatrolContentPoint")]
        public SimpleRaycast PatrolContentPoint_SimpleRaycast;


        ExploreItem exploreItem;
        //事件类型
        public PatrolMapEnum type;
        //位置
        public PatrolPoint Location;

        private PatrolManager manager;
        private EndlessSpireManager endlessSprireManager;

        private float time;
        private PatrolPoint savePoint;
        public System.Action ClickAction;
        bool canClick = true;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            endlessSprireManager = GameDocument.Instance.EndlessSpireManager;
            PatrolContentPoint_ButtonEx.onClick.Add(() =>
            {
                ClickAction?.Invoke();
            });
        }
        public void SetExploreItem(ExploreItem item)
        {
            this.exploreItem = item;
            patrolPointItem.exploreItem = exploreItem;
        }
        public void Rest()
        {
            grid.gameObject.SetActive(false);
            canClick = false;
            PatrolContentPoint_ButtonEx.enabled = false;
            loader.Hide();
            Location = null;
        }
        protected override void OnHide()
        {
            Rest();
        }
        protected override void OnShow()
        {
            UpdateIconLoader();
        }
        /// <summary>
        /// 初始化总会显示的点
        /// </summary>
        /// <param name="point"></param>
        public void InitAlaysShowPoint(PatrolPoint point)
        {
            Show();
            type = point.MapEnum;
            Location = point;
            grid.gameObject.SetActive(true);
            canClick = false;
            PatrolContentPoint_ButtonEx.enabled = false;
            loader.SetData(point);
        }
        /// <summary>
        /// 初始化起始点
        /// </summary>
        /// <param name="point"></param>
        public void InitStartPoint(PatrolPoint point)
        {
            Show();
            type = point.MapEnum;
            Location = point;
            grid.gameObject.SetActive(true);
            PatrolContentPoint_ButtonEx.enabled = false;
            loader.SetData(point);
            canClick = false;
        }
        /// <summary>
        /// 已经探索过
        /// </summary>
        public void UpdateExploreState()
        {
            if (Location == null)
                return;

            if (type == PatrolMapEnum.Path)
            {
                loader.Hide();
            }
            else
            {
                if (Location.Explored == 0)
                {
                    loader.SetData(Location);
                }
                else
                {
                    loader.Hide();
                }
            }
        }
        public void SetShow(bool istrue, bool playAnimation = false)
        {
            if (type == PatrolMapEnum.Path)
            {
                loader.Hide();
            }
            else
            {
                grid.gameObject.SetActive(istrue);
                canClick = istrue;
                PatrolContentPoint_ButtonEx.enabled = istrue;
                UpdateIconLoader();
            }
        }
        Vector3 initAnimationScale = new Vector3(0.5f, 0.5f, 0.5f);
        float initAnimationDuration = 0.5f;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PatrolAwardFlyViewOnePoint };

        public IPointerClickHandler InterableUI => PatrolContentPoint_ButtonEx;

        public void PlayShow(System.Action onfinsh)
        {
            gameObject.transform.localScale = initAnimationScale;
            gameObject.transform.DOScale(Vector3.one, initAnimationDuration).OnCompleteEx(onfinsh);
        }

        public void PlayMoveAnimation()
        {
            patrolPointItem.PlayMoveAnimation();
        }

        public async ETTask PlayShowAnimation()
        {
            grid.gameObject.SetActive(true);
            UpdateIconLoader();
            await patrolPointItem.PlayShowAnimation();
            PatrolContentPoint_ButtonEx.enabled = true;
            loader.SetArriveActive(true);
        }


        public void RecoveryCommItem()
        {
            if (Location != null)
            {
                ShowPoint(Location);
            }
        }
        public void UpdateIconLoader()
        {
            if (Location == null)
            {
                loader.Hide();
            }
            else
            {
                if (Location.Explored == 1)
                {
                    loader.Hide();
                }
                else
                {
                    if (manager.IsAlwaysShow(Location))
                    {
                        loader.Show();
                        loader.SetArriveActive(true);
                    }
                    else
                    {
                        if (manager.HasShowPoints.Contains(Location))
                        {
                            loader.SetData(Location);
                        }
                        else
                        {
                            loader.Hide();
                        }
                    }
                }

            }
        }
        public void ShowPoint(PatrolPoint point)
        {
            type = point.MapEnum;
            Location = point;
            bool isStartPoint = Location.Equal(manager.PatrolMap[0][0]);
            if (isStartPoint)
            {
                grid.gameObject.SetActive(true);
                PatrolContentPoint_ButtonEx.enabled = false;
                canClick = false;
            }
            else if (type == PatrolMapEnum.Path)
            {
                grid.gameObject.SetActive(false);
            }
            else
            {
                grid.gameObject.SetActive(true);
            }
            UpdateIconLoader();
        }

        public async ETTask PlayBossKeyAnimation()
        {
            if (loader.PatrolIcon is PatrolBossItem bossItem) {
                 await bossItem.PlayDisappearCover();
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PatrolAwardFlyViewOnePoint)
            {
                return loader.pointData!=null&& loader.pointData.Explored==0 &&GameDocument.Instance.PatrolManager.HasShowPoints.Contains(loader.pointData);
            }
            return false;
        }
    }
}