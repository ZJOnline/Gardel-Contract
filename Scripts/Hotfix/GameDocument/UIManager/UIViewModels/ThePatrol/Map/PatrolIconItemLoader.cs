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

namespace ETHotfix
{
    public partial class PatrolIconItemLoader : UIControllerBase, IPatrolIcon, IPoolLoader
    {
        [UIFieldInit("target")]
        public Transform target;


        public IPatrolIcon PatrolIcon { private set; get; }

        private PatrolManager manager;
        UIPoolItem poolItem;
        public PatrolPoint pointData;


        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            ThePatrolMapView view = GameDocument.Instance.UIManager.GetUIViewModel<ThePatrolMapView>();
            if (view != null)
                poolItem = view.UIPoolItem;
        }
        protected override void OnShow()
        {
            RecoveryCommItem();
        }
        protected override void OnHide()
        {
            HardReleaseItems();
        }
        public void RecoveryCommItem()
        {
            if (PatrolIcon != null && pointData != null)
            {
                PatrolIcon.SetData(pointData);
            }
        }
        public void SetData(PatrolPoint point)
        {
            if (point.MapEnum == PatrolMapEnum.Path)
                return;
            HardReleaseItems();
            pointData = point;
            bool isStart = point.Equal(manager.PatrolMap[0][0]);
            if (isStart)
            {
                PatrolIcon = poolItem.CreateItem<PatrolStartlItem>(this, target.transform);
            }
            else
            {
                switch (point.MapEnum)
                {
                    case PatrolMapEnum.Boss:
                        PatrolIcon = poolItem.CreateItem<PatrolBossItem>(this, target);
                        break;
                    case PatrolMapEnum.Treasure:
                        PatrolIcon = poolItem.CreateItem<PatrolTreasureChestItem>(this, target);
                        break;
                    default:
                        PatrolIcon = poolItem.CreateItem<PatrolNormalItem>(this, target);
                        break;
                }
            }
            PatrolIcon.SetData(point);
            Show();
        }

        public void HardReleaseItems()
        {
            pointData = null;
            PatrolIcon = null;
            poolItem.ReleaseChildren(target, this);
        }

        public void SetArriveActive(bool isActivie)
        {
               PatrolIcon?.SetArriveActive(isActivie);
        }
    }
}