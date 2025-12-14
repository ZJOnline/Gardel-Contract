using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;
using UnityEngine.U2D;
using System.Linq;
using static ETHotfix.MistMinimapUnitObj;
using Excel;

namespace ETHotfix
{
    [UIViewModel("MistForestMinimapView", EnumUIType.Window)]
    public partial class MistForestMinimapView : UIViewModelBase, IUIUpdator
    {
        private GameObjectPool m_UnitObjectPool;
        private GameObject unitObjectTemplate;

        public Vector2 MapScaleFactor { get; private set; }

        private Dictionary<long, MistRuleUI_MinimapItem> runTimeItems = new Dictionary<long, MistRuleUI_MinimapItem>();

        Dictionary<long, MistUnit> showUnitsDic = new Dictionary<long, MistUnit>();
        Dictionary<long, MistMinimapUnitObj> showUIunitObjDic = new Dictionary<long, MistMinimapUnitObj>();
        Dictionary<int, MistMinimapUnitObj> showUIScheduleObjDic = new Dictionary<int, MistMinimapUnitObj>();
        private string abName;

        List<MistMinimapIconObjData> mistMinimapIconObjDatas = new List<MistMinimapIconObjData>();
        List<MistTeleporter> mistMinimapMistTeleporters = new List<MistTeleporter>();
        float mapScale = 5.4f;
        protected override void OnAwake()
        {
            selfVision.gameObject.SetActive(false);
            Mask.BgMask.SetAlpha(0.1f);
            Mask.EnableRaycast = false;
            GameDocument.Instance.ResourcesManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE);
            mateItem_MistRuleUI_MinimapItem.gameObject.SetActive(false);
            bossItem_MistRuleUI_MinimapItem.gameObject.SetActive(false);
            WantItem.gameObject.SetActive(false);

            var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(MistMinimapUnitObj));
            abName = abInfo.UIControllerAssetBundleName;
            var prefabName = abInfo.UIControllerAssetName;
            GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
            unitObjectTemplate = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            m_UnitObjectPool = GameObjectPool.CreateSetScalePool("UnitObjectPool", gameObject.transform);
            Btn_Close3.onClick.Add(Hide);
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
            Mask.gameObject.SetActive(false);
            CloseTeleporter();
            var texAtlas = GameDocument.Instance.ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE, ProjectStringConfig.MIST_TEXTURE_ATLAS_NAME) as SpriteAtlas;
            if (texAtlas != null && MistBattleEnvironment.Instance != null)
            {
                string texName = $"mist_minimap_{MistBattleEnvironment.Instance.MapId}";
                MiniMap.sprite = texAtlas.GetSprite(texName);
                if (MiniMap.sprite != null)
                {
                    MapScaleFactor = new Vector2(MiniMap.rectTransform.rect.width / (MiniMap.sprite.rect.width / mapScale), MiniMap.rectTransform.rect.height / (MiniMap.sprite.rect.width / mapScale));
                }
                UpdateTeammateItem();
                UpdateSafeRegion();
                InitShowUnitObj();
                UpdateMiniMapIconObj();
            }
            EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, OnTeamInfoChanged);
            EventManager.Regist(HotfixEventId.MistShowBossKeyPos, OnBossKeyShowEffect);
            EventManager.Regist(HotfixEventId.MistMapWantedPlayerChanged, OnWantedPlayerShowEffect);
            EventManager.Regist(EventId.OnMistAddMiniMapUnit, OnAddUnitShowMiniMap);
            EventManager.Regist(EventId.OnMistRemoveMiniMapUnit, OnRemoveUnitShowMiniMap);
            EventManager.Regist(HotfixEventId.MistUpdateMiniMapData, OnMistUpdateMiniMapData);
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
            EventManager.UnRegist(HotfixEventId.MistMapWantedPlayerChanged, OnWantedPlayerShowEffect);
            EventManager.UnRegist(EventId.OnMistAddMiniMapUnit, OnAddUnitShowMiniMap);
            EventManager.UnRegist(EventId.OnMistRemoveMiniMapUnit, OnRemoveUnitShowMiniMap);
            EventManager.UnRegist(HotfixEventId.MistUpdateMiniMapData, OnMistUpdateMiniMapData);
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
            var miniGo = m_UnitObjectPool.Get(unitObjectTemplate, MiniMap.transform);
            miniGo.transform.localPosition = mistUnit.UnityPosition * MapScaleFactor;
            var unitGo = AddMissingController<MistMinimapUnitObj>(miniGo);
            unitGo.SetUnitData(ParentType.MinimapView, mistUnit);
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
                unitGo.SetScheduleData(ParentType.MinimapView, config);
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
                    var go = GameObject.Instantiate(mateItem_MistRuleUI_MinimapItem.gameObject, MiniMap.transform) as GameObject;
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
            selfItem.transform.localPosition = player.UnityPosition * MapScaleFactor;
            //更新朝向
            var angle = Vector2.SignedAngle(Vector2.up, player.Toward);
            selfItem.transform.localRotation = Quaternion.Euler(0, 0, angle);
            //更新视野
            //var lightImgRect = player.LightRange * 2 * MapScaleFactor;
            //selfVision.rectTransform.sizeDelta = lightImgRect;

            VisionItem.transform.localPosition = selfItem.transform.localPosition;

            TransObjUtil.FixPositionInView(MiniMap.rectTransform, VisionItem.rectTransform);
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
            bossItem_MistRuleUI_MinimapItem.gameObject.transform.localPosition = showPos * MapScaleFactor;
            bossItem_MistRuleUI_MinimapItem.gameObject.SetActive(true);
            await 5f;
            bossItem_MistRuleUI_MinimapItem.gameObject.SetActive(false);
        }

        protected override void OnClickMask()
        {

        }

        private void OnMistUpdateMiniMapData()
        {
            UpdateMiniMapIconObj();
        }

        void UpdateMiniMapIconObj()
        {
            mistMinimapIconObjDatas.Clear();
            var list = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistShowDataList;
            foreach (var item in list)
            {
                var pos = MistUnit.GridPos2UnityPos(new Vector2Int(item.Pos.X, item.Pos.Y)) * MapScaleFactor;
                mistMinimapIconObjDatas.Add(new MistMinimapIconObjData(item.TargetType, item.TargetId, pos));
            }
            iconPool.UpdateList<MistMinimapIconObjData, MistMinimapIconObj>(mistMinimapIconObjDatas);
        }
        /// <summary>
        /// 打开传送阵
        /// </summary>
        public void OpenTeleporter()
        {
            teleporterPool.Show();
            mistMinimapMistTeleporters.Clear();
            var cfg = GameDocument.Instance.MistBattleManager.GetMistWorldMapConfig(GameDocument.Instance.MistBattleManager.MapId);
            var num = cfg.teleporterlist.Count;
            for (int i = 0; i < num; i++)
            {
                mistMinimapMistTeleporters.Add(new MistTeleporter(i, cfg.teleporterlist[i], MapScaleFactor));
            }
            teleporterPool.UpdateList<MistTeleporter, MistMinimapTeleporter>(mistMinimapMistTeleporters);
        }
        void CloseTeleporter()
        {
            teleporterPool.Hide();
        }

        public void ShowGuideEffect()
        {
            foreach (var obj in showUIunitObjDic)
            {
                obj.Value.ShowGuideEffect();
            }
            foreach (var obj in showUIScheduleObjDic)
            {
                obj.Value.ShowGuideEffect();
            }
        }
    }
}





