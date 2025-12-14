using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("PetEscapeActivityView", EnumUIType.Window)]
    public partial class PetEscapeActivityView : UIViewModelBase, IRevertableUI
    {

        PetEscapeManager manager;
        Tweener to;


        protected override void OnAwake()
        {
            StartGameButton_ButtonEx.onClick.Add(OnStartGame);
            Btn_Close.onClick.Add(OnClose);
            rankBtn_ButtonEx.onClick.Add(OnOpenRankWindow);
            rankRewardBtn_ButtonEx.onClick.Add(OnOpenRewardRank);
            helpBtn_ButtonEx.onClick.Add(OnHelp);
            manager = GameDocument.Instance.PetEscapeManager;

        }

        private void OnHelp()
        {
            GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(manager.Activity.ActivityDetails);
        }

        protected override void OnClickMask()
        {

        }
        void OnOpenRewardRank()
        {
            GameDocument.Instance.UIManager.ShowUI<RankActivityRewardView>().SetupData(manager.Activity);
        }
        private void OnOpenRankWindow()
        {
            GameDocument.Instance.UIManager.ShowUI<RankActivityWindow>().SetActivity(manager.Activity);
        }

        private void OnClose()
        {
            if (GamePanel.State == PetEscapeActivityView_GamePanel.GameState.EndGame ||
                GamePanel.State == PetEscapeActivityView_GamePanel.GameState.Free)
            {
                Hide();
            }
            else
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[5005008], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                {
                    if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        GamePanel.ReqGameOver();
                        Hide();
                    }
                });
            }
        }
        int gameDuration;


        private void OnStartGame()
        {
            if (manager.TimesLimit <= manager.PlayTimes)
                return;
            manager.ReqPetAvoidanceStart((s) =>
            {
                gameDuration = s;
                GameStartCountDown();
            });
        }

        private void GameStartCountDown()
        {
            notStartNode.gameObject.SetActive(false);
            if (to != null)
                to.Kill();
            countDownImg.gameObject.SetActive(true);
            GamePanel.Show();
            GamePanel.ReadyGame();
            countDownImg.SetSprite(UISpriteLoader.PetEscapeActivityView._mlddb_djs3);
            to = DOTween.To(() => 0, (number) =>
            {
                int countDonw = 3 - number;
                string spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs3;
                switch (countDonw)
                {
                    case 3:
                        spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs3;
                        break;
                    case 2:
                        spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs2;
                        break;
                    case 1:
                        spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs1;
                        break;
                    default:
                        if (countDonw <= 0)
                        {
                            spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs1;
                        }
                        else
                        {
                            spriteName = UISpriteLoader.PetEscapeActivityView._mlddb_djs3;
                        }
                        break;
                }
                countDownImg.SetSprite(spriteName);

            }, 2, 3).OnComplete(OnCountDownEnd);
        }
        void OnCountDownEnd()
        {
            countDownImg.gameObject.SetActive(false);
            GamePanel.StartGame(gameDuration);
        }

        protected override void OnShow()
        {
            GamePanel.Hide();
            countDownImg.gameObject.SetActive(false);
            OnRefreshView();
            manager.UpdateTimeAction += OnRefreshView;
            GamePanel.GameStateUpdateAction += GamePanel_GameStateUpdateAction;
        }

        private void GamePanel_GameStateUpdateAction(PetEscapeActivityView_GamePanel.GameState gameState)
        {
            switch (gameState)
            {
                case PetEscapeActivityView_GamePanel.GameState.Free:
                    TitleImage.SetSprite(UISpriteLoader.PetEscapeActivityView._mlddb_bt);
                    notStartNode.gameObject.SetActive(true);
                    break;
                case PetEscapeActivityView_GamePanel.GameState.EndGame:
                    TitleImage.SetSprite(UISpriteLoader.PetEscapeActivityView._mlddb_jies);
                    notStartNode.gameObject.SetActive(true);
                    break;
                case PetEscapeActivityView_GamePanel.GameState.Playing:
                    notStartNode.gameObject.SetActive(false);
                    break;
                case PetEscapeActivityView_GamePanel.GameState.Ready:
                    notStartNode.gameObject.SetActive(false);
                    break;
                default:
                    break;
            }
        }

        protected override void OnHide()
        {
            if (to != null)
                to.Kill();
            manager.UpdateTimeAction -= OnRefreshView;
            GamePanel.GameStateUpdateAction -= GamePanel_GameStateUpdateAction;
        }
        void OnRefreshView()
        {
            playNumber_Text.text = (manager.TimesLimit - manager.PlayTimes).TargetColorByConComMax(manager.TimesLimit);
        }

        public void RevertUI()
        {
            if (GamePanel.State == PetEscapeActivityView_GamePanel.GameState.Playing)
            {
                manager.ReqPetAvoidanceStatus((s) =>
                {
                    if (s == PetAvoidanceStatus.PasNotInGame)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[5005009],
                            MessageBox.MessageBoxStyleFlag.BTN_OK, (callback) =>
                        {
                            if (callback == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GamePanel.GameOver();
                            }
                        });
                    }
                    else if (s == PetAvoidanceStatus.PasInGame)
                    {
                        if (GamePanel.IsClientGameOver)//服务器没同步
                        {
                            GamePanel.ReqGameOver();
                        }
                    }
                });
            }
        }
    }
}
