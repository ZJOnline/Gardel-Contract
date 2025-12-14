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
    public class CrazyDuelListControll : UIControllerBase
    {
        [UIFieldInit("TeamButton")]
        public CImage TeamButton_Image;
        [UIFieldInit("TeamButton")]
        public ButtonEx TeamButton_ButtonEx;
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;
        [UIFieldInit("NotChallengedToggle")]
        public UnityEngine.UI.Toggle NotChallengedToggle_Toggle;
        [UIFieldInit("NotChallengedToggle")]
        public ToggleAudioPlayer NotChallengedToggle_ToggleAudioPlayer;
        [UIFieldInit("ChallengingToggle")]
        public UnityEngine.UI.Toggle ChallengingToggle_Toggle;
        [UIFieldInit("ChallengingToggle")]
        public ToggleAudioPlayer ChallengingToggle_ToggleAudioPlayer;
        [UIFieldInit("btn_Left")]
        public CImage btn_Left_Image;
        [UIFieldInit("btn_Left")]
        public ButtonEx btn_Left_ButtonEx;
        [UIFieldInit("btn_Right")]
        public CImage btn_Right_Image;
        [UIFieldInit("btn_Right")]
        public ButtonEx btn_Right_ButtonEx;
        [UIFieldInit("btn_Right")]
        public Coffee.UIExtensions.UIFlip btn_Right_UIFlip;
        [UIFieldInit("Toggle")]
        public List<UnityEngine.UI.Toggle> Toggle;
        [UIFieldInit("PageNode")]
        public UnityEngine.GameObject PageNode;


        private CrazyDuelTeamControll crazyDuelTeamControll;
        protected override void OnAwake()
        {
            TeamButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<CrazyDuelMyTeamView>();
                //if (crazyDuelTeamControll == null)
                //{
                //    crazyDuelTeamControll = CreateChildController<CrazyDuelTeamControll>(AssetList.CrazyDuelTeamControll, gameObject.transform.parent);
                //    crazyDuelTeamControll.HideAction = () => { gameObject.SetActive(true); };
                //}
                //crazyDuelTeamControll.gameObject.SetActive(true);
                //gameObject.SetActive(false);
            });

            NotChallengedToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(NotChallengedToggle_Toggle);
                }
            });
            ChallengingToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(ChallengingToggle_Toggle);
                }
            });

            btn_Left_ButtonEx.onClick.Add(() =>
            {
                if (CurNotChallengPage > 0)
                {
                    CurNotChallengPage--;
                }
                GetData();
            });

            btn_Right_ButtonEx.onClick.Add(() =>
            {
                if (CurNotChallengPage < GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage-1)
                {
                    CurNotChallengPage++;
                }
                GetData();
            });
        }

        public bool isChallenging = false;

        private void onValueChanged(Toggle toggle)
        {
            isChallenging = toggle == ChallengingToggle_Toggle;
            GetData();
        }

        private static int PointNum = 10;

        private int CurNotChallengPage = 0;

        private async void GetData()
        {

            var list = await GameDocument.Instance.CrazyDuelManager.ClaimPageData(isChallenging ? 0 : CurNotChallengPage, isChallenging ? 1 : 0);
            LoopListScrollView_LoopListView.UpdateList<CrazyDuelPagePlayer, CrazyDuelListPlayerItem>(this, list);
            if (isChallenging == false && GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage > 1)
            {
                PageNode.gameObject.SetActive(GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage > 1);
                btn_Left_ButtonEx.gameObject.SetActive(GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage > 1 && CurNotChallengPage > 0);
                btn_Right_ButtonEx.gameObject.SetActive(GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage > 1 && CurNotChallengPage < GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage-1);

                var select = CurNotChallengPage % Toggle.Count;
                var page = GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage / PointNum;
                var modePage = GameDocument.Instance.CrazyDuelManager.NotChallengTotalPage % PointNum;

                if (CurNotChallengPage >= page * PointNum)
                {
                    for (int i = 0; i < Toggle.Count; i++)
                    {
                        Toggle[i].gameObject.SetActive(i <= modePage);
                    }
                }
                else
                {
                    for (int i = 0; i < Toggle.Count; i++)
                    {
                        Toggle[i].gameObject.SetActive(true);
                    }
                }
                var showToggle = Toggle.Where(s => s.gameObject.activeSelf).ToList();
                for (int i = 0; i < showToggle.Count; i++)
                {
                    showToggle[i].isOn = i == select;
                }
            }
            else
            {
                PageNode.gameObject.SetActive(false);
            }
        }

        protected override void OnShow()
        {
            GetData();
        }
    }
}
