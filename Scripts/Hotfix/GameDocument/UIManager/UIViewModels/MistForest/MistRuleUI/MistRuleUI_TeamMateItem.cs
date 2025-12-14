using ETHotfix.GameManager;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_TeamMateItem : UIControllerBase, ILoopListItem<BattlePlayerInfo>, IUIUpdator
    {
        public static readonly Color IndexColor1 = CommonTools.HexToColor(0xA29118FF);
        public static readonly Color IndexColor2 = CommonTools.HexToColor(0xA36F37FF);
        public static readonly Color IndexColor3 = CommonTools.HexToColor(0x497AB9FF);
        public static readonly Color IndexColor4 = CommonTools.HexToColor(0x4A863CFF);
        public static readonly Color IndexColor5 = CommonTools.HexToColor(0xA29118FF);

        public static readonly string COORDFORMAT = "({0},{1})";

        [UIFieldInit("mateName")]
        public Text Name;
        [UIFieldInit("scoreValue")]
        public Text ScoreValue;
        [UIFieldInit("battleValue")]
        public Text battleValue;
        [UIFieldInit("mateTypeIcon")]
        public Image mateTypeIcon;
        [UIFieldInit("LvlTxt")]
        public Text Level;
        [UIFieldInit("Avatar")]
        public AvatarController Avatar;
        [UIFieldInit("coordinateTxt")]
        public Text Coordinate;
        [UIFieldInit("EmojiBord")]
        public GameObject EmojiBord;
        [UIFieldInit("emojiTxt")]
        public Text EmojiTxt;
        [UIFieldInit("BtnAddMate")]
        public Button AddmateButton;
        [UIFieldInit("NoMateTip")]
        public GameObject NoMateTip;
        [UIFieldInit("noDataNode")]
        public GameObject NoDataNode;
        [UIFieldInit("hasDataNode")]
        public GameObject HasDataNode;
        [UIFieldInit("IndexText")]
        public Text IndexText;
        [UIFieldInit("IndexBg")]
        public Image IndexBg;
        [UIFieldInit("KickoutButton")]
        public Button KickoutButton;
        [UIFieldInit("BattleIcon")]
        public GameObject BattleIcon;
        [UIFieldInit("mateType")]
        public Text MateTypeText;
        [UIFieldInit("newTitleNode")]
        public GameObject newTitleNode;

        BattlePlayerInfo m_dataContext;
        PlayerUnit m_player;
        UIEffectObject titleEffect;

        protected override void OnAwake()
        {
            KickoutButton?.onClick.Add(OnClickKickoutButton);
            AddmateButton?.onClick.Add(OnClickAddMateButton);
        }

        protected override void OnShow()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.UnitSystem.OnUnitAdd += MistEnv_OnUnitAdd;
                GameDocument.Instance.MistBattleManager.MistEnv.UnitSystem.OnRemoveUnit += MistEnv_OnRemoveUnit;
            }
        }

        protected override void OnHide()
        {
            if (m_dataContext != null)
            {
                m_dataContext.OnDataChanged -= updateUI;
            }
            if (m_player != null)
            {
                m_player.OnShowText -= ShowEmoji;
            }

            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.UnitSystem.OnUnitAdd -= MistEnv_OnUnitAdd;
                GameDocument.Instance.MistBattleManager.MistEnv.UnitSystem.OnRemoveUnit -= MistEnv_OnRemoveUnit;
            }
        }

        private void OnClickAddMateButton()
        {
            EventManager.Dispatch(HotfixEventId.MistAddTeammateBtnClicked);
        }

        private void OnClickKickoutButton()
        {
            if (m_dataContext != null)
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.KickoutTeammate(m_dataContext.PlayerId);
        }

        public void SetData(BattlePlayerInfo mateInfo)
        {
            if (NoDataNode != null && HasDataNode != null)
            {
                NoDataNode.SetActive(mateInfo == null);
                HasDataNode.SetActive(mateInfo != null);
            }

            if (m_dataContext != null)
            {
                m_dataContext.OnDataChanged -= updateUI;
            }
            if (m_player != null)
            {
                m_player.OnShowText -= ShowEmoji;
                m_player = null;
            }

            m_dataContext = mateInfo;

            if (m_dataContext == null)
            {
                return;
            }
            else
            {
                NoMateTip?.SetActive(false);
                AddmateButton?.gameObject.SetActive(false);

                CheckPlayerUnityInstance();

                if (EmojiBord != null && EmojiTxt != null)
                {
                    EmojiBord.SetActive(false);
                }

                m_dataContext.OnDataChanged += updateUI;
                gameObject.transform.localScale = Vector3.one;
            }

            updateUI();
        }

        private void MistEnv_OnUnitAdd(MistUnit newUnit)
        {
            if (m_dataContext != null)
            {
                if (newUnit is PlayerUnit playerU)
                {
                    if (m_dataContext.PlayerId == playerU.PlayerId)
                    {
                        m_player = playerU;
                        m_player.OnShowText += ShowEmoji;
                    }
                }
            }
        }

        private void MistEnv_OnRemoveUnit(MistUnit removedUnit)
        {
            if (m_player == removedUnit)
            {
                m_player = null;
            }
        }


        float emojiHideTime;
        private void ShowEmoji(int emojiId, float hideTime)
        {
            if (EmojiBord == null) return;
            if (EmojiTxt == null) return;

            EmojiBord.SetActive(true);
            EmojiTxt.text = GameDocument.Instance.StrLib[emojiId];

            emojiHideTime = hideTime;
        }

        private void updateUI()
        {
            if (m_dataContext == null) return;

            if (IndexBg != null && IndexText != null)
            {
                var index = GameDocument.Instance.MistBattleManager.MistEnv.TeamMember.IndexOf(m_dataContext.PlayerId) + 1;
                IndexText.text = index.ToString();
                switch (index)
                {
                    case 1: IndexBg.color = IndexColor1; break;
                    case 2: IndexBg.color = IndexColor2; break;
                    case 3: IndexBg.color = IndexColor3; break;
                    case 4: IndexBg.color = IndexColor4; break;
                    case 5: IndexBg.color = IndexColor5; break;
                }
            }

            if (Name != null) Name.text = m_dataContext.PlayerName;
            if (ScoreValue != null) ScoreValue.text = m_dataContext.Score.ToString();
            if (Level != null) Level.text = CommonTools.GetLvlString(m_dataContext.Level);
            if (Avatar != null)
            {
                var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(m_dataContext.AvatorId);
                Avatar.SetData(m_dataContext.AvatorBorderId, m_dataContext.AvatorId, m_dataContext.AvatarRankIndex);
            }
            if (battleValue != null) battleValue.text = m_dataContext.BattleValue.ToString();
            if (newTitleNode != null)
            {
                var titleConfig = GameDocument.Instance.TitleManager.GetTitleCfg(m_dataContext.NewTitleId);
                if (titleConfig != null)
                {
                    if (titleEffect != null)
                    {
                        ReleaseUIEffect(titleEffect);
                    }
                    titleEffect = CreateUIEffect(titleConfig.samllprefab, newTitleNode.transform);
                    newTitleNode.SetActive(true);
                }
                else
                {
                    newTitleNode.SetActive(false);
                }
            }
        }

        private int coordX = -1;
        private int coordY = -1;
        private void UpdateCoordi()
        {
            if (Coordinate != null && m_dataContext != null && m_dataContext.IsValid)
            {
                if (GameDocument.Instance.MistBattleManager != null && GameDocument.Instance.MistBattleManager.MistEnv != null)
                {
                    if (m_player != null)
                    {
                        var tempX = (int)m_player.Position.x;
                        var tempY = (int)m_player.Position.y;
                        if (coordX != tempX || coordY != tempY)
                        {
                            coordX = tempX; coordY = tempY;
                            Coordinate.text = string.Format(COORDFORMAT, coordX, coordY);
                        }
                    }
                }
            }
        }

        private void UpdateBattleIcon()
        {
            if (BattleIcon != null && m_dataContext != null && m_dataContext.IsValid)
            {
                if (GameDocument.Instance.MistBattleManager != null && GameDocument.Instance.MistBattleManager.MistEnv != null)
                {
                    if (m_player != null)
                    {
                        BattleIcon.SetActive(m_player.BattlingType != MistUnit.BattleingTypeEnum.None);
                    }
                }
            }
        }

        public void OnUpdate()
        {
            CheckPlayerUnityInstance();
            //UpdateCoordi();
            UpdateEmojiUI();
            UpdateOpButtonUI();
            UpdateBattleIcon();
        }

        private void CheckPlayerUnityInstance()
        {
            if (m_dataContext == null) return;

            if (m_player == null)
            {
                m_player = GameDocument.Instance.MistBattleManager.MistEnv.UnitSystem.GetPlayerUnitByPlayerId(m_dataContext.PlayerId);
                if (m_player != null) m_player.OnShowText += ShowEmoji;
            }
        }

        private void UpdateOpButtonUI()
        {
            bool isLeaderShowMode = GameDocument.Instance.MistBattleManager.MistEnv.IsSelfLeader;
            if (m_dataContext != null)
            {
                bool isSelfNode = m_dataContext.PlayerId == GameDocument.Instance.PlayerManager.PlayerIdInLong;
                var isLeader = GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.LeaderPlayerId == m_dataContext.PlayerId;
                if (mateTypeIcon != null)
                    mateTypeIcon.gameObject.SetActive(isLeader);

                KickoutButton?.gameObject.SetActive(isLeaderShowMode && !isSelfNode);

                if (MateTypeText != null)
                    MateTypeText.text = GameDocument.Instance.StrLib[isSelfNode ? 2493 : 2494];
            }
            NoMateTip?.SetActive(!isLeaderShowMode);
            AddmateButton?.gameObject.SetActive(isLeaderShowMode);
        }

        private void UpdateEmojiUI()
        {
            if (EmojiBord == null) return;
            if (EmojiTxt == null) return;

            if (EmojiBord.activeSelf && emojiHideTime <= 0)
            {
                EmojiBord.SetActive(false);
            }

            if (emojiHideTime > 0)
                emojiHideTime -= Time.deltaTime;
        }
    }
}

