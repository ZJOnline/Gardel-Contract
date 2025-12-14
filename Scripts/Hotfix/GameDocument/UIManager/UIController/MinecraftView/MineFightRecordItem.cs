using ETHotfix.GameManager;
using GameClass.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MineFightRecordItem : UIControllerBase, ILoopListResizableItem<MineFightRecordData>
    {
        [UIFieldInit("TimestampNode")]
        public GameObject TimestampNode;
        [UIFieldInit("timeStampTxt")]
        public Text TimestampTxt;
        [UIFieldInit("DataViewNode")]
        public GameObject DataViewNode;
        [UIFieldInit("ResultIcon")]
        public LocalizationImage ResultIcon;
        [UIFieldInit("Avatar")]
        public AvatarController Avatar;
        [UIFieldInit("PlayerName")]
        public Text PlayerName;
        [UIFieldInit("Num")]
        public Text VipLevel;
        [UIFieldInit("PlayerLevel")]
        public Text PlayerLevel;
        [UIFieldInit("State")]
        public Text State;
        [UIFieldInit("MineName")]
        public Text MineName;
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;

        public event Action OnSizeChanged;

        public void SetData(MineFightRecordData data)
        {
            DataViewNode.SetActive(false);
            TimestampNode.SetActive(false);

            if (data.IsTimeSplitData)
            {
                TimestampNode.SetActive(true);
                TimestampTxt.text = string.Format("{0}.{1:00}.{2:00}", data.RecordTime.Year, data.RecordTime.Month, data.RecordTime.Day);
                (gameObject.transform as RectTransform).SetRectTransHeightSize(45);
            }
            else
            {
                DataViewNode.SetActive(true);

                ResultIcon.SetSprite(data.IsWinner ? UISpriteLoader.UIBase2._kqzd_icon_sheng : UISpriteLoader.UIBase2._kqzd_icon_bai);
                Avatar.SetData(data.AvatorBorderId, data.AvatorId, data.AvatarRankIndex);
                PlayerName.text = data.Name;
                VipLevel.text = data.VipLvl.ToString();
                PlayerLevel.text = CommonTools.GetLvlString(data.Level);
                State.text = GameDocument.Instance.StrLib[data.IsDefense ? 2121 : 2122];
                MineName.text = data.MineName;
                TitleIdentifyControl.SetTitle(data.PlayerTitle);
                Time.text = string.Format("{0:00}:{1:00}", data.RecordTime.Hour, data.RecordTime.Minute);
                (gameObject.transform as RectTransform).SetRectTransHeightSize(98);
            }
            OnSizeChanged?.Invoke();
        }
    }
}
