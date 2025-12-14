using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static GPPlatform.CustomServiceGetWoDetail;

namespace ETHotfix
{
    public class RoleFeedbackDetailsItem : UIControllerBase, ILoopListResizableItem<DetailInfo>
    {
        public event Action OnSizeChanged;

        [UIFieldInit("Title")]
        public Text Title;
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("Content")]
        public Text Content;

        public void SetData(DetailInfo data)
        {
            if (data != null)
            {
                Title.text = data.title;
                Time.text = CommonTools.TimestampToServerZoneDateTime(data.time).ToString();
                Content.text = data.content;
            }
        }
    }


}
