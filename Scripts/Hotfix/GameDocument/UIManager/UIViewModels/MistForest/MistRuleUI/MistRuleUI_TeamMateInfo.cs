using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;
using GameClass.UI;

namespace ETHotfix
{
    public class MistRuleUI_TeamMateInfo : UIControllerBase, IMistRuleUI, IRevertableUI, IUIUpdator
    {
        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("mateItemList")]
        public List<MistRuleUI_TeamMateItem> mateItemList;


        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("EmojiBord")]
        public GameObject EmojiBord_HorizontalLayoutGroup;
        [UIFieldInit("EmojiBord")]
        public UnityEngine.UI.ContentSizeFitter EmojiBord_ContentSizeFitter;
        [UIFieldInit("emojiTxt")]
        public GameClass.UI.LinkImageText emojiTxt;
        [UIFieldInit("text")]
        public UnityEngine.UI.Text text_Text;
        [UIFieldInit("text")]
        public UnityEngine.UI.ContentSizeFitter text_ContentSizeFitter;
        [UIFieldInit("OneItem")]
        public UnityEngine.GameObject OneItem;
        [UIFieldInit("mateName")]
        public UnityEngine.UI.Text mateName_Text;
        [UIFieldInit("mateName")]
        public UnityEngine.UI.ContentSizeFitter mateName_ContentSizeFitter;

        public void Refresh()
        {
            UpdateTeammateUI();
        }

        protected override void OnShow()
        {
            OneItem.gameObject.SetActive(false);
            EventManager.Regist(EventId.OnMistPlayerSayWord, ShowEmoji);
            GameDocument.Instance.MistBattleManager.OnTeamInfoChanged += UpdateTeammateUI;
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistPlayerSayWord, ShowEmoji);
            GameDocument.Instance.MistBattleManager.OnTeamInfoChanged -= UpdateTeammateUI;
        }

        private void UpdateTeammateUI()
        {
            return;//¾ÉµÄÂß¼­
            var m_battleManager = GameDocument.Instance.MistBattleManager;
            if (m_battleManager.MistEnv != null)
            {
                if (m_battleManager.MistEnv.TeamMember.Count == 0)
                {
                    root.SetActive(false);
                }
                else
                {
                    root.SetActive(true);
                    //ÅÅ³ý×Ô¼º
                    var teammateWithoutSelf = m_battleManager.MistEnv.TeamMember
                        .Where(id => id != m_battleManager.MistEnv.LocalPlayer.PlayerId)
                        .ToArray();
                    for (int i = 0; i < mateItemList.Count; i++)
                    {
                        if (teammateWithoutSelf.Length > i)
                        {
                            mateItemList[i].Show();
                            long playerId = teammateWithoutSelf[i];
                            var playerInfo = m_battleManager.GetPlayerInfo(playerId);
                            mateItemList[i].SetData(playerInfo);
                        }
                        else
                        {
                            mateItemList[i].Hide();
                            mateItemList[i].SetData(null);
                        }
                    }
                }

            }
        }

        public void RevertUI()
        {
            UpdateTeammateUI();
        }

        public void OnUpdate()
        {
            UpdateEmojiUI();
        }
        float emojiHideTime;
        private void ShowEmoji(object arg1, object arg2)
        {
            ShowEmojiView((long)arg1, (int)arg2);
        }
        private void ShowEmojiView(long playerId, int emojiId, float hideTime = 3)
        {
            var m_battleManager = GameDocument.Instance.MistBattleManager;
            var playerInfo = m_battleManager.GetPlayerInfo(playerId);
            if (playerInfo != null && AvatarController != null)
            {
                mateName_Text.text = playerInfo.PlayerName;
                var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(playerInfo.AvatorId);
                AvatarController.SetData(playerInfo.AvatorBorderId, playerInfo.AvatorId, playerInfo.AvatarRankIndex);
            }
            if (EmojiBord_HorizontalLayoutGroup == null) return;
            if (emojiTxt == null) return;

            OneItem.SetActive(true);
            emojiTxt.text = GameDocument.Instance.StrLib[emojiId];

            emojiHideTime = hideTime;
        }
        private void UpdateEmojiUI()
        {
            if (EmojiBord_HorizontalLayoutGroup == null) return;
            if (emojiTxt == null) return;

            if (EmojiBord_HorizontalLayoutGroup.activeSelf && emojiHideTime <= 0)
            {
                OneItem.SetActive(false);
            }

            if (emojiHideTime > 0)
                emojiHideTime -= Time.deltaTime;
        }
    }
}
