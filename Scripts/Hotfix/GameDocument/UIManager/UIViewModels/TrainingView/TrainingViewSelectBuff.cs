using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 祝福卡选择界面
    /// </summary>
    [UIViewModel("TrainingViewSelectBuff", EnumUIType.Window)]
    public partial class TrainingViewSelectBuff : UIViewModelBase
    {
        private TrainingManager mgr;

        private int currentCardId = -1;
        private int currentCardPos = -1;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            OKBtn_ButtonEx.onClick.Add(OnClickOK);
        }
        public void SetData(List<int> buffItemList)
        {
            currentCardId = -1;
            foreach (var it in BuffItems) {
                it.Hide();
            }
            for (int i = 0; i < buffItemList.Count; i++)
            {
                var item = BuffItems[i];
                item.OnSelect = OnClickSelect;
                item.Show();
                item.SetData(buffItemList[i],i);
                item.PlayEnterAnim();
            }
        }
        private void OnClickSelect(int cardId,int buffPos)
        {
            currentCardId = cardId;
            currentCardPos = buffPos;
            for (int i = 0; i < BuffItems.Count; i++)
            {
                var item = BuffItems[i];
                item.SetSelect(item.CardId == cardId);
            }
        }

        protected override void OnShow()
        {
            
        }
        
        private void OnClickOK()
        {
            if (currentCardId < 0)
            {
                return;
            }
            mgr.ReqTrainAlertBuffChose(currentCardId,OnCallbackChoseSuccess);
        }

        private void OnCallbackChoseSuccess()
        {
            // PatrolAwardFlyView.InvokBuff(BuffItems[currentCardPos].gameObject.transform.position, 
            //     mgr.BuffBtnPos,
            //     new List<int>() {BuffItems[currentCardPos].BuffId});
            mgr.OnSelectWishCard?.Invoke(currentCardId);
            Hide();
        }
    }
}