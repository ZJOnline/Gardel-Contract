using ETHotfix.GameManager;
using ETModel;
using GameClass.UI;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarRecordItem : UIControllerBase, ILoopListResizableItem<TheWarRecordData>
    {
        [UIFieldInit("TimestampNode")]
        public GameObject TimestampNode;
        [UIFieldInit("timeStampTxt")]
        public Text TimestampTxt;
        [UIFieldInit("DataViewNode")]
        public GameObject DataViewNode;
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
        [UIFieldInit("Time")]
        public Text Time;
        [UIFieldInit("Name")]
        public Text CellName;
        [UIFieldInit("pos")]
        public Text CellPos;
        [UIFieldInit("posGrid")]
        public Button PosBtn;

        public TheWarRecordData DataContext { get; private set; }

        public event Action OnSizeChanged;

        protected override void OnAwake()
        {
            PosBtn.onClick.Add(OnClickPos);
        }

        private void OnClickPos()
        {
            TheWarMapController.Instance.CameraJumpToTile(DataContext.CellPos);
        }

        public void SetData(TheWarRecordData data)
        {
            DataContext = data;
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

                if (data.HasTargetPlayer)
                {
                    Avatar.gameObject.SetActiveEx(true);
                    PlayerName.gameObject.SetActiveEx(true);
                    VipLevel.gameObject.transform.parent.gameObject.SetActiveEx(true);
                    PlayerLevel.gameObject.SetActiveEx(true);

                    Avatar.SetData(data.AvatorBorderId, data.AvatorId, data.AvatarRankIndex);
                    PlayerName.text = data.Name;
                    VipLevel.text = data.VipLvl.ToString();
                    PlayerLevel.text = CommonTools.GetLvlString(data.Level);
                }
                else
                {
                    Avatar.gameObject.SetActiveEx(false);
                    PlayerName.gameObject.SetActiveEx(false);
                    VipLevel.gameObject.transform.parent.gameObject.SetActiveEx(false);
                    PlayerLevel.gameObject.SetActiveEx(false);
                }
                Time.text = string.Format("{0:00}:{1:00}", data.RecordTime.Hour, data.RecordTime.Minute);

                State.text = GameDocument.Instance.StrLib[data.IsDefense ? 8669 : 8668];
                CellName.text = GameDocument.Instance.StrLib[data.CellName];
                CellPos.text = data.CellPos.ToString();

                (gameObject.transform as RectTransform).SetRectTransHeightSize(98);
            }
            OnSizeChanged?.Invoke();
        }
    }
}
