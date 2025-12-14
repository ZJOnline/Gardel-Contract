using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ArenaRankNewView", EnumUIType.Window)]
    public partial class ArenaRankNewView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {

        }

        public void Init(SC_ClaimRanking request)
        {
            var config = GameDocument.Instance.PlayerManager.TitleSytemConfig["id"][request.Dan];
            if(config == null)
            {
                TitleText_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[5006000]/*"{0}段位排行榜"*/, "");
            }
            else
            {
                TitleText_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[5006000]/*"{0}段位排行榜"*/, GameDocument.Instance.StrLib[config.name]);
            }
            var list = request.RankingInfo.ToList();
            ScrollView_LoopListView.UpdateList<PlayerRankingInfo, ArenaRankNewItem>(this, list);
        }
    }
}
