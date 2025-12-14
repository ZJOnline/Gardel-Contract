using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
namespace ETHotfix
{
    public class CommentViewItem : UIControllerBase, ILoopListLoadingSupportUI<CommentClientData>
    {
        [UIFieldInit("CommentItem")]
        public RectTransform ItemRect;

        [UIFieldInit("awesomeBtn")]
        public ButtonEx awesomeBtn;

        [UIFieldInit("awesomeImage")]
        public Image awesomeImage;

        [UIFieldInit("awesomeNum")]
        public Text awesomeNum;

        [UIFieldInit("comment")]
        public Text comment;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Avatar")]
        public AvatarController Avatar;

        [UIFieldInit("Load")]
        public GameObject Load;

        [UIFieldInit("ReportBtn")]
        public ButtonEx ReportBtn;

        [UIFieldInit("awesomSpr")]
        public GameObject awesomSpr;
        

        public event Action OnSizeChanged;

        public Action<long, Action> onValueChanged;
        public Action<CommentViewItem> ClickRoleAction;

        public Action<CommentViewItem> ReportAction;

        public CommentClientData curData;
        public async void OnLoading(Action loadCallback)
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<CommentView>();
            if (view != null)
            {
                if (view.isEnd())
                {
                    view.LoadMore(() => { loadCallback?.Invoke(); });
                }
                else
                {
                    loadCallback?.Invoke();
                }

            }
        }
        protected override void OnAwake()
        {
            Avatar.OnClick += () =>
            {
                ClickRoleAction?.Invoke(this);
            };
            awesomeBtn.onClick.Add(() =>
            {
                if (curData.isAwesome == false)
                {
                    onValueChanged?.Invoke(curData.CommentId, () =>
                     {
                         awesomeNum.text = curData.AwesomeNum.ToString();
                         awesomeImage.SetSprite(curData.isAwesome == false ? UISpriteLoader.CommentView._pinglun_zan_2 : UISpriteLoader.CommentView._pinglun_zan_1);
                         awesomSpr.gameObject.SetActive(curData.isAwesome);
                     });
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[88]);
                }
            });
            ReportBtn.onClick.Add(() =>
            {
                if (curData != null)
                {
                    ReportAction?.Invoke(this);
                }
            });
        }
        public void SetData(CommentClientData data)
        {
            Load.SetActive(false);
            ReportBtn.gameObject.SetActive(data != null && !data.PlayerInfo.PlayerId.Equals(GameDocument.Instance.PlayerManager.PlayerId));
            curData = data;
            comment.text = data.CommentStr;
            Avatar.SetData(data.AvatarBorderId, data.AvatarId, data.AvatarRankIndex);
            Name.text = data.Name;
            awesomeImage.SetSprite(curData.isAwesome == false ? UISpriteLoader.CommentView._pinglun_zan_2 : UISpriteLoader.CommentView._pinglun_zan_1);
            awesomSpr.gameObject.SetActive(curData.isAwesome);
            awesomeNum.text = data.AwesomeNum.ToString();
            Canvas.ForceUpdateCanvases();
            if (data != null)
            {
                if (data.CommentStr.Equals("****"))
                {
                    ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0);
                    gameObject.SetActive(false);
                }
                else
                {
                    var rect = comment.transform as RectTransform;
                    float size = rect.rect.height + 70;
                    if (rect.rect.height + 70 < 81)
                    {
                        size = 80;
                    }
                    ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
                    gameObject.SetActive(true);
                }
            }
    
            OnSizeChanged?.Invoke();
        }

        public void IsLoadingProxy(bool isLoadingProxy)
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<CommentView>();
            if (view != null)
            {
                if (isLoadingProxy)
                {
                    Load.SetActive(view.isEnd());
                }
                else
                {
                    Load.SetActive(false);
                }
            }
            else
            {
                Load.SetActive(false);
            }
            //OnSizeChanged?.Invoke();
        }
    }

}

