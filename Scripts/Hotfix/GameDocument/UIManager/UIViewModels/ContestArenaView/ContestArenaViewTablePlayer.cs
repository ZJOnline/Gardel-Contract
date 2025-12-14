using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass.UI;
using GPCommon;

namespace ETHotfix
{
    public class ContestArenaViewTablePlayer : UIControllerBase
    {
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("LikeBtn")]
        public CImage LikeBtn_Image;
        [UIFieldInit("LikeBtn")]
        public ButtonEx LikeBtn_ButtonEx;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText;
        [UIFieldInit("LikeCountText")]
        public UnityEngine.UI.Text LikeCountText;
        [UIFieldInit("HonorImage")]
        public CImage HonorImage;
        [UIFieldInit("HonorText")]
        public LocalizationText HonorText;
        [UIFieldInit("Honor")]
        public CImage Honor;


        private ContestArenaManager mgr;

        private CrossArenaOneInfo oneInfo;
        private PlayerBaseInfo playerInfo;
        private int like;

        public Action ClickLikeAction;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            
            LikeBtn_ButtonEx.onClick.AddListener(OnClickLike);
            AvatarController.OnClick += OnClickAvatar;
        }

        private void OnClickLike()
        {
            ClickLikeAction?.Invoke();
            // mgr.ReqCrossArenaLike(oneInfo.TableId,)
        }

        private void OnClickAvatar()
        {
            
        }

        protected override void OnShow()
        {
            
        }

        private string GetLikeText()
        {
            return like > 99 ? "99+" : like.ToString();
        }

        public void SetShowLike(bool isShow)
        {
            LikeBtn_ButtonEx.gameObject.SetActiveEx(isShow);
        }
        public void SetData(PlayerBaseInfo playerInfo, int like, CrossArenaOneInfo crossArenaOneInfo)
        {
            this.playerInfo = playerInfo;
            this.like = like;
            this.oneInfo = crossArenaOneInfo;
            
            NameText.text = playerInfo.PlayerName;
            LikeCountText.text = GetLikeText();
            BattlePower.text = playerInfo.Power.ToKMString();
                
            AvatarController.SetData(playerInfo.AvatarBorder,playerInfo.Avatar,playerInfo.AvatarBorderRank);

            SetShowLike(crossArenaOneInfo.State == CrossArenaState.Fight);

            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[playerInfo.HonorLv];
            Honor.gameObject.SetActiveEx(cfg != null);
            //HonorText.gameObject.SetActiveEx(cfg != null);
            if (cfg != null)
            {
                HonorImage.SetSprite(cfg.icon);
                //HonorText.text = GameDocument.Instance.StrLib[cfg.name];
            }
            else
            {
                UnityEngine.Debug.LogWarning($"未找到等级为 {playerInfo.HonorLv} 的荣誉等级配置");
            }
        }
    }
}