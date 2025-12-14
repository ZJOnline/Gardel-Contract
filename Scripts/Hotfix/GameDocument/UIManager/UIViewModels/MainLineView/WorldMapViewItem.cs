using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System.Linq;
using Excel;
using GameClass.UI;
using GameClass;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class WorldMapViewItem : UIControllerBase
    {
        [UIFieldInit("ItemButton")]
        public Button button;
        [UIFieldInit("ItemButton")]
        public Image buttonImg;
        [UIFieldInit("effect")]
        public GameObject effectTf;
        [UIFieldInit("NextOpt")]
        public GameObject NextOpt;

        [UIFieldInit("Name")]
        public LocalizationImage Name;

        public int ChapterId;
        private UIEffectObject effect;
        private MainLineMission curMainLineMission;
        protected override void OnAwake()
        {
            buttonImg.alphaHitTestMinimumThreshold = 0.1f;
            button.onClick.Add(() =>
            {
                if (GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(ChapterId))
                {
                    if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Contains(ChapterId))
                    {
                        GameDocument.Instance.MainLineManager.NewUnLockChapterId.Remove(ChapterId);
                    }
                    GameDocument.Instance.MainLineManager.ShowChapterId = ChapterId;
                    //  GameDocument.Instance.UIManager.ShowUI<MainLineView>();
                    EnterView();
                }
                else
                {
                    if (GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig.ContainsKey(ChapterId))
                    {
                        var CheckNodes = GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig[ChapterId];
                        if (CheckNodes != null && CheckNodes.Count > 0)
                        {
                            var firstCheck = CheckNodes[0];
                            if (firstCheck.nodelist.Count > 0)
                            {
                                var firstNode = firstCheck.nodelist[0];
                                var node = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(firstNode);
                                if (node != null && node.prevnodeid.Count > 0)
                                {
                                    var prevnode = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(node.prevnodeid[node.prevnodeid.Count - 1]);
                                    if (prevnode != null)
                                    {
                                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[69], GameDocument.Instance.MainLineManager.GetNodeName(prevnode.id)));
                                    }
                                }

                            }
                        }
                    }

                }
            });
        }

        private async void EnterView()
        {
            await SceneSwitcher.BeginSwitchUIOnly<MainLineView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
            {
                setProgress(0.1f);
                await Awaiters.NextFrame;
                setProgress(0.5f);
                await Awaiters.NextFrame;
                setProgress(1f);
                await Awaiters.NextFrame;
            });
        }
        public void SetChapter(MainLineMission iChapterIdConfig)
        {
            curMainLineMission = iChapterIdConfig;
            ChapterId = iChapterIdConfig.id;
            ChangesState();
        }

        private void ChangesState()
        {
            NextOpt.gameObject.SetActive(false);
            Name.SetSprite(curMainLineMission.mapname, true);
            if (GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(ChapterId))
            {
                if (effect != null && GameDocument.Instance.MainLineManager.AllEvents.Count == 0)
                {
                    effect.gameObject.SetActive(false);
                }
                var CheckPoint = GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig[ChapterId].FirstOrDefault(s => s.isthelastpoint == true);
                if (CheckPoint != null && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(CheckPoint.id) ||
                    GameDocument.Instance.MainLineManager.CurChapterId == ChapterId)
                {
                    if (GameDocument.Instance.MainLineManager.AllEvents.Count > 0)
                    {
                        if (GameDocument.Instance.MainLineManager.CurChapterId - 1 == ChapterId && effect == null)
                        {
                            effect = CreateUIEffect(UIEffectloader.ui_gwrq_jiaoji_01, effectTf.transform);
                        }
                        NextOpt.gameObject.SetActive(GameDocument.Instance.MainLineManager.CurChapterId == ChapterId);
                    }
                    else
                    {
                        if (GameDocument.Instance.MainLineManager.CurChapterId == ChapterId)
                        {
                            if (effect == null)
                            {
                                effect = CreateUIEffect(UIEffectloader.ui_gwrq_jiaoji_01, effectTf.transform);
                            }
                            else
                            {
                                effect.gameObject.SetActive(true);
                            }
                        }
                    }
                    // button.enabled = true;
                    buttonImg.Recovery();
                    Name.Recovery();
                }
            }
            else
            {

                //button.enabled = false;
                buttonImg.SetUIGray();
                //Name.SetUIGray();
            }

        }

        protected override void OnShow()
        {
            if (ChapterId != 0)
            {
                ChangesState();
            }
        }
        protected override void OnHide()
        {

        }
    }
}
  

