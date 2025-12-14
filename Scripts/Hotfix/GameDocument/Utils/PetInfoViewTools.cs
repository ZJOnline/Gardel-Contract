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
    /// <summary>
    /// 宠物展示工具类
    /// </summary>
    public static class PetInfoViewTools
    {
        public static void ShowBestPet(int bookId, int avatarId, int avatarBorder, string playerName, int rankIndex)
        {
            GameDocument.Instance.PetViewManager.ReqStrongestPetDetail(bookId, (response) =>
            {
                GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>().SetInfo(response, avatarId, avatarBorder, playerName, rankIndex);
            });
        }
    }
}