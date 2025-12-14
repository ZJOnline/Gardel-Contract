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

namespace ETHotfix
{
    [UIViewModel("PatrolAwardFlyView", EnumUIType.Window)]
    public partial class PatrolAwardFlyView : UIViewModelBase/*,IUIUpdator*/
    {
        public override bool Topmonst => true;
        List<RewardView> rewardViews = new List<RewardView>();
        float delayTime = 0.35f;
        UnityEngine.Transform resItemTransParent;
        private List<PatrolAwardGetItem> activateList = new List<PatrolAwardGetItem>();
        public static PatrolAwardFlyView Ins;
        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            Mask.Visible = false;
            resItemTransParent = resItemParent.transform;
        }
        protected override void OnShow()
        {
            foreach (var it in ResGetItems_PatrolAwardGetItem)
            {
                it.Hide();
            }
        }
        public static void Open()
        {
            if (Ins != null)
            {
                Ins.Show();
            }
            else
            {
                Ins = GameDocument.Instance.UIManager.ShowUI<PatrolAwardFlyView>();
            }
        }
        public static void Close()
        {
            if (Ins != null)
            {
                Ins.Hide();
            }
        }
        protected override void OnDispose()
        {
            base.OnDispose();
            Ins = null;
        }
        /// <summary>
        /// buff
        /// </summary>
        /// <param name="patrolSearchEvent"></param>
        /// <param name="rewards"></param>
        public static void InvokBuff(PatrolSearchEvent patrolSearchEvent, List<int> rewards)
        {
            if (rewards == null || rewards.Count == 0) return;

            List<int> rewardList = new List<int>();
            foreach (var item in rewards)
            {
                rewardList.Add(item);
            }
            if (Ins != null)
            {
                Ins.StartBuffAnimation(patrolSearchEvent, rewardList);
            }
        }

        /// <summary>
        /// 获得buff动画飞向指定坐标
        /// </summary>
        /// <param name="from">世界坐标</param>
        /// <param name="to">世界坐标</param>
        /// <param name="buffIds"></param>
        public static void InvokBuff(Vector3 from, Vector3 to, List<int> buffIds)
        {
            if (buffIds == null || buffIds.Count == 0) return;
            
            if (Ins != null)
            {
                Ins.StartBuffAnimation(new List<Vector3>() {from}, new List<Vector3>() {to}, buffIds);
            }
        }
        public static void InvokBuff(List<Vector3> froms, Vector3 to, List<int> buffIds)
        {
            if (buffIds == null || buffIds.Count == 0) return;
            
            if (Ins != null)
            {
                Ins.StartBuffAnimation(froms, new List<Vector3>() {to}, buffIds);
            }
        }        
        private async void StartBuffAnimation(List<Vector3> froms, List<Vector3> tos, List<int> buffIds)
        {
            AudioManager.PlaySound(8);
            foreach (var item in activateList)
            {
                item.Hide();
                item.StopAnimation();
            }
            activateList.Clear();
            for (int i = 0; i < buffIds.Count; i++)
            {
                if (i >= buffIds.Count)
                {
                    ResGetItems_PatrolAwardGetItem.Add(CreateChildController<PatrolAwardGetItem>("PatrolAwardGetItem", resItemTransParent));
                }
                ResGetItems_PatrolAwardGetItem[i].SetBuffInfo(buffIds[i]);
                ResGetItems_PatrolAwardGetItem[i].transform.SetSiblingIndex(buffIds.Count - i - 1);
                ResGetItems_PatrolAwardGetItem[i].Show();
                Vector3 from = i < froms.Count ? froms[i] : froms[0];
                Vector3 to = i < tos.Count ? tos[i] : tos[0];
                ResGetItems_PatrolAwardGetItem[i].MoveTo(from, to);
                ResGetItems_PatrolAwardGetItem[i].MoveEnd = (it) =>
                {
                    FlyEnd?.Invoke(it);
                };
                activateList.Add(ResGetItems_PatrolAwardGetItem[i]);
                await delayTime;
            }                 
        }
        private async void StartBuffAnimation(Vector3 from, Vector3 to, List<int> buffIds)
        {
            StartBuffAnimation(new List<Vector3>() {from}, new List<Vector3>() {to}, buffIds);
        }
        public async void StartBuffAnimation(PatrolSearchEvent patrolSearchEvent, List<int> patrolBuffData)
        {
            StartBuffAnimation(bufffPosList[(int) patrolSearchEvent].transform.position, buffEndtPos.transform.position,
                patrolBuffData);
        }


        /// <summary>
        /// 奖励
        /// </summary>
        /// <param name="rewards"></param>
        public static void InvokReward(List<Reward> rewards)
        {
            if (rewards == null || rewards.Count == 0 || Ins == null) return;
            
            InvokReward(Ins.awardStartPos.transform.position, Ins.awardEndtPos.transform.position, rewards);
        }

        public static void InvokReward(Vector3 from, Vector3 to, List<Reward> rewards)
        {
            if (rewards == null || rewards.Count == 0 || Ins == null) return;

            List<RewardView> rewardList = new List<RewardView>();
            foreach (var item in rewards)
            {
                var rewardView = new RewardView(item);
                rewardList.Add(rewardView);
            }
            if (Ins != null)
            {
                Ins.StarAwardtAnimation(from, to,rewardList);
            }            
        }
        public async void StarAwardtAnimation(Vector3 from,Vector3 to,List<RewardView> rewardViews)
        {
            if (UIState != EnumViewState.Shown)
            {
                return;
            }
            AudioManager.PlaySound(8);
            this.rewardViews = rewardViews;
            foreach (var item in activateList)
            {
                item.Hide();
                item.StopAnimation();
            }
            activateList.Clear();
            for (int i = 0; i < rewardViews.Count; i++)
            {
                if (i >= rewardViews.Count)
                {
                    ResGetItems_PatrolAwardGetItem.Add(CreateChildController<PatrolAwardGetItem>("PatrolAwardGetItem", resItemTransParent));
                }
                ResGetItems_PatrolAwardGetItem[i].SetAwardInfo(rewardViews[i]);
                ResGetItems_PatrolAwardGetItem[i].transform.SetSiblingIndex(rewardViews.Count - i - 1);
                ResGetItems_PatrolAwardGetItem[i].Show();
                ResGetItems_PatrolAwardGetItem[i].MoveTo(from,to);
                ResGetItems_PatrolAwardGetItem[i].MoveEnd = (it) =>
                {
                    FlyEnd?.Invoke(it);
                };
                activateList.Add(ResGetItems_PatrolAwardGetItem[i]);
                await delayTime;
            }
        }

        /// <summary>
        /// 宠物
        /// </summary>
        /// <param name="rewards"></param>
        public static void InvokPet(List<PetInfo> rewards)
        {
            if (rewards == null || rewards.Count == 0 || Ins == null) return;
            InvokPet(Ins.awardStartPos.transform.position, Ins.petEndtPos.transform.position, rewards);
        }

        public static void InvokPet(Vector3 from, Vector3 to, List<PetInfo> rewards)
        {
            if (rewards == null || rewards.Count == 0 || Ins == null) return;

            List<RewardView> rewardList = new List<RewardView>();
            foreach (var item in rewards)
            {
                var rewardView = new RewardView(RewardTypeEnum.RtePet, item.PetConfig.petid, 1);
                rewardView.ExtraParameter = item;
                rewardList.Add(rewardView);
            }
            if (Ins != null)
            {
                Ins.StarPetAnimation(from,to,rewardList);
            }
        }
        
        public static System.Action<PatrolFlyType> FlyEnd;
        public async void StarPetAnimation(Vector3 from,Vector3 to, List<RewardView> rewardViews)
        {
            AudioManager.PlaySound(8);
            this.rewardViews = rewardViews;
            foreach (var item in activateList)
            {
                item.Hide();
                item.StopAnimation();
            }
            activateList.Clear();
            for (int i = 0; i < rewardViews.Count; i++)
            {
                if (i >= rewardViews.Count)
                {
                    ResGetItems_PatrolAwardGetItem.Add(CreateChildController<PatrolAwardGetItem>("PatrolAwardGetItem", resItemTransParent));
                }
                ResGetItems_PatrolAwardGetItem[i].SetPetInfo(rewardViews[i]);
                ResGetItems_PatrolAwardGetItem[i].transform.SetSiblingIndex(rewardViews.Count - i - 1);
                ResGetItems_PatrolAwardGetItem[i].Show();
                ResGetItems_PatrolAwardGetItem[i].MoveTo(from, to);
                if (i == (rewardViews.Count - 1))
                {
                    ResGetItems_PatrolAwardGetItem[i].MoveEnd = (it) =>
                    {
                        FlyEnd?.Invoke(it);
                    };
                }
                activateList.Add(ResGetItems_PatrolAwardGetItem[i]);
                await delayTime;
            }

        }

        public void OnUpdate()
        {
            //if (Input.GetKeyUp(KeyCode.A))
            //{
            //    StarAwardtAnimation(rewardViews);
            //}
            //if (Input.GetKeyUp(KeyCode.S))
            //{
            //    InvokPet(GameDocument.Instance.PetViewManager.PetDataInfo);
            //    Debug.LogError("ssss");
            //}
        }


    }
}