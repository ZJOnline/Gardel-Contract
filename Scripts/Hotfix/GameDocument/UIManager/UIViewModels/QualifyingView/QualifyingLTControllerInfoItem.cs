using UnityEngine;
using UnityEngine.UI;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel;
using GPCommon;
using Timer = GPCommon.Timer;
using System;

namespace ETHotfix
{
    public class QualifyingLTControllerInfoItem : UIControllerBase, IUIPool<MatchArenaLTOneInfo>,IUIPoolIndex
    {

        [UIFieldInit("stateTip")]
        public GameClass.UI.LocalizationText stateTip;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Text Time;
        [UIFieldInit("RingNameText")]
        public GameClass.UI.LocalizationText RingNameText_LocalizationText;
        [UIFieldInit("RingNameText")]
        public UnityEngine.UI.Outline RingNameText_Outline;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("WinTip")]
        public CImage WinTip_Image;
        [UIFieldInit("WinTip")]
        public UnityEngine.UI.VerticalLayoutGroup WinTip_VerticalLayoutGroup;
        [UIFieldInit("BuffTip")]
        public GameClass.UI.LocalizationText BuffTip;
        [UIFieldInit("Btn_Watch")]
        public CImage Btn_Watch_Image;
        [UIFieldInit("Btn_Watch")]
        public ButtonEx Btn_Watch_ButtonEx;
        [UIFieldInit("Btn_Guess")]
        public CImage Btn_Guess_Image;
        [UIFieldInit("Btn_Guess")]
        public ButtonEx Btn_Guess_ButtonEx;
        [UIFieldInit("Btn_UnBattle")]
        public CImage Btn_UnBattle_Image;
        [UIFieldInit("Btn_UnBattle")]
        public ButtonEx Btn_UnBattle_ButtonEx;
        [UIFieldInit("Btn_Battle")]
        public CImage Btn_Battle_Image;
        [UIFieldInit("Btn_Battle")]
        public ButtonEx Btn_Battle_ButtonEx;
        [UIFieldInit("stateBg")]
        public CImage stateBg_Image;
        [UIFieldInit("stateBg")]
        public UnityEngine.UI.HorizontalLayoutGroup stateBg_HorizontalLayoutGroup;
        [UIFieldInit("stateBg")]
        public UnityEngine.UI.ContentSizeFitter stateBg_ContentSizeFitter;
        [UIFieldInit("RawImage")]
        public UnityEngine.UI.RawImage RawImage;
        [UIFieldInit("WinNum")]
        public GameClass.UI.LocalizationText WinNum;


        private MatchArenaLTOneInfo CurData;

        private Timer _timer;
        private DateTime startTime;

        public void PoolSetData(MatchArenaLTOneInfo data)
        {
            CurData = data;
            var spriteName = UISpriteLoader.QualifyingView._pipei_frame_dengdai;
            var stateText =GameDocument.Instance.StrLib[7717];
            switch (data.State)
            {
                case MatchArenaLTState.Fight:
                    spriteName = UISpriteLoader.QualifyingView._pipei_frame_zhandou;
                    stateText = GameDocument.Instance.StrLib[6638];
                    break;
                case MatchArenaLTState.Settle:
                    spriteName = UISpriteLoader.QualifyingView._pipei_frame_jiesuan;
                    stateText = GameDocument.Instance.StrLib[880];
                    break;
            }
            RawImage.ShowUIModel(data.ShowPetId);
            RawImage.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Action);
            stateBg_Image.SetSprite(spriteName);
            stateTip.text = stateText;
            Name.text = data.Playerinfo.PlayerName;
            var buffCount = GameDocument.Instance.MatchArenaLTManager.MatchArenaLTConfig.winbuff.Count;
            var buffid = GameDocument.Instance.MatchArenaLTManager.MatchArenaLTConfig.winbuff[data.DefWinNum >= buffCount ? buffCount - 1 : data.DefWinNum];
            var buffConfig = GameDocument.Instance.MatchArenaLTManager.GetBuffDispById(buffid);
            _timer.TryKill();
            _timer = GPCommon.Timer.EndlessRepeat(1.0f, TimeUpdate, null);
            startTime = CommonTools.TimestampToDateTime(CurData.DefTime);
            TimeUpdate();
            BuffTip.gameObject.SetActive(buffConfig != null);
            if (buffConfig != null)
            {
                BuffTip.text = GameDocument.Instance.StrLib[buffConfig.desc];
            }
            WinNum.text = $"X{data.DefWinNum}";
            WinTip_Image.gameObject.SetActive(data.DefWinNum>0);
            Btn_UnBattle_ButtonEx.gameObject.SetActive(CurData.State == MatchArenaLTState.Wait&& data.Playerinfo.PlayerId == GameDocument.Instance.PlayerManager.PlayerId);
            Btn_Battle_ButtonEx.gameObject.SetActive(CurData.State == MatchArenaLTState.Wait && data.Playerinfo.PlayerId != GameDocument.Instance.PlayerManager.PlayerId);
            Btn_Watch_ButtonEx.gameObject.SetActive(CurData.State != MatchArenaLTState.Wait && data.Playerinfo.PlayerId != GameDocument.Instance.PlayerManager.PlayerId );
            Btn_Guess_ButtonEx.gameObject.SetActive(CurData.State != MatchArenaLTState.Wait && data.Playerinfo.PlayerId != GameDocument.Instance.PlayerManager.PlayerId );

        }
        private void TimeUpdate()
        {
            Time.text = (CommonTools.ServerTime - startTime).ToAutoDHMS();
        }

        protected override void OnHide()
        {
            _timer.TryKill();
        }

        protected override void OnDispose()
        {
            _timer.TryKill();
        }

        public void SetIndex(int index)
        {
            //RingNameText.text = $"{index}{GameDocument.Instance.StrLib[7715]}";
            RingNameText_LocalizationText.text = $"{index+1}";
        }

        protected override void OnAwake()
        {
            Btn_Watch_ButtonEx.onClick.Add(() =>
            {
                if (CurData.State == MatchArenaLTState.Fight)
                {
                    GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTViewFight(CurData.LeitaiId);
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[880]);
                }
               
            });
            Btn_Guess_ButtonEx.onClick.Add(() =>
            {
                if (CurData.State == MatchArenaLTState.Fight)
                {
                    GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTGuessInfo(CurData.LeitaiId, (info) =>
                    {
                        GameDocument.Instance.UIManager.ShowUI<QualifyingGuessInfoView>().SetData(info, CurData);
                    });
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[880]);
                }
                   
            });
            Btn_Battle_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTAtt(CurData.LeitaiId);
            });
            Btn_UnBattle_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTQuit(CurData.LeitaiId);
            });
        }
    }
}
