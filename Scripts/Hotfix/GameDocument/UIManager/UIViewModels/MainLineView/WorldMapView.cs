using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System.Linq;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;

namespace ETHotfix
{
    [UIViewModel("WorldMapView", EnumUIType.Page)]
    public partial class WorldMapView : UIViewModelBase
    {
        private WorldMapViewNode worldNode;
        private int MapType;

        private bool isShow = true;
        private TweenerCore<Vector3, Vector3, VectorOptions> doRotatoin;
        private float ShowPos;
        private Tweener doMove;
        public List<int> isShowEffect;

        private bool Complete = true;
        protected override void OnAwake()
        {
            ShowPos = Grid_Image.rectTransform.localPosition.x;
            isShowEffect = new List<int>();
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            CurrencyBar1.SetType(GameManager.MoneyType.Gold);
            CurrencyBar2.SetType(GameManager.MoneyType.Diamond);

            foreach (var item in Toggle_WorldMapViewChooseBtn)
            {

                item.action = BtnClick;
            }

            SuoButton_ButtonEx.onClick.Add(()=> {
                if (Complete)
                {
                    Complete = false;
                    if (isShow)
                    {
                        doRotatoin?.Kill();
                        doRotatoin = ILDotween.To(
                            () => vector,
                            (value) =>
                            {
                                vector = value;
                                jiant_Image.transform.SetRotatoin(value.x, value.y, value.z);
                            },
                             Vector3.zero,
                            0.5f
                            );
                        doMove?.Kill();

                        doMove = Grid_Image.rectTransform.DOLocalMoveX((Grid_Image.rectTransform.localPosition.x + Grid_Image.rectTransform.rect.width - 100), 0.5f);
                        doMove.OnCompleteEx(() =>
                        { isShow = false; Complete = true; });

                    }
                    else
                    {
                        doRotatoin?.Kill();
                        doRotatoin = ILDotween.To(
                            () => vector,
                            (value) =>
                            {
                                jiant_Image.transform.SetRotatoin(value.x, value.y, value.z);
                                vector = value;
                            },
                   new Vector3(0, 0, 180f),
                        0.5f
                            );
                        doMove?.Kill();
                        doMove = Grid_Image.rectTransform.DOLocalMoveX(ShowPos, 0.5f);
                        doMove.OnCompleteEx(() => { isShow = true; Complete = true; });
                    }
                }
            });
        }
        Vector3 vector = new Vector3(0, 0, 180f);
        private void BtnClick(int mapType)
        {
            if (MapType != mapType)
            {
                LoadWorldMapRes(mapType);
                var curConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(GameDocument.Instance.MainLineManager.CurChapterId);
                Toggle_WorldMapViewChooseBtn.ForEach(s => s.gameObject.SetActive(curConfig != null && curConfig.maptype > 1 && s.MapType <= curConfig.maptype));
                ArrowObject.SetActive(false);
            }
        }

        protected override void OnShow()
        {
            Debug.Log($"{GameDocument.Instance.MainLineManager.ReallyOldChapterId}<=======");

            int chapterId = GameDocument.Instance.MainLineManager.CurChapterId;

            if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Count > 0)
            {
                chapterId = GameDocument.Instance.MainLineManager.ReallyOldChapterId;

            }
            ArrowObject.SetActive(false);
            var curConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(chapterId);
            if (curConfig != null)
            {
                var allChapter = GameDocument.Instance.MainLineManager.GetAllChapterMission(curConfig.maptype);
                if (worldNode == null)
                {
                    MapType = curConfig.maptype;
                    worldNode = CreateChildController<WorldMapViewNode>(curConfig.worldmapres, MapNode.transform);
                }
                else
                {
                    if (worldNode != null && MapType != curConfig.maptype)
                    {
                        worldNode.Dispose();
                        MapType = curConfig.maptype;
                        worldNode = CreateChildController<WorldMapViewNode>(curConfig.worldmapres, MapNode.transform);
                    }
                }

                if (worldNode != null)
                {
                    worldNode.SetData(allChapter);
                }
                Toggle_WorldMapViewChooseBtn.ForEach(s => s.gameObject.SetActive(MapType > 1 && s.MapType <= curConfig.maptype));
                Toggle_WorldMapViewChooseBtn.ForEach(s => s.Toggle_Toggle.isOn = s.MapType == MapType);
                CurImage.SetSprite(CommonTools.GetMainlineMissionMapTypeIcon(MapType,true));
                CurText_LocalizationText.text = CommonTools.GetMainlineMissionMapTypeName(MapType);
                if (GameDocument.Instance.MainLineManager.NewUnLockChapterId.Count > 0)
                {
                    var newConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(GameDocument.Instance.MainLineManager.CurChapterId);
                    var oldConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(GameDocument.Instance.MainLineManager.ReallyOldChapterId);
                    if (newConfig.maptype != oldConfig.maptype)
                    {
                        StartCoroutine(AnimO());
                    }
                    else
                    {
                        ScrollView.gameObject.SetActive(curConfig != null && curConfig.maptype > 1);
                    }
                }
                else
                {
                    ScrollView.gameObject.SetActive(curConfig != null && curConfig.maptype > 1);
                }
            }
        }
        public IEnumerator AnimO()
        {
            var curConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(GameDocument.Instance.MainLineManager.CurChapterId);
            if (curConfig.maptype > 1)
            {
                if (!isShowEffect.Contains(GameDocument.Instance.MainLineManager.CurChapterId))
                {
                    //yield return new WaitForSeconds(1f);
                    //var teffect = CreateUIEffect(UIEffectloader.ui_yqsl_gongxitongguan, gameObject.transform);
                    //yield return new WaitForSeconds(1f);
                    //ReleaseUIEffect(teffect);
                    GameDocument.Instance.UIManager.ShowUI<WorldMapPassView>().SetData(GameDocument.Instance.MainLineManager.ReallyOldChapterId, GameDocument.Instance.MainLineManager.CurChapterId);
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<WorldMapPassView>();
                    while (view != null && view.UIState != EnumViewState.Hidden)
                    {
                        yield return null;
                    }
                    isShowEffect.Add(GameDocument.Instance.MainLineManager.CurChapterId);
                }
                foreach (var item in Toggle_WorldMapViewChooseBtn)
                {
                    if (item.MapType == curConfig.maptype)
                    {
                        ArrowObject.SetParent(item.gameObject.transform);
                        ArrowObject.transform.localPosition = new Vector3(0, -80, 0);
                        ArrowObject.SetActive(true);
                        break;
                    }
                }
            }
            Toggle_WorldMapViewChooseBtn.ForEach(s => s.gameObject.SetActive(curConfig != null && curConfig.maptype > 1 && s.MapType <= curConfig.maptype));
            CurImage.SetSprite(CommonTools.GetMainlineMissionMapTypeIcon(curConfig.maptype));
            CurText_LocalizationText.text = CommonTools.GetMainlineMissionMapTypeName(curConfig.maptype);
            ScrollView.gameObject.SetActive(curConfig.maptype > 1);
        }
        private void LoadWorldMapRes(int mapType)
        {
            var allChapter = GameDocument.Instance.MainLineManager.GetAllChapterMission(mapType);
            CurImage.SetSprite(CommonTools.GetMainlineMissionMapTypeIcon(mapType,true));
            CurText_LocalizationText.text = CommonTools.GetMainlineMissionMapTypeName(mapType);
            //Grid_ContentSizeFitter.gameObject.SetActive(mapType > 1);
            if (allChapter.Count > 0)
            {
                if (worldNode == null)
                {
                    MapType = mapType;
                    worldNode = CreateChildController<WorldMapViewNode>(allChapter[0].worldmapres, MapNode.transform);
                }
                else
                {
                    if (worldNode != null && MapType != mapType)
                    {
                        worldNode.Dispose();
                        MapType = mapType;
                        worldNode = CreateChildController<WorldMapViewNode>(allChapter[0].worldmapres, MapNode.transform);
                    }
                }

                if (worldNode != null)
                {
                    worldNode.SetData(allChapter);
                }
            }
        }
    }
}
