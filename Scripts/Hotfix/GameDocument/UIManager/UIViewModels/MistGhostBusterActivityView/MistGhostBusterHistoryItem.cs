using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    public class MistGhostBusterHistoryItem : UIControllerBase,ILoopListItem<GhostBusterHistoryRecord>
    {
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt_Text;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.ContentSizeFitter Rank_Txt_ContentSizeFitter;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Text Time_Text;
        [UIFieldInit("Time")]
        public UnityEngine.UI.ContentSizeFitter Time_ContentSizeFitter;
        [UIFieldInit("fractionValue")]
        public UnityEngine.UI.Text fractionValue_Text;
        [UIFieldInit("fractionValue")]
        public UnityEngine.UI.ContentSizeFitter fractionValue_ContentSizeFitter;
        [UIFieldInit("bg")]
        public CImage bg;

        public GhostBusterHistoryRecord info;
        public void SetData(GhostBusterHistoryRecord data)
        {
            info = data;
            Rank_Txt_Text.text = data.RankIndex==-1? GameDocument.Instance.StrLib[1068] :data.RankIndex.ToString();
            Time_Text.text = data.DateTime.ToString("yyyy-MM-dd HH:MM");
            fractionValue_Text.text = data.Score == 0 ? GameDocument.Instance.StrLib[2293] : data.Score.ToString();
        
        }
        public void SetBg(int index)
        {
            bg.gameObject.SetActive(index % 2 == 1);
        }
    }
}
