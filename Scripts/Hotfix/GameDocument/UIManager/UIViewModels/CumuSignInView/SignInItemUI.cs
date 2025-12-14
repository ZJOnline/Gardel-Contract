using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.GameManager.CumuSignInManager;

namespace ETHotfix
{
    public class SignInItemUI : UIControllerBase, IUIPool<SignItem>
    {
        [UIFieldInit("SignFlag")]
        public GameObject SignFlag;
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("Title")]
        public Text Title;
        [UIFieldInit("SignItem")]
        public Button Button;

        public SignItem DataContext { get; private set; }

        protected override void OnAwake()
        {
            GameDocument.Instance.CumuSignInManager.OnSignStateChanged += CumuSignInManager_OnSignStateChanged;
        }

        protected override void OnDispose()
        {
            GameDocument.Instance.CumuSignInManager.OnSignStateChanged -= CumuSignInManager_OnSignStateChanged;
        }

        private async void CumuSignInManager_OnSignStateChanged(SignItem obj)
        {
            if (DataContext == obj)
            {
                SignFlag.gameObject.SetActive(false);
                var effect = CreateUIEffect(UIEffectloader.ui_mrqd_02, gameObject.transform);

                await 1f;

                ReleaseUIEffect(effect);

                UpdateStateUI();
                await 0.5f;

                CommGetView.Invoke(GameDocument.Instance.CumuSignInManager.SignInReward);
                GameDocument.Instance.CumuSignInManager.SignInReward.Clear();
            }
        }

        public void UpdateStateUI()
        {
            SignFlag.gameObject.SetActive(DataContext.State == 1);
            Button.interactable = DataContext.State != 1;
            int day = 0;
            if (DataContext.index <= PAGECOUNT)
                day = DataContext.index;
            else
                day = (int)Mathf.Repeat(DataContext.index, PAGECOUNT + 1) + 1;
            Title.text = string.Format(GameDocument.Instance.StrLib[2279], day);
        }

        public void PoolSetData(SignItem data)
        {
            DataContext = data;
            CommItem.SetData(data.RewardList[0]);
            UpdateStateUI();
        }
    }
}
