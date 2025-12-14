using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MainLinePlotTaskViewItem : UIControllerBase
    {
        [UIFieldInit("TitleText")]
        public GameClass.UI.LocalizationText TitleText;
        [UIFieldInit("ResImage")]
        public CImage ResImage;
        [UIFieldInit("Rewargrid")]
        public ETHotfix.UIControlPool Rewargrid_UIControlPool;
        [UIFieldInit("Rewargrid")]
        public UnityEngine.UI.HorizontalLayoutGroup Rewargrid_HorizontalLayoutGroup;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("completeButton")]
        public CImage completeButton_Image;
        [UIFieldInit("completeButton")]
        public ButtonEx completeButton_ButtonEx;
        [UIFieldInit("TaskScrollView")]
        public UnityEngine.UI.ScrollRect TaskScrollView_ScrollRect;
        [UIFieldInit("TaskScrollView")]
        public SuperScrollView.LoopListView TaskScrollView_LoopListView;
        [UIFieldInit("UncompleteBtn")]
        public CImage UncompleteBtn_Image;
        [UIFieldInit("UncompleteBtn")]
        public ButtonEx UncompleteBtn_ButtonEx;
        [UIFieldInit("UncompleteTxt")]
        public GameClass.UI.LocalizationText UncompleteTxt;
        [UIFieldInit("Tip")]
        public TextEx Tip;
        [UIFieldInit("Slider")]
        public Slider slider;
        [UIFieldInit("SliderText")]
        public Text sliderText;
        [UIFieldInit("receivedBtn")]
        public CImage receivedBtn_Image;
        [UIFieldInit("receivedBtn")]
        public ButtonEx receivedBtn_ButtonEx;

        private int CurKeyNode;
        private int CurChapterId;

        protected override void OnAwake()
        {
            completeButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MainLineManager.Completekeynodemission();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate += KeyNodeMissonUpdate;

        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate -= KeyNodeMissonUpdate;
        }

        private void KeyNodeMissonUpdate()
        {
            SetData(CurChapterId, CurKeyNode);
        }

        public void SetData(int iChapterId, int KeyNodeId)
        {
            CurChapterId = iChapterId;
            CurKeyNode = KeyNodeId;
            var keyNodeConfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(KeyNodeId);
            if (keyNodeConfig != null)
            {
                var configMission = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(iChapterId);
                var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(keyNodeConfig.mainlinenodeid);
                TitleText.text = $"{(configMission != null ? GameDocument.Instance.StrLib[configMission.title] : string.Empty)} : {(nodeConfig != null ? GameDocument.Instance.StrLib[nodeConfig.showname] : string.Empty)}";
                Rewargrid_UIControlPool.UpdateList<List<int>, CommItem>(keyNodeConfig.reward);
                Desc.text = GameDocument.Instance.StrLib[keyNodeConfig.desc];
                ResImage.SetSprite(keyNodeConfig.icon);
                Tip.text = GameDocument.Instance.StrLib[keyNodeConfig.tip];
            }
            var missionInfos = GameDocument.Instance.MainLineManager.GetKeyNodeMissionInfoByKeyNodeId(KeyNodeId);

            List<iMissInfoItem> iMissInfoItems = new List<iMissInfoItem>();
            bool isComplete = true;
            foreach (var item in missionInfos)
            {
                var MissionStatus = item.MissionStatus;
                if (KeyNodeId < GameDocument.Instance.MainLineManager.CurKeyNodeId)
                {
                    MissionStatus = MissionStatusEnum.MseFinished;
                }
                iMissInfoItems.Add(new MissInfoItem() { Describ = item.Describ, MaxStep = item.MaxStep, MissionStatus = MissionStatus, MissionTargetType = item.MissionTargetType, Setp = item.Step });
                if (item.MissionStatus == MissionStatusEnum.MseUnFinished)
                {
                    isComplete = false;
                }
            }
            completeButton_ButtonEx.gameObject.SetActive(isComplete && GameDocument.Instance.MainLineManager.CurKeyNodeClaim == false);

            receivedBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.MainLineManager.CurKeyNodeClaim);

            UncompleteBtn_ButtonEx.gameObject.SetActive(isComplete == false || KeyNodeId < GameDocument.Instance.MainLineManager.CurKeyNodeId);

            UncompleteTxt.text = KeyNodeId < GameDocument.Instance.MainLineManager.CurKeyNodeId ? GameDocument.Instance.StrLib[72] : GameDocument.Instance.StrLib[310003];

            TaskScrollView_LoopListView.UpdateList<iMissInfoItem, MainLinePlotTaskMissontem>(this, iMissInfoItems, (item) =>
             {
                 item.SetIndex(iMissInfoItems.IndexOf(item.iMissInfo));
             });

            //设置进度条
            //List<int> curChapterKeyNodes = GameDocument.Instance.MainLineManager.GetKeyNodeListByChapterId(CurChapterId);
            //int curKeyNodeIndex = curChapterKeyNodes.IndexOf(CurKeyNode);//0 base
            //slider.value = (float)curKeyNodeIndex / curChapterKeyNodes.Count;
            //sliderText.text = $"{(int)(slider.value * 100)}%";
        }

    }
}
