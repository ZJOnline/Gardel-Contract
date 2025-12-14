using System.Collections.Generic;
using DG.Tweening;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using UnityEngine;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public class ContestArenaViewScreen : UIControllerBase
    {
        [UIFieldInit("IndexText")]
        public UnityEngine.UI.Text IndexText;
        [UIFieldInit("SceneLayer")]
        public UnityEngine.GameObject SceneLayer;
        [UIFieldInit("Tables")]
        public List<UnityEngine.GameObject> Tables;
        [UIFieldInit("Arena")]
        public UnityEngine.GameObject Arena;
        [UIFieldInit("PlayerShowList")]
        public EditorPathScript PlayerShowList;
        [UIFieldInit("ChatBubble")]
        public UnityEngine.GameObject ChatBubble;
        
        
        private List<Transform> playerPositionTrans;
        
        private readonly List<ContestArenaViewTable> screenViewTables = new List<ContestArenaViewTable>();
        public readonly List<ContestArenaViewPlayer> ScreenPlayers = new List<ContestArenaViewPlayer>();
        // public Dictionary<string, ContestArenaViewPlayer> screenPlayerDic { get; private set; }
        // private List<List<ContestArenaViewPlayer>> rectPlayerList = new List<List<ContestArenaViewPlayer>>();
        private ContestArenaView mainView => GameDocument.Instance.UIManager.GetUIViewModel<ContestArenaView>();

        private ContestArenaScreenData data;

        private ContestArenaManager mgr;

        private int rectPlayerShowCount;
        private int currScreenId = -1;
        // private List<Timer> punchScaleTimers = new List<Timer>();
        private Timer frameTimer;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;

            ResetPlayerList();
            // for (int i = 0; i < PlayerRects.Count; i++)
            // {
            //     rectPlayerList.Add(new List<ContestArenaViewPlayer>());
            // }
            // screenPlayerDic = new Dictionary<string, ContestArenaViewPlayer>();


            for (int i = 0; i < ContestArenaConst.ONE_SCREEN_CONTEST_COUNT; i++)
            {
                screenViewTables.Add(null);
            }
        }

        
        protected override void OnShow()
        {
            // EventManager.Regist(HotfixEventId.ContestArenaPlayerChat,OnEventPlayerChat);
        }
        
        protected override void OnHide()
        { 
            // EventManager.UnRegist(HotfixEventId.ContestArenaPlayerChat,OnEventPlayerChat);

            // for (int i = 0; i < screenTables.Count; i++)
            // {
            //     var table = screenTables[i];
            //     mainView.PoolRemoveTablePrefab(table);
            // }
            frameTimer = null;
            PoolRemoveTables();
        }

        private void ResetPlayerList()
        {
            for (int i = 0; i < PlayerShowList.transform.childCount; i++)
            {
                ScreenPlayers.Add(null);
            }            
        }
        
        public ContestArenaViewPlayer GetViewPlyerById(string playerId)
        {
            return ScreenPlayers.Find(s => s != null && s.data.PlayerIdx == playerId);
        }
        
        public void AddOrUpdateTableInfo(CrossArenaOneInfo info)
        {
            if (data == null)
            {
                Debug.Log($"[擂台赛]AddOrUpdateTableInfo data==null");
                SetData(info.GetScreenId());
                return;
            }
            
            if (data.ScreenId != info.GetScreenId())
            {
                Debug.Log("[擂台赛]当前擂台页面不匹配TableId:" + info.TableId);
                return;
            }
            var tableIdx = info.GetTableIdx();
            if (tableIdx >= screenViewTables.Count)
            {
                Debug.LogError($"[擂台赛]AddOrUpdateTableInfo 擂台id={info.TableId},tableIdx={tableIdx},Tables.Count={Tables.Count}");
                return;
            }

            ContestArenaViewTable viewTable = screenViewTables[tableIdx];
            if (viewTable == null)
            {
                viewTable = mainView.PoolGetTablePrefab(Tables[tableIdx].transform);
                screenViewTables[tableIdx] = viewTable;                
            }

            // if (tableIdx < screenViewTables.Count)
            // {
            //     viewTable = screenViewTables[tableIdx];
            // }
            // else
            // {
            //     viewTable = mainView.PoolGetTablePrefab(Tables[tableIdx].transform);
            //     if (viewTable == null)
            //     {
            //         return;
            //     }            
            //     screenViewTables.Add(viewTable);
            // }
            viewTable.SetData(info);
        }

        // private Vector3 RandomV3InScreen()
        // {
        //     Vector3 pos = Vector3.zero;
        //     pos.x = Random.Range(-588.0f, 588.0f); 
        //     pos.y = Random.Range(-268.0f, 30.0f);
        //     return pos;
        // }

        // private Vector3 RandomV3InRect(int rectIdx)
        // {
        //     var rectTrans = PlayerRects[rectIdx];
        //     var count = rectPlayerList[rectIdx].Count;
        //     Rect rect = rectTrans.rectTransform.rect;
        //     var centerPos = rectTrans.rectTransform.localPosition;
        //     rect.Set(centerPos.x - rect.width / 2,
        //         centerPos.y - rect.height / 2,rect.width,rect.height);
        //
        //     float playerW = rect.width / ContestArenaConst.AREA_MAX_PLAYER_COUNT;
        //     float randomHeight = (rect.height - ContestArenaConst.PLAYER_SIZE_Y) / 2;
        //     Vector3 v3 = Vector3.zero;
        //     v3.x = rect.min.x + (count - 1) * playerW + ContestArenaConst.PLAYER_SIZE_X / 2;
        //     v3.y = centerPos.y + Random.Range(-randomHeight, randomHeight);
        //     return v3;
        // }

        private Transform GetParentTransformByPos(int pos)
        {
            if (playerPositionTrans == null)
            {
                playerPositionTrans = new List<Transform>();
                for (int i = 0; i < PlayerShowList.transform.childCount; i++)
                {
                    playerPositionTrans.Add(PlayerShowList.transform.GetChild(i));
                }
            }
            
            if (playerPositionTrans.Count <= pos)
            {
                return null;
            }

            return playerPositionTrans[pos];
        }

        public bool RemovePlayer(string playerId)
        {
            for (int i = 0; i < ScreenPlayers.Count; i++)
            {
                var playerView = ScreenPlayers[i];
                if (playerView != null && playerView.data.PlayerIdx == playerId)
                {
                    mainView.PoolRemovePlayerPrefab(playerView);
                    ScreenPlayers[i] = null;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveTable(int tableId)
        {
            var sceneId = ContestArenaUtil.GetSceneIdByTableId(tableId);
            if (sceneId != currScreenId)
            {
                return false;
            }

            for (int i = 0; i < screenViewTables.Count; i++)
            {
                var viewTable = screenViewTables[i];
                if (viewTable != null && viewTable.TableId == tableId)
                {
                    viewTable.gameObject.SetActiveEx(false);
                    return true;
                }
            }

            return false;
        }
        
        public void AddOrUpdatePlayer(ContestArenaPlayerData playerData)
        {
            var viewPlayer = ScreenPlayers[playerData.AtPos];

            if (viewPlayer == null)
            {
                viewPlayer = mainView.PoolGetPlayerPrefab(SceneLayer.transform);
                ScreenPlayers[playerData.AtPos] = viewPlayer;
            }

            var tf = GetParentTransformByPos(playerData.AtPos);
            if (tf == null)
            {
                return;
            }

            viewPlayer.SetData(playerData.info);
            viewPlayer.gameObject.transform.localScale = tf.localScale;
            viewPlayer.gameObject.transform.position = tf.position;
            viewPlayer.gameObject.name = "PlayerHeadPos" + playerData.AtPos;
            // Vector3[] v3s = new[]
            // {
            //     viewPlayer.gameObject.transform.localPosition,
            //     RandomV3InScreen(),
            //     RandomV3InScreen(),
            //     RandomV3InScreen(),
            //     viewPlayer.gameObject.transform.localPosition
            // };
            // //
            // viewPlayer.gameObject.transform.DOLocalPath(
            //     v3s,  
            //     Random.Range(15, 60), 
            //     PathType.Linear,
            //     PathMode.Sidescroller2D).SetLoops(Random.Range(-1, 11));
            
            PlayerHeadSortUpdate();
        }
        
        private void PoolRemoveTables()
        {
            // for (int i = 0; i < screenViewTables.Count; i++)
            // {
            //     var table = screenViewTables[i];
            //     mainView.PoolRemoveTablePrefab(table);
            // }
            // screenViewTables.Clear();
            
            // for (int i = 0; i < punchScaleTimers.Count; i++)
            // {
            //     punchScaleTimers[i].TryKill();
            // }
            // punchScaleTimers.Clear();
        }

        private void PoolRemovePlayer()
        {
            for (int i = 0; i < ScreenPlayers.Count; i++)
            {
                var player = ScreenPlayers[i];
                // player.gameObject.transform.DOKill();
                if (player != null)
                {
                    mainView.PoolRemovePlayerPrefab(player);
                    ScreenPlayers[i] = null;
                }
            }
            // ScreenPlayers.Clear();
        }

        public void SetData(int screenId)
        {
            currScreenId = screenId;
            // frameTimer?.TryKill();
            // frameTimer = Timer_DelayActionNextFrame(SetScreenData);
            SetScreenData();
        }

        private void SetScreenData()
        {
            data = mgr.GetScreenDataById(currScreenId);
            SetData(data);            
        }

        private void SetData(ContestArenaScreenData data)
        {
            // if (currScreenId == data.ScreenId)
            // {
            //     return;
            // }

            currScreenId = data.ScreenId;
            this.data = data;
            IndexText.text = data.ScreenId.ToString();

            for (int i = 0; i < screenViewTables.Count; i++)
            {
                screenViewTables[i]?.gameObject.SetActiveEx(false);
            }
            
            
            for (int i = 0; i < data.Tables.Count; i++)
            {
                CrossArenaOneInfo tableData = data.Tables[i];
                var idx = tableData.GetTableIdx();
                screenViewTables[idx]?.gameObject.SetActiveEx(true);
                AddOrUpdateTableInfo(tableData);
            }
            
            // foreach (var table in screenViewTables)
            // {
            //     PlayPunchScaleTable(table);
            // }
            RefreshPlayerList();
        }

        // private void PlayPunchScaleTable(ContestArenaViewTable table)
        // {
        //     table.gameObject.transform.localScale = Vector3.one;
        //     var timer = Timer_DelayAction(0.1f* (table.TableIdx - 1), () =>
        //     {
        //         table.gameObject.transform.DOPunchScale(new Vector3(-0.1f, 0.2f), 0.5f);
        //     });
        //     
        //     punchScaleTimers.Add(timer);
        // }
        
        public void RefreshPlayerList()
        {
            PoolRemovePlayer();
            // await Awaiters.NextFrame;
            if (data.PlayerInfos == null)
            {
                return;
            }
            foreach (var playerInfo in data.PlayerInfos)
            {
                AddOrUpdatePlayer(playerInfo.Value);
            }
        }

        private List<Transform> sortTransforms = new List<Transform>();

        public void PlayerHeadSortUpdate()
        {
            sortTransforms.Clear();
            for (int i = 0; i < SceneLayer.gameObject.transform.childCount; i++)
            {
                var tf = SceneLayer.gameObject.transform.GetChild(i);
                sortTransforms.Add(tf);
            }
            
            sortTransforms.Sort(SortTfComparison);
            
            for (int i = 0; i < sortTransforms.Count; i++)
            {
                var tf = sortTransforms[i];
                tf.SetSiblingIndex(i);
            }
        }

        private int SortTfComparison(Transform x, Transform y)
        {
            return y.position.y.CompareTo(x.position.y);
        }
    }
}