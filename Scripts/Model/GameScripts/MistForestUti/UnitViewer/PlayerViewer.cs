using ETModel;
using ETModel.Proto;
using Excel;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using static GameClass.MistUnit;

namespace GameClass
{
    public class PlayerViewer : UnitViewer
    {
        public Transform TowardNode;
        public SpriteRenderer HeadRender;
        public SpriteRenderer BorderRenderer;
        public TextMesh RankValue;
        public GameObject SelfFlag;
        private GameObject _clickEffectGo;
        private Rigidbody2D _rigidbody;

        public PlayerUnit PlayerDataContext { get { return DataContext as PlayerUnit; } }
        BattlePlayerInfo m_playerInfo;

        private bool _isShowProtectedEffect;
        private bool _flashFlag;

        GameObject battlingFlag;

        public BattlePlayerInfo PlayerInfo
        {
            get { return m_playerInfo; }
            set
            {
                if (m_playerInfo != null)
                    m_playerInfo.OnDataChanged -= UpdateHead;

                m_playerInfo = value;
                m_playerInfo.OnDataChanged += UpdateHead;
                UpdateHead();
            }
        }

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            SelfFlag.SetActive(dataContext.IsLocalUnit);
            if (dataContext.IsLocalUnit)
                UnitViewer.VirtualCamera.Follow = transform;

            PlayerDataContext.OnPickedTreasureBag += PlayerDataContext_OnPickedTreasureBag;
            PlayerDataContext.InCobWebStateChanged += DataContext_InCobWebStateChanged;
            DataContext.OnPropertyChangedEvent += OnPropertyChange;
            RefreshProtectedEffect();
            CheckOpenAreaBox(false);
            AddRigidbody();
        }

        protected override void OnDispose()
        {
            PlayerDataContext.OnPickedTreasureBag -= PlayerDataContext_OnPickedTreasureBag;
            PlayerDataContext.InCobWebStateChanged -= DataContext_InCobWebStateChanged;
            DataContext.OnPropertyChangedEvent -= OnPropertyChange;
            if (m_playerInfo != null)
                m_playerInfo.OnDataChanged -= UpdateHead;
            DisposeCobEffect();
            DisposeBattleFlag();
            DisposeClickEffect();
            RemoveRigidbody();
        }

        protected override void OnUpdate()
        {
            if (PlayerDataContext.IsLocalPlayer)
            {
#if UNITY_EDITOR
                _keyboradControl();
#endif
                _mouseControl();
            }

            UpdateToward();
            UpdateProtectedEffect();
            UpdateBattleFlag();
        }

        private void AddRigidbody()
        {
            if (DataContext.IsLocalUnit)
            {
                _rigidbody = gameObject.AddComponent<Rigidbody2D>();
                _rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
                Collider.isTrigger = true;
            }
            else
            {
                RemoveRigidbody();
            }
        }

        private void RemoveRigidbody()
        {
            if (_rigidbody != null)
            {
                Destroy(_rigidbody);
                _rigidbody = null;
            }
            Collider.isTrigger = false;
        }

        private void CheckOpenAreaBox(bool isErrorTip)
        {
            var boxUnitId = PlayerDataContext.OpeningAreaBoxId;
            if (PlayerDataContext.IsLocalPlayer && boxUnitId > 0)
            {
                var boxUnit = MistBattleEnvironment.Instance.GetUnitById(boxUnitId) as SelfChooseBoxUnit;
                if (boxUnit != null)
                {
                    EventManager.Dispatch(EventId.OnMistOpenAreaBox, boxUnit);
                }
                else
                {
                    MistBattleEnvironment.Instance.EventInvoker.ClearOpeningAreaBoxId(boxUnitId);
                    if (isErrorTip)
                        MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.CollectFailedBecauseOfUnitDead);
                }
            }
        }


        private void UpdateHead()
        {
            if (m_playerInfo != null)
            {
                var config = MistBattleEnvironment.ExcelGetter.GetExcelData<Head>()["id"][m_playerInfo.AvatorId];
                if (config != null)
                {
                    MistBattleEnvironment.SetSpriteRender(HeadRender, config.icon);
                    handleAtlasSpriteHeadCircleShader();
                }
                var avatarConf = MistBattleEnvironment.ExcelGetter.GetExcelData<HeadBorder>()["id"][m_playerInfo.AvatorBorderId];
                if (avatarConf != null)
                {
                    if (avatarConf != null && !string.IsNullOrEmpty(avatarConf.showarenarankres) && m_playerInfo.AvatarRankIndex != 0)
                    {
                        RankValue.gameObject.SetActive(true);
                        MistBattleEnvironment.SetSpriteRender(BorderRenderer, avatarConf.showarenarankres);
                        RankValue.text = m_playerInfo.AvatarRankIndex.ToString();
                    }
                    else
                    {
                        RankValue.gameObject.SetActive(false);
                        MistBattleEnvironment.SetSpriteRender(BorderRenderer, avatarConf != null ? avatarConf.borderres : null);
                    }
                }
            }
        }

        void handleAtlasSpriteHeadCircleShader()
        {
            var sprite = HeadRender.sprite;
            var material = HeadRender.material;
            var w = sprite.texture.width;
            var h = sprite.texture.height;
            var sx = sprite.textureRect.x * 1.0f / w;
            var sy = sprite.textureRect.y * 1.0f / h;
            var wr = sprite.textureRect.width / w;
            var hr = sprite.textureRect.height / h;
            var wr_2 = wr / 2;
            var hr_2 = hr / 2;
            material.SetFloat("_CenterX", sx + wr_2);
            material.SetFloat("_CenterY", sy + hr_2);
            material.SetFloat("_Width", wr_2);
            material.SetFloat("_Height", hr_2);
            material.SetFloat("_LengthRate", 0.21f * 4);//magic number,我也没搞懂
        }

        private async void PlayerDataContext_OnPickedTreasureBag(string effectName)
        {
            if (this == null) return;

            if (string.IsNullOrWhiteSpace(effectName)) return;

            var effect = MistBattleEnvironment.MistEffectGetter.Invoke(effectName);
            effect.transform.SetParent(VisualRoot.transform);
            effect.transform.localPosition = Vector3.zero;
            effect.transform.localScale = Vector3.one;

            await 1f;

            MistBattleEnvironment.EffectReleaser.Invoke(effect);
        }


        private void OnPropertyChange(MistUnitPropTypeEnum prop, long oldValue, long newValue)
        {
            switch (prop)
            {
                case MistUnitPropTypeEnum.MuptIsBornProtected:
                    RefreshProtectedEffect();
                    break;
                case MistUnitPropTypeEnum.MuptOpeningAreaBoxId:
                    CheckOpenAreaBox(true);
                    break;
            }
        }

        private void RefreshProtectedEffect()
        {
            if (DataContext.IsProtected)
            {
                _isShowProtectedEffect = true;
            }
            else
            {
                _isShowProtectedEffect = false;
                VisualRoot.localPosition = Vector3.zero;
            }
        }

        private GameObject cobEffect;
        private void DataContext_InCobWebStateChanged()
        {
            if (PlayerDataContext.InCobWeb && cobEffect == null)
            {
                cobEffect = MistBattleEnvironment.MistEffectGetter.Invoke("mist_zhuwang_01");
                cobEffect.transform.SetParent(VisualRoot.transform);
                cobEffect.transform.localPosition = Vector3.zero;
                cobEffect.transform.localScale = Vector3.one;
            }
            else if (!PlayerDataContext.InCobWeb)
            {
                DisposeCobEffect();
            }
        }

        private void DisposeCobEffect()
        {
            if (cobEffect != null)
            {
                MistBattleEnvironment.EffectReleaser.Invoke(cobEffect);
                cobEffect = null;
            }
        }


        private void UpdateToward()
        {
            if (PlayerDataContext != null)
            {
                //处理朝向显示
                var temp = TowardNode.eulerAngles;
                temp.z = Vector2.SignedAngle(Vector2.down, PlayerDataContext.Toward);
                TowardNode.eulerAngles = temp;
            }
        }

        private void UpdateProtectedEffect()
        {
            if (_isShowProtectedEffect)
            {
                if (Time.frameCount % 3 == 0)
                {
                    _flashFlag = !_flashFlag;
                    //用移动坐标的方式实现隐藏和显示,避免调用SetActive增加性能开销
                    if (_flashFlag)
                        VisualRoot.localPosition = MistUnit.HalfMapSize * 2;
                    else
                        VisualRoot.localPosition = Vector3.zero;
                }
            }
        }

        private void UpdateBattleFlag()
        {
            bool isShow = IsNeedShowBattleFlag;
            //管理"VS"标志
            if (battlingFlag == null && isShow)
            {
                battlingFlag = GameObject.Instantiate(BattlingFlagTemplate, VisualRoot);
            }
            else if (battlingFlag != null && !isShow)
            {
                Destroy(battlingFlag);
                battlingFlag = null;
            }

            if (battlingFlag != null)
            {
                switch (DataContext.BattlingSide)
                {
                    case BattleSide.Center:
                        battlingFlag.transform.localPosition = new Vector3(0, 0.5f, -1f);
                        break;
                    case BattleSide.Left:
                        battlingFlag.transform.localPosition = new Vector3(0.5f, 0, -1f);
                        break;
                    case BattleSide.Right:
                        battlingFlag.transform.localPosition = new Vector3(-0.5f, 0, -1f);
                        break;
                }
            }
        }

        private bool IsNeedShowBattleFlag => DataContext.IsBattling
            && (DataContext.BattlingTarget == null || DataContext.BattlingTarget.UnitType != MistUnitTypeEnum.MutPlayer || DataContext.BattlingSide == BattleSide.Left);

        private void DisposeBattleFlag()
        {
            if (battlingFlag != null)
            {
                Destroy(battlingFlag);
                battlingFlag = null;
            }
        }


        void _keyboradControl()
        {
            if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MovePad)
            {
                Vector2 direct = Vector2.zero;
                if (Input.GetKey(KeyCode.W))
                {
                    direct.y += 1;
                }
                if (Input.GetKey(KeyCode.A))
                {
                    direct.x -= 1;
                }
                if (Input.GetKey(KeyCode.S))
                {
                    direct.y -= 1;
                }
                if (Input.GetKey(KeyCode.D))
                {
                    direct.x += 1;
                }
                PlayerDataContext.SetToward(direct);
            }
        }

        #region 鼠标控制移动
        void _mouseControl()
        {
            if (MistBattleEnvironment.MoveControlType != MistMoveControlEnum.MovePad)
            {
                bool clickOrTouch = IsClickOrTouch();
                if (clickOrTouch)
                {
                    Vector3 clickPos = GetClickPos();
                    //防止点ui穿透 pc上
                    if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                        return;
                    Vector2 targetPos = MistBattleEnvironment.MistCamera.ScreenToWorldPoint(clickPos);
                    ShowClickEffect(targetPos);

                    if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MouseLine)
                    {
                        PlayerDataContext.PathToByLine(targetPos);
                    }
                    else if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MouseAStar)
                    {
                        PlayerDataContext.PathToByAStar(targetPos);
                    }
                }
            }
        }

        Vector3 GetClickPos()
        {
#if _DEBUG || UNITY_EDITOR
            return Input.mousePosition;
#else
            return Input.GetTouch(0).position;
#endif
        }

        bool isPointUI = false;
        private bool IsClickOrTouch()
        {
#if _DEBUG ||UNITY_EDITOR
            return Input.GetMouseButtonUp(0);
#else
            if (Input.touchCount > 0)
            {
                if(Input.GetTouch(0).phase == TouchPhase.Began)
                {
                    isPointUI = UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId);

                    if (isPointUI)
                    {
                        return false;
                    }
                }
                else if (Input.GetTouch(0).phase == TouchPhase.Ended)
                {
                    return !isPointUI;
                }
            }
            return false;
#endif
        }
        #endregion

        #region 点击特效
        private void ShowClickEffect(Vector3 position)
        {
            StopAllCoroutines();
            if (_clickEffectGo == null)
            {
                _clickEffectGo = MistBattleEnvironment.MistEffectGetter("mist_new_jiantou");
                _clickEffectGo.transform.SetParent(Root.parent);
                _clickEffectGo.transform.localScale = Vector3.one;
            }
            _clickEffectGo.transform.position = position;
            StartCoroutine(ShowClickEffectCoroutine());
        }

        private IEnumerator ShowClickEffectCoroutine()
        {
            _clickEffectGo.SetActive(false);
            _clickEffectGo.SetActive(true);
            yield return new WaitForSeconds(1f);
            _clickEffectGo.SetActive(false);
        }

        private void DisposeClickEffect()
        {
            StopAllCoroutines();
            if (_clickEffectGo != null)
            {
                MistBattleEnvironment.EffectReleaser(_clickEffectGo);
                _clickEffectGo = null;
            }
        }
        #endregion


        #region 宝珠收集
        //private CollectingContainer _container;
        //private CollectingContainer Container
        //{
        //    get
        //    {
        //        if (_container == null)
        //        {
        //            var prefab = Game.Scene.GetComponent<ResourcesComponent>().GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_MAP, "CollectingContainer") as GameObject;
        //            _container = GameObject.Instantiate(prefab, VisualRoot).GetComponent<CollectingContainer>();
        //            _container.transform.localPosition = Vector3.zero;
        //            _container.transform.localScale = Vector3.one;
        //        }
        //        return _container;
        //    }
        //}

        //private void RefreshCollectionCount()
        //{
        //    var count = PlayerDataContext.JewelryCount;
        //    if (count > 0 || _container != null)
        //    {
        //        Container.SetNum(count);
        //        if (PlayerDataContext.IsLocalPlayer)
        //        {
        //            EventManager.Dispatch(EventId.OnMistJewelryCountChange);
        //        }
        //    }
        //}
        #endregion
    }
}
