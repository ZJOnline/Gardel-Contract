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
using GPCommon;
namespace ETHotfix
{
    public partial class GloryRankItem : UIControllerBase, IUIPool<PlayerRankingInfo>
    {
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;
        [UIFieldInit("IDController")]
        public ETHotfix.NewTitleMark IDController;
        [UIFieldInit("RankItem")]
        public UnityEngine.GameObject RankItem;
        [UIFieldInit("Empty")]
        public UnityEngine.GameObject Empty;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;




        public void PoolSetData(PlayerRankingInfo data)
        {
            if (data == null)
            {
                Empty.gameObject.SetActive(true);
                RankItem.gameObject.SetActive(false);
            }
            else
            {
                Empty.gameObject.SetActive(false);
                RankItem.gameObject.SetActive(true);

                PlayerName_Text.text = data.PlayerName;


                if (data.NewTitleId > 0)
                {
                    IDController.SetInfo(data.NewTitleId);
                    IDController.gameObject.SetActiveEx(true);
                }
                else
                    IDController.gameObject.SetActiveEx(false);

                PlayerHeadItem.SetInfo(data.AvatarBorder, data.PlayerAvatar, data.AvatarBorderRank,data.PlayerIdx);
            }
        }
    }
}