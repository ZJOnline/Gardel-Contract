using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.GameManager.CumuSignInManager;
using System;

namespace ETHotfix
{
    public class ActivityCumuSignIn : UIControllerBase
    {
        [UIFieldInit("CountValue")]
        public UnityEngine.UI.Text CountValue_Text;
        [UIFieldInit("CountValue")]
        public UnityEngine.UI.ContentSizeFitter CountValue_ContentSizeFitter;
        [UIFieldInit("CountValue")]
        public Coffee.UIExtensions.UIGradient CountValue_UIGradient;
        [UIFieldInit("content")]
        public UnityEngine.UI.GridLayoutGroup content_GridLayoutGroup;
        [UIFieldInit("content")]
        public ETHotfix.UIControlPool content_UIControlPool;
        [UIFieldInit("content")]
        public UnityEngine.UI.ContentSizeFitter content_ContentSizeFitter;
        DelayFrameTask frameTask;
        System.Collections.Generic.List<SignItem> signList;
        int taskNumEachFrame = 7;
        protected override void OnAwake()
        {
            frameTask = new DelayFrameTask(0, 0, taskNumEachFrame, OnGetMinMaxIndex, OnDotask);
            frameTask.FinshAction += FrameTask_FinshAction;
        }

        private void ReqBeginClaim()
        {
            GameDocument.Instance.CumuSignInManager.BeginClaim();
        }

        private void FrameTask_FinshAction()
        {
            ReqBeginClaim();
        }

        private Vector2Int OnGetMinMaxIndex()
        {
            return new Vector2Int(0, signList.Count);
        }

        private void OnDotask(int index)
        {
            content_UIControlPool.AddItem<SignItem, SignInItemUI>(signList[index]);
        }


        private void OnUpdate()
        {
            frameTask.UpdateTask();
        }

        private void UpdateSignTimeUI(SignItem item)
        {
            CountValue_Text.text = GameDocument.Instance.CumuSignInManager.SignTime.ToString();

            //for (int i = 0; i < GameDocument.Instance.CumuSignInManager.SignItemList.Count; i++)
            //{
            //    var target = GameDocument.Instance.CumuSignInManager.SignItemList[i];
            //    if (target.State == 2 || target.State == 3)
            //    {
            //        int index = i / 6;
            //        SignItemList_LoopListView.MovePanelToItemIndex(index, 0);
            //        break;
            //    }
            //}
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CumuSignInManager.OnSignStateChanged += UpdateSignTimeUI;
            signList = GameDocument.Instance.CumuSignInManager.SignItemList;

            UpdateSignTimeUI(null);
            if (frameTask.State == FrameTaskState.End && content_UIControlPool.ActivtyNum == signList.Count)//已经创建出来了，不需要再此分帧创建
            {
                content_UIControlPool.RefreshItemDatas<SignItem, SignInItemUI>(signList);
                frameTask.TaskNumEachFrame = signList.Count;
                ReqBeginClaim();
            }
            else
            {
                frameTask.TaskNumEachFrame = taskNumEachFrame;
                content_UIControlPool.Init();
                frameTask.StartTask();
                Timer_Repeat(3, 0.02f, OnUpdate);
            }

        }

        protected override void OnHide()
        {
            GameDocument.Instance.CumuSignInManager.OnSignStateChanged -= UpdateSignTimeUI;
        }
    }
}
