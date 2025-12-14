using ETHotfix.GameManager;
using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MineFriendHelper_FriendFormList : UIControllerBase
    {
        [UIFieldInit("HelperFormListView")]
        public LoopListView FriendFormList;
        [UIFieldInit("NoDataTips")]
        public GameObject NoDataTips;

        protected override async void OnShow()
        {
            NoDataTips.SetActive(false);
            FriendFormList.UpdateList<MineFriendHelpFormData, MineFriendHelper_FriendFormItem>(this, new List<MineFriendHelpFormData>());
            var formList = await GameDocument.Instance.MinecraftManager.FriendHelper.GetFriendHelperForm();
            FriendFormList.UpdateList<MineFriendHelpFormData, MineFriendHelper_FriendFormItem>(this, formList);
            NoDataTips.SetActive(formList.Count==0);
        }
    }
}
