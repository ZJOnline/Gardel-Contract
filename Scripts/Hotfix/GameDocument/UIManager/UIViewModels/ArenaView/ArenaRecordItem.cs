using ETHotfix.PetUtils;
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
using GameClass.UI;
using DG.Tweening;

namespace ETHotfix
{
    public partial class ArenaRecordItem : UIControllerBase, ILoopListResizableItem<ArenaRecordData>
    {
        [UIFieldInit("consumeBar")]
        public ConsumeBar consumeBar;
        [UIFieldInit("BattlePower")]
        public Text BattlePower;
        [UIFieldInit("sprite")]
        public GameObject sprite;
        [UIFieldInit("Score")]
        public Text Score;
        [UIFieldInit("infoText")]
        public GameObject infoText;
        [UIFieldInit("DataViewNode")]
        public GameObject DataViewNode;
        [UIFieldInit("HeadIcon")]
        public PlayerHeadItem HeadIcon;
        [UIFieldInit("PlayerName")]
        public Text PlayerName;
        [UIFieldInit("State")]
        public Text State;
        [UIFieldInit("pointNumber")]
        public Text pointNumber;
        [UIFieldInit("Btn_Challenge")]
        public Button Btn_Challenge;
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("DanTip")]
        public GameObject DanTip;
        [UIFieldInit("Defeated")]
        public GameObject Defeated;
        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl;
        [UIFieldInit("VideosNode")]
        public ETHotfix.UIControlPool VideosNode_UIControlPool;
        [UIFieldInit("VideosNode")]
        public UnityEngine.UI.VerticalLayoutGroup VideosNode_VerticalLayoutGroup;
        [UIFieldInit("RecordBtn")]
        public CImage RecordBtn_Image;
        [UIFieldInit("RecordBtn")]
        public ButtonEx RecordBtn_ButtonEx;
        RectTransform VideosNode;
        RectTransform RectTransform;
        ArenaRecordData data;
        ArenaManager manager;
        //const string defendColor = "#30F9F2";
        //const string attackColor = "#DF1717";
        List<ArenaPlayBack> playBacks = new List<ArenaPlayBack>();
        float LargeHeight => smallHeight + (itemHeight + itemSpaceHegiht) * data.record.PlayBack.count;
        float TopPos => (itemHeight + itemSpaceHegiht) * data.record.PlayBack.count;

        float bottomPos = 0;
        float smallHeight = 86.39f;
        float duration = 0.3f;
        float itemHeight = 105f;
        float itemSpaceHegiht;
        public event Action OnSizeChanged;
        /// <summary>
        /// 是否已经展开
        /// </summary>
        bool HasUnfolded
        {
            get => data.HasUnfolded;
            set => data.HasUnfolded = value;
        }
        bool isMoveing = false;
        Tweener to;
        protected override void OnAwake()
        {
            VideosNode = VideosNode_UIControlPool.gameObject.transform as RectTransform;
            RectTransform = gameObject.transform as RectTransform;
            manager = GameDocument.Instance.ArenaManager;
            Btn_Challenge.onClick.Add(OnChallenge);
            RecordBtn_ButtonEx.onClick.Add(OnRecord);
            itemSpaceHegiht = VideosNode_VerticalLayoutGroup.spacing;
        }

        private void OnRecord()
        {
            if (isMoveing)
                return;
            if (data.record.PlayBack.Count > 1)
            {
                float topPos = TopPos;

                if (!HasUnfolded)//伸展
                {
                    isMoveing = true;
                    VideosNode_UIControlPool.Show();
                    OnSizeChanged?.Invoke();
                    if (to != null)
                        to.Complete(false);
                    to = DOTween.To(() => topPos, (number) =>
                     {
                         VideosNode.anchoredPosition = new Vector2(0, number);
                         RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, smallHeight + topPos - number);
                         OnSizeChanged?.Invoke();
                     }, bottomPos, duration).OnComplete(OnMoveEnd);

                }
                else//缩回
                {
                    isMoveing = true;

                    if (to != null)
                        to.Complete(false);
                    to = DOTween.To(() => bottomPos, (number) =>
                    {
                        VideosNode.anchoredPosition = new Vector2(0, number);
                        RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, smallHeight + topPos - number);
                        OnSizeChanged?.Invoke();
                    }, topPos, duration).OnComplete(OnMoveEnd);
                }

            }
            else
            {
                if (data.record.PlayBack == null || data.record.PlayBack.Count == 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1999]);
                }
                else
                {
                    long linkBattleId = 0;
                    if (!long.TryParse(data.record.PlayBack[0].LinkBattleId, out linkBattleId))
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[9275]);
                        return;
                    }

                    RecordDifferencesSetting.ShowBattleDetailView(linkBattleId);
                }
            }
        }
        void OnMoveEnd()
        {
            to = null;
            isMoveing = false;
            if (!HasUnfolded)//伸展结束
            {
                RecordBtn_Image.SetSprite(UISpriteLoader.Arena._jingjichang_button_shen);
            }
            else//缩回结束
            {
                RecordBtn_Image.SetSprite(UISpriteLoader.Arena._jingjichang_button_suo);
                RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, smallHeight);
                VideosNode_UIControlPool.Hide();
                OnSizeChanged?.Invoke();
            }
            HasUnfolded = !HasUnfolded;
        }
        private void Manager_HitBackSuccessAction(string id)
        {
            if (data.record.OpponentIdx == id)
            {
                Btn_Challenge.gameObject.SetActive(false);
                Defeated.gameObject.SetActive(true);
            }
        }
        protected override void OnShow()
        {
            manager.HitBackSuccessAction += Manager_HitBackSuccessAction;
        }


        protected override void OnHide()
        {
            manager.HitBackSuccessAction -= Manager_HitBackSuccessAction;
            isMoveing = false;
            if (to != null)
            {
                to.Complete(false);
            }
            to = null;
        }
        private void OnChallenge()
        {
            manager.TryChallenge(data.record.OpponentIdx, true);
        }

        void OnShowPlayerInfo(string playerId)
        {
            manager.RequestClaimArenaOpponentTotalInfo(playerId, (it) =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaPlayerView>().SetInfo(it);
            });
        }
        public void SetData(ArenaRecordData data)
        {
            isMoveing = false;
            this.data = data;
            DataViewNode.SetActive(false);

            //if (data.IsTimeSplitData)
            //{
            //    TimestampNode.SetActive(true);
            //    TimestampTxt.text = string.Format("{0}.{1:00}.{2:00}", data.RecordTime.Year, data.RecordTime.Month, data.RecordTime.Day);
            //}
            //else
            //{
            DataViewNode.SetActive(true);
            HeadIcon.SetInfo(data.record.OpponentAvatarBorder, data.record.OpponentAvatar, data.record.OpponentAvatarBorderRank, data.record.OpponentIdx, OnShowPlayerInfo);
            PlayerName.text = GameDocument.Instance.ArenaManager.GetContinsServerName(data.record.OpponentName, data.record.OpponentServer);
            State.text = GameDocument.Instance.StrLib[data.record.BattleType == 2 ? 2121 : 2122];
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(CommonTools.CurrentTimestamp - data.record.BattleTime);
            Score.text = data.record.OpponentScore.ToString();
            if (timeSpan.TotalHours < 1)
            {
                Time.text = GameDocument.Instance.StrLib[345];
            }
            else if (timeSpan.TotalHours < 24)
            {
                Time.text = string.Format(GameDocument.Instance.StrLib[346], (int)timeSpan.TotalHours);
            }
            else
            {
                Time.text = string.Format(GameDocument.Instance.StrLib[347], (int)timeSpan.TotalDays);
            }
            pointNumber.text = data.record.ScoreChange >= 0 ? ("+" + data.record.ScoreChange).SetColor(Color.green) : data.record.ScoreChange.ToString().SetColor(Color.red);
            Btn_Challenge.gameObject.SetActive(data.record.BattleType == 2 && data.record.BattleResult == 2 && !data.record.HitBackSuccessfully);
            Defeated.gameObject.SetActive(data.record.BattleResult == 2 && data.record.HitBackSuccessfully);
            sprite.SetActive(data.record.BattleResult == 2);
            bool isFree = (manager.ArenaConfig.dailyfreetimes - manager.TodayFreeChallengeTimes) > 0;
            infoText.gameObject.SetActive(isFree);
            consumeBar.gameObject.SetActive(!isFree);
            BattlePower.text = (data.record.OpponentAbility.ToRealAbilityNumber()).ToKMString();
            consumeBar.SetItemInfo((int)ItemIDEnum.ArenaTicket, 1);

            TitleIdentifyControl.Hide();//由于戴宾娥需求隐藏称号
            //TitleIdentifyControl.SetTitle(data.record.OpponentTitleId);


            if (data.record.PlayBack.Count > 1)
            {
                if (HasUnfolded)
                {
                    VideosNode_UIControlPool.Show();
                    if (RectTransform.sizeDelta.y < LargeHeight)
                    {
                        RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, LargeHeight);
                        OnSizeChanged?.Invoke();
                    }

                    RecordBtn_Image.SetSprite(UISpriteLoader.Arena._jingjichang_button_shen);
                }
                else
                {
                    VideosNode_UIControlPool.Hide();
                    if (RectTransform.sizeDelta.y > smallHeight)
                    {
                        RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, smallHeight);
                        OnSizeChanged?.Invoke();
                    }

                    RecordBtn_Image.SetSprite(UISpriteLoader.Arena._jingjichang_button_suo);
                }
                int index = data.record.PlayBack.count > 1 ? 0 : -1;
                playBacks.Clear();
                foreach (var item in data.record.PlayBack)
                {
                    playBacks.Add(new ArenaPlayBack(item, index++, data.record.OpponentName, data.record.OpponentAvatarBorder, data.record.OpponentAvatar,
                        data.record.OpponentAvatarBorderRank));
                }
                VideosNode_UIControlPool.UpdateList<ArenaPlayBack, ArenaRecordItem_VideoItem>(playBacks);
            }
            else
            {
                RecordBtn_Image.SetSprite(UISpriteLoader.UIBase._ryzl_button_bofang);
                VideosNode_UIControlPool.Hide();
                if (RectTransform.sizeDelta.y > smallHeight)
                {
                    RectTransform.sizeDelta = new Vector2(RectTransform.sizeDelta.x, smallHeight);
                    OnSizeChanged?.Invoke();
                }
            }
            //}
        }
    }
}