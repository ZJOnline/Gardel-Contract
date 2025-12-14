using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    [UIViewModel("MainLineEpisodePlotReView", EnumUIType.Window)]
    public partial class MainLineEpisodePlotReView : UIViewModelBase
    {
        private EpisodeInfo episodeInfo;
        protected override void OnAwake()
        {
            Mask.Alpha = 0.7f;
        }
        public void SetData(EpisodeInfo info)
        {
            episodeInfo = info;
            List<EpisodePlotReviewData> plotreviews = new List<EpisodePlotReviewData>();
            List<MainLineEpisodePlotReviewConfig> Temp = new List<MainLineEpisodePlotReviewConfig>();
            foreach (var item in info.MainLineEpisodeConfig.episondenodeid)
            {
                if (info.isFinish || item < info.CurEpisodeNodeId)
                {
                    #region aaaa
                    //  var NodeConfig = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(item);
                    //  if (NodeConfig != null)
                    //  {
                    //      int flag = 0;
                    //      var PlotRe = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(NodeConfig.reviewplot);
                    //      if (PlotRe != null)
                    //      {
                    //          plotreviews.Add(new EpisodePlotReviewData() { Plot = PlotRe.id, EpisodeInfo = info });
                    //      }
                    //      while (PlotRe != null && PlotRe.nextid > 0 ||
                    //      PlotRe != null && PlotRe.branchlist.Count > 0)
                    //      {
                    //          flag++;//·ÀÖ¹ËÀÑ­»·
                    //          if (PlotRe.nextid > 0)
                    //          {
                    //              PlotRe = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(PlotRe.nextid);
                    //              if (PlotRe != null)
                    //                  plotreviews.Add(new EpisodePlotReviewData() { Plot = PlotRe.id, EpisodeInfo = info });
                    //          }
                    //          else if (PlotRe != null && PlotRe.branchlist.Count > 0)
                    //          {
                    //              for (int i = 0; i < PlotRe.branchlist.Count; i++)
                    //              {
                    //                  var tempConfig = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(PlotRe.branchlist[i]);
                    //                  if (tempConfig != null && info.SelectPlotId.Contains(tempConfig.plotid))
                    //                  {
                    //                      if (tempConfig.nextid > 0)
                    //                      {
                    //                          PlotRe = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(tempConfig.nextid);
                    //                          if (PlotRe != null)
                    //                              plotreviews.Add(new EpisodePlotReviewData() { Plot = PlotRe.id, EpisodeInfo = info });
                    //                      }
                    //                      else
                    //                      {
                    //                          plotreviews.Add(new EpisodePlotReviewData() { Plot = PlotRe.id, EpisodeInfo = info });
                    //                      }
                    //                      break;
                    //                  }
                    //              }
                    //          }
                    //          if (flag >= 500)
                    //          {
                    //              break;
                    //          }
                    //      }
                    //  }

                     #endregion
                    var NodeConfig = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(item);
                    if (NodeConfig != null)
                    {
                        var PlotRe = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(NodeConfig.reviewplot);
                        if (PlotRe != null)
                            GetAllPlot(plotreviews, info.SelectPlotId, PlotRe.id, info);
                    }
                }
            }
            ReviewListScrollView_LoopListView.UpdateList<EpisodePlotReviewData, MainLineEpisodePlotReViewItem>(this, plotreviews);
        }



        private void GetAllPlot(List<EpisodePlotReviewData> plotreviews,List<int> selectPlot, int id, EpisodeInfo info)
        {
            plotreviews.Add(new EpisodePlotReviewData() { Plot = id, EpisodeInfo = info });
            var PlotRe = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(id);
            if (PlotRe != null && PlotRe.nextid > 0)
            {
                GetAllPlot(plotreviews,selectPlot, PlotRe.nextid, info);
            }
            else if (PlotRe != null && PlotRe.branchlist.Count > 0)
            {
                for (int i = 0; i < PlotRe.branchlist.Count; i++)
                {
                    var tempConfig = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(PlotRe.branchlist[i]);
                    if (tempConfig != null && selectPlot.Contains(tempConfig.plotid))
                    {
                        if (tempConfig.nextid > 0)
                        {
                            GetAllPlot(plotreviews, selectPlot, tempConfig.nextid, info);
                        }
                        else
                        {
                            plotreviews.Add(new EpisodePlotReviewData() { Plot = tempConfig.id, EpisodeInfo = info });
                            return;
                        }
                        break;
                    }
                }
            }
            return;
        }
    }

    public class EpisodePlotReviewData
    {
        public EpisodeInfo EpisodeInfo;
        public int Plot;

    }
}
