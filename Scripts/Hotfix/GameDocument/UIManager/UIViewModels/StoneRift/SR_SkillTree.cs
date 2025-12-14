using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Linq;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class SR_SkillTree : UIControllerBase
    {
        [UIFieldInit("LineParent")]
        public UnityEngine.GameObject LineParent;
        [UIFieldInit("ItemParent")]
        public UnityEngine.GameObject ItemParent;
        [UIFieldInit("PrefabLine")]
        public CImage PrefabLine;
        [UIFieldInit("PrefabItem")]
        public CImage PrefabItem_Image;
        [UIFieldInit("PrefabItem")]
        public ButtonEx PrefabItem_ButtonEx;
        [UIFieldInit("PrefabItem")]
        public ETHotfix.StoneRiftSkillItem PrefabItem_StoneRiftSkillItem;

        [UISerializable]
        private float Top = 15;
        [UISerializable]
        private float Bottom = 20;
        [UISerializable]
        private float IntervalRow = 190;
        [UISerializable]
        private float IntervalColumn = 188;
        [UISerializable]
        private float LineOffsetX = 10f;
        [UISerializable]
        private float LineOffsetY = 6.5f;

        private float m_Heigth = 0; //当前内容高的最大值
        private RectTransform m_Rect;

        StoneRiftSkillTree SkillTree => GameDocument.Instance.StoneRiftManager.SkillTree;

        private GameObjectPool m_TreePool;
        private Dictionary<int, StoneRiftSkillItem> itemDic = new Dictionary<int, StoneRiftSkillItem>();
        private Dictionary<int, CImage> lineDic = new Dictionary<int, CImage>();

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        protected override void OnAwake()
        {
            m_Rect = gameObject.transform as RectTransform;
            PrefabLine.gameObject.SetActive(false);
            PrefabItem_StoneRiftSkillItem.gameObject.SetActive(false);
            m_TreePool = GameObjectPool.CreateSetScalePool("TreePool", gameObject.transform);
        }

        protected override void OnShow()
        {
            manager.action_OneSkill += OnUpdateSkill;
        }

        protected override void OnHide()
        {
            manager.action_OneSkill -= OnUpdateSkill;
        }

        private void OnUpdateSkill(StoneRiftSkillInfo _info)
        {
            //这里主要处理线段显示更新
            foreach (var kvp in itemDic)
            {
                if(kvp.Value.info.Id == _info.Id && kvp.Value.info.HasPrve)
                {
                    SetItemLine(kvp.Value, itemDic[kvp.Value.info.PrveId]);
                }
            }
        }

        public void Init(Action<StoneRiftSkillItem> skillClickAction)
        {
            //先放置所有item位置
            var infolist = SkillTree.SkillInfoDic.Values.ToList();
            List<StoneRiftSkillItem> itemlist = new List<StoneRiftSkillItem>();
            StoneRiftSkillInfo info;
            for (int i = 0; i < infolist.Count; i++)
            {
                info = infolist[i];
                StoneRiftSkillItem item;
                if (!itemDic.ContainsKey(info.Id))
                {
                    var itemobj = m_TreePool.Get(PrefabItem_StoneRiftSkillItem.gameObject, ItemParent.transform);
                    item = AddMissingController<StoneRiftSkillItem>(itemobj);
                    itemDic[info.Id] = item;
                }
                else
                {
                    item = itemDic[info.Id];
                }
                item.gameObject.SetActive(true);
                //设置位置
                Vector2 pos = ToPos(info.config.pos);
                SetItemPos(item, pos);
                //初始化数据
                item.SetData(info, skillClickAction);
                itemlist.Add(item);
                //默认选中第一个
                if(pos.y == 0)
                {
                    skillClickAction?.Invoke(item);
                }
            }
            m_Rect.sizeDelta = new Vector2(m_Rect.rect.width, m_Heigth);
            m_Rect.anchoredPosition = Vector3.zero;
            //线段处理
            StoneRiftSkillItem curItem;
            for (int i = 0; i < itemlist.Count; i++)
            {
                curItem = itemlist[i];
                if (curItem.info.HasPrve)
                {
                    //有前置ID的才连线
                    SetItemLine(curItem, itemDic[curItem.info.PrveId]);
                }
            }
        }

        private Vector2 ToPos(List<int> list)
        {
            if(list.Count < 2)
            {
                Debug.LogError("配置有问题，坐标长度不够");
                return Vector2.zero;
            }
            return new Vector2(list[0], list[1]);
        }

        private void SetItemPos(StoneRiftSkillItem item, Vector2 pos)
        {
            RectTransform rect = item.gameObject.transform as RectTransform;
            float x = (pos.x - 2) * IntervalColumn;
            float y = -Top - pos.y * IntervalRow;
            item.SetAnchorPos(x, y, pos.y == 0);
            float height = pos.y * IntervalRow + Top + rect.rect.height + Bottom;
            if(height > m_Heigth)
            {
                m_Heigth = height;
            }
        }

        private void SetItemLine(StoneRiftSkillItem curItem, StoneRiftSkillItem prveItem)
        {
            CImage lineimg;
            if (lineDic.ContainsKey(curItem.info.Id))
            {
                lineimg = lineDic[curItem.info.Id];
            }
            else
            {
                var lineobj = m_TreePool.Get(PrefabLine.gameObject, LineParent.transform);
                lineimg = lineobj.GetComponent<CImage>();
                lineDic[curItem.info.Id] = lineimg;
            }
            lineimg.gameObject.SetActive(true);
            RectTransform linerect = lineimg.gameObject.transform as RectTransform;
            RectTransform itemrect = curItem.gameObject.transform as RectTransform;
            if (curItem.anchorPos.x == prveItem.anchorPos.x)
            {
                //用竖线
                lineimg.SetSprite(curItem.info.UnLock ? UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie : UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie03);
                linerect.localRotation = Quaternion.Euler(Vector3.zero);
                linerect.anchoredPosition = new Vector2(prveItem.anchorPos.x, prveItem.anchorPos.y - itemrect.rect.height / 2 + LineOffsetY);
                linerect.sizeDelta = new Vector2(lineimg.sprite.textureRect.width, prveItem.anchorPos.y - curItem.anchorPos.y);
            }
            else if(curItem.anchorPos.x < prveItem.anchorPos.x)
            {
                if(curItem.anchorPos.y == prveItem.anchorPos.y)
                {
                    //左
                    lineimg.SetSprite(curItem.info.UnLock ? UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie : UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie03);
                    linerect.localRotation = Quaternion.Euler(new Vector3(0, 0, -90));
                    linerect.anchoredPosition = new Vector2(prveItem.anchorPos.x, prveItem.anchorPos.y - itemrect.rect.height / 2 + LineOffsetY - lineimg.sprite.textureRect.width / 2);
                    linerect.sizeDelta = new Vector2(lineimg.sprite.textureRect.width, prveItem.anchorPos.x - curItem.anchorPos.x);
                }
                else
                {
                    //左下
                    lineimg.SetSprite(curItem.info.UnLock ? UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie02 : UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie04);
                    linerect.localRotation = Quaternion.Euler(Vector3.zero);
                    linerect.anchoredPosition = new Vector2(curItem.anchorPos.x + IntervalColumn / 2, prveItem.anchorPos.y - itemrect.rect.height / 2 + LineOffsetY);
                    linerect.sizeDelta = new Vector2(prveItem.anchorPos.x - curItem.anchorPos.x + LineOffsetX, prveItem.anchorPos.y - curItem.anchorPos.y);
                }
            }
            else
            {
                if(curItem.anchorPos.y == prveItem.anchorPos.y)
                {
                    //右
                    lineimg.SetSprite(curItem.info.UnLock ? UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie : UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie03);
                    linerect.localRotation = Quaternion.Euler(new Vector3(0, 0, 90));
                    linerect.anchoredPosition = new Vector2(prveItem.anchorPos.x, prveItem.anchorPos.y - itemrect.rect.height / 2 + LineOffsetY - lineimg.sprite.textureRect.width / 2);
                    linerect.sizeDelta = new Vector2(lineimg.sprite.textureRect.width, curItem.anchorPos.x - prveItem.anchorPos.x);
                }
                else
                {
                    //右下
                    lineimg.SetSprite(curItem.info.UnLock ? UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie02 : UISpriteLoader.StoneRiftSkillTree._kejishu_line_lianjie04);
                    linerect.localRotation = Quaternion.Euler(new Vector3(0, 180, 0));
                    linerect.anchoredPosition = new Vector2(curItem.anchorPos.x - IntervalColumn / 2, prveItem.anchorPos.y - itemrect.rect.height / 2 + LineOffsetY);
                    linerect.sizeDelta = new Vector2(curItem.anchorPos.x - prveItem.anchorPos.x + LineOffsetX, prveItem.anchorPos.y - curItem.anchorPos.y);
                }
            }
        }

        protected override void OnDispose()
        {
            m_TreePool.ClearAll();
        }
    }
}
