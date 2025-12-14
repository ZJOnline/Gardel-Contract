using System;
using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ETHotfix
{
    [UIViewModel("StarrySkyTreasureView", EnumUIType.Window)]
    public partial class StarrySkyTreasureView : UIViewModelBase
    {
        private StarrySkyTreasureManager mgr=>GameDocument.Instance.StarrySkyTreasureManager;

        private RewardView consumeItem;
        private List<GameObject> lines = new List<GameObject>();
        private List<StarrySkyTreasureViewPoint> points = new List<StarrySkyTreasureViewPoint>();
        
        private Array poolColorEnumArr = Enum.GetValues(typeof(ENUMStarTreasureRewardPoolColor));

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.AddListener(Hide);
            Btn_Star_ButtonEx.onClick.AddListener(OnClickStar);
            Btn_Select_ButtonEx.onClick.AddListener(OnClickSelect);
            RecordBtn_ButtonEx.onClick.AddListener(OnClickRecord);
            queryBtn_ButtonEx.onClick.AddListener(OnClickHelp);
            
            RewardPoint.gameObject.SetActiveEx(false);
            ShownLine.gameObject.SetActiveEx(false);
            // mgr.OnStarTreasureRecord += OnStarTreasureRecord;
        }

        private void OnClickHelp()
        {
            GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(mgr.CurActivity.ActivityDetails);
        }
        
        private float GetAngle(Vector3 startPos, Vector3 endPos)
        {
            Vector3 dir = endPos - startPos;
            float angle = Vector3.Angle(Vector3.right, dir);
            Vector3 cross = Vector3.Cross(Vector3.right, dir);
            float dirF = cross.z > 0 ? 1 : -1;
            angle = angle * dirF;
            return angle;
        }

        private void InitShownLine()
        {
            if (lines.Count > 0)
            {
                return;
            }
            
            for (int i = 0; i < mgr.ShownRewardCount-1; i++)
            {
                var startTf = ShownRewardPool.transform.GetChild(i) as RectTransform;
                var endTf = ShownRewardPool.transform.GetChild(i + 1) as RectTransform;
                var targetDir = endTf.localPosition - startTf.localPosition;

                var go = GameObject.Instantiate(ShownLine.gameObject, ShownLine.transform.parent, false);
                go.SetActiveEx(true);
                go.transform.localPosition = startTf.localPosition;
                var rectTransform = go.transform as RectTransform;
                rectTransform.eulerAngles = new Vector3(0, 0, GetAngle(startTf.localPosition, endTf.localPosition));
                var length = Mathf.Abs(targetDir.magnitude);
                rectTransform.SetRectTransWidthSize(length);
                lines.Add(go);
            }
        }
        
        private void InitRewardPoint()
        {
            if (points.Count > 0)
            {
                return;
            }
            
            for (int i = 0; i < mgr.ShownRewardCount; i++)
            {
                var tf = ShownRewardPool.transform.GetChild(i);
                var go = GameObject.Instantiate(RewardPoint.gameObject, tf, false);
                var ctrl = go.GetController<StarrySkyTreasureViewPoint>(this);
                ctrl.gameObject.transform.localPosition = Vector3.zero;
                ctrl.gameObject.SetActiveEx(true);
                points.Add(ctrl);
            }
        }

        private ENUMStarTreasureRewardPoolColor RandomPoolColor()
        {
            var r = Random.Range(2, poolColorEnumArr.Length - 1);
            return (ENUMStarTreasureRewardPoolColor)poolColorEnumArr.GetValue(r);
        }
        
        private void ShownReward()
        {
            InitRewardPoint();
            InitShownLine();
            
            for (int i = 0; i < points.Count; i++)
            {
                if (mgr.IsChooseAllFull())
                {
                    var item = mgr.StarTreasureInfo.ChooseItems[i];
                    points[i].SetData(item);
                }
                else
                {
                    var item = new StarTreasureChooseItem();
                    item.PoolColor = RandomPoolColor();
                    points[i].SetData(item);
                    
                }
            }
        }

        private void RefreshBagItem()
        {
            var bagItemNum = GameDocument.Instance.BagManager.GetItemNumber(mgr.StarTreasureInfo.StarTreasureInfo.CostItem.Id);
            StarValText.text = consumeItem.Name + ":" + bagItemNum;            
        }

        private void SetCurrentConsumeBar()
        {
            var cost = mgr.StarTreasureInfo.StarTreasureInfo.CostItem;
            var count = mgr.CurrentCostCount();
            consumeBar_ConsumeBar.gameObject.SetActiveEx(count > 0);
            
            if (count > 0)
            {
                consumeBar_ConsumeBar.SetInfo((int) cost.RewardType, cost.Id, count);
            }
        }
        private void OnStarTreasureInfo()
        {
            if (consumeItem == null)
            {
                consumeItem = new RewardView(mgr.StarTreasureInfo.StarTreasureInfo.CostItem);
            }

            ActTimeText.text = GameDocument.Instance.StrLib[2483].Format(mgr.CurActivity.GetEndTimeStr());
            // PoolItem_UIControlPool.UpdateList<StarTreasureChooseItem,StarrySkyTreasureViewShowItem>(mgr.StarTreasureInfo.ChooseItems);
            RefreshBagItem();
            ShownReward();
            SetCurrentConsumeBar();
            // Btn_Select_ButtonEx.interactable = mgr.StarTreasureInfo.ChooseItems.Count == 0;
        }

        private void OnDarwStarTreasure()
        {
            points[mgr.CurrentDrawChooseIndex].PlayWinVFX();
            Timer_DelayAction(1.2f, () =>
            {
                OnStarTreasureInfo();
                Reward reward = mgr.GetReward(mgr.CurrentDrawChooseIndex);
                CommGetView.Invoke(new List<Reward>(){reward});
            });
            // mgr.ReqStarTreasure();
        }
        
        private void OnBagUpdate()
        {
            RefreshBagItem();
        }
        
        private void OnClickRecord()
        {
            GameDocument.Instance.UIManager.ShowUI<StarrySkyRecordView>();
        }
        
        private void OnClickSelect()
        {
            if (mgr.StarTreasureInfo.ChooseItems.Count > 0)
            {
                TipsView.ShowTipsView(5004059);
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<StarrySkyRewardView>();
        }

        private void OnClickStar()
        {
            var count = mgr.CurrentCostCount();

            if (count == -1)
            {
                return;
            }
            
            for (int i = 0; i < points.Count; i++)
            {
                points[i].TryPlayDraw();
            }

            Timer_DelayAction(1, () => mgr.ReqDarwStarTreasure());
        }

        protected override void OnShow()
        {
            mgr.OnStarTreasureInfo += OnStarTreasureInfo;
            mgr.OnDarwStarTreasure += OnDarwStarTreasure;
            GameDocument.Instance.BagManager.OnBagUpdate += OnBagUpdate;
            
            OnStarTreasureInfo();            
        }

        protected override void OnHide()
        {
            mgr.OnStarTreasureInfo -= OnStarTreasureInfo;
            mgr.OnDarwStarTreasure -= OnDarwStarTreasure;
            // mgr.OnStarTreasureRecord += OnStarTreasureRecord;
            GameDocument.Instance.BagManager.OnBagUpdate -= OnBagUpdate;
        }
    }
}