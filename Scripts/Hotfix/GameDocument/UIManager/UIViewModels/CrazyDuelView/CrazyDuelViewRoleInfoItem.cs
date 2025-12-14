using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class CrazyDuelViewRoleInfoItem : UIControllerBase
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationTextEx Name_LocalizationTextEx;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("Button")]
        public CImage Button_Image;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("Rate")]
        public UnityEngine.UI.Text Rate;
        [UIFieldInit("BattleCount")]
        public UnityEngine.UI.Text BattleCount;
        [UIFieldInit("Integral")]
        public UnityEngine.UI.Text Integral;
        [UIFieldInit("GloryIcon")]
        public CImage GloryIcon_Image;
        [UIFieldInit("GloryIcon")]
        public UnityEngine.UI.LayoutElement GloryIcon_LayoutElement;
        [UIFieldInit("Choose")]
        public CImage Choose_Image;
        [UIFieldInit("Choose")]
        public UnityEngine.CanvasGroup Choose_CanvasGroup;
        [UIFieldInit("TextAdd")]
        public GameClass.UI.LocalizationTextEx TextAdd_LocalizationTextEx;
        [UIFieldInit("TextAdd")]
        public UnityEngine.UI.ContentSizeFitter TextAdd_ContentSizeFitter;
        [UIFieldInit("AddParent")]
        public UnityEngine.UI.HorizontalLayoutGroup AddParent_HorizontalLayoutGroup;
        [UIFieldInit("AddParent")]
        public UnityEngine.UI.ContentSizeFitter AddParent_ContentSizeFitter;
        [UIFieldInit("NewTitleNode")]
        public Transform NewTitleNode;

        private UIEffectObject titleEffect;

        public CrazyLobbyTeam crazyLobbyTeam;
        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(async () =>
            {
                var info = await GameDocument.Instance.CrazyDuelManager.QueryOtherDetail(crazyLobbyTeam.PlayerIdx);
                if (info != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<CrazyDuelOtherChallengeView>().SetData(info);
                }
            });
        }
        public void SetData(CrazyLobbyTeam lobbyTeam)
        {

            crazyLobbyTeam = lobbyTeam;
            Name_LocalizationTextEx.text = lobbyTeam.PlayerName.ToString();
            Integral.text = lobbyTeam.Score.ToString();
            AvatarController.SetData(lobbyTeam.AvatarBorderId, lobbyTeam.Header, 0);
            BattlePower_Text.text = lobbyTeam.Ability.ToKMString();
            BattleCount.text = lobbyTeam.DuelCount.ToString();
            Rate.text = $"{(int)(lobbyTeam.SuccessRate * 100)}%";
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(lobbyTeam.HonorLv);
            if (cfg != null)
            {
                GloryIcon_Image.SetSprite(cfg.icon);
            }
            if (lobbyTeam.FinishChallenge)
            {
                Button_ButtonEx.interactable = false;
                gameObject.SetUIGrayInChildren();
                AvatarController.SetGray();
            }
            else
            {
                Button_ButtonEx.interactable = true;
                gameObject.RecoveryInChildren();
                AvatarController.ResumeGray();
            }
            if (GameDocument.Instance.CrazyDuelManager.IsChoosePlayer(crazyLobbyTeam.PlayerIdx))
            {
                Choose_Image.SetSprite(UISpriteLoader.CrazyDuelView._lts_fkdj_bg_wanjiaxuanzhong);
            }
            else
            {
                Choose_Image.SetSprite(UISpriteLoader.CrazyDuelView._lts_fkdj_bg_wanjia);
            }
            float p = crazyLobbyTeam.ScoreAddition / 1000f;
            AddParent_HorizontalLayoutGroup.gameObject.SetActive(p != 0);
            TextAdd_LocalizationTextEx.text = GameDocument.Instance.StrLib[4530] + p.ToPercentStr(0);

            var newTitleConfig = GameDocument.Instance.TitleManager.GetTitleCfg(lobbyTeam.NewTitleId);
            NewTitleNode.gameObject.SetActive(newTitleConfig != null);
            if (newTitleConfig != null)
            {
                if (titleEffect != null)
                {
                    ReleaseUIEffect(titleEffect);
                }
                titleEffect = CreateUIEffect(newTitleConfig.samllprefab, NewTitleNode);
            }
        }
    }
}
