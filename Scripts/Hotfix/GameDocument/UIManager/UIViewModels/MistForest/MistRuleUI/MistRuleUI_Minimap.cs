using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using BattlePlayerInfo = GameClass.BattlePlayerInfo;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine.U2D;
using Excel;
using System.Linq;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using static ETHotfix.MistMinimapUnitObj;

namespace ETHotfix
{
    public class MistRuleUI_Minimap : UIControllerBase, IUIUpdator, IMistRuleUI, IHeedCallUI
    {
        [UIFieldInit("selfItem")]
        public GameObject selfItem;
        [UIFieldInit("selfVision")]
        public Image visionArea;
        [UIFieldInit("mateItem")]
        public MistRuleUI_MinimapItem ItemTemplate;
        [UIFieldInit("MiniMap")]
        public Image MiniMap;
        [UIFieldInit("safeRegion")]
        public Image safeRegion;
        [UIFieldInit("bossItem")]
        public GameObject bossItem;
        [UIFieldInit("coord_Text")]
        public Text coord_Text;
        [UIFieldInit("mapName_Text")]
        public Text mapName_Text;
        [UIFieldInit("WantItem")]
        public CImage WantItem;
        [UIFieldInit("MapBorder")]
        public RectTransform MapBorder;
        [UIFieldInit("zoom")]
        public UnityEngine.UI.Image zoom_Image;
        [UIFieldInit("zoom")]
        public ButtonEx zoom_ButtonEx;

        private GameObjectPool m_UnitObjectPool;
        private GameObject unitObjectTemplate;

        private Vector3 InitPos;

        public Vector2 MapScaleFactor { get; private set; }

        private Dictionary<long, MistRuleUI_MinimapItem> runTimeItems = new Dictionary<long, MistRuleUI_MinimapItem>();

        Dictionary<long, MistUnit> showUnitsDic = new Dictionary<long, MistUnit>();
        Dictionary<long, MistMinimapUnitObj> showUIunitObjDic = new Dictionary<long, MistMinimapUnitObj>();
        Dictionary<int, MistMinimapUnitObj> showUIScheduleObjDic = new Dictionary<int, MistMinimapUnitObj>();
        private string abName;

        float yoffest;
        float xoffest;

        float mapScale = 5.4f;

        protected override void OnAwake()
        {
            visionArea.gameObject.SetActive(false);
            zoom_ButtonEx.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MistForestMinimapView>();
                if (view == null || view != null && view.UIState == EnumViewState.Hidden)
                {
                    GameDocument.Instance.UIManager.ShowUI<MistForestMinimapView>();
                }
                else
                {
                    view.Hide();
                }

            });
            GameDocument.Instance.ResourcesManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE);
            ItemTemplate.gameObject.SetActive(false);
            bossItem.SetActive(false);
            WantItem.gameObject.SetActive(false);

            var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(MistMinimapUnitObj));
            abName = abInfo.UIControllerAssetBundleName;
            var prefabName = abInfo.UIControllerAssetName;
            GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
            unitObjectTemplate = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            m_UnitObjectPool = GameObjectPool.CreateSetScalePool("UnitObjectPool", gameObject.transform);
            InitPos = GameDocument.Instance.UIManager.ScreenToWorldPos(TransObjUtil.screenCenter);
            xoffest = MiniMap.rectTransform.rect.width / 2 - MapBorder.rect.width / 2;
            yoffest = MiniMap.rectTransform.rect.height / 2 - MapBorder.rect.height / 2;
        }

        protected override void OnDispose()
        {
            GameDocument.Instance.ResourcesManager.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE);
            m_UnitObjectPool.ClearAll();
            unitObjectTemplate = null;
            GameDocument.Instance.UIManager.ResourcesComponent.UnloadBundle(abName);
        }

        protected override void OnShow()
        {
            var texAtlas = GameDocument.Instance.ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE, ProjectStringConfig.MIST_TEXTURE_ATLAS_NAME) as SpriteAtlas;
            if (texAtlas != null && MistBattleEnvironment.Instance != null)
            {
                string texName = $"mist_minimap_{MistBattleEnvironment.Instance.MapId}";
                MiniMap.sprite = texAtlas.GetSprite(texName);
                if (MiniMap.sprite != null)
                {
                    MapScaleFactor = new Vector2(MiniMap.rectTransform.rect.width / (MiniMap.sprite.rect.width / mapScale), MiniMap.rectTransform.rect.height / (MiniMap.sprite.rect.height / mapScale));
                }
                UpdateTeammateItem();
                UpdateSafeRegion();
                InitShowUnitObj();
            }
            EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, OnTeamInfoChanged);
            EventManager.Regist(HotfixEventId.MistShowBossKeyPos, OnBossKeyShowEffect);
            //EventManager.Regist(EventId.OnMistLocalPlayerPositionChanged, UpdateTopTipCoord);
            EventManager.Regist(EventId.OnMistMazeLeveChanged, UpdateTopTipMapName);
            EventManager.Regist(HotfixEventId.MistMapWantedPlayerChanged, OnWantedPlayerShowEffect);
            EventManager.Regist(EventId.OnMistAddMiniMapUnit, OnAddUnitShowMiniMap);
            EventManager.Regist(EventId.OnMistRemoveMiniMapUnit, OnRemoveUnitShowMiniMap);
        }

        protected override void OnHide()
        {
            foreach (var item in showUIunitObjDic.Values)
            {
                item.Dispose();
                m_UnitObjectPool.Release(item.gameObject);
            }
            showUIunitObjDic.Clear();

            foreach (var item in showUIScheduleObjDic.Values)
            {
                item.Dispose();
                m_UnitObjectPool.Release(item.gameObject);
            }
            showUIScheduleObjDic.Clear();

            EventManager.UnRegist(HotfixEventId.MistShowBossKeyPos, OnBossKeyShowEffect);
            EventManager.UnRegist(EventId.OnMistLocalPlayerTeamInfoChanged, OnTeamInfoChanged);
            //EventManager.UnRegist(EventId.OnMistLocalPlayerPositionChanged, UpdateTopTipCoord);
            EventManager.UnRegist(EventId.OnMistMazeLeveChanged, UpdateTopTipMapName);
            EventManager.UnRegist(HotfixEventId.MistMapWantedPlayerChanged, OnWantedPlayerShowEffect);
            EventManager.UnRegist(EventId.OnMistAddMiniMapUnit, OnAddUnitShowMiniMap);
            EventManager.UnRegist(EventId.OnMistRemoveMiniMapUnit, OnRemoveUnitShowMiniMap);
        }

        private void InitShowUnitObj()
        {
            showUnitsDic = MistBattleEnvironment.Instance.UnitSystem.GetAllUnitsShowInMiniMap();
            foreach (var item in showUnitsDic.Keys)
            {
                var mistUnit = showUnitsDic[item];
                if (!showUIunitObjDic.ContainsKey(item))
                {
                    CreateMistUnitObj(item, mistUnit);
                }
            }

            var scheduleDic = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.ScheduleDic;
            foreach (var item in scheduleDic.Keys)
            {
                CreateMistScheduleObj(item);
            }
        }

        private void CreateMistUnitObj(long unitId, MistUnit mistUnit)
        {
            var mineGo = m_UnitObjectPool.Get(unitObjectTemplate, MiniMap.transform);
            mineGo.transform.localPosition = mistUnit.MiniMapPosition * MapScaleFactor;
            var unitGo = AddMissingController<MistMinimapUnitObj>(mineGo);
            unitGo.SetUnitData(ParentType.RuleUI_Minimap, mistUnit);
            showUIunitObjDic.Add(unitId, unitGo);
        }

        private void CreateMistScheduleObj(int sheduleCfgId)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MistScheduleConfig>()["id"][sheduleCfgId];
            if (config.showinminimapwhenclosing.Count > 1)
            {
                var miniGo = m_UnitObjectPool.Get(unitObjectTemplate, MiniMap.transform);
                var unityPosition = MistUnit.GridPos2UnityPos(new Vector2Int(config.showinminimapwhenclosing[0], config.showinminimapwhenclosing[1]));
                miniGo.transform.localPosition = unityPosition * MapScaleFactor;
                var unitGo = AddMissingController<MistMinimapUnitObj>(miniGo);
                unitGo.SetScheduleData(ParentType.RuleUI_Minimap, config);
                showUIScheduleObjDic.Add(sheduleCfgId, unitGo);
            }
        }

        private void OnAddUnitShowMiniMap(object oUnitId)
        {
            if (oUnitId is long unitId)
            {
                showUnitsDic = MistBattleEnvironment.Instance.UnitSystem.GetAllUnitsShowInMiniMap();
                if (showUnitsDic.ContainsKey(unitId) && !showUIunitObjDic.ContainsKey(unitId))
                {
                    CreateMistUnitObj(unitId, showUnitsDic[unitId]);
                }
            }
        }
        private void OnRemoveUnitShowMiniMap(object oUnitId)
        {
            if (oUnitId is long unitId)
            {
                if (showUIunitObjDic.TryGetValue(unitId, out MistMinimapUnitObj unitObj))
                {
                    unitObj.gameObject.SetActive(false);
                    unitObj.Dispose();
                    m_UnitObjectPool.Release(unitObj.gameObject);
                    showUIunitObjDic.Remove(unitId);
                    showUnitsDic.Remove(unitId);
                }
            }
        }

        private void OnWantedPlayerShowEffect(object pos_obj)
        {
            if (pos_obj is Vector2 pos)
                WantedPlayerShowEffect(pos);
        }

        private async void WantedPlayerShowEffect(Vector2 showPos)
        {
            showPos -= ((Vector2)MistBattleEnvironment.Instance.MapSize / 2f);
            var go = GameObject.Instantiate(WantItem.gameObject, MiniMap.transform) as GameObject;
            go.transform.localPosition = showPos * MapScaleFactor;
            go.SetActive(true);
            await 5f;
            GameObject.Destroy(go);
        }


        private void OnBossKeyShowEffect(object pos_obj)
        {
            if (pos_obj is Vector2 pos)
                SetBossKeyEffect(pos);
        }

        private void OnTeamInfoChanged(object teamInfo_obj)
        {
            UpdateTeammateItem();
        }

        public void OnUpdate()
        {
            UpdateSelfItem();
            RunTeammateItem();
        }

        private List<long> m_cacheRemovingItem = new List<long>();
        private void UpdateTeammateItem()
        {
            m_cacheRemovingItem.Clear();
            m_cacheRemovingItem.AddRange(runTimeItems.Keys);


            foreach (var playerId in MistBattleEnvironment.Instance.TeamMember)
            {
                if (playerId == MistBattleEnvironment.Instance.LocalPlayer.PlayerId) continue;

                if (!runTimeItems.ContainsKey(playerId))
                {
                    var info = GameDocument.Instance.MistBattleManager.GetPlayerInfo(playerId);
                    var go = GameObject.Instantiate(ItemTemplate.gameObject, MiniMap.transform) as GameObject;
                    go.SetActive(true);
                    var mateItemUI = AddMissingController<MistRuleUI_MinimapItem>(go);
                    mateItemUI.SetData(info);
                    runTimeItems.Add(playerId, mateItemUI);
                }

                m_cacheRemovingItem.Remove(playerId);
            }

            foreach (var playerId in m_cacheRemovingItem)
            {
                GameObject.Destroy(runTimeItems[playerId].gameObject);
                runTimeItems.Remove(playerId);
            }
        }

        private void RunTeammateItem()
        {
            foreach (var item in runTimeItems)
            {
                item.Value.Update(MapScaleFactor);
            }
        }

        private void UpdateSelfItem()
        {
            if (MistBattleEnvironment.Instance == null) return;

            var player = MistBattleEnvironment.Instance.LocalPlayer;
            if (player == null) return;

            //更新位置
            //selfItem.transform.localPosition = player.UnityPosition * MapScaleFactor;
            //更新朝向
            var angle = Vector2.SignedAngle(Vector2.up, player.Toward);
            selfItem.transform.localRotation = Quaternion.Euler(0, 0, angle);
            //更新视野
            //var lightImgRect = player.LightRange * 2 * MapScaleFactor;
            //visionArea.rectTransform.sizeDelta = lightImgRect;

            Vector3 pos = player.UnityPosition * MapScaleFactor;
            var offset = InitPos - pos;
            var offset1 = offset;

            if (offset.x < -xoffest)
            {
                offset.x = -xoffest;
            }
            else if (offset.x > xoffest)
            {
                offset.x = xoffest;
            }
            if (offset.y < -yoffest)
            {
                offset.y = -yoffest;
            }
            else if (offset.y > yoffest)
            {
                offset.y = yoffest;
            }
            MiniMap.transform.localPosition = offset;
            selfItem.transform.localPosition = offset - offset1;
        }

        private void UpdateSafeRegion()
        {
            var safeRegionRect = MistBattleEnvironment.Instance.SafeRegion;

            float width = safeRegionRect[1].x - safeRegionRect[0].x - 1;
            float height = safeRegionRect[1].y - safeRegionRect[0].y - 1;

            //获取安全区域中心位置
            var centerPos = new Vector2(safeRegionRect[0].x + width / 2, safeRegionRect[0].y + height / 2);
            centerPos -= ((Vector2)MistBattleEnvironment.Instance.MapSize / 2f);
            safeRegion.transform.localPosition = centerPos * MapScaleFactor;

            //计算安全区域范围
            var widthPer = width / MistBattleEnvironment.Instance.MapSize.x;
            var heightPer = height / MistBattleEnvironment.Instance.MapSize.y;
            safeRegion.rectTransform.sizeDelta = MiniMap.rectTransform.rect.size * new Vector2(widthPer, heightPer);
        }



        public async void SetBossKeyEffect(Vector2 showPos)
        {
            showPos -= ((Vector2)MistBattleEnvironment.Instance.MapSize / 2f);
            bossItem.transform.localPosition = showPos * MapScaleFactor;
            bossItem.SetActive(true);
            await 5f;
            bossItem.SetActive(false);
        }

        private void UpdateTopTipCoord()
        {
            if (coord_Text == null || coord_Text.gameObject == null) return;
            if (GameDocument.Instance.MistBattleManager.MistEnv == null) return;

            var localPlayer = GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer;
            if (localPlayer != null)
            {
                var tempX = (int)localPlayer.Position.x;
                var tempY = (int)localPlayer.Position.y;
                {
                    coord_Text.text = string.Format(MistRuleUI_TeamMateItem.COORDFORMAT, tempX, tempY);
                }
            }
        }

        private void UpdateTopTipMapName()
        {
            //var mapConf = GameDocument.Instance.ExcelLoader.GetExcelData<MistWorldMapConfig>()["mapid"][GameDocument.Instance.MistBattleManager.MapId];
            //mapName_Text.text = GameDocument.Instance.StrLib[mapConf.mapname];
            if (GameDocument.Instance.MistBattleManager.CurrentMapRule != ETModel.Proto.EnumMistRuleKind.EmrkMaze)
            {
                mapName_Text.text = string.Format(GameDocument.Instance.StrLib[2044], GameDocument.Instance.MistBattleManager.MapId);
            }
            else
            {
                mapName_Text.text = string.Format(GameDocument.Instance.StrLib[2044], GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer.MazeLevel);
            }
            mapName_Text.gameObject.SetActive(GameDocument.Instance.MistBattleManager.CurrentMapRule != ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster);

        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistMiniMapZoomBtn };

        public IPointerClickHandler InterableUI => zoom_ButtonEx;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return heedCallType == EnumHeedCallTypeFlag.MistMiniMapZoomBtn;
        }

        public void Refresh()
        {
            UpdateTopTipMapName();
            //UpdateTopTipCoord();
        }
    }
}

