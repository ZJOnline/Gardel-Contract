using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using Excel;

namespace ETHotfix
{
    public class ShuraLogItem : UIControllerBase, ILoopListItem<MagicThronRecord>
    {
        [UIFieldInit("Time")]
        public GameClass.UI.LocalizationTextEx Time;
        [UIFieldInit("PlayBack")]
        public CImage PlayBack_Image;
        [UIFieldInit("PlayBack")]
        public ButtonEx PlayBack_ButtonEx;
        [UIFieldInit("Head")]
        public CImage Head;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationTextEx Name;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("State")]
        public GameClass.UI.LocalizationTextEx State;
        [UIFieldInit("Imagewin")]
        public CImage Imagewin;
        [UIFieldInit("Imagelose")]
        public CImage Imagelose;

        MagicThronRecord data;

        protected override void OnAwake()
        {
            PlayBack_ButtonEx.onClick.Add(OnClick_PlayBack);
        }

        protected override void OnShow()
        {

        }

        public void SetData(MagicThronRecord _data)
        {
            data = _data;
            Time.text = CommonTools.TimestampToServerZoneDateTime(data.Time).ToString("yy-MM-dd HH:mm");
            if (data.Power != 0)
            {
                BattlePower_Text.text = data.Power.ToKMString();
            }
            else
            {
                BattlePower_Text.text = FightPowerUtils.GetFightMakeSumFight(data.Record.FightMakeId).ToKMString();
            }
            PlayerStatisticData enemy = data.Record.PlayerDataList.ToList().FirstOrDefault(s => s.PlayerBaseInfo.PlayerId != GameDocument.Instance.PlayerManager.PlayerId);
            PlayerStatisticData my = data.Record.PlayerDataList.ToList().FirstOrDefault(s => s.PlayerBaseInfo.PlayerId == GameDocument.Instance.PlayerManager.PlayerId);
            if(enemy != null && my != null)
            {
                var headres = GameDocument.Instance.PlayerManager.FindAvatarById(enemy.PlayerBaseInfo.Avatar);
                Head.SetSprite(headres);
                if (string.IsNullOrEmpty(enemy.PlayerBaseInfo.PlayerName))
                {
                    FightMake fightMakeConfig = GameDocument.Instance.FightConfigManager.GetFightMakeConfig(data.Record.FightMakeId);
                    Name.text = fightMakeConfig == null ? "" : GameDocument.Instance.StrLib[fightMakeConfig.name];
                }
                else
                {
                    Name.text = enemy.PlayerBaseInfo.PlayerName;
                }
                State.text = my.Camp == 1 ? GameDocument.Instance.StrLib[2122] : GameDocument.Instance.StrLib[2121];
                Imagewin.gameObject.SetActive(my.Camp == data.Record.WinnerCamp);
                Imagelose.gameObject.SetActive(my.Camp != data.Record.WinnerCamp);
            }
            else
            {
                Debug.Log("enemy == null  FightMakeId:" + data.Record.FightMakeId);
            }
        }

        private void OnClick_PlayBack()
        {
            Debug.Log("»Ø·Å " + data.Record.BattleId);
            if (data.Record.BattleId == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9275]);
                return;
            }
            RecordDifferencesSetting.ShowBattleDetailView(data.Record.BattleId);
        }
    }
}
