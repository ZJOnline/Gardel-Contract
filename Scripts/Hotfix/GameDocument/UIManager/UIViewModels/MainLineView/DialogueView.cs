using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;
using UnityEngine.EventSystems;
using DG.Tweening;
using Excel;
using System.Text.RegularExpressions;
using ExcelModelBase;
using HotfixExcel;
using ETHotfix.HttpPlatform;

namespace ETHotfix
{
    [UIViewModel("DialogueView", EnumUIType.Window)]
    public partial class DialogueView : UIViewModelBase
    {
        private List<int> PlotList;
        private int CurPlotId;
        private Action EndAction;
        private Plot afterPlot;
        bool isAnim;

        public float Shakeduration = 1f;

        private int DialogueViewType;
        private int iEpisodeId;
        private List<int> _watchedList = new List<int>();
     
        public Regex PATTERN;

        protected override void OnAwake()
        {
            Mask.EnableBlurEffect = true;
            var patt = string.Empty;
            foreach (Hotfix_PlotReplaceStr item in GameDocument.Instance.MainLineManager.PlotReplaceStr)
            {
                patt += item.id + '|';
            }
            patt = patt.TrimEnd('|');
            PATTERN = new Regex(patt);
            Mask.Visible = false;
            PlotList = new List<int>();
            GoBtn_ButtonEx.onClick.Add(() =>
            {
                OnClickContinue();
            });
            Bg_Image.AddListener(EventTriggerType.PointerClick, (baseData) =>
            {
                if (branchBg.gameObject.activeSelf)
                {
                    return;
                }
                if (baseData is PointerEventData pData)
                {
                    OnClickContinue();
                }
            });

            Skip_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            ClosetPlotControll.ClickAction = Hide;

        }

        private async void OnClickContinue()
        {
            if (isAnim)
            {
                return;
            }
            PlotList.Remove(CurPlotId);
            var config = GameDocument.Instance.MainLineManager.GetConfigByPlotId(CurPlotId);
            afterPlot = config;
            if (PlotList.Count > 0)
            {
                var nextPlot = GameDocument.Instance.MainLineManager.GetConfigByPlotId(PlotList[0]);
                if (nextPlot != null && nextPlot.type != config.type ||
                    nextPlot != null && nextPlot.name != config.name)
                {
                    AnimImage_DOTweenAnimation.DOPlayBackwards();
                    await Awaiters.Seconds(0.2f);
                }
            }
            else
            {
                AnimImage_DOTweenAnimation.DOPlayBackwards();
                await Awaiters.Seconds(0.2f);
            }
            anim.gameObject.SetActive(config != null && config.anim == 2);
            if (config != null && config.anim == 2)
            {
                anim.SetAlpha(0);
                var tween = anim.DOFade(1, 1);
                tween.Play();
                tween.OnCompleteEx(() =>
                {
                    anim.gameObject.SetActive(false);
                    if (PlotList.Count > 0)
                    {
                        SetData(PlotList, EndAction, DialogueViewType, iEpisodeId);
                    }
                    else
                    {
                        Hide();
                    }
                });
            }
            else
            {
                if (PlotList.Count > 0)
                {
                    SetData(PlotList, EndAction, DialogueViewType, iEpisodeId);
                }
                else
                {
                    Hide();
                }
            }
        }

        private bool state;

        public async void SetData(List<int> plotIdList, Action action = null, int type = 0, int EpisodeId = 0)
        {
            DialogueViewType = type;
            PlotList = plotIdList;
            Skip_ButtonEx.gameObject.SetActive(true);
            foreach (var item in PlotList)
            {
                var config = GameDocument.Instance.MainLineManager.GetConfigByPlotId(item);
                bool isBranch = config != null && config.branchlist.Count > 0;
                if (isBranch)
                {
                    Skip_ButtonEx.gameObject.SetActive(!isBranch);
                    break;
                }
            }
            if (type == 1)
            {
                iEpisodeId = EpisodeId;
            }
            if (action != null)
            {
                EndAction = action;
            }
            if (plotIdList.Count > 0)
            {
                CurPlotId = plotIdList[0];
                var config = GameDocument.Instance.MainLineManager.GetConfigByPlotId(CurPlotId);
                anim.gameObject.SetActive(config != null && config.anim == 1);
                if (config != null)
                {
                    WatchOnePlot(CurPlotId);
                    ShowImage.gameObject.SetActive(!string.IsNullOrEmpty(config.showimage));
                    ShowImage.SetSprite(config.showimage);

                    anim.gameObject.SetActive(config.anim == 1);
                    if (config.anim == 1)
                    {
                        anim.SetAlpha(1);
                        var tween = anim.DOFade(0, 1);
                        tween.Play();
                        tween.OnCompleteEx(() => { anim.gameObject.SetActive(false); });
                    }
                    LeftGo.SetActive(config.type == 1);
                    LeftNameImage.gameObject.SetActive(LeftGo.activeSelf);
                    RightGo.SetActive(config.type == 2);
                    RightNameImage_Image.gameObject.SetActive(RightGo.activeSelf);
                    dialogueText.text = PATTERN.Replace(GameDocument.Instance.StrLib[config.plotres].Replace("#PlayerName", GameDocument.Instance.PlayerManager.PlayerName), MatchHandle);

                    LeftName.text = config.image.Contains(GameManager.PlayerManager.zhujueStr) ? GameDocument.Instance.PlayerManager.PlayerName : GameDocument.Instance.StrLib[config.name];
                    RightName.text = config.image.Contains(GameManager.PlayerManager.zhujueStr) ? GameDocument.Instance.PlayerManager.PlayerName : GameDocument.Instance.StrLib[config.name];

                    LeftRes.gameObject.SetActive(config.type == 1 && !String.IsNullOrEmpty(config.image));
                    RightRes.gameObject.SetActive(config.type == 2 && !String.IsNullOrEmpty(config.image));

                    var halfImage = GameDocument.Instance.PlayerManager.GetStringMasterRes(config.image);
                    LeftRes.SetSprite(halfImage, true);
                    LeftRes.SyncSpritePivot();
                    LeftRes.SetNativeSize();
                    RightRes.SetSprite(halfImage, true);
                    RightRes.SyncSpritePivot();
                    RightRes.SetNativeSize();
                    GoBtn_ButtonEx.gameObject.SetActive(config.branchlist.Count == 0);
                    branchBg.gameObject.SetActive(config.branchlist.Count > 0);
                    branchNode_UIControlPool.UpdateList<int, DialogueBranchItem>(config.branchlist, (it) =>
                     {
                         it.clickAction = OnClickBranch;
                     });
                    state = textNode_DOTweenAnimation.gameObject.activeSelf;
                    textNode_DOTweenAnimation.gameObject.SetActive(!(config.plotres == 81111111));
                    if (config.anim == 3)
                    {
                        isAnim = true;
                        GameDocument.Instance.UIManager.WindowShaker.duration = Shakeduration;
                        GameDocument.Instance.UIManager.WindowShaker.Shake();
                        await Awaiters.Seconds(GameDocument.Instance.UIManager.WindowShaker.duration);
                        isAnim = false;
                    }

                    if (afterPlot == null || afterPlot != null && afterPlot.type != config.type ||
                        afterPlot != null && afterPlot.name != config.name ||
                        state != textNode_DOTweenAnimation.gameObject.activeSelf && textNode_DOTweenAnimation.gameObject.activeSelf)
                    {

                        //if (config.type == 3)
                        //{
                        //    //ShowImage.SetSprite(config.showimage, true);
                        //    //ShowImage.transform.SetAsFirstSibling();
                        //}
                        //else if (config.type == 4)
                        //{
                        //    //ShowImage.SetSprite(config.showimage, true);
                        //    //ShowImage.transform.SetAsLastSibling();
                        //}
                        //else
                        {
                            isAnim = true;
                            AnimImage_DOTweenAnimation.DORestart();
                            await Awaiters.Seconds(0.2f);
                            isAnim = false;
                        }
                    }

                    if (config.anim == 4)
                    {
                        isAnim = true;
                        GameDocument.Instance.UIManager.WindowShaker.duration = Shakeduration;
                        GameDocument.Instance.UIManager.WindowShaker.Shake();
                        await Awaiters.Seconds(GameDocument.Instance.UIManager.WindowShaker.duration);
                        isAnim = false;
                    }
                }
                else { Hide(); }
            }
            else
            {
                Hide();
            }
        }

        private string MatchHandle(Match match)
        {
            var Config = GameDocument.Instance.MainLineManager.GetPlotReplaceStr(match.Value);
            if (Config != null)
            {
                return match.Result(GameDocument.Instance.StrLib[GameDocument.Instance.PlayerManager.Sex == 1 ? Config.male : Config.female]);
            }
            return string.Empty;
        }

        private void OnClickBranch(int PlotId)
        {
            GameDocument.Instance.MainLineManager.Choosemainlineplot(PlotId, DialogueViewType, iEpisodeId);
            var Newconfig = GameDocument.Instance.MainLineManager.GetConfigByPlotId(PlotId);
            if (Newconfig != null && Newconfig.nextplotidlist.Count > 0)
            {
                if (isAnim)
                {
                    return;
                }
                PlotList.Clear();
                PlotList.AddRange(Newconfig.nextplotidlist);
                OnClickContinue();
            }
            else
            {
                Hide();
            }
        }

        protected override void OnHide()
        {
            afterPlot = null;
            ReportDialogue();
            if (GameDocument.Instance.MainLineManager.PlotReward != null)
            {
                CommGetView.Invoke(GameDocument.Instance.MainLineManager.PlotReward).HideAction = () => EndAction?.Invoke();
                GameDocument.Instance.MainLineManager.PlotReward = null;
            }
            else
            {
                EndAction?.Invoke();
            }
        }

        protected override void OnWillShow()
        {

        }
        protected override async ETTask OnWillHide()
        {
            //AnimImage_DOTweenAnimation.DOPlayBackwards();
            //await Awaiters.Seconds(0.2f);
        }


        #region 埋点
        private void WatchOnePlot(int plotId)
        {
            if (IsNeedReportPlot(plotId))
            {
                _watchedList.Add(plotId);
            }
        }

        private void ReportDialogue()
        {
            var skipList = new List<int>();
            if (PlotList.Count > 0)
            {
                PlotList.RemoveAt(0);
                foreach (var plot in PlotList)
                {
                    if (IsNeedReportPlot(plot))
                    {
                        skipList.Add(plot);
                    }
                }
            }
            HttpPlatformInterface.ReportPlot(HttpPlatformInterface.ReportPlotEnum.Dialogue, _watchedList, skipList);
            _watchedList.Clear();
        }

        private bool IsNeedReportPlot(int plotId)
        {
            var list = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_GameConfig>()["id"][1].reportmainlinedialogue;
            return list.Contains(plotId);
        }
        #endregion
    }


}
