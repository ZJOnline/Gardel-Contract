/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/23 17:54:15
* 文件名：CATopPlayerRankItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
    /// 巅峰赛排行榜
    /// </summary>
    public class CATopPlayerRankItem : UIControllerBase, ILoopListItem<CrossArenaTopPlayDB>
    {
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;
        [UIFieldInit("Scroe")]
        public UnityEngine.UI.Text Scroe_Text;
        [UIFieldInit("Scroe")]
        public UnityEngine.UI.ContentSizeFitter Scroe_ContentSizeFitter;
        [UIFieldInit("rankText")]
        public UnityEngine.UI.Text rankText_Text;
        [UIFieldInit("rankText")]
        public UnityEngine.UI.ContentSizeFitter rankText_ContentSizeFitter;
        [UIFieldInit("rankIcon")]
        public CImage rankIcon;
        [UIFieldInit("power")]
        public UnityEngine.UI.Text power;
        CrossArenaTopPlayManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaTopPlayManager;
        }

        public void SetData(CrossArenaTopPlayDB data)
        {
            PlayerName_Text.text = data.Name;
            Scroe_Text.text = data.Grade.ToString();
            power.text = data.Power.ToKMString();
            SetRank(data.Sort);
        }
        public void SetRank(int rank)
        {
            switch (rank)
            {
                case 1:
                    rankIcon.gameObject.SetActive(true);
                    rankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1);
                    rankText_Text.gameObject.SetActive(false);
                    break;
                case 2:
                    rankIcon.gameObject.SetActive(true);
                    rankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2);
                    rankText_Text.gameObject.SetActive(false);
                    break;
                case 3:
                    rankIcon.gameObject.SetActive(true);
                    rankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3);
                    rankText_Text.gameObject.SetActive(false);
                    break;
                default:
                    rankIcon.gameObject.SetActive(false);
                    rankText_Text.gameObject.SetActive(true);
                    rankText_Text.text = rank.ToString();
                    break;
            }
        }
    }
}