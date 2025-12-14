using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using Random = UnityEngine.Random;
using DG.Tweening;

namespace ETHotfix
{

    public class PetEscapeActivityView_GamePanel : UIControllerBase, IUIUpdator
    {
        public enum GameState
        {
            /// <summary>
            /// 游戏倒计时准备阶段
            /// </summary>
            Ready,
            /// <summary>
            /// 游戏未开始
            /// </summary>
            Free,
            /// <summary>
            /// 游戏中
            /// </summary>
            Playing,
            /// <summary>
            /// 游戏结束
            /// </summary>
            EndGame
        }
        public enum PlayerState
        {
            Normal,
            /// <summary>
            /// 受到攻击，无敌
            /// </summary>
            Invincible
        }
        #region ui
        [UIFieldInit("PetHead")]
        public ETHotfix.PetEscapeActivityView_PetHead PetHead_PetEscapeActivityView_PetHead;
        [UIFieldInit("PetHead")]
        public UnityEngine.CanvasGroup PetHead_CanvasGroup;
        [UIFieldInit("boxPool")]
        public ETHotfix.UIPoolItem boxPool;
        [UIFieldInit("boxPanel")]
        public UnityEngine.UI.RectMask2D boxPanel;
        [UIFieldInit("boundary")]
        public UnityEngine.GameObject boundary;
        [UIFieldInit("lifeStar")]
        public ETHotfix.PetLevelStarWithBalck lifeStar_PetLevelStarWithBalck;
        [UIFieldInit("lifeStar")]
        public UnityEngine.UI.HorizontalLayoutGroup lifeStar_HorizontalLayoutGroup;
        [UIFieldInit("countDown")]
        public UnityEngine.UI.Text countDown;
        [UIFieldInit("score")]
        public UnityEngine.UI.Text score;
        [UIFieldInit("invokePoints")]
        public List<UnityEngine.GameObject> invokePoints;
        [UIFieldInit("startPos")]
        public UnityEngine.GameObject startPos;
        [UIFieldInit("countDownBg")]
        public CImage countDownBg;






        List<PetEscapeActivityView_BoxItem> bulletList = new List<PetEscapeActivityView_BoxItem>();
        Bounds bounds;
        #endregion

        #region 游戏状态

        private int m_Life;
        public GameState State => gameState;
        GameState gameState = GameState.Free;
        PlayerState playerState = PlayerState.Normal;
        /// <summary>
        /// 游戏时长
        /// </summary>
        public float GameTime => Time.time - gameStartTime;
        public int Life
        {
            get => m_Life;
            set
            {
                m_Life = Mathf.Clamp(value, 0, maxLife);
                lifeStar_PetLevelStarWithBalck.SetStar(m_Life, maxLife);
                if (value <= 0 && gameState == GameState.Playing)
                {
                    //游戏结束
                    ReqGameOver();
                }

            }
        }
        public int GameScore
        {
            get
            {
                return gameScore;
            }
            set
            {
                gameScore = value;
                score.text = string.Format(GameDocument.Instance.StrLib[5005002], gameScore.ToString());
            }
        }
        private int gameScore;
        public event System.Action<GameState> GameStateUpdateAction;
        public bool IsClientGameOver => isClientGameOver;
        bool isClientGameOver = false;
        #endregion

        #region 变量
        /// <summary>
        /// 当前发射子弹的间隔时间,会随着时间变化（单位毫秒）
        /// </summary>
        public float currentInovkeInterval = 5;
        /// <summary>
        /// 游戏开始时间
        /// </summary>
        public float gameStartTime;
        /// <summary>
        /// 上次发射时间记录
        /// </summary>
        private float lastInovkeTime;
        /// <summary>
        /// 无敌开始时间
        /// </summary>
        private float invincibleStartTime;
        /// <summary>
        /// 上次同步时间
        /// </summary>
        private float lastUpdateFrameTime;
        #endregion

        #region 游戏参数
        //服务器数据
        public float GameMaxTime = 120f;

        //本地配置
        /// <summary>
        /// 最大生命
        /// </summary>
        public int maxLife = 3;
        /// <summary>
        /// 无敌时间
        /// </summary>        
        public float InvincibleTime = 2;
        /// <summary>
        /// 关键帧同步时间 （毫秒）
        /// </summary>
        public float UpdateFrameTime = 2;

        #endregion

        PetEscapeManager manager;
        HotfixExcel.Hotfix_PetEscapeBulletInvokeCfg currentInvokeCfg;


        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetEscapeManager;
            boxPool.GetPrfabNameFunc += OnGetPrfabNameFunc;
            boxPool.InitSetting(30, 50);
            boxPool.InitPrefab<PetEscapeActivityView_BoxItem>(10);
            if (boundary.transform is RectTransform boundRect)
            {
                var pos = boundRect.localPosition;

                bounds = new Bounds(pos, new Vector3(boundRect.rect.width, boundRect.rect.height, 1));
            }
            lifeStar_PetLevelStarWithBalck.SetStar(maxLife, maxLife);

            maxLife = manager.PetEscapeSettingCfg.maxlife;
            InvincibleTime = manager.PetEscapeSettingCfg.invincibletime;
            UpdateFrameTime = manager.PetEscapeSettingCfg.updateframetime;
        }

        private string OnGetPrfabNameFunc(System.Type arg1, object arg2)
        {
            return AssetList.PetEscapeActivityView_BoxItem;

        }

        private void OnGameEnd(int score)
        {
            GameScore = score;
            GameOver();
        }
        protected override void OnShow()
        {
            gameState = GameState.Free;
            GameStateUpdateAction?.Invoke(gameState);
            PetHead_PetEscapeActivityView_PetHead.gameObject.SetActive(false);
            manager.GameEndAciton += OnGameEnd;
        }


        protected override void OnHide()
        {
            isClientGameOver = false;
            gameState = GameState.Free;
            manager.GameEndAciton -= OnGameEnd;
            StopGame();
        }
        public void ReadyGame()
        {
            gameState = GameState.Ready;
            isClientGameOver = false;
            playerState = PlayerState.Normal;
            PetHead_PetEscapeActivityView_PetHead.gameObject.SetActive(false);
            PetHead_PetEscapeActivityView_PetHead.gameObject.transform.position = startPos.transform.position;
            GameScore = 0;
            PetHead_CanvasGroup.alpha = 1;
            currentInovkeInterval = manager.InvokeCfgs[0].invokeinterval;
            Life = maxLife;
            lastInovkeTime = -currentInovkeInterval / 1000;
            lastUpdateFrameTime = -UpdateFrameTime / 1000;
            countDownBg.gameObject.SetActive(false);
            countDown.text = string.Format(GameDocument.Instance.StrLib[5005004], TimeSpan.FromSeconds(GameMaxTime).ToMinuteSecondString());
            GameStateUpdateAction?.Invoke(gameState);
        }

        public void StartGame(int duration)
        {
            PetHead_PetEscapeActivityView_PetHead.gameObject.SetActive(true);
            GameMaxTime = duration;
            gameState = GameState.Playing;
            gameStartTime = Time.time;
            GameStateUpdateAction?.Invoke(gameState);
        }
        public void GameOver()
        {
            gameState = GameState.EndGame;
            StopGame();
        }
        public void ReqGameOver()
        {
            isClientGameOver = true;
            manager.ReqPetAvoidanceEnd(gameScore);
        }
        public void StopGame()
        {
            bulletList.Clear();
            boxPool.ReleaseChildren(boxPanel.transform, this);
            PetHead_PetEscapeActivityView_PetHead.gameObject.SetActive(false);
            KillInvincible();
            GameStateUpdateAction?.Invoke(gameState);
        }
        #region 子弹逻辑
        private void UpdateInvokeCfg()
        {
            float gameTime = GameTime;

            foreach (var item in manager.InvokeCfgs)
            {
                if (gameTime >= item.rangetime[0] && gameTime <= item.rangetime[1])
                {
                    currentInovkeInterval = item.invokeinterval;
                    currentInvokeCfg = item;
                    return;
                }
            }
            currentInvokeCfg = manager.InvokeCfgs[manager.InvokeCfgs.Count - 1];
        }
        List<int> tempIds = new List<int>();
        void InvokeBullet()
        {
            tempIds.Clear();
            foreach (var pointId in currentInvokeCfg.invokepoints)
            {
                tempIds.Add(pointId);
            }
            for (int i = 0; i < currentInvokeCfg.invokepointnum; i++)
            {
                var pointId = tempIds[Random.Range(0, tempIds.Count)];
                InvokeBulletByPointId(pointId);
                tempIds.Remove(pointId);
            }
        }
        Dictionary<Vector2Int, int> dropWightDic = new Dictionary<Vector2Int, int>();
        /// <summary>
        /// 根据点位生成子弹(根据权重随机生成子弹)
        /// </summary>
        /// <param name="pointId"></param>
        void InvokeBulletByPointId(int pointId)
        {
            dropWightDic.Clear();
            HotfixExcel.Hotfix_PetEscapeBulletDropRuleCfg dropRuleCfg = manager.GetEscapeBulletRuleCfg(pointId);
            int bulletId = MathUtils.RandomByWeight(dropRuleCfg.dropweight);
            //Debug.Log($"点位:{pointId} 掉落规则随机到了:{bulletId}");
            CreateBullet(pointId, bulletId);
        }
        public void CreateBullet(int invokePointId, int bulletId)
        {
            Vector3 pos = invokePoints[invokePointId - 1].transform.position;
            HotfixExcel.Hotfix_PetEscapeBulletCfg cfg = manager.GetPetEscapeBulletCfg(bulletId);

            var bulletItem = boxPool.CreateItem<PetEscapeActivityView_BoxItem>(this, boxPanel.transform);
            bulletItem.gameObject.transform.position = pos;
            //bulletItem.gameObject.name = bulletItem.GetHashCode().ToString(); ;
            Vector3 dir = PetHead_PetEscapeActivityView_PetHead.gameObject.transform.position - pos;
            dir.SetZ(0);
            dir = Vector3.Normalize(dir);
            ///设置id
            bulletItem.SetInfo(cfg, dir);
            bulletList.Add(bulletItem);
        }
        private void RelaseBullet(PetEscapeActivityView_BoxItem item)
        {
            if (bulletList.Contains(item))
            {
                boxPool.ReleaseItem(item, this);
                //Debug.Log($"Release {item.GetHashCode()} ");
                bulletList.Remove(item);
            }
        }
        #endregion
        public void OnUpdate()
        {
            if (isClientGameOver)
            {
                if (Time.time - invincibleStartTime >= InvincibleTime / 1000)
                {
                    ExitInvincibleState();
                }
                return;
            }
            if (gameState == GameState.Playing)//游戏进行中
            {
                countDownBg.gameObject.SetActive(true);
                UpdateInvokeCfg();
                if (GameTime >= GameMaxTime)
                {
                    ReqGameOver();
                    return;
                }
                if (Time.time - invincibleStartTime >= InvincibleTime / 1000)
                {
                    ExitInvincibleState();
                }
                if (bulletList.Count > 0)
                {
                    for (int i = bulletList.Count - 1; i >= 0; i--)
                    {
                        if (bulletList.Count == 0)
                            break;
                        var item = bulletList[i];
                        //超出边界

                        bool isHit = false;
                        if (PetHead_PetEscapeActivityView_PetHead.BoxCollider.IsIntersect(item.BoxCollider)) //受到攻击
                        {
                            isHit = HitByBox(item);
                        }
                        if (!isHit && !bounds.Contains(item.gameObject.transform.localPosition))
                        {
                            RelaseBullet(item);
                        }
                    }
                }
                foreach (var item in bulletList)
                {
                    item.Move();
                }

                if (Time.time - lastInovkeTime >= currentInovkeInterval / 1000)
                {
                    lastInovkeTime = Time.time;
                    InvokeBullet();
                }

                countDown.text = string.Format(GameDocument.Instance.StrLib[5005004], TimeSpan.FromSeconds(GameMaxTime - GameTime).ToMinuteSecondString());
                if (Time.time - lastUpdateFrameTime >= UpdateFrameTime / 1000)
                {
                    lastUpdateFrameTime = Time.time;
                    manager.ReqPetAvoidanceFrameData(gameScore);
                }
            }
            else
            {
                countDownBg.gameObject.SetActive(false);
            }


        }
        /// <summary>
        /// 受到攻击
        /// </summary>
        bool HitByBox(PetEscapeActivityView_BoxItem item)
        {
            if (playerState == PlayerState.Invincible && item.Cfg.addblood < 0)
            {
                return false;
            }
            if (item.Cfg.aduio != 0)
                AudioManager.PlaySound(item.Cfg.aduio);
            Life += item.Cfg.addblood;
            RelaseBullet(item);
            if (item.Cfg.addblood < 0)
            {
                EnterInvincibleState();
            }
            GameScore += item.Cfg.addscore;
            return true;
        }
        Tweener invincibleTween;


        /// <summary>
        /// 进入无敌状态
        /// </summary>
        public void EnterInvincibleState()
        {
            playerState = PlayerState.Invincible;
            //记录无敌时间
            invincibleStartTime = Time.time;
            KillInvincible();

            invincibleTween = PetHead_CanvasGroup.DOFade(0, 0.3f).SetLoops(-1, LoopType.Yoyo);
        }


        /// <summary>
        /// 退出无敌状态
        /// </summary>
        public void ExitInvincibleState()
        {
            invincibleStartTime = -InvincibleTime / 1000;
            playerState = PlayerState.Normal;
            PetHead_CanvasGroup.alpha = 1;
            KillInvincible();
        }

        private void KillInvincible()
        {
            if (invincibleTween != null)
                invincibleTween.Kill();
            invincibleTween = null;
        }
    }
}
