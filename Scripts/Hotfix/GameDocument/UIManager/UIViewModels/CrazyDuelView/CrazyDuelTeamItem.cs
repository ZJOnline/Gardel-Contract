using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CrazyDuelTeamItem : UIControllerBase, ILoopListItem<ICrazyDueTeamDisplay>
    {
        [UIFieldInit("empty")]
        public UnityEngine.GameObject empty;
        [UIFieldInit("setBtn")]
        public CImage setBtn_Image;
        [UIFieldInit("setBtn")]
        public ButtonEx setBtn_ButtonEx;
        [UIFieldInit("TeamInfo")]
        public UnityEngine.GameObject TeamInfo;
        [UIFieldInit("PowerCount")]
        public UnityEngine.UI.Text PowerCount_Text;
        [UIFieldInit("PowerCount")]
        public UnityEngine.UI.ContentSizeFitter PowerCount_ContentSizeFitter;
        [UIFieldInit("PetNodeGrid")]
        public UnityEngine.UI.GridLayoutGroup PetNodeGrid_GridLayoutGroup;
        [UIFieldInit("PetNodeGrid")]
        public ETHotfix.UIControlPool PetNodeGrid_UIControlPool;
        [UIFieldInit("BuffGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup BuffGrid_HorizontalLayoutGroup;
        [UIFieldInit("BuffGrid")]
        public ETHotfix.UIControlPool BuffGrid_UIControlPool;
        [UIFieldInit("BuffGrid")]
        public UnityEngine.UI.ContentSizeFitter BuffGrid_ContentSizeFitter;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("EditButton")]
        public CImage EditButton_Image;
        [UIFieldInit("EditButton")]
        public ButtonEx EditButton_ButtonEx;
        [UIFieldInit("NoBuffItem")]
        public CImage NoBuffItem_Image;
        [UIFieldInit("NoBuffItem")]
        public UnityEngine.UI.HorizontalLayoutGroup NoBuffItem_HorizontalLayoutGroup;


        private ICrazyDueTeamDisplay curSetDate;

        private CrazyDuelTeamSet CurTeamSet;
        public void SetData(ICrazyDueTeamDisplay data)
        {
            curSetDate = data;
            //var setCount= data.petDisplays.Where(s => s != null).Count();
            empty.gameObject.SetActive(false);
            //TeamInfo.SetActive(setCount != 0);
            PowerCount_Text.text = data.PowerCount.ToKMString();

            setBtn_ButtonEx.gameObject.SetActive(false);
            if (curSetDate.parameter is CrazyDuelTeamSet duelTeamSet)
            {
                CurTeamSet = duelTeamSet;
                Name.text = GameDocument.Instance.StrLib[102 + duelTeamSet.Floor];
                setBtn_ButtonEx.gameObject.SetActive(true);
                NoBuffItem_Image.gameObject.SetActive(duelTeamSet.BuffId.Count == 0);
                BuffGrid_UIControlPool.UpdateList<int, BossTowerBuffItem>(duelTeamSet.BuffId);
                empty.gameObject.SetActive(data.petDisplays.Count<=0);
            }
            else if (curSetDate.parameter is CrazyDuelTeam crazyDuelTeam)
            {
                //BuffGrid_UIControlPool.UpdateList<int, CrazyDuelBuffItem>(crazyDuelTeam.TeamBuff);
                //Image.gameObject.SetActive(crazyDuelTeam.TeamType != 0);
                //var tip = (crazyDuelTeam.TeamType == 1 ? 83023 : (crazyDuelTeam.TeamType == 2 ? 83022 : 0));
                //tip_LocalizationText.text = GameDocument.Instance.StrLib[tip];
            }
            PetNodeGrid_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(data.petDisplays);

        }

        protected override void OnAwake()
        {
            setBtn_ButtonEx.onClick.Add(() =>
            {
                if (curSetDate != null)
                {
                    if (curSetDate.parameter is CrazyDuelTeamSet duelTeamSet)
                    {
                        var config = GameDocument.Instance.CrazyDuelManager.GetCrazyDuelDanConfig();
                        var lim = config != null ? config.buffnum : 0;
                        GameDocument.Instance.UIManager.ShowUI<CrazyDuelSetTeamView>().SetData(duelTeamSet, lim, async (petmap, skill, bufflist) =>
                        {
                            var sucess = await GameDocument.Instance.CrazyDuelManager.SettingCrazyDuelTeam(duelTeamSet, petmap, skill, bufflist);
                        });
                    }
                }
            });

            EditButton_ButtonEx.onClick.Add(() =>
            {
                //GameDocument.Instance.UIManager.ShowUI<CrazyDuelSelectBuffNewView>().SetData(CurTeamSet);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
