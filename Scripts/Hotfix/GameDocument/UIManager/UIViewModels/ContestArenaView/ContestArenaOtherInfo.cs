using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ContestArenaOtherInfo", EnumUIType.Window)]
    public partial class ContestArenaOtherInfo : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.AddListener(Hide);
        }

        public void SetData(CrossArenaPlyInfoBase playerInfo)
        {
            TitleText_LocalizationText.text = playerInfo.Name;
            ContestNode.SetData(playerInfo.PlayerIdx);
        }
    }
}