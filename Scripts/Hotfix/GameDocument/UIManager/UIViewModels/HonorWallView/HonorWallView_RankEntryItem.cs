using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Excel;
using System;

namespace ETHotfix
{
    public class HonorWallView_RankEntryItem : UIControllerBase, ILoopListItem<RankInstance>, IUIPool<RankInstance>
    {
        [UIFieldInit("RankName")]
        public UnityEngine.UI.Text RankName;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName;
        [UIFieldInit("PetName")]
        public UnityEngine.UI.Text PetName;
        [UIFieldInit("rankValue")]
        public ETHotfix.RankActivityPage_RankValue rankValue;
        [UIFieldInit("comRedPoint")]
        public RedPoint rp;
        [UIFieldInit("ClickBtn")]
        public Button ClickBtn;
        [UIFieldInit("bg")]
        public Image bg;
        [UIFieldInit("Empty")]
        public GameObject Empty;
        [UIFieldInit("Anim")]
        public UnityEngine.Animation Anim;


        public RankInstance DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClickEnter);
        }

        private void OnClickEnter()
        {
            GameDocument.Instance.UIManager.ShowUI<UniversalRankView>().SetData(DataContext);
        }

        public void PoolSetData(RankInstance data)
        {
            SetData(data);
        }

        public void SetData(RankInstance data)
        {
            DataContext = data;
            DataContext.dataChange = ChangeAction;
            RankName.text = data.RankName;
            PlayerName.text = data.TopPlayerName.IsNullOrEmpty() ? GameDocument.Instance.StrLib[1942] : data.TopPlayerName;

            PetName.gameObject.SetActiveEx(data.TopPlayerPetBookId > 0);

            if (data.TopPlayerPetBookId > 0)
            {
                AvatarController.gameObject.SetActiveEx(true);
                Empty.gameObject.SetActiveEx(false);
                var petCfg = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][data.TopPlayerPetBookId];
                AvatarController.SetData(null, petCfg != null ? petCfg.petres : null);
                PetName.text = petCfg != null ? GameDocument.Instance.StrLib[petCfg.petname] : null;
            }
            else if (data.TopPlayerAvator > 0)
            {
                AvatarController.gameObject.SetActiveEx(true);
                Empty.gameObject.SetActiveEx(false);
                AvatarController.SetData(data.TopPlayerBorder, data.TopPlayerAvator, data.TopPlayerBorderRank);
            }
            else
            {
                AvatarController.gameObject.SetActiveEx(false);
                Empty.gameObject.SetActiveEx(true);
                AvatarController.SetData(null, UISpriteLoader.HonorWallView._ryq_yuweiyidai);
            }

            rankValue.SetRankValue(data.RankDataType, data.TopPlayerRankingScore, DataContext.RankDataType.GetRankScoreDesprefix(), data.TopPlayerRankTitle);

            //只显示Stable类型的荣誉墙的红点，Season荣誉墙已取消
            // rp.SetPoint(
            //     data.RankKind == RankInstance.EnumRankKind.Season ?
            //     RedTreeNodeName.HONORWALL_SEASONREWARD_LEAF :
            //     RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF,
            //     data.RankCfgID.ToString());
            if (data.RankKind == RankInstance.EnumRankKind.Stable)
            {
                rp.SetPoint(RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF, data.RankCfgID.ToString());
            }

            bg?.SetSprite(data.Config.bgres, true);
        }

        public void ChangeAction(EnumRankingType enumRankingType)
        {
            if (enumRankingType == DataContext.RankDataType)
            {
                SetData(DataContext);
            }
        }

        protected override void OnHide()
        {
            if (DataContext != null)
            {
                DataContext.dataChange = null;
            }
        }
    }
}
