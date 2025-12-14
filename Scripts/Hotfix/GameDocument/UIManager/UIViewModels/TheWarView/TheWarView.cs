using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using GameClass.UI;
using UnityEngine.Tilemaps;

namespace ETHotfix
{
    [UIViewModel("TheWarView", EnumUIType.Page)]
    public partial class TheWarView : UIViewModelBase, IRevertableUI, IUILateUpdator
    {
        public static bool NeedAutoCollection;

        public override CommonTools.BroadcastType broadcastType => CommonTools.BroadcastType.EMS_TheWar;
        private Queue<TheWarCellAgent> m_CellItemPool = new Queue<TheWarCellAgent>();

        //静态格子和非静态格子单独处理，静态格子只设置一次，动态格子使用池子处理，并使用分帧生成，固定时间销毁

        /// <summary>
        /// 现在显示的格子（只包含非静态格子）
        /// </summary>
        private Dictionary<UnityEngine.Vector2Int, TheWarCellAgent> m_activedCellItems = new Dictionary<UnityEngine.Vector2Int, TheWarCellAgent>();
        /// <summary>
        /// 与m_activedCellItems一样不过记录了顺序
        /// </summary>
        private List<Vector2Int> m_activedCellItemList = new List<Vector2Int>();
        /// <summary>
        /// 应该显示的格子（可能还没显示）
        /// </summary>
        private HashSet<Vector2Int> m_activedPos = new HashSet<Vector2Int>();
        /// <summary>
        /// 将要显示格子的任务，需要分帧完成，与m_activedPos不同之处是有顺序，显示时会从最新的数据显示
        /// </summary>
        private List<Vector2Int> m_willShowPosTask = new List<Vector2Int>();

        /// <summary>
        /// 已经显示的所有静态格子，记录下来防止重复添加
        /// </summary>
        private HashSet<Vector2Int> m_hasShowStaticCell = new HashSet<Vector2Int>();

        /// <summary>
        /// 延迟格子释放时间（每隔多长时间释放格子资源）
        /// </summary>
        private const float m_ReleaseCellTime = 15f;

        TheWarMapController MapController => TheWarMapController.Instance;


        private float m_lastReleaseTime;
        /// <summary>
        /// 每帧创建最大数量
        /// </summary>
        private int m_MaxCreateCountEachFrame = 30;
        /// <summary>
        /// 每帧释放数量
        /// </summary>
        private float m_ReleaseFactorEachFrame = 0.3f;
        /// <summary>
        /// 最大缓存数量
        /// </summary>
        private int m_MaxCachCount = 80;
        /// <summary>
        /// 超过该数量不需要等待m_ReleaseCellTime时间后销毁,应该超过一屏的最大个数
        /// </summary>
        private int m_MaxSaveCount = 500;
        List<Vector2Int> m_CellAgentPosList = new List<Vector2Int>();
        protected override void OnAwake()
        {
            Mask.Alpha = 0;

            Btn_Shop_ButtonEx.onClick.Add(() =>
            {
                ShopView.ShowShopByID(ShopTypeEnum.SteTheWar);
            });

            BackBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.TheWarManager.ExitBattle();
                SceneSwitcher.BeginSwitchPageback("MainScene", LoadingView.ViewStyle.Cloud);

            });

            Btn_EditTeam_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteTheWar, TeamTypeEnum.TteTheWar);
            });

            Btn_BuyBack_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarBuyBackView>();
            });

            DragRegion.AddListener(EventTriggerType.PointerDown, OnPointDown);
            DragRegion.AddListener(EventTriggerType.Drag, OnDragMap);
            DragRegion.AddListener(EventTriggerType.PointerUp, OnClickMap);

            Btn_MiniMap_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarMapView>();
            });
            btn_Pet_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<TheWarPlayerConsole>().SetupPage(TheWarPlayerConsole.PageEnum.Pet));
            btn_Jobtile_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<TheWarPlayerConsole>().SetupPage(TheWarPlayerConsole.PageEnum.Jobtile));
            btn_Equipment_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<TheWarPlayerConsole>().SetupPage(TheWarPlayerConsole.PageEnum.Equipment));

            Btn_Chat_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarChatView>();
            });

            Btn_Station_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarGarrisonView>();
            });

            Btn_Rank_ButtonEx.onClick.Add(OnClickRank);

            Btn_Record_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarRecordView>();
            });
        }
        private void OnClickRank()
        {
            UniversalRankView.Invoke(EnumRankingType.ErtTheWarKillMonster);
            //GameDocument.Instance.UIManager.ShowUI<TheWarRankView>();
        }

        private bool triggerClickWhenMouseUp;

        private void OnPointDown(BaseEventData eventData)
        {
            if (Input.touchCount < 2)
                triggerClickWhenMouseUp = true;
            else
                triggerClickWhenMouseUp = false;
        }

        private void OnClickMap(BaseEventData eventData)
        {
            if (!triggerClickWhenMouseUp) return;
            if (MapController == null) return;
            if (GameDocument.Instance.TheWarManager.Environment == null) return;

            var worldPos = MapController.GameCamera.ScreenToWorldPoint(Input.mousePosition);
            var cellPos = MapController.GetClickedTilePos(worldPos);
            var logicCell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(cellPos);
            CellController.SetData(logicCell);
        }

        private void OnDragMap(BaseEventData eventData)
        {
            /*if (Input.touchCount > 1) //当多指拖拽时,执行放大缩小的逻辑
            {
                float zoomFactorDelta = 0;

                Vector2 firstTouchPosition = default;
                for (int i = 0; i < Input.touches.Length; i++)
                {
                    var touch = Input.touches[i];
                    if (i == 0)
                    {
                        firstTouchPosition = touch.rawPosition;
                    }
                    else
                    {
                        var rawDist = Vector2.Distance(firstTouchPosition, touch.position - touch.deltaPosition);
                        var deltaDist = Vector2.Distance(firstTouchPosition, touch.position);

                        if (rawDist > deltaDist)
                        {
                            zoomFactorDelta += 0.1f;
                        }
                        else if (rawDist < deltaDist)
                        {
                            zoomFactorDelta -= 0.1f;
                        }
                    }
                }

                MapController.ZoomOutFactor += zoomFactorDelta;
            }
            else*/
            {
                triggerClickWhenMouseUp = false;

                if (MapController == null) return;

                MapController.DragCamera();
            }
        }


        protected override void OnShow()
        {
            m_lastReleaseTime = Time.time;
            if (GameDocument.Instance.TheWarManager.Environment == null || MapController == null)
            {
                Hide();
                Debug.LogError("TheWarEnvironment is null , ui will hide");
                return;
            }

            MapController.OnCellNeedShow += Instance_OnCellNeedShow;
            MapController.OnCellNeedHide += Instance_OnCellNeedHide;
            MapController.OnCameraUpdated += Instance_OnCameraUpdated;

            CellController.SetData(null);
            PrepareEmptySlotController.SetTeamNum(TeamNumEnum.TneTeamNull);

            EventManager.Regist(ETModel.EventId.TheWarKickout, OnKickOut);
            EventManager.Regist(ETModel.EventId.OnExtraBattleRewardGet, OnExtraBattleRewardGet);

            var s = GameDocument.Instance.StrLib;
            OnExtraBattleRewardGet();

            //显示战场追赶奖励
            var rewards = GameDocument.Instance.TheWarManager.GetPursuitRewards();
            if (rewards != null)
            {
                RewardMessageBox.Invoke(s[3903], rewards, MessageBox.MessageBoxStyleFlag.BTN_OK, s[3905]);
            }
            if (GameDocument.Instance.TheWarManager.CurrentPlan != null && GameDocument.Instance.TheWarManager.CurrentPlan.MapConfig != null)
            {
                queryBtn_IntroImageParam.ImageNams = GameDocument.Instance.TheWarManager.CurrentPlan.MapConfig.ruleimage;
                name.text = GameDocument.Instance.StrLib[GameDocument.Instance.TheWarManager.CurrentPlan.MapConfig.name];
            }
        }

        private void OnExtraBattleRewardGet()
        {
            //显示战斗额外奖励
            var rewards = GameDocument.Instance.TheWarManager.GetBattleRewards();
            if (rewards != null)
            {
                RewardMessageBox.Invoke(GameDocument.Instance.StrLib[3978], rewards, MessageBox.MessageBoxStyleFlag.BTN_OK, GameDocument.Instance.StrLib[3979]);
            }
        }

        /// <summary>
        /// 发起请求自动获取奖励
        /// </summary>
        public void AutoCollection()
        {
            if (!NeedAutoCollection) return;

            NeedAutoCollection = false;

            //显示自动收取挂机奖励对话框
            if (GameDocument.Instance.TheWarManager.HasCollection)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8660], MessageBox.MessageBoxStyleFlag.BTN_OK,
                    (flag) =>
                    {
                        GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.BeginClaimAFKReward();
                        GameDocument.Instance.TheWarManager.LastCollectTime = CommonTools.ServerTime.DateTimeToTimestamp();
                    });
            }
        }

        private void ClearData()
        {
            m_hasShowStaticCell.Clear();
            m_activedPos.Clear();
            m_willShowPosTask.Clear();
            m_activedCellItemList.Clear();
        }

        protected override void OnHide()
        {
            if (MapController != null)
            {
                MapController.OnCellNeedShow -= Instance_OnCellNeedShow;
                MapController.OnCellNeedHide -= Instance_OnCellNeedHide;
                MapController.OnCameraUpdated -= Instance_OnCameraUpdated;

                MapController.RecordLastCameraPos();
            }

            EventManager.UnRegist(ETModel.EventId.TheWarKickout, OnKickOut);
            EventManager.UnRegist(ETModel.EventId.OnExtraBattleRewardGet, OnExtraBattleRewardGet);
            foreach (var item in m_activedCellItems)
            {
                item.Value.Hide();
            }

            ClearData();

        }

        private void OnKickOut()
        {
            SceneSwitcher.BeginSwitchPageback("MainScene", LoadingView.ViewStyle.Cloud);
        }

        public void Init(bool resumeLastOpPos)
        {

            ClearData();
            List<Vector2Int> toList = m_activedCellItems.Keys.ToList();
            ReleaseCellItem(toList);
            Instance_OnCellNeedShow(MapController.GetShowPos());

            if (resumeLastOpPos)
                MapController.CameraJumpToTile(GameDocument.Instance.TheWarManager.Environment.LastOpPos);

            if (GameDocument.Instance.TheWarManager.Environment.IsFirstEnter)
            {
                EventManager.Dispatch(HotfixEventId.FirstEnterTheWarRoom);
            }
        }

        private void Instance_OnCameraUpdated()
        {
            CellController.UpdatePos();
            CellFloatUINode.UpdateFloatUIPos();
        }
        #region settiles


        Dictionary<Tilemap, TileMapAgent> TileMapAgentDic = new Dictionary<Tilemap, TileMapAgent>();
        public void TileMapAgentAddTile(Tilemap tilemap, Vector3Int pos, TileBase tile)
        {
            if (!TileMapAgentDic.ContainsKey(tilemap))
            {
                TileMapAgentDic.Add(tilemap, new TileMapAgent(tilemap));
            }
            TileMapAgentDic[tilemap].AddTile(pos, tile);
        }

        private void TileMapAgentClearData()
        {
            TileMapAgentDic.Clear();
            //foreach (var item in TileMapAgentDic)
            //{
            //    item.Value.ClearData();
            //}
        }

        private void TilemapAgentSetTiles()
        {
            foreach (var item in TileMapAgentDic)
            {
                item.Value.SetTile();
            }
        }
        public void SetTiles(HashSet<Vector2Int> cellPoss)
        {
            if (cellPoss.Count == 0)
                return;
            TileMapAgentClearData();
            m_CellAgentPosList.Clear();
            foreach (var pos in cellPoss)
            {
                Vector3Int vector3 = (UnityEngine.Vector3Int)pos;
                var cells = MapController.GetCellInfo(pos);
                if (cells == null) continue;
                foreach (var cellInfo in cells)
                {
                    WarTile tileObj = MapController.CreateTileObject(cellInfo.Name);
                    if (tileObj.StaticTile) continue;//静态格子已经设置了，不需要再次设置
                    var targetTilemap = MapController.GetTilemapByIndex(cellInfo.TileMapIndex);
                    TileMapAgentAddTile(targetTilemap, vector3, tileObj);
                    tileObj.HostTile = targetTilemap;
                    tileObj.CurrentPos = vector3;
                }
                m_CellAgentPosList.Add(pos);
                m_activedCellItemList.Add(pos);
                CellFloatUINode.CreateFloatUI(pos);
            }
            TilemapAgentSetTiles();
            foreach (var pos in m_CellAgentPosList)//只能先设置title再设置TheWarCellAgent，不然会找不到tile
            {
                TheWarCellAgent cellItem = GetCellItem(pos);
                cellItem.ClearData(MapController);
                cellItem.SetData(MapController, pos);
                m_activedCellItems[pos] = cellItem;
            }
            CellFloatUINode.UpdateFloatUIPos();
        }
        /// <summary>
        /// 设置格子的基础数据（静态格子，浮动图标）
        /// </summary>
        /// <param name="cellPos"></param>
        public void InitTiles(HashSet<Vector2Int> cellPoss)
        {
            TileMapAgentClearData();

            foreach (var pos in cellPoss)
            {
                if (m_hasShowStaticCell.Add(pos))//防止静态格子重复刷新
                {
                    Vector3Int vector3 = (UnityEngine.Vector3Int)pos;
                    var cells = MapController.GetCellInfo(pos);
                    if (cells == null) continue;
                    foreach (var cellInfo in cells)
                    {
                        if (cellInfo.IsStatic)
                        {
                            WarTile tileObj = MapController.CreateTileObject(cellInfo.Name);
                            var targetTilemap = MapController.GetTilemapByIndex(cellInfo.TileMapIndex);
                            TileMapAgentAddTile(targetTilemap, vector3, tileObj);
                            tileObj.HostTile = targetTilemap;
                            tileObj.CurrentPos = vector3;
                        }
                    }
                }
            }
            TilemapAgentSetTiles();

        }
        #endregion

        private void ReleaseCellItemPos(UnityEngine.Vector2Int cellPos)
        {
            m_activedPos.Remove(cellPos);//从应该里面移除不需要显示的格子
            m_willShowPosTask.Remove(cellPos);//从任务里面移除不需要显示的格子
        }
        private void ReleaseCellItem(IEnumerable<Vector2Int> cellPoss)
        {
            TileMapAgentClearData();
            foreach (var cellPos in cellPoss)
            {
                Vector3Int vector3 = (UnityEngine.Vector3Int)cellPos;
                m_activedCellItems.TryGetValue(cellPos, out TheWarCellAgent cellItem);
                if (cellItem != null)
                {
                    var cells = MapController.GetCellInfo(cellPos);
                    if (cells == null) continue;
                    foreach (var cellInfo in cells)
                    {
                        if (!cellInfo.IsStatic)
                        {
                            var targetTilemap = MapController.GetTilemapByIndex(cellInfo.TileMapIndex);
                            TileMapAgentAddTile(targetTilemap, vector3, null);
                        }
                    }
                    cellItem.ClearData(MapController);
                    m_activedCellItems.Remove(cellPos);
                    m_activedCellItemList.Remove(cellPos);

                    m_CellItemPool.Enqueue(cellItem);
                    cellItem.Hide();
                    CellFloatUINode.ReleaseFloatUI(cellPos);
                }



            }

            TilemapAgentSetTiles();
        }
        private TheWarCellAgent GetCellItem(UnityEngine.Vector2Int cellPos)
        {
            TheWarCellAgent cellItem = null;
            m_activedCellItems.TryGetValue(cellPos, out cellItem);
            if (cellItem == null)
            {
                if (m_CellItemPool.Count == 0)
                {
                    cellItem = new TheWarCellAgent();
                    cellItem.Show();
                }
                else
                {
                    cellItem = m_CellItemPool.Dequeue();
                    cellItem.Show();
                }

            }
            cellItem.SetEnvironment(GameDocument.Instance.TheWarManager.Environment);
            return cellItem;
        }


        private void Instance_OnCellNeedHide(System.Collections.Generic.IList<UnityEngine.Vector3Int> removedPos)
        {
            foreach (UnityEngine.Vector2Int pos in removedPos)
            {
                ReleaseCellItemPos(pos);
            }
        }

        private HashSet<Vector2Int> m_setedPos = new HashSet<Vector2Int>();
        private void Instance_OnCellNeedShow(System.Collections.Generic.IList<UnityEngine.Vector3Int> addPos)
        {
            m_setedPos.Clear();
            int number = 0;
            foreach (UnityEngine.Vector2Int pos in addPos)
            {
                var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell((UnityEngine.Vector2Int)pos);//静态格子默认全部生成
                if (cell != null && cell.SlaveCells.Count > 0)
                {
                    foreach (var slaveCellPos in cell.SlaveCells)
                    {
                        if (m_setedPos.Add(slaveCellPos))
                        {
                            number++;
                        }
                    }
                }
                if (m_setedPos.Add(pos))
                {
                    number++;
                }

                if (!m_activedPos.Add(pos))//点已被缓存时不需要加入任务
                {
                    continue;
                }
                m_willShowPosTask.Add(pos);
            }
            InitTiles(m_setedPos);
        }

        public void RevertUI()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;

            GameDocument.Instance.TheWarManager.RequestEnter(true);
        }

        private void ReleaseCellItems()
        {
            m_setedPos.Clear();
            int releaseMaxCount = GetReleaseCountEachFrame();
            foreach (var pos in m_activedCellItemList)
            {
                if (releaseMaxCount <= m_setedPos.Count)
                {
                    break;
                }
                if (!m_activedPos.Contains(pos))//不在列表中的回收
                {
                    m_setedPos.Add(pos);
                }
            }

            ReleaseCellItem(m_setedPos);
            m_lastReleaseTime = Time.time;
        }

        public void OnLateUpdate()
        {
            if (m_activedCellItemList.Count > m_MaxSaveCount)//固定时间当缓存数量大于m_MaxCachCount时，最大移除m_MaxReleaseCountEachFrame，
            {
                ReleaseCellItems();
            }
            else
            {
                if (Time.time - m_lastReleaseTime >= m_ReleaseCellTime)
                {
                    if (MapController != null)
                    {
                        if (m_activedCellItemList.Count > m_MaxCachCount)//固定时间当缓存数量大于m_MaxCachCount时，最大移除m_MaxReleaseCountEachFrame，
                        {
                            ReleaseCellItems();
                        }
                    }
                }
            }
            if (m_willShowPosTask.Count > 0)
            {
                m_setedPos.Clear();
                for (int i = m_willShowPosTask.Count - 1; i >= 0; i--)
                {
                    if (m_setedPos.Count >= m_MaxCreateCountEachFrame)//当达到每帧的最大时间则留到下帧执行
                    {
                        break;
                    }
                    Vector2Int pos = m_willShowPosTask[i];
                    if (!m_activedCellItems.ContainsKey(pos))//已经显示的格子不需要再次显示
                    {
                        var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell((UnityEngine.Vector2Int)pos);
                        if (cell != null)
                        {
                            if (cell.SlaveCells.Count > 0)
                            {
                                foreach (var slaveCellPos in cell.SlaveCells)
                                {
                                    if (!m_activedCellItems.ContainsKey(slaveCellPos))
                                    {
                                        m_setedPos.Add(slaveCellPos);
                                    }
                                }
                            }
                            m_setedPos.Add(pos);
                        }

                        m_willShowPosTask.RemoveAt(i);
                    }
                }
                SetTiles(m_setedPos);
            }
        }
        public int GetReleaseCountEachFrame()
        {
            return (int)(m_activedCellItemList.Count * m_ReleaseFactorEachFrame);
        }
    }
}
