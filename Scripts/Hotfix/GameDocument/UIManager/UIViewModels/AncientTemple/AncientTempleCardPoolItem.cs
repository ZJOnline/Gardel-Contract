using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using GameClass.UI;

namespace ETHotfix
{
    public class AncientTempleCardPoolItem : UIControllerBase, ILoopListItem<RollCard>
    {
        [UIFieldInit("Text")]
        private LocalizationText showText;
        [UIFieldInit("CardPoolItem")]
        private ButtonEx button;
        [UIFieldInit("root")]
        private Transform rootTransform;
        [UIFieldInit("SelectedContent")]
        private GameObject selectedGO;
        [UIFieldInit("IconPetType")]
        private CImage petTypeImage;
        [UIFieldInit("TextBG")]
        private CImage textBG;

        public RollCard info;
        private AncientTempleManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.AncientTempleManager;
            button.onClick.Add(ChangeCardPool);
        }

        public void SetData(RollCard info)
        {
            this.info = info;

            //button.interactable = (info.id == manager.baseInfo.Pool) ? true : false;
            SetImageState((info.id == manager.baseInfo.Pool) ? true : false);
            selectedGO.SetActive(info.id == manager.activetyPoolIndex ? true : false);

            switch(info.enumcardpool)
            {
                case 0:
                    //¸¨Öú
                    petTypeImage.SetSprite(UISpriteLoader.AncientTemple._shenmiao_btn_fuzhu);
                    textBG.SetSprite(UISpriteLoader.AncientTemple._shenmiao_frame_name_fuzhu);
                    break;
                case 1:
                    //Êä³ö
                    petTypeImage.SetSprite(UISpriteLoader.AncientTemple._shenmiao_btn_shuchu);
                    textBG.SetSprite(UISpriteLoader.AncientTemple._shenmiao_frame_name_shuchu);
                    break;
                case 2:
                    //Õ½Éñ
                    petTypeImage.SetSprite(UISpriteLoader.AncientTemple._shenmiao_btn_zhanshen);
                    textBG.SetSprite(UISpriteLoader.AncientTemple._shenmiao_frame_name_zhanshen);
                    break;
            }

            int currentID = info.id;
            if (currentID == manager.activetyPoolIndex)
            {
                SetScale(1, 1, false);
            }
            else if (currentID == manager.activetyPoolIndex - 1 || currentID == manager.activetyPoolIndex + 1)
            {
                SetScale(0.9f, 0.9f, true);
            }
            else
            {
                SetScale(0.7f, 0.7f, true);
            }
        }

        public void SetScale(float x,float y,bool wrapText)
        {
            if (rootTransform.localScale.x == x && rootTransform.localScale.y == y) 
                return;
            rootTransform.localScale = new Vector3(x, y, 1);

            int textIndex = wrapText ? 4100309 : info.name;
            showText.text = GameDocument.Instance.StrLib[textIndex];
        }

        private void ChangeCardPool()
        {
            manager.RequestChangePool(info.id);
        }

        private void SetImageState(bool active)
        {
            button.interactable = active;
            if (active)
            {
                petTypeImage.Recovery();
                textBG.Recovery();
            }
            else
            {
                petTypeImage.SetUIGray();
                textBG.SetUIGray();
            }
        }
    }
}
