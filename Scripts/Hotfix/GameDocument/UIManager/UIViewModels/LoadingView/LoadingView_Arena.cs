using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using System.Collections;
using System;
using FightLogic_Hotfix.Scripts.Data;

namespace ETHotfix
{
    public class LoadingView_Arena : UIControllerBase, LoadingView.ILoadingStyle, IUIUpdator
    {
        [UIFieldInit("loadingProgressLeft")]
        public UnityEngine.UI.Slider loadingProgressLeft;
        [UIFieldInit("LoadingProgressRight")]
        public UnityEngine.UI.Slider LoadingProgressRight;
        [UIFieldInit("Animation")]
        public Animation Animation;
        [UIFieldInit("WaitPlayerNode")]
        public TextTimer WaitPlayerNode;
        [UIFieldInit("WinCount")]
        public TextEx WinCount;
        [UIFieldInit("BuffDesc")]
        public TextEx BuffDesc;

        float m_targetProgress;
        float m_startprogress;
        float m_time;
        float m_maxTime = 0.2f;

        public LoadingView.EnumStyleState StyleState { get; private set; }

        void _setLoadingProgress(float progress)
        {
            m_startprogress = loadingProgressLeft.value;
            m_targetProgress = progress;
            m_time = 0;
        }

        protected override void OnShow()
        {
            loadingProgressLeft.value = 0;
            LoadingProgressRight.value = 0;

            WaitPlayerNode.gameObject.SetActive(false);
            WinCount.gameObject.SetActive(false);
            BuffDesc.gameObject.SetActive(false);
            switch (GameDocument.Instance.FightManager.BattleSubType)
            {
                case BattleSubTypeEnum.BsteMatchArenaLeitai:
                case BattleSubTypeEnum.BsteArena:
                    long winCount = GameDocument.Instance.FightManager.EnemyPlayerInfo.GetPlayerExtDataTxt(PlayerExtDataEnum.PedeArenaLtWinNum);
                    if (winCount > 0)
                    {
                        WinCount.gameObject.SetActive(true);
                        BuffDesc.gameObject.SetActive(true);
                        WinCount.text = string.Format(GameDocument.Instance.StrLib[7716], winCount);
                        BuffDesc.text = GameDocument.Instance.MatchArenaLTManager.GetDefWinDesc((int)winCount);
                    }
                    break;
                default:
                    break;
            }
        }

        public void OnUpdate()
        {
            if (m_targetProgress != SceneSwitcher.LoadProgressValue)
            {
                _setLoadingProgress(SceneSwitcher.LoadProgressValue);
            }

            m_time += Time.deltaTime;
            loadingProgressLeft.value = Mathf.SmoothStep(m_startprogress, m_targetProgress, m_time / m_maxTime);
            LoadingProgressRight.value = Mathf.SmoothStep(m_startprogress, m_targetProgress, m_time / m_maxTime);
        }

        public IEnumerator EndAnimation()
        {
            StyleState = LoadingView.EnumStyleState.Ending;

            if (GameDocument.Instance.FightManager.IsInBattle && !GameDocument.Instance.FightManager.IsFightStart)
            {
                WaitPlayerNode.gameObject.SetActive(true);
                WaitPlayerNode.SetTime(TimeSpan.FromSeconds(GameDocument.Instance.GameConfig.fightwaittimeout), (ts) => string.Format(GameDocument.Instance.StrLib[2598], ts.ToSecondString()));
                yield return new WaitUntil(() => GameDocument.Instance.FightManager.IsFightStart);
                WaitPlayerNode.gameObject.SetActive(false);
            }

            AudioManager.PlaySound(142);
            Animation.Play("ui_jjc_vs_02");
            yield return new WaitUntil(() => !Animation.isPlaying);


            StyleState = LoadingView.EnumStyleState.End;
            yield break;
        }

        public IEnumerator StartAnimation(LoadingView.ViewSubStyle subStyle)
        {
            StyleState = LoadingView.EnumStyleState.Starting;
            Animation.Play("ui_jjc_vs_01");
            yield return new WaitUntil(() => !Animation.isPlaying);
            StyleState = LoadingView.EnumStyleState.Idle;
            yield break;
        }
    }
}
