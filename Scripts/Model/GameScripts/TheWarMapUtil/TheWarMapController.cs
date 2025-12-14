using Cinemachine;
using ETHotfix;
using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TheWarMapController : MonoBehaviour
{
    public static TheWarMapController Instance { get; private set; }
    static string CELLEFFECT_BUNDLENAME = ProjectStringConfig.CELLEFFECT_BUNDLENAME;
    const int CELL_PAD = 5;

    [SerializeField]
    Tilemap tileLayerTemplate;
    [SerializeField]
    public PolygonCollider2D cameraMoveBound;
    [SerializeField]
    public CinemachineConfiner VCConfiner;
    [SerializeField]
    public Camera GameCamera;
    [Header("摄像头缩放倍数限制")]
    [SerializeField]
    float CameraSizeMin = 0.3f;
    [SerializeField]
    Transform mapEffectNode;

    /// <summary> 标识占领格子的Prefab模板 </summary>
    public OccTileView OccTileViewTemplate { get; private set; }

    /// <summary> 格子选中效果 </summary>
    public CellSelectEffect CellSelectEffect { get; private set; }

    public event Action OnCameraUpdated;

    private Dictionary<string, Queue<WarTile>> m_modifiableTilePool = new Dictionary<string, Queue<WarTile>>();

    /// <summary> 当屏幕上出现需要绘制的格子时触发 </summary>
    public event Action<IList<Vector3Int>> OnCellNeedShow;
    /// <summary> 当屏幕上不再需要绘制的格子时触发 </summary>
    public event Action<IList<Vector3Int>> OnCellNeedHide;
    /// <summary> 地图名称 </summary>
    public string MapName { get; private set; }
    /// <summary> 指示是否已经加载完成 </summary>
    public bool LoadReady { get; private set; }

    public static Vector3? LastCameraPosRecord { get; private set; }
    private float m_zoomOutFactor = 1f;
    /// <summary>
    /// 调整摄像头缩放系数,数值越大,视距范围越小
    /// </summary>
    public float ZoomOutFactor
    {
        get => m_zoomOutFactor;
        set
        {
            value = Mathf.Clamp(value, CameraSizeMin, 1f);
            if (value == m_zoomOutFactor) return;

            m_zoomOutFactor = value;

            var vcCamera = VCConfiner.VirtualCamera as CinemachineVirtualCamera;
            var setting = vcCamera.m_Lens;
            setting.OrthographicSize = 5f / m_zoomOutFactor;
            vcCamera.m_Lens = setting;

            CalcCellCanShowCountInScreen(out int showCellAmountInY, out int showCellAmountInX);

            shownCellInfo.ChangeCellCountData(showCellAmountInY, showCellAmountInX);

            UpdateScreenCells();
        }
    }

    public TheWarEffectManager EffectManager { get; private set; }
    /// <summary> 运行时Tilemap列表 </summary>
    private List<Tilemap> LayerTilemap = new List<Tilemap>();
    /// <summary> 格子坐标到格子信息的映射 </summary>
    private Dictionary<Vector2Int, List<TheWarCell>> m_Pos_CellInfoDict = new Dictionary<Vector2Int, List<TheWarCell>>();
    /// <summary> Bundle资源加载组件 </summary>
    private ResourcesComponent m_resouceCom;
    /// <summary> 2D流式加载容器，保存当前处于显示中的格子数量 </summary>
    private ShownCells shownCellInfo;
    /// <summary> 保存小地图绘制相关参数 </summary>
    public List<MinimapDrawConfig> miniMapDrawConfigList = new List<MinimapDrawConfig>();
    /// <summary> 区域 </summary>
    private Dictionary<TheWarMapDataRegion, Bounds> m_RegionsBoundsDict = new Dictionary<TheWarMapDataRegion, Bounds>();
    /// <summary> 当前区域 </summary>
    private TheWarMapDataRegion m_currentRegion;
    /// <summary> 已加载常驻特效Bundle </summary>
    private List<string> m_loadedMapEffectBundles = new List<string>();
    /// <summary> 当前区域 </summary>
    public TheWarMapDataRegion CurrentRegion
    {
        get => m_currentRegion;
        private set
        {
            if (m_currentRegion == value) return;

            m_currentRegion = value;
            if (value == null) return;

            var b = m_RegionsBoundsDict[value];
            cameraMoveBound.points = new Vector2[4]
            {
                new Vector2(b.max.x,b.max.y),
                new Vector2(b.min.x,b.max.y),
                new Vector2(b.min.x,b.min.y),
                new Vector2(b.max.x,b.min.y)
            };

            VCConfiner.InvalidatePathCache();

            MinimapDrawConfig temp = null;
            foreach (var drawConf in miniMapDrawConfigList)
            {
                if (drawConf.Region == value)
                {
                    temp = drawConf;
                    break;
                }
            }

            CurrentMiniMap = temp;
        }
    }

    public Bounds GetRegionBounds(TheWarMapDataRegion region)
    {
        return m_RegionsBoundsDict[region];
    }

    private MinimapDrawConfig m_currentMiniMap;
    /// <summary> 当前摄像机所在小地图 </summary>
    public MinimapDrawConfig CurrentMiniMap
    {
        get => m_currentMiniMap;
        set
        {
            m_currentMiniMap = value;
            EventManager.Dispatch(EventId.OnCameraSeeMapLayerChanged);
        }
    }

    private void Awake()
    {
        EffectManager = new TheWarEffectManager(this);
        tileLayerTemplate.gameObject.SetActive(false);
        CalcCameraViewData();
        Instance = this;
    }

    public IEnumerator LoadMapAsyn(string mapDataName, ResourcesComponent rc, List<string> mapEffects, float selectZ)
    {
        m_resouceCom = rc;

        UnloadMap();
        MapName = mapDataName;
        m_resouceCom.LoadBundle(ProjectStringConfig.BUNDLE_NAME_THEWAR_PREFAB);
        var occGo = m_resouceCom.GetAsset(ProjectStringConfig.BUNDLE_NAME_THEWAR_PREFAB, "OccTileView") as GameObject;
        OccTileViewTemplate = occGo.GetComponent<OccTileView>();

        yield return 0.3f;

        var bundleName = $"{MapName}{ProjectStringConfig.SUFFIX_THEWAR_MAPDATA}".ToLower();
        m_resouceCom.LoadBundle(bundleName);

        yield return 0.4f;

        var mapPrefab = m_resouceCom.GetAsset(bundleName, MapName) as GameObject;

        yield return 0.5f;

        _initMap(mapPrefab);

        yield return 0.6f;

        m_resouceCom.UnloadBundle(bundleName);

        yield return 0.7f;

        if (CellSelectEffect == null)
        {
            rc.LoadBundle(CELLEFFECT_BUNDLENAME);
            var cellEffect = rc.GetAsset(CELLEFFECT_BUNDLENAME, "CellSelectEffect") as GameObject;
            CellSelectEffect = GameObject.Instantiate(cellEffect, this.transform.parent).GetComponent<CellSelectEffect>();
            CellSelectEffect.transform.localPosition = new Vector3(0, 0, selectZ);
            yield return 0.8f;
        }

        if (mapEffects != null && mapEffects.Count > 0)
        {
            float current = 0.8f;
            float step = 0.2f / mapEffects.Count;
            foreach (var effectResStr in mapEffects)
            {
                if (effectResStr.IsNullOrEmpty()) continue;

                string abName = $"{ProjectStringConfig.PRE_SUFFIX_EFFECT_BUNDLE}{effectResStr}";
                rc.LoadBundle(abName);
                current += step;
                yield return current;
                var effectGo = rc.GetAsset(abName, effectResStr) as GameObject;
                effectGo = GameObject.Instantiate(effectGo, mapEffectNode, true);
                effectGo.transform.SetParent(mapEffectNode, true);
                m_loadedMapEffectBundles.Add(abName);
            }
        }

        yield return 1f;

        LoadReady = true;
    }

    public void DragCamera()
    {
        Vector2 delta = GameCamera.ScreenToWorldPoint(Input.mousePosition) - GameCamera.ScreenToWorldPoint(m_lastMousePos);
        VCConfiner.VirtualCamera.transform.position -= (Vector3)delta;
    }

    /// <summary>
    /// 将摄像机跳转到指定格子坐标
    /// </summary>
    /// <param name="tilePos"></param>
    public void CameraJumpToTile(Vector2Int tilePos)
    {
        var pos = tileLayerTemplate.CellToWorld((Vector3Int)tilePos);

        MoveCameraToPosition((Vector2)pos);
    }

    /// <summary> 将摄像机移动到指定位置 </summary>
    /// <param name="targetPosition"></param>
    public void MoveCameraToPosition(Vector2 targetPosition, bool updateScreenCell = true)
    {
        var temp = VCConfiner.VirtualCamera.transform.position;
        temp.x = targetPosition.x; temp.y = targetPosition.y;
        VCConfiner.VirtualCamera.transform.position = temp;
        GameCamera.transform.position = temp;
        if (updateScreenCell)
            UpdateScreenCells();
    }

    public Vector2Int GetClickedTilePos(Vector3 worldPos)
    {
        return (Vector2Int)tileLayerTemplate.WorldToCell(worldPos);
    }

    public WarTile CreateTileObject(string tileName)
    {
        m_modifiableTilePool.TryGetValue(tileName, out Queue<WarTile> pool);
        if (pool == null || pool.Count == 0)
        {
            var tileAsset = GetSourceTileAsset(tileName);
            if (tileAsset.StaticTile)
                return tileAsset;

            var tileAssetInstance = GameObject.Instantiate(tileAsset);
            tileAssetInstance.AssetName = tileAsset.AssetName;
            tileAssetInstance.TriggerManager.Setup(tileAssetInstance);
            return tileAssetInstance;
        }
        else
        {
            var tileAsset = GetSourceTileAsset(tileName);
            var tileInstance = pool.Dequeue();

            return tileInstance;
        }
    }

    public WarTile GetSourceTileAsset(string tileName)
    {
        return m_resouceCom.GetAsset(ProjectStringConfig.BUNDLE_NAME_THEWAR_PREFAB, tileName) as WarTile;
    }

    public void ReleaseTileObject(WarTile tile)
    {
        if (tile == null) return;

        tile.TriggerManager.CancelTriggerExecuting();

        if (!m_modifiableTilePool.ContainsKey(tile.AssetName))
            m_modifiableTilePool.Add(tile.AssetName, new Queue<WarTile>());

        //Revert Property to Source
        var sourceTile = GetSourceTileAsset(tile.AssetName);
        tile.ReplacePropertyByDict(sourceTile.thePropertyDict);
        //RevertSprite
        tile.SpriteIndex = sourceTile.SpriteIndex;
        //RevertEffect
        EffectManager.ReleaseAllEffect(tile);

        m_modifiableTilePool[tile.AssetName].Enqueue(tile);
    }

    public List<TheWarCell> GetCellInfo(Vector2Int pos)
    {
        m_Pos_CellInfoDict.TryGetValue(pos, out List<TheWarCell> res);
        return res;
    }

    public Dictionary<Vector2Int, List<TheWarCell>> GetAllCellInfo()
    {
        return m_Pos_CellInfoDict;
    }

    public Tilemap GetTilemapByIndex(int index)
    {
        return LayerTilemap[index];
    }

    public List<Vector3Int> GetShowPos()
    {
        return shownCellInfo.GetAllCells();
    }

    public int GetShowPosCount()
    {
        return shownCellInfo.XCellCount * shownCellInfo.YCellCount;
    }

    public Vector3 GetCellWorldPosition(Vector3Int cellPos)
    {
        return tileLayerTemplate.CellToWorld(cellPos);
    }

    private void _initMap(GameObject mapPrefab)
    {
        var tileMaps = mapPrefab.GetComponentsInChildren<Tilemap>(true);
        for (int i = 0; i < tileMaps.Length; i++)
        {
            var tilemap = tileMaps[i];

            var layerTile = GameObject.Instantiate(tileLayerTemplate, transform).GetComponent<Tilemap>();
            layerTile.gameObject.SetActive(true);
            layerTile.gameObject.name = tilemap.name;
            layerTile.transform.localPosition = new Vector3(0, 0, tilemap.transform.localPosition.z);
            LayerTilemap.Add(layerTile);

            tilemap.CompressBounds();
            for (int x = tilemap.cellBounds.min.x; x < tilemap.cellBounds.max.x; x++)
            {
                for (int y = tilemap.cellBounds.min.y; y < tilemap.cellBounds.max.y; y++)
                {
                    //建立世界坐标到格子信息的映射
                    var tilePos = new Vector2Int(x, y);

                    if (!m_Pos_CellInfoDict.ContainsKey(tilePos))
                        m_Pos_CellInfoDict.Add(tilePos, new List<TheWarCell>());

                    var tile = tilemap.GetTile((Vector3Int)tilePos) as WarTile;
                    if (tile != null)
                    {
                        m_Pos_CellInfoDict[tilePos].Add(new TheWarCell
                        {
                            IsStatic = tile.StaticTile,
                            Name = tile.AssetName,
                            Pos = new Position { X = x, Y = y },
                            TileMapIndex = i
                        });
                    }
                }
            }
        }

        var LocalDefinerList = mapPrefab.GetComponentsInChildren<LocalDefiner>(true);
        List<TheWarMapDataRegion> regions = new List<TheWarMapDataRegion>();
        foreach (var localDef in LocalDefinerList)
        {
            var region = new TheWarMapDataRegion
            {
                RegionName = localDef.name,
                Size = new PositionFloat { X = localDef.LocalSize.x, Y = localDef.LocalSize.y },
                CenterPos = new PositionFloat { X = localDef.Center.x, Y = localDef.Center.y },
                RegionLocalNameId = localDef.NameId
            };
            regions.Add(region);
        }
        foreach (var region in regions)
        {
            Bounds b = new Bounds(new Vector3(region.CenterPos.X, region.CenterPos.Y), new Vector3(region.Size.X, region.Size.Y));
            m_RegionsBoundsDict.Add(region, b);
        }

        _initMiniMapDrawParam();

        UpdateScreenCells();
    }


    private void _initMiniMapDrawParam()
    {
        miniMapDrawConfigList = new List<MinimapDrawConfig>();

        foreach (var item in m_RegionsBoundsDict)
        {
            var region = item.Key;
            var bounds = item.Value;

            var miniDrawConf = new MinimapDrawConfig();
            miniDrawConf.MapFileName = $"{MapName}_{region.RegionName}";
            miniDrawConf.MapName = region.RegionLocalNameId;
            miniDrawConf.ShaderWidth = region.Size.X / 1.4f;
            miniDrawConf.ShaderHeight = region.Size.Y / 1.25f;
            miniDrawConf.Region = region;
            miniDrawConf.RegionBounds = bounds;
            miniMapDrawConfigList.Add(miniDrawConf);
        }
    }

    private void CalcCameraViewData()
    {
        int showCellAmountInY, showCellAmountInX;
        CalcCellCanShowCountInScreen(out showCellAmountInY, out showCellAmountInX);

        shownCellInfo = new ShownCells(showCellAmountInY, showCellAmountInX);
        shownCellInfo.OnAddPos += ShownCellInfo_OnAddPos;
        shownCellInfo.OnRemovPos += ShownCellInfo_OnRemovPos;
    }

    private void CalcCellCanShowCountInScreen(out int showCellAmountInY, out int showCellAmountInX)
    {
        var min = GameCamera.ScreenToWorldPoint(new Vector2(0, 0));
        var max = GameCamera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        var cameraViewWidth = max.x - min.x;
        var cameraViewHeight = max.y - min.y;

        float CellYStep = tileLayerTemplate.CellToWorld(new Vector3Int(0, 1, 0)).y - tileLayerTemplate.CellToWorld(new Vector3Int(0, 0, 0)).y;
        float CellXStep = tileLayerTemplate.CellToWorld(new Vector3Int(1, 0, 0)).x - tileLayerTemplate.CellToWorld(new Vector3Int(0, 0, 0)).x;

        showCellAmountInY = (int)(cameraViewHeight / CellYStep) + CELL_PAD;
        showCellAmountInX = (int)(cameraViewWidth / CellXStep) + CELL_PAD;
    }

    private void ShownCellInfo_OnRemovPos(IList<Vector3Int> removeList)
    {
        OnCellNeedHide?.Invoke(removeList);
    }

    private void ShownCellInfo_OnAddPos(IList<Vector3Int> addList)
    {
        OnCellNeedShow?.Invoke(addList);
    }

    void UnloadMap()
    {
        if (MapName != null)
        {
            MapName = null;
            var rc = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
            rc.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_THEWAR_PREFAB);
            rc.UnloadBundle(CELLEFFECT_BUNDLENAME);
            foreach (var abName in m_loadedMapEffectBundles) rc.UnloadBundle(abName);
            m_loadedMapEffectBundles.Clear();
            LayerTilemap.Clear();
            m_Pos_CellInfoDict.Clear();
            m_RegionsBoundsDict.Clear();
            CurrentRegion = null;
            OccTileViewTemplate = null;

            foreach (var tilePool in m_modifiableTilePool.Values)
            {
                foreach (var tile in tilePool)
                    GameObject.Destroy(tile);
            }
            m_modifiableTilePool.Clear();
        }

        LoadReady = false;
    }

    private Vector3 m_lastCameraPos;
    private Vector3 m_lastMousePos;

    private void LateUpdate()
    {
#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.KeypadPlus))
        {
            ZoomOutFactor += 0.01f;
        }
        if (Input.GetKey(KeyCode.KeypadMinus))
        {
            ZoomOutFactor -= 0.01f;
        }
#endif

        if (GameCamera.transform.localPosition != m_lastCameraPos)
        {
            UpdateScreenCells();
        }

        m_lastMousePos = Input.mousePosition;
        m_lastCameraPos = GameCamera.transform.localPosition;

        VCConfiner.VirtualCamera.transform.localPosition = GameCamera.transform.localPosition;

        OnCameraUpdated?.Invoke();
    }

    private void UpdateScreenCells()
    {
        var CenterCellPos = tileLayerTemplate.WorldToCell(GameCamera.transform.position);
        foreach (var item in m_RegionsBoundsDict)
        {
            if (item.Value.Contains(new Vector3(GameCamera.transform.position.x, GameCamera.transform.position.y, 0)))
            {
                CurrentRegion = item.Key;
                break;
            }
        }

        shownCellInfo.ChangeCenterPos(CenterCellPos);
    }

    private void OnDestroy()
    {
        EffectManager.Dispose();
        RecordLastCameraPos();
        Instance = null;
        UnloadMap();
    }

    public void RecordLastCameraPos()
    {
        LastCameraPosRecord = m_lastCameraPos;

    }

    public class ShownCells : IEnumerable<Vector3Int>
    {
        public Vector3Int CenterCellPos;
        public List<Vector3Int> NearCellPos;

        public int YCellCount { get; private set; }
        public int XCellCount { get; private set; }

        private List<Vector3Int> tempCells = new List<Vector3Int>();
        private HashSet<Vector3Int> tempCells_Hash = new HashSet<Vector3Int>();
        private List<Vector3Int> removedPos = new List<Vector3Int>();
        private List<Vector3Int> addPos = new List<Vector3Int>();
        private List<Vector3Int> cacheCells = new List<Vector3Int>();
        private HashSet<Vector3Int> cacheCells_Hash = new HashSet<Vector3Int>();

        public event Action<IList<Vector3Int>> OnRemovPos;
        public event Action<IList<Vector3Int>> OnAddPos;

        public ShownCells(int yCellCount, int xCellCount)
        {
            YCellCount = yCellCount;
            XCellCount = xCellCount;
        }

        public void ChangeCellCountData(int yCellCount, int xCellCount)
        {
            YCellCount = yCellCount;
            XCellCount = xCellCount;

            NearCellPos = null;
            CenterCellPos = default;

            tempCells.Clear();
            tempCells_Hash.Clear();
            removedPos.Clear();
            addPos.Clear();

            OnRemovPos?.Invoke(cacheCells);
            cacheCells.Clear();
            cacheCells_Hash.Clear();
        }


        public void ChangeCenterPos(Vector3Int newCenterCellPos)
        {
            if (NearCellPos == null) //初始化
            {
                CenterCellPos = newCenterCellPos;
                NearCellPos = new List<Vector3Int>();
                for (int x = CenterCellPos.x - XCellCount / 2; x <= CenterCellPos.x + XCellCount / 2; x++)
                {
                    for (int y = CenterCellPos.y - YCellCount / 2; y <= CenterCellPos.y + YCellCount / 2; y++)
                    {
                        NearCellPos.Add(new Vector3Int(x, y, 0));
                    }
                }

                cacheCells.Clear();
                cacheCells_Hash.Clear();
                cacheCells.Add(CenterCellPos);
                cacheCells_Hash.Add(CenterCellPos);
                cacheCells.AddRange(NearCellPos);
                cacheCells_Hash.UnionWith(NearCellPos);

                OnAddPos?.Invoke(cacheCells);
            }
            else
            {
                if (newCenterCellPos == CenterCellPos) return;

                removedPos.Clear();
                addPos.Clear();

                var offset = newCenterCellPos - CenterCellPos;
                CenterCellPos = newCenterCellPos;
                for (int i = 0; i < NearCellPos.Count; i++)
                {
                    NearCellPos[i] += offset;
                }

                tempCells.Clear();
                tempCells_Hash.Clear();
                tempCells.Add(CenterCellPos);
                tempCells_Hash.Add(CenterCellPos);
                tempCells.AddRange(NearCellPos);
                tempCells_Hash.UnionWith(NearCellPos);

                //对比显示格子差异
                for (int i = 0; i < tempCells.Count; i++)
                {
                    var newPos = tempCells[i];
                    var oldPos = cacheCells[i];
                    if (!tempCells_Hash.Contains(oldPos))
                    {
                        removedPos.Add(oldPos);
                    }
                    if (!cacheCells_Hash.Contains(newPos))
                    {
                        addPos.Add(newPos);
                    }
                }

                cacheCells.Clear();
                cacheCells_Hash.Clear();
                cacheCells.AddRange(tempCells);
                cacheCells_Hash.UnionWith(tempCells);

                OnRemovPos?.Invoke(removedPos);
                OnAddPos?.Invoke(addPos);
            }
        }


        public List<Vector3Int> GetAllCells()
        {
            return cacheCells;
        }

        IEnumerator<Vector3Int> IEnumerable<Vector3Int>.GetEnumerator()
        {
            return cacheCells.GetEnumerator();
        }

        public IEnumerator GetEnumerator()
        {
            return cacheCells.GetEnumerator();
        }
    }
}
