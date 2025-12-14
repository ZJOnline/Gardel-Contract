using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GPCommon;

namespace ETHotfix
{
    interface ViewItem
    {
        void SetUIGray();
        void Recovery();
        void SetNumber(long number);
        bool IsShowNumber { get; set; }
        GameObject GameObject { get; }
        void SetInfo(object data);
        void SetShowRarity(bool isShow);
    }
    public interface ICommItem : IUIPool<Reward>, IUIPool<RewardView>, ILoopListItem<RewardView>
    {
        /// <summary>
        /// 底层接口
        /// </summary>
        /// <param name="view"></param>
        void SetRewardView(RewardView view);

    }
    public interface ICommItemWithDecorator : ICommItem
    {
        void SetDecorator(bool hasDecorator);
    }
    /// <summary>
    /// 注意不要直接复制该组件。可能会复制到下面的池子里面的物体。引起池子错误
    /// </summary>
    public class CommItem : UIControllerBase, ViewItem, ICommItem, IPoolLoader, IUIPool<List<int>>
    {
        public enum ItemType
        {
            Item,
            Pet,
            PetDebris,
            Rune,
            VoidStone,
            PetGem,
            GemInscription,
        }

        SimpleUIBehaviour simpleUIBehaviour;
        [UIFieldInit("target")]
        public Transform target;
        [UIFieldInit("target")]
        public UnityEngine.UI.Image target_Image;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("RewardViewFloatInvoker")]
        public ETHotfix.RewardViewFloatInvoker RewardViewFloatInvoker;

        [UISerializable]
        private bool IsShowItemInfo = true;
        [UISerializable]
        private bool IsShowDebrisInfo = true;
        [UISerializable]
        private bool IsShowPetInfo = true;
        [UISerializable]
        private bool IsShowRuneInfo = true;
        [UISerializable]
        private bool IsPetGemInfo = true;
        [UISerializable]
        private int UseEffectByQuality = -1;
        [UISerializable]
        private bool IsShowItemNumber = true;
        /// <summary>
        /// 是否显示品质框
        /// </summary>
        [UISerializable]
        private bool IsShowRarity = true;
        /// <summary>
        /// 是否显示活动流光特效
        /// </summary>
        [UISerializable]
        private bool IsShowActivityEffect = false;
        ViewItem currenItem;


        public event Action OnClick;
        public readonly static Vector2 baseSize = new Vector2(80, 80);


        bool isInitScale = false;

        ItemType currentType;
        RewardView rewardView;

        public bool IsShowInfo { get; set; }
        public bool IsShowNumber { get; set; }
        public GameObject GameObject { get => gameObject; }

        RectTransform rectTransform;
        UIEffectObject uIEffectObject;
        protected override void OnAwake()
        {
            simpleUIBehaviour = gameObject.GetComponent<SimpleUIBehaviour>();
            rectTransform = gameObject.transform as RectTransform;
            AutoSetScale();
            //Debug.Log("size=>" + rectTransform.rect.size.x + "," + rectTransform.rect.size.y);
            target_Image.enabled = false;
            simpleUIBehaviour.SizeChangeAction += OnSimpleUIBehaviour_SizeChangeAction;
            RewardViewFloatInvoker.OnClick += OnClickThis;
            if (IsShowActivityEffect)
            {
                OpenEffectByActivity();
            }
        }

        private void OnSimpleUIBehaviour_SizeChangeAction()
        {
            AutoSetScale();
        }

        public void AutoSetScale()
        {
            target.transform.localScale = Vector3.one;
            if (rectTransform != null)
            {
                var size = rectTransform.rect.size;
                if (size.x <= 0 || size.y <= 0)
                {
                    return;
                }
                isInitScale = true;
                target.transform.localScale = new Vector3(size.x / baseSize.x, size.y / baseSize.y);
                if (effect == null)
                {
                    Debug.LogError("=======该commitem没有引用预制件=======");
                    return;
                }
                effect.transform.localScale = new Vector3(size.x / baseSize.x, size.y / baseSize.y);
            }
        }

        private void InitCurrentItem()
        {

        }
        public void RealseChildren(ItemType retainType)
        {
            GameObject retainObj = currenItem != null ? currenItem.GameObject : null;
            UIPoolView.ReleaseChildren(target, this, (go) => !((currentType == retainType) && (go == retainObj)));
        }
        public void LoadItem(ItemType type)
        {
            RealseChildren(type);
            currentType = type;
            if (UIState == EnumViewState.Shown)
            {
                switch (type)
                {
                    case ItemType.Item:
                        if (currenItem == null || !(currenItem is SimpleItem))
                        {
                            currenItem = UIPoolView.CreateItem<SimpleItem>(this, target);
                            InitCurrentItem();
                        }
                        break;
                    case ItemType.Pet:
                        if (currenItem == null || !(currenItem is RewardPetItem))
                        {
                            currenItem = UIPoolView.CreateItem<RewardPetItem>(this, target);
                            InitCurrentItem();
                        }
                        break;
                    case ItemType.PetDebris:
                        if (currenItem == null || !(currenItem is PetPetDebrisItem))
                        {
                            currenItem = UIPoolView.CreateItem<PetPetDebrisItem>(this, target);
                            InitCurrentItem();
                        }
                        break;
                    case ItemType.Rune:
                        if (currenItem == null || !(currenItem is SimpleRuneItem))
                        {
                            currenItem = UIPoolView.CreateItem<SimpleRuneItem>(this, target);
                            InitCurrentItem();
                        }
                        break;
                    //case ItemType.VoidStone:
                    //    if (currenItem == null || !(currenItem is GemstoneItem))
                    //    {
                    //        currenItem = UIPoolView.CreateItem<GemstoneItem>(this, target);
                    //        InitCurrentItem();
                    //    }
                    //    break;
                    case ItemType.PetGem:
                        if (currenItem == null || !(currenItem is SimpleGemItem))
                        {
                            currenItem = UIPoolView.CreateItem<SimpleGemItem>(this, target);
                            InitCurrentItem();
                        }
                        break;
                    case ItemType.GemInscription:
                        if (currenItem == null || !(currenItem is SimpleInscription))
                        {
                            currenItem = UIPoolView.CreateItem<SimpleInscription>(this, target);
                            InitCurrentItem();
                        }
                        break;
                }
            }
            else
            {
                currenItem = null;
            }
            if (target.childCount >= 2)
            {
                Debug.LogError("find too many item");
            }
            if (currenItem != null)
            {
                currenItem.Recovery();
                currenItem.IsShowNumber = IsShowItemNumber;
            }
        }

        private void OnClickThis()
        {
            OnClick?.Invoke();
        }

        public void SetRes(Reward reward, bool showColor = false)
        {
            var view = new RewardView(reward);
            SetRewardView(view);
        }

        public void SetRewardView(RewardView view)
        {
            rewardView = view;
            bool isShowInfo;
            if (view.Type == RewardTypeEnum.RtePetFragment)
            {
                LoadItem(ItemType.PetDebris);
                currenItem?.SetInfo(view);
                isShowInfo = IsShowDebrisInfo;
            }
            else if (view.Type == RewardTypeEnum.RtePet)
            {
                var petConfig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(view.Id);
                if (petConfig != null)
                {
                    PetInfo petInfo = new PetInfo(petConfig, view.Quality);
                    if ((view.ExtraParameter != null) && (view.ExtraParameter is IPetDisplay petDisplay))
                    {
                        petInfo.petProto.PetLvl = petDisplay.Level;
                        petInfo.petProto.PetRarity = petDisplay.Rarity;
                        petInfo.petProto.EvolveLv = petDisplay.EvolveLv;
                    }
                    else
                    {
                        view.ExtraParameter = petInfo;
                    }
                    LoadItem(ItemType.Pet);
                    currenItem?.SetInfo(rewardView);
                }
                isShowInfo = IsShowPetInfo;
            }
            else if (view.Type == RewardTypeEnum.RteRune)
            {
                LoadItem(ItemType.Rune);
                currenItem?.SetInfo(view);
                isShowInfo = IsShowRuneInfo;
            }
            else if (view.Type == RewardTypeEnum.RteVoidStone)
            {
                LoadItem(ItemType.VoidStone);
                currenItem?.SetInfo(view);
                isShowInfo = IsShowItemInfo;
            }
            else if (view.Type == RewardTypeEnum.RteGem)
            {
                LoadItem(ItemType.PetGem);
                currenItem?.SetInfo(view);
                isShowInfo = IsPetGemInfo;
            }
            else if (view.Type == RewardTypeEnum.RteInscription)
            {
                LoadItem(ItemType.GemInscription);
                currenItem?.SetInfo(view);
                isShowInfo = IsPetGemInfo;
            }
            else
            {
                LoadItem(ItemType.Item);
                currenItem?.SetInfo(view);
                isShowInfo = IsShowItemInfo;
            }

            RewardViewFloatInvoker.SetRewardView(view, isShowInfo);
            SetShowRarity(IsShowRarity);
            LoadEffect();
        }
        public void SetPet(IPetDisplay petInfo)
        {
            rewardView = new RewardView(RewardTypeEnum.RtePet, petInfo.Id, 1);
            rewardView.ExtraParameter = petInfo;
            SetRewardView(rewardView);
        }
        public void SetData(RewardView data)
        {
            SetRewardView(data);
        }

        public void SetData(ExchangeItem item)
        {
            var data = item.ConvertToRewardView();
            if (data != null)
                SetData(data);
        }

        bool isGray = false;
        public void SetUIGray()
        {
            isGray = true;
            currenItem?.SetUIGray();
        }

        public void Recovery()
        {
            isGray = false;
            currenItem?.Recovery();
            if (UseEffectByQuality > 0)
            {
                LoadEffect();
            }
        }

        public void SetNumber(long number)
        {
            currenItem?.SetNumber(number);
        }

        public void PoolSetData(RewardView data)
        {
            SetRewardView(data);
        }
        public void PoolSetData(List<int> data)
        {
            SetRewardView(new RewardView(data));
        }

        public void RemoveAllLisener()
        {
            //currenItem?.RemoveAllLisener();
        }
        public void RecoveryCommItem()
        {
            switch (currentType)
            {
                default:
                    if (rewardView != null)
                    {
                        SetRewardView(rewardView);
                    }
                    break;
            }
            if (isGray)
            {
                SetUIGray();
            }
            else
            {
                Recovery();
            }
        }
        protected override void OnShow()
        {
            RecoveryCommItem();
        }
        protected override void OnHide()
        {
            HardReleaseItems();
        }
        public void CloesEffect()
        {
            UseEffectByQuality = -1;
            TryDestroyEffect();
        }
        public void OpenEffectByActivity()
        {
            OpenEffect(GameDocument.Instance.ActivityManager.Showeffectminquality);
        }
        public void OpenEffect(int quality = 5)
        {
            UseEffectByQuality = quality;
            LoadEffect();
        }
        public void LoadEffect()
        {
            if (UseEffectByQuality <= 0)
                return;
            switch (currentType)
            {
                case ItemType.Item:
                case ItemType.PetDebris:
                case ItemType.Rune:
                case ItemType.VoidStone:
                case ItemType.PetGem:
                case ItemType.GemInscription:
                    if (rewardView != null)
                    {
                        LoadEffectByQuality(rewardView.Quality);
                    }
                    break;
                case ItemType.Pet:
                    LoadEffectByQuality(rewardView.Quality.GetRarityInfo().Index);
                    break;
            }
        }
        int currentQuality;
        public void LoadEffectByQuality(int quality)
        {
            if (uIEffectObject != null && currentQuality == quality) //去重
                return;
            currentQuality = quality;
            TryDestroyEffect();
            if (quality < UseEffectByQuality)
                return;
            switch (quality)
            {
                case 3:
                case 4:
                    uIEffectObject = CreateUIEffect(UIEffectloader.ui_eff_blue, effect.transform);
                    break;
                case 5:
                case 6:
                    uIEffectObject = CreateUIEffect(UIEffectloader.ui_eff_purple, effect.transform);
                    break;
                case 7:
                case 8:
                    uIEffectObject = CreateUIEffect(UIEffectloader.ui_eff_orange_huodong, effect.transform);
                    break;
                case 9:
                case 10:
                    uIEffectObject = CreateUIEffect(UIEffectloader.ui_eff_red, effect.transform);
                    break;
            }
        }
        public void TryDestroyEffect()
        {
            if (uIEffectObject != null)
            {
                ReleaseUIEffect(uIEffectObject);
                uIEffectObject = null;
            }
        }
        public void HardReleaseItems()
        {
            RemoveAllLisener();
            currenItem = null;
            UIPoolView.ReleaseChildren(target, this);
            TryDestroyEffect();
        }
        public void SetInfo(object data)
        {
            SetRewardView((RewardView)data);
        }

        public void PoolSetData(Reward data)
        {
            SetRes(data);
        }
        /// <summary>
        /// 是否启动点击
        /// </summary>
        /// <param name="enable"></param>
        public void EnableClick(bool enable)
        {
            RewardViewFloatInvoker.gameObject.SetActive(enable);
        }

        public void SetShowRarity(bool isShow)
        {
            currenItem?.SetShowRarity(isShow);
        }
        //public void SolftReleaseItems()
        //{
        //    if (UIPool.Pool.CanReleaseCommItem())
        //    {
        //        RemoveAllLisener();
        //        currenItem = null;
        //        SimpleItem = null;
        //        PetPetDebrisItem = null;
        //        RewardPetItem = null;
        //        UIPool.Pool.ReleaseChildren(target, this);
        //    }
        //}
    }
}

