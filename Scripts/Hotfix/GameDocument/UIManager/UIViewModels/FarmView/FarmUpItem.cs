using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FarmUpItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Button_Cut")]
        public CImage Button_Cut_Image;
        [UIFieldInit("Button_Cut")]
        public ButtonEx Button_Cut_ButtonEx;
        [UIFieldInit("Button_Add")]
        public CImage Button_Add_Image;
        [UIFieldInit("Button_Add")]
        public ButtonEx Button_Add_ButtonEx;
        [UIFieldInit("number")]
        public CImage number_Image;
        [UIFieldInit("number")]
        public UnityEngine.UI.InputField number_InputField;
        [UIFieldInit("Button_Max")]
        public CImage Button_Max_Image;
        [UIFieldInit("Button_Max")]
        public ButtonEx Button_Max_ButtonEx;

        public FarmSpeedAddInfo info { get; private set; }

        private int MaxNum = 0;
        public int CurrentNum
        {
            get
            {
                if (int.TryParse(number_InputField.text, out int num))
                {
                    return num;
                }
                return 0;
            }
            private set
            {
                number_InputField.text = value.ToString();
            }
        }

        protected override void OnAwake()
        {
            Button_Cut_ButtonEx.onClick.Add(OnClick_Cut);
            Button_Add_ButtonEx.onClick.Add(OnClick_Add);
            Button_Max_ButtonEx.onClick.Add(OnClick_Max);
        }

        protected override void OnShow()
        {

        }

        public void SetData(FarmSpeedAddInfo _info)
        {
            info = _info;
            CommItem.SetData(info.Reward);
            MaxNum = System.Convert.ToInt32(info.Reward.Num);
            CurrentNum = 0;
        }

        private void OnClick_Cut()
        {
            if (CurrentNum > 0)
            {
                CurrentNum -= 1;
            }
        }

        private void OnClick_Add()
        {
            if (CurrentNum < MaxNum)
            {
                CurrentNum += 1;
            }
        }

        private void OnClick_Max()
        {
            CurrentNum = MaxNum;
        }
    }
}
