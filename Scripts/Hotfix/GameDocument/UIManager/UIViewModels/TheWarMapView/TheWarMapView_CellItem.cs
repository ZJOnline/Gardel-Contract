using ETModel;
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
    public class TheWarMapView_CellItem : UIControllerBase, ILoopListItem<UnityEngine.Vector2Int>
    {
        [UIFieldInit("CellName")]
        public Text CellNameTxt;
        [UIFieldInit("position")]
        public Text positionTxt;
        [UIFieldInit("BtnShare")]
        public Button BtnShare;
        [UIFieldInit("BtnRemove")]
        public Button BtnRemove;
        [UIFieldInit("position")]
        public Button PosButton;
        [UIFieldInit("remainBg")]
        public GameObject remainBg;
        [UIFieldInit("remainRemoveTime")]
        public RemainTimeCounter remainRemoveTime;

        public Action<TheWarMapView_CellItem> OnClickRemoveHandle;

        private CellTypeEnum m_cellType;
        public CellTypeEnum CellType
        {
            get => m_cellType;
            set
            {
                m_cellType = value;

                UpdateUI();
            }
        }

        public Vector2Int Pos { get; private set; }

        protected override void OnAwake()
        {
            BtnShare.onClick.Add(OnClickShare);
            BtnRemove.onClick.Add(OnClickRemove);
            PosButton.onClick.Add(OnClickPos);

            EventManager.Regist(ETModel.EventId.OnCellPropertyChanged, OnPropertyChanged);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.OnCellPropertyChanged, OnPropertyChanged);
        }

        private void OnPropertyChanged(object pos_obj)
        {
            if (pos_obj is UnityEngine.Vector2Int changedPos)
            {
                if (changedPos == Pos)
                {
                    UpdateUI();
                }
            }
        }

        private void OnClickPos()
        {
            TheWarMapController.Instance.CameraJumpToTile(Pos);
        }

        private void OnClickRemove()
        {
            OnClickRemoveHandle?.Invoke(this);
        }

        private void OnClickShare()
        {
            GameDocument.Instance.ChatManager.SetWarCellCopy(1, CellNameTxt.text, Pos, $"#{ColorUtility.ToHtmlStringRGB(Color.yellow)}");
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[3942]);
        }

        public void SetData(UnityEngine.Vector2Int data)
        {
            Pos = data;
        }

        private async void UpdateUI()
        {
            if (UIState != EnumViewState.Shown) return;

            var env = GameDocument.Instance.TheWarManager.Environment;
            var cellObj = env.GetLogicCell(Pos);
            CellNameTxt.text = cellObj.GetCellNameWithLevel();
            positionTxt.text = Pos.ToString();

            remainBg.gameObject.SetActiveEx(false);

            if (cellObj is LogicCell_FootHold fh)
            {
                if (CellType == CellTypeEnum.Mark)
                {
                    remainBg.gameObject.SetActiveEx(false);
                }
                else if (CellType == CellTypeEnum.Occ)
                {
                    if (fh.IsRemoving)
                    {
                        remainBg.gameObject.SetActiveEx(true);
                        remainRemoveTime.StartCount(fh.RemainRemoveTime - CommonTools.ServerTime);
                    }
                    else
                    {
                        remainBg.gameObject.SetActiveEx(false);
                    }
                }
            }
        }

        public enum CellTypeEnum
        {
            Occ, Mark
        }
    }
}
