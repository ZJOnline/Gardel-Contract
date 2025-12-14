using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class FarmStealBtn : UIControllerBase
    {
        [UIFieldInit("Button_Steal")]
        public CImage Button_Steal_Image;
        [UIFieldInit("Button_Steal")]
        public ButtonEx Button_Steal_ButtonEx;
        [UIFieldInit("Arrow")]
        public UnityEngine.GameObject Arrow;
        [UIFieldInit("Image_Icon")]
        public CImage Image_Icon;

        private RectTransform mrect;
        public RectTransform mRect
        {
            get
            {
                if(mrect == null)
                {
                    mrect = gameObject.transform as RectTransform;
                }
                return mrect;
            }
        }
        public FarmUIStealInfo info { get; private set; }
        protected override void OnAwake()
        {
            Button_Steal_ButtonEx.onClick.Add(OnClick_Stael);
        }

        public void SetData(FarmUIStealInfo _info, Vector2 anchorPos)
        {
            info = _info;
            FarmMineOneInfo MineInfo = GameDocument.Instance.FarmManager.MineDic[info.Idx];
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][MineInfo.BaseProduceId];
            Image_Icon.SetSprite(new RewardView(config.reward).Icon);
            mRect.anchoredPosition = anchorPos;
            //箭头方向计算
            Vector2 vector = new Vector2(info.Pos.x, info.Pos.y) - anchorPos;
            float rota = Mathf.Atan2(vector.y, vector.x) * 180 / Mathf.PI;
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, rota + 90));  //图片是给的朝下的箭头，所以需要加90度
            gameObject.SetActive(true);
        }

        private async void OnClick_Stael()
        {
            Debug.Log("OnClick_Stael " + info.Idx);
            _ = await GameDocument.Instance.FarmManager.Send_CS_FarmMineSteal(info.Idx);
        }
    }
}
