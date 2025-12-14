using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MainLineEpisodePlotReViewPoolItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public UnityEngine.UI.LayoutElement Text_LayoutElement;

        private int PlotId;
        private int descid;
        public void PoolSetData(int data)
        {
            var config = GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(data);
            if (config != null)
            {
                PlotId = config.plotid;
                descid = config.descid;
                Text_Text.text = GameDocument.Instance.StrLib[config.descid].SetColor("#CEB395".ToColor());
            }
            else
            {
                Debug.Log(data);
            }

        }

        public void SetTextColor(EpisodeInfo episode)
        {
            if (episode.SelectPlotId.Contains(PlotId))
            {
                Text_Text.text = GameDocument.Instance.StrLib[descid].SetColor(Color.red);
            }
            else
            {

                Text_Text.text = GameDocument.Instance.StrLib[descid].SetColor("#CEB395".ToColor());
            }
        }
    }
}
