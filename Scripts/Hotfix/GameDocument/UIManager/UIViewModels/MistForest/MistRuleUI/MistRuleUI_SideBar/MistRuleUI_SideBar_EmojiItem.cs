using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using Excel;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_EmojiItem : UIControllerBase, ILoopListItem<MistEmojiConfig>
    {
        [UIFieldInit("emojiButton")]
        public Button clickButton;
        [UIFieldInit("text")]
        public Text EmojiText;

        int emojiId;

        protected override void OnAwake()
        {
            clickButton.onClick.Add(() =>
            {
                var mistEnv = GameDocument.Instance.MistBattleManager.MistEnv;
                if (mistEnv != null && mistEnv.LocalPlayer != null)
                {
                    mistEnv.LocalPlayer.SendEmoji(emojiId);
                }
            });
        }

        protected override void OnDispose()
        {
            clickButton.onClick.RemoveAllListeners();
        }

        public void SetData(MistEmojiConfig data)
        {
            emojiId = data.textid;
            EmojiText.text = GameDocument.Instance.StrLib[data.textid];
        }
    }
}
