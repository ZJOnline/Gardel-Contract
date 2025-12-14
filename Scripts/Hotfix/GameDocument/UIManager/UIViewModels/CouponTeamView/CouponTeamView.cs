using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("CouponTeamView", EnumUIType.Window)]
    public partial class CouponTeamView : UIViewModelBase
    {
        List<CouponTeamData> couponTeamDatas = new List<CouponTeamData>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
            couponTeamDatas.Clear();
            var list = GameDocument.Instance.PetViewManager.CouponTeam.PetMap;
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                string petIdx = null;
                if (list.Count >= i)
                {
                    petIdx = list[i - 1].PetIdx;
                }
                couponTeamDatas.Add(new CouponTeamData() { CurPos = i, PetIdx = petIdx, UnLockNumber = GameDocument.Instance.PrepareWarManager.UnlockPosition });
            }
            PetItems_UIControlPool.UpdateList<CouponTeamData, CouponTeamItem>(couponTeamDatas);
            Tip.text = string.Format(ColorStringUtil.DouHaoFormat,GameDocument.Instance.StrLib[7603], string.Format(GameDocument.Instance.StrLib[7604], GameDocument.Instance.GameConfig.coupteamminlv, GameDocument.Instance.GameConfig.coupteampetlvdif));
            Lvl.text = string.Format(GameDocument.Instance.StrLib[7601], GameDocument.Instance.PetViewManager.CouponLvl);
        }
    }
}