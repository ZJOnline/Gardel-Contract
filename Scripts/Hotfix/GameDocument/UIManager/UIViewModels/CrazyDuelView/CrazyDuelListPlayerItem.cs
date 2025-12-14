using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class CrazyDuelListPlayerItem : UIControllerBase, ILoopListItem<CrazyDuelPagePlayer>
    {
        [UIFieldInit("setBtn")]
        public CImage setBtn_Image;
        [UIFieldInit("setBtn")]
        public ButtonEx setBtn_ButtonEx;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText;
        [UIFieldInit("BattleNum")]
        public GameClass.UI.LocalizationText BattleNum;
        [UIFieldInit("RateNum")]
        public GameClass.UI.LocalizationText RateNum;
        [UIFieldInit("Lowerlimit")]
        public UnityEngine.UI.Text Lowerlimit;
        [UIFieldInit("Upperlimit")]
        public UnityEngine.UI.Text Upperlimit;
        [UIFieldInit("Tip")]
        public GameClass.UI.LocalizationText Tip_LocalizationText;
        [UIFieldInit("Tip")]
        public UnityEngine.UI.Outline Tip_Outline;
        [UIFieldInit("Image")]
        public CImage Image;


        private CrazyDuelPagePlayer CurData;
        public void SetData(CrazyDuelPagePlayer data)
        {
            CurData = data;
            NameText.text = data.PlayerName;
            BattleNum.text = data.DuelCount.ToString();
            RateNum.text = $"{(int)(data.SuccessRate*100)}%";
            Lowerlimit.text = data.AbilityLow.ToKMString();
            Upperlimit.text = data.AbilityHigh.ToKMString();
            AvatarController.SetData(data.AvatorBorderId, data.Header, data.AvatorBorderId);
            Image.gameObject.SetActive(data.TeamType != 0);
            var tip = ((int)data.TeamType == 1 ? 83023 : ((int)data.TeamType == 2 ? 83022 : 0));
            Tip_LocalizationText.text = GameDocument.Instance.StrLib[tip];
        }

        protected override void OnAwake()
        {
            setBtn_ButtonEx.onClick.Add(async () =>
            {
                if (CurData != null)
                {
                    var info = await GameDocument.Instance.CrazyDuelManager.QueryOtherDetail(CurData.PlayerIdx);
                    if (info!=null)
                    {
                        /*GameDocument.Instance.UIManager.ShowUI<CrazyDuelOtherTeamListView>().SetData(CurData.PlayerIdx, info.Teams.ToList());*/
                    }
                }
            });
        }

    }
}
