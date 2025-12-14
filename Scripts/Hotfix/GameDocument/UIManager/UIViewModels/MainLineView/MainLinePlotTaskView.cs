using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("MainLinePlotTaskView", EnumUIType.Window)]
    public partial class MainLinePlotTaskView : UIViewModelBase
    {
        private int KeyNodeIndex;
        private int KeyNodeId;
        private List<int> CurChapterKeyNodeList;

        private int _selectedId;
        private MainLinePlotTaskViewTitleItem _preSelectItemView;

        private List<CommItem> commItems;
        private int SelectedId
        {
            set
            {
                _selectedId = value;
                SetData(_selectedId);
            }
            get { return _selectedId; }
        }
        private int SelectedKeyNodeId;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                var state = GameDocument.Instance.RedNoticeManager.GetNodeState(RedTreeNodeName.MAINLINEPLOTTASK_LEAF);
                if (state)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[310007], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                      {
                          if (flag == MessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                          {
                              Hide();
                          }
                      });
                }
                else
                {
                    Hide();
                }
            });

            MoreBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLinePlotOverview>().SetData(GameDocument.Instance.MainLineManager.ChapterKeyNodeConfigDic.Keys.ToList());
            });

            LeftBtn_ButtonEx.onClick.Add(() =>
            {
                KeyNodeIndex = Mathf.Clamp(KeyNodeIndex - 1, 0, KeyNodeIndex);
                KeyNodeId = CurChapterKeyNodeList[KeyNodeIndex];
                Item_MainLinePlotTaskViewItem.SetData(_selectedId, KeyNodeId);
                ButtonState();
                GameDocument.Instance.MainLineManager.OnChangeKeyNodeByArrow?.Invoke(KeyNodeId);
            });

            RightBtn_ButtonEx.onClick.Add(() =>
            {
                KeyNodeIndex = Mathf.Clamp(KeyNodeIndex + 1, 0, CurChapterKeyNodeList.Count - 1);
                KeyNodeId = CurChapterKeyNodeList[KeyNodeIndex];
                Item_MainLinePlotTaskViewItem.SetData(_selectedId, KeyNodeId);
                ButtonState();
                GameDocument.Instance.MainLineManager.OnChangeKeyNodeByArrow?.Invoke(KeyNodeId);
            });

        }

        private void OnSelectedKeyNodeChanged(int keyNodeIndex,int keyNodeId)
        {
            if (keyNodeIndex == this.KeyNodeIndex && keyNodeId == this.KeyNodeId)
                return;
            this.KeyNodeIndex = keyNodeIndex;
            this.KeyNodeId = keyNodeId;
            ButtonState();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate += KeyNodeUpDate;
            GameDocument.Instance.MainLineManager.OnChangeKeyNodeByToggle += this.OnSelectedKeyNodeChanged;
           
        }


        public void SetData( int iChapterId,int iKeyNodeId)
        {
            SelectedKeyNodeId = iKeyNodeId>GameDocument.Instance.MainLineManager.CurKeyNodeId? GameDocument.Instance.MainLineManager.CurKeyNodeId: iKeyNodeId;
            var config = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(SelectedKeyNodeId);
            SelectedId = config != null ? config.mainlinemissionid : GameDocument.Instance.MainLineManager.CurChapterId;
            LoopListScrollView_LoopListView.UpdateList<int, MainLinePlotTaskViewTitleItem>(this, GameDocument.Instance.MainLineManager.ChapterKeyNodeConfigDic.Keys.ToList(), (item) =>
            {
                item.action = OnClickTitle;
                item.Select(_selectedId);
            });
        }

        private void OnClickTitle(MainLinePlotTaskViewTitleItem item)
        {
            if (SelectedId == 0)
            {
                SelectedId = item.ChapterId;
                item.Select(SelectedId);
            }
            if (_preSelectItemView != null && SelectedId != item.ChapterId)
            {
                SelectedId = item.ChapterId;
                _preSelectItemView.Select(SelectedId);
                item.Select(SelectedId);
            }
            _preSelectItemView = item;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.KeyNodeMissonUpdate -= KeyNodeUpDate;
            GameDocument.Instance.MainLineManager.OnChangeKeyNodeByToggle -= this.OnSelectedKeyNodeChanged;
        }

        private void KeyNodeUpDate()
        {
            SetData(GameDocument.Instance.MainLineManager.CurChapterId, GameDocument.Instance.MainLineManager.CurKeyNodeId);
        }

        public void SetData(int iChapterId)
        {
            _selectedId = iChapterId;
            CurChapterKeyNodeList = GameDocument.Instance.MainLineManager.GetKeyNodeListByChapterId(iChapterId);
            if (CurChapterKeyNodeList.Count == 0)
            {
                _selectedId = GameDocument.Instance.MainLineManager.MainLineMissionDic.Keys.Last<int>();
                CurChapterKeyNodeList = GameDocument.Instance.MainLineManager.MainLineMissionDic[_selectedId].Keys.ToList();
            }

            if (CurChapterKeyNodeList.Contains(SelectedKeyNodeId))
            {
                KeyNodeId = SelectedKeyNodeId;
                KeyNodeIndex = CurChapterKeyNodeList.IndexOf(SelectedKeyNodeId);
            }
            else
            {
                KeyNodeId = CurChapterKeyNodeList[0];
                KeyNodeIndex = 0;
            }
            var Keyconfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId);

            Item_MainLinePlotTaskViewItem.gameObject.SetActive(iChapterId== Keyconfig.mainlinemissionid);
            Item_MainLinePlotTaskViewItem.SetData(_selectedId, KeyNodeId);
            PlotReview.gameObject.SetActive(iChapterId < Keyconfig.mainlinemissionid);
            if (iChapterId < Keyconfig.mainlinemissionid)
            {
                var keyNodeConfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(KeyNodeId);
                if (keyNodeConfig != null)
                {
                    //var tip = "chalilaoshi.png|aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa|bulaike.png|aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaad" +
                    //"aaaaaaaaaaaaaa|bulaike.png";
                    var plotreviews = GameDocument.Instance.StrLib[keyNodeConfig.plotreview].Split('|').ToList();
                    ReviewListScrollView_LoopListView.UpdateList<string, MainLinePlotTaskViewPlotReviewItem>(this, plotreviews);
                }
            }
            ButtonState();
        }

        private void ButtonState()
        {
            LeftBtn_ButtonEx.gameObject.SetActive(KeyNodeIndex != 0);
            //RightBtn_ButtonEx.gameObject.SetActive(KeyNodeIndex != CurChapterKeyNodeList.Count - 1 && KeyNodeId < GameDocument.Instance.MainLineManager.CurKeyNodeId);
            RightBtn_ButtonEx.gameObject.SetActive(KeyNodeIndex != CurChapterKeyNodeList.Count - 1);
        }
    }
}
