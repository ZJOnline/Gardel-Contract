using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetEscapeActivityView_BoxItem : UIControllerBase
    {
        [UIFieldInit("icon")]
        public CImage icon;

        public EscapeBoxCollider BoxCollider;
        public Vector3 MoveDir;
        public HotfixExcel.Hotfix_PetEscapeBulletCfg Cfg => m_cfg;
        private HotfixExcel.Hotfix_PetEscapeBulletCfg m_cfg;
        RectTransform rectTransform;
        private Vector2 size = Vector2.one * 60;
        public Vector2 Size
        {
            get { return size; }
            set
            {
                size = value;
                rectTransform.sizeDelta = size;
                BoxCollider.SetSize(size);
            }
        }
        protected override void OnAwake()
        {
            BoxCollider = new EscapeBoxCollider(gameObject.transform, Size);
            rectTransform = icon.gameObject.transform as RectTransform;
        }

        protected override void OnShow()
        {
        }
        public void SetInfo(HotfixExcel.Hotfix_PetEscapeBulletCfg cfg, Vector3 dir)
        {
            MoveDir = dir;
            m_cfg = cfg;
            icon.SetSprite(cfg.icon);
            size = new Vector2(cfg.collidersize[0], cfg.collidersize[1]);
            icon.rectTransform.sizeDelta = new Vector2(cfg.iconsize[0], cfg.iconsize[1]);
        }
        public void Move()
        {
            gameObject.transform.localPosition += MoveDir * Cfg.speed;
        }
    }
}
