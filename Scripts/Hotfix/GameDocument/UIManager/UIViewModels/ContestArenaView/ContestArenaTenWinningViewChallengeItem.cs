using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;

namespace ETHotfix
{
    public class ContestArenaTenWinningViewChallengeItem : UIControllerBase, IUIPool<ContestArenaTenWinningData>
    {
        [UIFieldInit("ReceivedGo")]
        public CImage ReceivedGo;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("TargetText")]
        public UnityEngine.UI.Text TargetText;
        [UIFieldInit("DescText")]
        public UnityEngine.UI.Text DescText;
        [UIFieldInit("ChallengeBtn")]
        public CImage ChallengeBtn_Image;
        [UIFieldInit("ChallengeBtn")]
        public ButtonEx ChallengeBtn_ButtonEx;
        [UIFieldInit("CurrProgressImage")]
        public CImage CurrProgressImage;
        [UIFieldInit("Unlock")]
        public UnityEngine.GameObject Unlock;

        private ContestArenaTenWinningData data;
        private ContestArenaManager mgr;
        protected override void OnAwake()
        {
            ChallengeBtn_ButtonEx.onClick.AddListener(OnClickChallenge);
            mgr = GameDocument.Instance.ContestArenaManager;
        }

        private void OnClickChallenge()
        {
            ReadyFight(data.EventId);
        }

        private void ReadyFight(int evtId)
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneMatchArenaLeiTai1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9420], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队
                
                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
                    view.UseMainLineBestTeam();
                });
            }
            else
            {
                // var cfg = LogicConfigManager.Instance.CrossArenaEvent_id[evtId];
                
                GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrossArenaEvent, false, evtId.ToString());
                
                // GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>()
                //     .SetData(BattleSubTypeEnum.BsteCrossArenaEvent,cfg.fightmakeid,evtId.ToString());
            }
        }
        
        protected override void OnShow()
        {
            
        }

        private int GetFightMakeId()
        {
            var cfg = LogicConfigManager.Instance.CrossArenaEvent_id[data.EventId];
            return cfg.fightmakeid;
        }
        
        private void SetHead()
        {
            var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(GetFightMakeId());
            if (petData == null)
            {
                return;
            }

            var petconfig = LogicConfigManager.Instance.PetBaseProperties_petid[petData.petCfgId];
            if (petconfig == null)
            {
                return;
            }

            var petInfo = new PetInfo(petconfig.petid.ToString(),petconfig.petid,petData.petRarity);
            CommItem.SetPet(petInfo);

            TargetText.text = GameDocument.Instance.StrLib[petconfig.petname].SetPetNameByQuality(petData.petRarity);
            DescText.text = "Lv." + petData.petLevel;
        }
        public void PoolSetData(ContestArenaTenWinningData data)
        {
            this.data = data;
            SetHead();

            Unlock.gameObject.SetActiveEx(data.CurStatus == ContestArenaTenEnum.Unlock);
            ChallengeBtn_ButtonEx.gameObject.SetActiveEx(data.CurStatus == ContestArenaTenEnum.Curr);
            ReceivedGo.gameObject.SetActiveEx(data.CurStatus == ContestArenaTenEnum.Finish);
            CurrProgressImage.gameObject.SetActiveEx(data.CurStatus == ContestArenaTenEnum.Curr);
        }
    }
}