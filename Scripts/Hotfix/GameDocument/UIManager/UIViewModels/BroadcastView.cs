using DG.Tweening;
using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.UI;

namespace ETHotfix
{
    [UIViewModel("BroadcastView", EnumUIType.Window)]
    public partial class BroadcastView : UIViewModelBase
    {
        public Broadcast CurBroadcast { get; private set; }
        Tweener doMove;
        protected override void OnAwake()
        {
            Mask.Visible = false;
            NoticeText_Text.text = string.Empty;
            NoticeText_Text.rectTransform.localPosition = new Vector3(NoticeBg.rectTransform.rect.width / 2, NoticeText_Text.transform.localPosition.y);
        }
        public override bool Topmonst => true;
        protected override void OnWillShow()
        {

        }
        protected override async ETTask OnWillHide()
        {

        }
        public void SetBroadcast(Broadcast broadcast)
        {
            CurBroadcast = broadcast;
            NoticeText_Text.text = broadcast.Content;
            NoticeText_Text.rectTransform.localPosition = new Vector3(NoticeBg.rectTransform.rect.width / 2, NoticeText_Text.transform.localPosition.y);
            var duration = broadcast.Duration <= 0 ? broadcast.Content.Length * GameDocument.Instance.GameConfig.broadcastduration : broadcast.Duration;
            if (broadcast.Duration <= 0)
            {
                duration = Mathf.Clamp(duration, GameDocument.Instance.GameConfig.broadcastmin, GameDocument.Instance.GameConfig.broadcastmax);
            }
            doMove = NoticeText_Text.rectTransform.DOLocalMoveX(-(NoticeBg.rectTransform.rect.width / 2 + NoticeText_Text.preferredWidth), duration);
            doMove.SetEase(Ease.Linear);
            doMove.SetLoops(broadcast.Loops);
            doMove.OnCompleteEx(OnComplete);
        }
        public void OnComplete()
        {
            doMove?.Kill();
            NoticeText_Text.rectTransform.localPosition = new Vector3(NoticeBg.rectTransform.rect.width / 2, NoticeText_Text.transform.localPosition.y);
            Hide();
            GameDocument.Instance.BroadcastManager.RemoveBroadcast(CurBroadcast);
        }
        protected override void OnHide()
        {
            doMove.Kill();
        }
    }
}
