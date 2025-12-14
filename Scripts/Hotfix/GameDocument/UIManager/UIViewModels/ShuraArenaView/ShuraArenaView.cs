using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;

namespace ETHotfix
{
    [UIViewModel("ShuraArenaView", EnumUIType.Page)]
    public partial class ShuraArenaView : UIViewModelBase
    {
        ShuraArenaManager manager => GameDocument.Instance.ShuraArenaManager;
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            Button_Chanllge_ButtonEx.onClick.Add(OnClick_Chanllge);
            Btn_BD_ButtonEx.onClick.Add(OnClick_BianDui);
            Btn_JL_ButtonEx.onClick.Add(OnClick_JiLu);
            Btn_SHPH_ButtonEx.onClick.Add(OnClick_DamageRank);
            Button_blessing_ButtonEx.onClick.Add(OnClick_Blessing);
            Button_Rank_ButtonEx.onClick.Add(OnClick_Rnak);
        }

        protected override void OnShow()
        {
            manager.action_UpdatePanelData += OnUpdatePanelData;
            manager.action_UpdateAreaInfo += OnUpdateSelfRank;
            InitUI();
        }

        protected override void OnHide()
        {
            manager.action_UpdatePanelData -= OnUpdatePanelData;
            manager.action_UpdateAreaInfo -= OnUpdateSelfRank;
        }

        /// <summary>
        /// 排行数据或者buff有更新
        /// </summary>
        private void OnUpdatePanelData()
        {
            InitUI();
        }

        private void InitUI()
        {
            TextBossTimes_Text.text = GameDocument.Instance.StrLib[7556] + manager.GetCurBossTimes();
            OnUpdateSelfRank();
            ShowCustoms();
            LogicPetData logicdata = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(manager.PanelData.FightMakeId);
            RawImage.ShowUIModel(logicdata.petCfgId, logicdata.petLevel);
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][manager.PanelData.Buff];
            if (cfg != null)
            {
                Button_blessing_Image.SetSprite(cfg.icontop);
                Text_blessing_LocalizationText.text = GameDocument.Instance.StrLib[cfg.name];
            }
            else
            {
                Text_blessing_LocalizationText.text = "";
                Debug.LogError("找不到buff配置：" + manager.PanelData.Buff);
            }
        }

        private void ShowCustoms()
        {
            for (int i = 0; i < CustomNode_UIControlPool.Count; i++)
            {
                var find = manager.PanelData.ArenaInfo.ToList().Find(s => { return s.Id == (i + 1); });
                if(find != null)
                {
                    CustomNode_UIControlPool[i].gameObject.SetActive(true);
                    CustomNode_UIControlPool[i].UpdateList<MagicArenaPlayerVo, ShuraCustom>(find.Players.ToList());
                }
                else
                {
                    CustomNode_UIControlPool[i].gameObject.SetActive(false);
                }
            }
        }

        private void OnUpdateSelfRank()
        {
            SelfRank.text = manager.PanelData.PlayerRank == -1 ? GameDocument.Instance.StrLib[9206] : manager.PanelData.PlayerRank.ToString();
            SelfAllAttNum.text = manager.PanelData.PlayerCumuDamage.ToKMString();
            SelfLastAttNum.text = manager.PanelData.PlayerLastDamage.ToKMString();
            CurSection.text = manager.GetAreaName(manager.PanelData.PlayerArea);
            TextBossTimes_Text.text = GameDocument.Instance.StrLib[7556] + manager.GetCurBossTimes();
        }

        private void OnSkillShow(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int skillId, int skillLevel, int evolveLv)
        {
            if (skillId != 0)
            {
                SkillTipView.PopSkill(screenPos, aligment, offset, skillId, skillLevel, evolveLv);
            }
        }

        #region 点击按钮处理
        private void OnClick_Chanllge()
        {
            GameDocument.Instance.UIManager.ShowUI<ShuraArenaDifficultyView>();
        }

        private void OnClick_BianDui()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            if (view != null)
            {
                view.SetEnterType(BattleSubTypeEnum.BsteMagicthron, TeamTypeEnum.TteMagicThron);
            }
        }

        private async void OnClick_JiLu()
        {
            var request = await GameDocument.Instance.ShuraArenaManager.Send_CS_MagicThronRecord();
            if (request != null)
            {
                GameDocument.Instance.UIManager.ShowUI<ShuraLogView>().SetData(request.Record.ToList());
            }
        }

        private void OnClick_DamageRank()
        {
            Debug.Log("伤害奖励");
            GameDocument.Instance.UIManager.ShowUI<ShuraDamageRewardView>();
        }

        private void OnClick_Blessing()
        {
            GameDocument.Instance.UIManager.ShowUI<ShuraWeekView>();
        }

        private async void OnClick_Rnak()
        {
            var request = await manager.Send_CS_MagicThronRank(1);
            if (request != null)
            {

            }
        }
        #endregion
    }
}
