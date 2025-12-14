using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ConfirmFightView", EnumUIType.Window)]
    public partial class ConfirmFightView : UIViewModelBase
    {
        private BossTowerInfo info;
        protected override void OnAwake()
        {
            comboBox.OnClickItem += TeamSelect_OnClickItem;
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_BattlePreparation_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteBossTower, TeamTypeEnum.TteCommon);
            });
            Challenge_ButtonEx.onClick.Add(() =>
            {
                if (info != null)
                {
                    GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteBossTower, false, info.id.ToString(), info.fightMakeId.ToString());
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            InitDrop();
        }
        private void InitDrop()
        {
            var prepareWarManager = GameDocument.Instance.PrepareWarManager;
            if (prepareWarManager != null && prepareWarManager.TeamInfos != null)
            {
                var select = prepareWarManager.Selection;
                List<string> names = new List<string>();
                for (int i = 0; i < prepareWarManager.TeamInfos.Count; i++)
                {
                    names.Add(prepareWarManager.TeamInfos[i].GetTeamName());
                }
                comboBox.InitStr(names, select, false, DropBtn.AssetList.DropBtnItemReady, false, () => { TipsView.ShowTipsView(GameDocument.Instance.StrLib[2336]); });

                var curTeamInfo = GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection];

                for (int i = 0; i < PetItems_ConfirmFightViewPetItem.Count; i++)
                {
                    var info = curTeamInfo.PetMap.FirstOrDefault(s => s.Position == PetItems_ConfirmFightViewPetItem[i].Pos);
                    if (info != null)
                    {
                        PetItems_ConfirmFightViewPetItem[i].SetData(info.PetIdx, GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    }
                    else
                    {
                        PetItems_ConfirmFightViewPetItem[i].SetData(string.Empty, GameDocument.Instance.PrepareWarManager.UnlockPosition);
                    }
                }
                Dictionary<PetType, int> bondData = new Dictionary<PetType, int>();
                bondData.Clear();
                for (int i = (int)PetType.Nature; i <= (int)PetType.Hell; i++)
                {
                    var count = PetItems_ConfirmFightViewPetItem.Where(s => s.petInfo != null && s.petInfo.PetType == i).Count();
                    bondData[(PetType)i] = count;
                }
                BondController.SetData(bondData);

                for (PetType i = PetType.Nature; i <= PetType.Hell; i++)
                {
                    var level = BondController.GetCurrentLevel(i);
                    var config = PetBondUtil.GetPetBondConfig((int)i, level);
                    if (((int)i - 1) < BondControllerInfo.Count)
                    {
                        BondControllerInfo[(int)i - 1].gameObject.SetActive(config != null);
                        if (config != null)
                        {
                            BondControllerInfo[(int)i - 1].text = GameDocument.Instance.StrLib[config.desc3];
                        }
                    }
                }
            }
        }
        private void TeamSelect_OnClickItem(DropBtnItem sender)
        {
            var prepareWarManager = GameDocument.Instance.PrepareWarManager;
            prepareWarManager.Selection = sender.Index;
            InitDrop();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
        }

        public void SetData(BossTowerInfo fightMakeId)
        {
            this.info = fightMakeId;
            InitDrop();
            SkillBtnGroup.SetData(TeamTypeEnum.TteCommon, BattleSubTypeEnum.BsteBossTower);

        }
    }

}

