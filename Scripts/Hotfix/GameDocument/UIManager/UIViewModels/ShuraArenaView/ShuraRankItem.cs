using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ShuraRankItem : UIControllerBase, ILoopListItem<MagicThronRank>
    {
        [UIFieldInit("TextRank")]
        public GameClass.UI.LocalizationTextEx TextRank;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextScore")]
        public GameClass.UI.LocalizationTextEx TextScore;
        [UIFieldInit("TextAdd")]
        public GameClass.UI.LocalizationTextEx TextAdd;
        [UIFieldInit("ImageRank1")]
        public CImage ImageRank1;
        [UIFieldInit("ImageRank2")]
        public CImage ImageRank2;
        [UIFieldInit("ImageRank3")]
        public CImage ImageRank3;
        [UIFieldInit("ImageHead")]
        public CImage ImageHead;
        [UIFieldInit("ScrollViewDay")]
        public UnityEngine.UI.ScrollRect ScrollViewDay_ScrollRect;
        [UIFieldInit("ScrollViewDay")]
        public SuperScrollView.LoopListView ScrollViewDay_LoopListView;
        [UIFieldInit("ScrollViewWeek")]
        public UnityEngine.UI.ScrollRect ScrollViewWeek_ScrollRect;
        [UIFieldInit("ScrollViewWeek")]
        public SuperScrollView.LoopListView ScrollViewWeek_LoopListView;

        public MagicThronRank data { get; private set; }

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(MagicThronRank _data)
        {
            data = _data;
            if(data == null)
            {
                gameObject.SetActive(false);
                return;
            }
            gameObject.SetActive(true);
            //ImageRank1.gameObject.SetActive(data.Pos == 1);
            //ImageRank2.gameObject.SetActive(data.Pos == 2);
            //ImageRank3.gameObject.SetActive(data.Pos == 3);
            //TextRank.gameObject.SetActive(data.Pos > 3);
            //TextRank.text = data.Pos.ToString();
            //ImageHead.SetSprite(GameDocument.Instance.PlayerManager.FindAvatarById(data.Avatar));
            //TextName.text = data.Name;
            //TextScore.text = data.Score.ToKMString();
        }

        /// <summary>
        /// 每日和每周奖励处理
        /// </summary>
        public void ShowAwards(int area)
        {
            //if (data == null) return;
            //var cfg = GameDocument.Instance.ShuraArenaManager.GetScoreTenCfg(area, data.Pos);
            //if(cfg != null)
            //{
            //    List<RewardView> list_day = new List<RewardView>();
            //    for (int i = 0; i < cfg.dailyreward.Count; i++)
            //    {
            //        list_day.Add(new RewardView(cfg.dailyreward[i]));
            //    }
            //    ScrollViewDay_LoopListView.UpdateList<RewardView, CommItem>(this, list_day);
            //    List<RewardView> list_week = new List<RewardView>();
            //    for (int i = 0; i < cfg.weeklyreward.Count; i++)
            //    {
            //        list_week.Add(new RewardView(cfg.weeklyreward[i]));
            //    }
            //    ScrollViewWeek_LoopListView.UpdateList<RewardView, CommItem>(this, list_week);
            //}
            ////伤害加成改成下日的，由前端读表处理
            //var cfg_sac = GameDocument.Instance.ExcelLoader.GetExcelData<ShuraArenaConfig>()["id"][area];
            //if(cfg_sac != null && data.Pos <= cfg_sac.custom.Count)
            //{
            //    int index = Mathf.Max(0, data.Pos - 1);
            //    var cfg_sacc = GameDocument.Instance.ExcelLoader.GetExcelData<ShuraArenaCustomConfig>()["id"][cfg_sac.custom[index]];
            //    BuffDisplayCfg buffconfig = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][cfg_sacc?.buff];
            //    if (buffconfig != null)
            //    {
            //        TextAdd.text = GameDocument.Instance.StrLib[buffconfig.desc];
            //    }
            //    else
            //    {
            //        TextAdd.text = GameDocument.Instance.StrLib[1871022];
            //    }
            //}
            //else
            //{
            //    TextAdd.text = GameDocument.Instance.StrLib[1871022];
            //}
        }
    }
}
