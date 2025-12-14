using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using System.Linq;
using Excel;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelMyTeamNewView", EnumUIType.Window)]
    public partial class CrazyDuelMyTeamNewView : UIViewModelBase
    {
        CrazyDuelManager manager => GameDocument.Instance.CrazyDuelManager;

        SC_QueryCrazyDuelTeamSetting SelfTeamSetting;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Button_Edit_ButtonEx.onClick.Add(OnClick_Edit);
            ButtonRefresh_ButtonEx.onClick.Add(OnClick_Refresh);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.CrazyDuelTeamDataChanged, ShowUI);
            ShowUI();
        }

        async void ShowUI()
        {
            SelfTeamSetting = await manager.Send_CS_QueryCrazyDuelTeamSetting();
            TeamInfo teaminfo = GameDocument.Instance.TempTeamManager.GetSaveTeamInfo(TeamNumEnum.TneTeamNull, SelfTeamSetting.Maps, new RepeatedField<SkillMap>());
            Dictionary<string, PetInfo> petdic = new Dictionary<string, PetInfo>();
            string idx;
            for (int i = 0; i < SelfTeamSetting.Maps.Count; i++)
            {
                idx = SelfTeamSetting.Maps[i].PetIdx;
                petdic[idx] = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(idx);
            }
            LayoutLeft.SetInfo(teaminfo, petdic);
            //队伍布局
            TeamParent_UIControlPool.ReleaseAll();
            for (int i = 0; i < SelfTeamSetting.Settings.Count; i++)
            {
                var item = TeamParent_UIControlPool.GetItem<CDMTNV_TeamItem>();
                item.SetData(SelfTeamSetting.Settings[i]);
            }
            //刷新按钮处理
            UpdateRefreshButton();
        }

        private void UpdateRefreshButton()
        {
            if (GameDocument.Instance.ContestArenaManager.LvGrade >= manager.CrazyDuelCfg.refreshunlockgradelv)
            {
                var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaLvCfg>()["lv"][GameDocument.Instance.ContestArenaManager.LvGrade];
                if (cfg != null)
                {
                    TextRefresh.text = string.Format("({0}/{1})", cfg.crazyduelcanrefresh - manager.RefreshTimes, cfg.crazyduelcanrefresh);
                    ButtonRefresh_ButtonEx.interactable = true;
                }
                else
                {
                    Debug.LogError("CrossArenaLvCfg 中没有找到lv=" + GameDocument.Instance.ContestArenaManager.LvGrade + "的配置信息");
                    TextRefresh.text = string.Format("({0}/{1})", 0, 0);
                    ButtonRefresh_ButtonEx.interactable = true;
                }
            }
            else
            {
                TextRefresh.text = string.Format(GameDocument.Instance.StrLib[100044001]/*"泰坦{0}级解锁"*/, manager.CrazyDuelCfg.refreshunlockgradelv);
                ButtonRefresh_ButtonEx.interactable = false;
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.CrazyDuelTeamDataChanged, ShowUI);
        }

        private void OnClick_Edit()
        {
            CrazyDuelTeamSet duelTeamSet = new CrazyDuelTeamSet(SelfTeamSetting.Maps.ToList());
            GameDocument.Instance.UIManager.ShowUI<CrazyDuelSetTeamView>().SetData(duelTeamSet, 1, async (petmap, skill, bufflist) =>
            {
                duelTeamSet.PetMap = petmap.ToList();   //CrazyDuelSetTeamView里缓存了这个数据用于刷新
                var sucess = await manager.Send_CS_SettingCrazyDuelTeam(petmap);
                if (!sucess)
                {
                    duelTeamSet.PetMap = SelfTeamSetting.Maps.ToList();
                }
            });
        }

        private void OnClick_Refresh()
        {
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaLvCfg>()["lv"][GameDocument.Instance.ContestArenaManager.LvGrade];
            if (cfg != null && manager.RefreshTimes < cfg.crazyduelcanrefresh)
            {
                manager.Send_CS_RefreshCrazyDuelTeamSetting();
            }
        }
    }
}
