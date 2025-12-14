using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("FarmMineDetaillView", EnumUIType.Window)]
    public partial class FarmMineDetaillView : UIViewModelBase
    {

        FarmMineOneInfo info;

        private UIEffectObject titleeff;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Button_Sure_ButtonEx.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
        }

        public void SetData(FarmMineOneInfo _info)
        {
            info = _info;
            MineUI_FarmMineUI.SetData(info);
            if(titleeff != null)
            {
                ReleaseUIEffect(titleeff);
            }
            if (string.IsNullOrEmpty(info.PlayerIdx))
            {
                State_Wait.gameObject.SetActive(!GameDocument.Instance.FarmManager.IsAuction(info.Idx) && info.IsDrain != 1);
                State_NoChoose.gameObject.SetActive(!GameDocument.Instance.FarmManager.IsAuction(info.Idx) && info.IsDrain == 1);
                PlayerInfo.SetActive(false);
            }
            else
            {
                var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(info.Avatar);
                Image_Head.SetSprite(avatorRes);
                NewTitleSytemConfig titleconfig = GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>()["id"][info.TitleIdPlayer];
                if (titleconfig != null)
                {
                    titleeff = CreateUIEffect(titleconfig.samllprefab, TitleParent.transform);
                }
                Text_Name.text = info.PlayerName;
                PlayerInfo.SetActive(true);
                State_Wait.gameObject.SetActive(false);
                State_NoChoose.gameObject.SetActive(false);
            }
            Image_Back.gameObject.SetActive(!GameDocument.Instance.FarmManager.IsAuction(info.Idx) || !string.IsNullOrEmpty(info.PlayerIdx));
            var list = GameDocument.Instance.FarmManager.FarmMineAwards(info);
            HLaytou_UIControlPool.UpdateList<FarmMineAwardInfo, FarmAwardItem>(list);
        }
    }
}
