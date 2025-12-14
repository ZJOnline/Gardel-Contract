/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/5 10:30:42
* 文件名：PetMapController
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{

    /// <summary>
    /// 宠物图鉴
    /// </summary>
    public class PetMapController : UIControllerBase
    {
        [UIFieldInit("petMapGroups")]
        public CImage petMapGroups_Image;
        [UIFieldInit("petMapGroups")]
        public UnityEngine.UI.VerticalLayoutGroup petMapGroups_VerticalLayoutGroup;
        [UIFieldInit("petMapGroups")]
        public ETHotfix.UIControlPool petMapGroups_UIControlPool;
        [UIFieldInit("petMapGroups")]
        public UnityEngine.UI.ContentSizeFitter petMapGroups_ContentSizeFitter;
        [UIFieldInit("allIconScrollView")]
        public UnityEngine.UI.ScrollRect allIconScrollView;
        [UIFieldInit("petType")]
        public ETHotfix.PetTypeCurrecy petType_PetTypeCurrecy;
        [UIFieldInit("petType")]
        public UnityEngine.UI.HorizontalLayoutGroup petType_HorizontalLayoutGroup;
        [UIFieldInit("petType")]
        public UnityEngine.UI.ToggleGroup petType_ToggleGroup;
        [UIFieldInit("petNumber")]
        public GameClass.UI.LocalizationText petNumber;
        [UIFieldInit("UIPoolItem")]
        public ETHotfix.UIPoolItem UIPoolItem;



        [UIFieldInit("petMapGroups")]
        public SimpleUIBehaviour petMapGroups_SimpleUIBehaviour;


        public RectTransform viewport => allIconScrollView.viewport;
        PetType m_currentFilterType;
        private PetType CurrentFilterType
        {
            get
            {
                return m_currentFilterType;
            }
            set
            {
                m_currentFilterType = value;
                GameDocument.Instance.PetViewManager.currentSetting.filterType = m_currentFilterType;
            }
        }
        PetMapManager manager;

        List<Vector2Int> groupKeys = new List<Vector2Int>();

        private void GetKeys()
        {
            groupKeys.Clear();
            foreach (var item in manager.PetcoreIdList)
            {
                groupKeys.Add(new Vector2Int(item, (int)CurrentFilterType));
            }
        }

        protected override void OnAwake()
        {
            UIPoolItem.GetPrfabNameFunc = GetPrefabName;
            manager = GameDocument.Instance.PetMapManager;
            petType_PetTypeCurrecy.ChoesAction += OnChoesPet;
            GetKeys();

            petType_PetTypeCurrecy.SetType(PetType.All, false);
            petMapGroups_UIControlPool.UpdateList<Vector2Int, PetMapGroup>(groupKeys, (s) => s.Init(this));
            petMapGroups_SimpleUIBehaviour.SizeChangeAction += PetMapController_SizeChangeAction; ;
            //UIPoolItem.Hide();
        }

        private void PetMapController_SizeChangeAction()
        {
            petMapGroups_UIControlPool.Forech<PetMapGroup>((s) => { s.pets_UIControlPool.Forech<PetMapLoaderItem>((it) => it.SizeChangeEnd()); });
        }

        private string GetPrefabName(Type arg1, object arg2)
        {
            if (arg1 == typeof(PetMapItem))
            {
                return AssetList.PetMapItem;
            }
            return null;
        }

        private void OnChoesPet(PetType obj)
        {
            CurrentFilterType = obj;
            RefreshItems();
        }

        private void RefreshItems()
        {
            GetKeys();
            petMapGroups_UIControlPool.UpdateList<Vector2Int, PetMapGroup>(groupKeys);
            allIconScrollView.verticalNormalizedPosition = 1;
            petNumber.text = string.Format(ColorStringUtil.numberFormat1, manager.CollectedPetCount, manager.PetMapDic.Count);
        }
        public TControl CreateItem<TControl>(UIObject parent, Transform parentPos, object parameter = null) where TControl : UIControllerBase, new()
        {
            return UIPoolItem.CreateItem<TControl>(parent, parentPos, parameter);
        }
        public void ReleaseChildren(Transform parentPos, UIObject parent, Func<GameObject, bool> check = null)
        {
            UIPoolItem.ReleaseChildren(parentPos, parent, check);
        }
        public void ReleaseItem(UIControllerBase target, UIObject parent)
        {
            UIPoolItem.ReleaseItem(target, parent);
        }
        protected override void OnShow()
        {
            manager.UpdatePetCollectAction += Manager_UpdatePetCollectAction;
            Init();
        }

        private void Manager_UpdatePetCollectAction()
        {
            Init();
        }

        public void Init()
        {
            if (manager.CollectionPetExps.Count > 0)
            {
                GameDocument.Instance.UIManager.ShowUI<MapExpGetView>().SetView(CollectionType.CtPet);
            }
            RefreshItems();
        }
        protected override void OnHide()
        {
            manager.UpdatePetCollectAction -= Manager_UpdatePetCollectAction;
        }
    }
}