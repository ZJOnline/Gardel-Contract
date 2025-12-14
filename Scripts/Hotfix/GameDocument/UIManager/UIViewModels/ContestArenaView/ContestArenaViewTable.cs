using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaViewTable : UIControllerBase
    {
        [UIFieldInit("TableIdText")]
        public UnityEngine.UI.Text TableIdText_Text;
        [UIFieldInit("TableIdText")]
        public UnityEngine.UI.Outline TableIdText_Outline;
        [UIFieldInit("LeftTablePlayer")]
        public ETHotfix.ContestArenaViewTablePlayer LeftTablePlayer;
        [UIFieldInit("RightTablePlayer")]
        public ETHotfix.ContestArenaViewTablePlayer RightTablePlayer;
        [UIFieldInit("PKStatusImage")]
        public UnityEngine.GameObject PKStatusImage;
        [UIFieldInit("ClickBtn")]
        public SimpleRaycast ClickBtn_SimpleRaycast;
        [UIFieldInit("ClickBtn")]
        public ButtonEx ClickBtn_ButtonEx;
        [UIFieldInit("FreeState")]
        public UnityEngine.GameObject FreeState;
        [UIFieldInit("FightState")]
        public UnityEngine.Animation FightState;
        [UIFieldInit("LeftPlayerEmpty")]
        public UnityEngine.GameObject LeftPlayerEmpty;
        [UIFieldInit("RightPlayerEmpty")]
        public UnityEngine.GameObject RightPlayerEmpty;
        [UIFieldInit("WinningText")]
        public UnityEngine.UI.Text WinningText;
        [UIFieldInit("Winning")]
        public UnityEngine.GameObject Winning;
        [UIFieldInit("WinningVFX")]
        public UnityEngine.GameObject WinningVFX;
        [UIFieldInit("Winning1LayerVFX")]
        public UnityEngine.GameObject Winning1LayerVFX;
        [UIFieldInit("Winning2LayerVFX")]
        public UnityEngine.GameObject Winning2LayerVFX;


        private CrossArenaOneInfo data;
        private List<UIEffectObject> winningVFXObjs;
        
        public int TableIdx { set; get; }
        public int TableId { private set; get; }
        protected override void OnAwake()
        {
            ClickBtn_ButtonEx.onClick.AddListener(OnClickBtn);

            LeftTablePlayer.ClickLikeAction = OnClickLikeDef;
            RightTablePlayer.ClickLikeAction = OnClickLikeAtt;
            
        }
        
        protected override void OnShow()
        {
            WinningVFX.gameObject.SetActiveEx(false);
        }

        protected override void OnHide()
        {
            
        }
        
        private void OnClickBtn()
        {
            if (data == null)
            {
                return;
            }
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaTableDetail(data.TableId);
        }

        private void OnClickLikeDef()
        {
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaLike(data.TableId,false, OnLikeSuccess);
        }

        private void OnClickLikeAtt()
        {
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaLike(data.TableId,true, OnLikeSuccess);
        }

        private void OnLikeSuccess()
        {
            TipsView.ShowTipsView(8884);
        }
        
        protected void SetPlayerInfo(ContestArenaViewTablePlayer tablePlayer, PlayerBaseInfo playerInfo, int like,
            CrossArenaOneInfo info, GameObject playerEmpty)
        {
            tablePlayer.gameObject.SetActiveEx(false);
            playerEmpty.gameObject.SetActiveEx(false);
            
            if (tablePlayer == null || playerInfo == null || string.IsNullOrEmpty(playerInfo.PlayerId))
            {
                playerEmpty.SetActiveEx(true);
                return;
            }
            tablePlayer.gameObject.SetActiveEx(true);

            tablePlayer.SetData(playerInfo,like, info);
        }

        private void SetPKState()
        {
            FreeState.gameObject.SetActiveEx(false);
            FightState.gameObject.SetActiveEx(false);
            switch (data.State)
            {
                case CrossArenaState.Ready:
                case CrossArenaState.Settle:
                case CrossArenaState.Fight:
                    FightState.gameObject.SetActiveEx(true);
                    break;
                default:
                    FreeState.gameObject.SetActiveEx(true);
                    break;
            }
        }

        private void ReleaseWinningVFX()
        {
            if (winningVFXObjs != null)
            {
                foreach (var obj in winningVFXObjs)
                {
                    ReleaseUIEffect(obj);
                }
                winningVFXObjs.Clear();
            }            
        }
        private void AddWinningVFX()
        {
            if (string.IsNullOrEmpty(data.PlayerDef.PlayerId))
            {
                ReleaseWinningVFX();
                return;
            }

            WinningVFX.gameObject.SetActiveEx(data.DefWinNum >= ContestArenaConst.TABLE_WINNING_VS_VFX);
            
            var winCfg = LogicConfigManager.Instance.CrossArenaWinTask_id[data.DefWinNum];
            if (winCfg == null || (string.IsNullOrEmpty(winCfg.deftenvfx1) && string.IsNullOrEmpty(winCfg.deftenvfx2)))
            {
                ReleaseWinningVFX();
                return;
            }
            
            if (winningVFXObjs == null)
            {
                winningVFXObjs = new List<UIEffectObject>();
            }
            else
            {
                ReleaseWinningVFX();
            }

            if (!string.IsNullOrEmpty(winCfg.deftenvfx1))
            {
                winningVFXObjs.Add(CreateUIEffect(winCfg.deftenvfx1,Winning1LayerVFX.transform));
            }
            if (!string.IsNullOrEmpty(winCfg.deftenvfx2))
            {
                winningVFXObjs.Add(CreateUIEffect(winCfg.deftenvfx2,Winning2LayerVFX.transform));
            }
        }
        
        public void SetData(CrossArenaOneInfo info)
        {
            data = info;
            TableIdx = data.GetTableIdx();
            TableId = info.TableId;
            TableIdText_Text.text = info.TableSort.ToString();
            if (info.DefWinNum > 0)
            {
                Winning.gameObject.SetActiveEx(true);
                WinningText.text = "x" + info.DefWinNum;
            }
            else
            {
                Winning.gameObject.SetActiveEx(false);
            }

            SetPKState();
            
            SetPlayerInfo(LeftTablePlayer,info.PlayerDef,info.ZanDef, info, LeftPlayerEmpty);
            SetPlayerInfo(RightTablePlayer,info.PlayerAtt,info.ZanAtt, info, RightPlayerEmpty);

            AddWinningVFX();
        }
    }
}