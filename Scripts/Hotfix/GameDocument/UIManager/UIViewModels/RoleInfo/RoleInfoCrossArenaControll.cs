using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    public class RoleInfoCrossArenaControll : UIControllerBase
    {
        [UIFieldInit("AchievementBtn")]
        public CImage AchievementBtn_Image;
        [UIFieldInit("AchievementBtn")]
        public ButtonEx AchievementBtn_ButtonEx;
        [UIFieldInit("honorIcon")]
        public CImage honorIcon;
        [UIFieldInit("honorName")]
        public UnityEngine.UI.Text honorName;
        [UIFieldInit("textGrid")]
        public List<ETHotfix.RoleInfoCrossArenaItem> textGrid_RoleInfoCrossArenaItem;
        [UIFieldInit("textGrid")]
        public List<CImage> textGrid_Image;
        [UIFieldInit("textGrid1")]
        public List<ETHotfix.RoleInfoCrossArenaItem> textGrid1_RoleInfoCrossArenaItem;
        [UIFieldInit("textGrid1")]
        public List<CImage> textGrid1_Image;
        [UIFieldInit("PlayerCrossArenaVipPanel")]
        public ETHotfix.PlayerCrossArenaVipPanel PlayerCrossArenaVipPanel;



        public static int RaenaRatio = 10000;

        protected override void OnAwake()
        {
            AchievementBtn_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.PlayerManager.PlayerId.Equals(Playeridx))
                {
                    GameDocument.Instance.UIManager.ShowUI<CrossArenaHonorView>();
                }
            });
        }

        protected override void OnShow()
        {



        }
        private CrossArenaPlyViewAll crossArenaPlyViewAll;

        private string Playeridx;
        public async void SetData(string idx)
        {
            Playeridx = idx;
            if (crossArenaPlyViewAll == null)
            {
                crossArenaPlyViewAll = await GameDocument.Instance.PlayerManager.QueryCrossArenaPlayerInfo(idx);
            }
            var lvGrade = 1;
            if (crossArenaPlyViewAll != null)
            {
                for (int i = 0; i < crossArenaPlyViewAll.DbKey.count; i++)
                {
                    if (crossArenaPlyViewAll.DbKey[i] == CrossArenaDBKey.LtGradelv)
                    {
                        lvGrade = crossArenaPlyViewAll.DbKeyVue[i];//特权等级
                        var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(lvGrade);
                        if (cfg != null)
                        {
                            honorIcon.SetSprite(cfg.icon);
                            honorName.text = GameDocument.Instance.StrLib[cfg.name];
                        }
                        break;
                    }
                }

                foreach (var item in textGrid_RoleInfoCrossArenaItem)
                {
                    item.SetData(crossArenaPlyViewAll.DbKey, crossArenaPlyViewAll.DbKeyVue);
                }

                foreach (var item in textGrid1_RoleInfoCrossArenaItem)
                {
                    item.SetData(crossArenaPlyViewAll.DbKey, crossArenaPlyViewAll.DbKeyVue);
                }

                //List<RoleInfoCrossArenaPetInfo> roleInfoCrossArenaPetInfos = new List<RoleInfoCrossArenaPetInfo>();

                //for (int i = 0; i < crossArenaPlyViewAll.DbPetId.count; i++)
                //{
                //    roleInfoCrossArenaPetInfos.Add(new RoleInfoCrossArenaPetInfo()
                //    { PetId = crossArenaPlyViewAll.DbPetId[i], RateNum = crossArenaPlyViewAll.DbPetRate[i], UseNum = crossArenaPlyViewAll.DbPetBatNum[i] });
                //}
                //Grid_UIControlPool.UpdateList<RoleInfoCrossArenaPetInfo, RoleInfoCrossArenaPetItem>(roleInfoCrossArenaPetInfos);
                if (Playeridx == GameDocument.Instance.PlayerManager.PlayerId)
                {
                    lvGrade = GameDocument.Instance.ContestArenaManager.LvGrade;
                }
                PlayerCrossArenaVipPanel.SetLvl(lvGrade);
            }
            else
            {
                foreach (var item in textGrid_RoleInfoCrossArenaItem)
                {
                    item.SetData(new Google.Protobuf.Collections.RepeatedField<CrossArenaDBKey>(), new Google.Protobuf.Collections.RepeatedField<int>());
                }

                foreach (var item in textGrid1_RoleInfoCrossArenaItem)
                {
                    item.SetData(new Google.Protobuf.Collections.RepeatedField<CrossArenaDBKey>(), new Google.Protobuf.Collections.RepeatedField<int>());
                }
                PlayerCrossArenaVipPanel.SetLvl(0);
            }


        }
        protected override void OnHide()
        {
            crossArenaPlyViewAll = null;
        }

    }

    public class RoleInfoCrossArenaPetInfo
    {
        public int RateNum;
        public int UseNum;
        public int PetId;
    }
}
