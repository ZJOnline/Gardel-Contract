using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using System.Linq;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("MainLineEpisodeNodeView", EnumUIType.Page)]
    public partial class MainLineEpisodeNodeView : UIViewModelBase,IRevertableUI
    {

        private List<MainLineEpisodeNodePoint> mainLineEpisodeNodePoints = new List<MainLineEpisodeNodePoint>();

        private EpisodeInfo EpisodeInfo;
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);

            Btn_ReView_ButtonEx.onClick.Add(() =>
            {
                if (EpisodeInfo != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<MainLineEpisodePlotReView>().SetData(EpisodeInfo);
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineEpisodeManager.EpisodeInfoChanged += ChangeData;
            SetData(GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo);
            GameDocument.Instance.MainLineEpisodeManager.Enterepisode(GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo.EpisodeId);

            if (GameDocument.Instance.MainLineEpisodeManager.ShowRewardList!=null)
            {
                CommGetView.Invoke(GameDocument.Instance.MainLineEpisodeManager.ShowRewardList);
                GameDocument.Instance.MainLineEpisodeManager.ShowRewardList = null;
            }
        }

        public void SetData(EpisodeInfo episodeInfo)
        {
            Res_Image.SetSprite(episodeInfo.MainLineEpisodeConfig.nodebgres,true);
            EpisodeInfo = episodeInfo;
            var width = Image_Image.rectTransform.rect.width / 2;
            var height = Image_Image.rectTransform.rect.height / 2;
            for (int i = 0; i < episodeInfo.MainLineEpisodeConfig.episondenodeid.Count; i++)
            {
                var nodeConfig = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(episodeInfo.MainLineEpisodeConfig.episondenodeid[i]);
                if (nodeConfig != null)
                {
                    var item = CreateChildController<MainLineEpisodeNodePoint>(MainLineEpisodeNodePoint.AssetList.MainLineEpisodeNodePoint, Image_Image.transform);
                    item.SetData(episodeInfo, nodeConfig);
                    item.ClickAction = ClickPointItem;
                    mainLineEpisodeNodePoints.Add(item);
                    mainLineEpisodeNodePoints[i].gameObject.transform.localPosition = new Vector3(nodeConfig.x, nodeConfig.y);
                }
            }
            Btn_ReView_ButtonEx.gameObject.SetActive(EpisodeInfo.MainLineEpisodeConfig.episondenodeid.IndexOf(EpisodeInfo.CurEpisodeNodeId) > 0);
            if (EpisodeInfo.GetBattlePlot())
            {
                var config = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(episodeInfo.CurEpisodeNodeId);

                if (config != null)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(config.laterplot), () =>
                        {
                            GameDocument.Instance.MainLineEpisodeManager.UpdateEpisodeStep(EpisodeInfo.EpisodeId, config.id, EpisodeProgressType.EptChatAfterFight);
                        }, 1, EpisodeInfo.EpisodeId);
                    }
                }
                EpisodeInfo.RestOldProgress();
            }
        }

        private void ClickPointItem(MainLineEpisodeNodeConfig mainLineEpisodeNode)
        {
            if (EpisodeInfo.CurEpisodeNodeId == mainLineEpisodeNode.id)
            {
                if (EpisodeInfo.Step == EpisodeProgressType.EptNull)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(mainLineEpisodeNode.beforeplot), () =>
                        {
                            GameDocument.Instance.MainLineEpisodeManager.UpdateEpisodeStep(EpisodeInfo.EpisodeId, mainLineEpisodeNode.id, EpisodeProgressType.EptChatBeforeFight, () =>
                             {
                                 if (mainLineEpisodeNode.fightmakeid > 0)
                                 {
                                     if (mainLineEpisodeNode.type == 1)
                                         GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteEpisodeGeneral, mainLineEpisodeNode.fightmakeid, mainLineEpisodeNode.id.ToString());
                                     if (mainLineEpisodeNode.type == 2)
                                         GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteEpisodeSpecial, mainLineEpisodeNode.fightmakeid, mainLineEpisodeNode.id.ToString());
                                 }
                             });
                        }, 1, EpisodeInfo.EpisodeId);
                    }
                }
                else if (EpisodeInfo.Step == EpisodeProgressType.EptChatBeforeFight)
                {
                    if (mainLineEpisodeNode.fightmakeid > 0)
                    {
                        if (mainLineEpisodeNode.type == 1)
                            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteEpisodeGeneral, mainLineEpisodeNode.fightmakeid, mainLineEpisodeNode.id.ToString());
                        if (mainLineEpisodeNode.type == 2)
                            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteEpisodeSpecial, mainLineEpisodeNode.fightmakeid, mainLineEpisodeNode.id.ToString());
                    }
                }
                else if (EpisodeInfo.Step == EpisodeProgressType.EptFight)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(mainLineEpisodeNode.laterplot), () =>
                        {
                            GameDocument.Instance.MainLineEpisodeManager.UpdateEpisodeStep(EpisodeInfo.EpisodeId, mainLineEpisodeNode.id, EpisodeProgressType.EptChatAfterFight);
                        }, 1, EpisodeInfo.EpisodeId);
                    }
                }
            }
        }

        private void ChangeData()
        {
            EpisodeInfo = GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo;
            foreach (var item in mainLineEpisodeNodePoints)
            {
                item.Refresh(GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo);
            }
            Btn_ReView_ButtonEx.gameObject.SetActive(EpisodeInfo.MainLineEpisodeConfig.episondenodeid.IndexOf(EpisodeInfo.CurEpisodeNodeId) > 0);
            if (EpisodeInfo.GetBattlePlot())
            {
                var config = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(EpisodeInfo.CurEpisodeNodeId);

                if (config != null)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(config.laterplot), () =>
                        {
                            GameDocument.Instance.MainLineEpisodeManager.UpdateEpisodeStep(EpisodeInfo.EpisodeId, config.id, EpisodeProgressType.EptChatAfterFight);
                        }, 1, EpisodeInfo.EpisodeId);
                    }
                }
                EpisodeInfo.RestOldProgress();
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineEpisodeManager.ShowRewardList = null;
            GameDocument.Instance.MainLineEpisodeManager.EpisodeInfoChanged -= ChangeData;
            for (int i = 0; i < mainLineEpisodeNodePoints.Count; i++)
            {
                mainLineEpisodeNodePoints[i].Dispose();
            }
            mainLineEpisodeNodePoints.Clear();
        }

        public void RevertUI()
        {
            ChangeData();
        }
    }
}
