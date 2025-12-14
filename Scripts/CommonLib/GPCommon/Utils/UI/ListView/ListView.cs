using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GPCommon
{
    public class ListView : MonoBehaviour
    {
        protected class VirtualItem
        {
            private static readonly string VirtualizeMessage = "Virtualize";

            public Vector3 LocalPosition;
            public BaseListViewItem ListViewItem;
            public int Index;
            public Transform Parent;
            public Action<BaseListViewItem, int> OnUpdate;
            public GameObjectPool Pool;
            public GameObject CurContent;
            public bool IsRealized;

            public Vector3 Position => LocalPosition + Parent.transform.localPosition;

            public bool Realize()
            {
                if (IsRealized)
                    return false;

                // Create content
                CurContent = Pool.Get(ListViewItem.gameObject, Parent);
                CurContent.transform.localPosition = LocalPosition;

                Update();

                IsRealized = true;

                return true;
            }

            public bool Virtualize()
            {
                if (!IsRealized || CurContent == null)
                {
                    return false;
                }

                CurContent.SendMessage(VirtualizeMessage, SendMessageOptions.DontRequireReceiver);

                Pool.Release(CurContent);

                CurContent = null;
                IsRealized = false;

                return true;
            }

            public void Update()
            {
                OnUpdate?.Invoke(CurContent.GetComponent<BaseListViewItem>(), Index);
            }
        }

        public bool EnableDebug;
        public BaseListViewItem ListViewItem;
        public bool ResetPositionOnEnable = true;
        public float MaxSpeed = 100f;

        public Transform Root;
        private GameObjectPool _pool;
        private ResizableList<VirtualItem> _virtualItems;
        private Action<BaseListViewItem, int> _internalItemUpdate;

        private bool _inited;

        public int ContentHeight
        {
            get
            {
                if (_virtualItems == null || ListViewItem == null)
                    return 0;

                var lineCount = Mathf.CeilToInt(_virtualItems.Count / ListViewItem.LineCount);
                return lineCount * ListViewItem.ItemHeight;
            }
        }

        public bool IsAtFirstIndex => DataCount == 0 || RangeStart == 0;
        public bool IsAtLastIndex => DataCount == 0 || RangeEnd == DataCount - 1;

        public int DataCount => _virtualItems == null ? 0 : _virtualItems.Count;

        private void OnEnable()
        {
            if (ResetPositionOnEnable && _inited)
            {
                ScrollPercent = 0;
            }
        }

        [ContextMenu("SortChildren")]
        public void SortChildren()
        {
            for (var i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                child.localPosition = GetItemLocalPosition(ListViewItem, i);
            }
        }

        public void UpdateList<T>(List<T> list)
        {
            Init();

            var t = list ?? new List<T>();

            _virtualItems.Resize(t.Count);

            _internalItemUpdate = (item, index) => { item.SetData(t[index], this); };

            InitScrolling();
        }

        public void UpdateList<TItem, TItemView>(List<TItem> list, Action<TItem, TItemView> onItemUpdated)
            where TItemView : BaseListViewItem
        {
            Init();

            var t = list ?? new List<TItem>();

            _virtualItems.Resize(t.Count);

            _internalItemUpdate = (item, index) =>
            {
                var data = t[index];
                item.SetData(data, this);
                onItemUpdated(data, item as TItemView);
            };

            InitScrolling();
        }

        public void UpdateList()
        {
            if (!_inited)
                return;

            _virtualItems.ForEach(x =>
            {
                if (x.IsRealized)
                    x.Update();
            });
        }

        protected virtual void Init()
        {
            if (_inited)
                return;

            // Create root for scrolling
            if (Root == null)
            {
                Root = new GameObject("Root").transform;
                Root.SetParent(transform, false);
            }

            // Create object pool in root
            _pool = GameObjectPool.CreateSetScalePool("Pool", Root);

            _pool.ReleaseAllChildren(transform, ListViewItem.gameObject, (go) => go != Root.gameObject && go != ListViewItem.gameObject);

            // Init virtual item record
            _virtualItems = new ResizableList<VirtualItem>(() =>
            {
                var item = new VirtualItem
                {
                    ListViewItem = ListViewItem,
                    Index = _virtualItems.Count,
                    Parent = Root,
                    OnUpdate = OnItemUpdate,
                    Pool = _pool
                };

                item.LocalPosition = GetItemLocalPosition(ListViewItem, item.Index);
                return item;
            }, VisualizeItem);

            _inited = true;
        }

        private void OnItemUpdate(BaseListViewItem item, int index)
        {
            _internalItemUpdate?.Invoke(item, index);
        }

        protected virtual Vector3 GetItemLocalPosition(BaseListViewItem listViewItem, int index)
        {
            var posX = (index % listViewItem.LineCount) * listViewItem.ItemWidth;
            var posY = -(index / listViewItem.LineCount) * listViewItem.ItemHeight;

            return new Vector3(posX, posY, 0);
        }

        #region Scrolling Input

        [Tooltip("Public for debugging")] public int RangeStart;

        [Tooltip("Public for debugging")] public int RangeEnd;

        public float MaxRootPosY;
        public float MinRootPosY;
        private float _velocity;

        public float RootPosY
        {
            get
            {
                if(!_inited){
                    return 0;
                }
                if(Root == null){
                    return 0;
                }
                return  Root.transform.localPosition.y ;
            }
            set
            {
                var localPosition = Root.transform.localPosition;
                localPosition.y = value;
                Root.transform.localPosition = localPosition;
            }
        }

        public void OnScroll(float deltaY)
        {
            if (!_inited)
            {
                UnityEngine.Debug.LogWarning("ListView haven't updated list yet");
                return;
            }

            _velocity = deltaY;
        }

        private void InitScrolling()
        {
            // Figure out max and min root postion
            MinRootPosY = 0f;

            if (_virtualItems.Count != 0)
            {
                var lastItem = _virtualItems.Last();
                var lastItemEndY = lastItem.LocalPosition.y - lastItem.ListViewItem.ItemHeight;
                MaxRootPosY = Mathf.Max(0, GetClipEndY(GetClipRect()) - lastItemEndY);
            }
            else
            {
                MaxRootPosY = 0f;
            }

            // Clamp root position between max and min position
            RootPosY = Mathf.Clamp(RootPosY, MinRootPosY, MaxRootPosY);

            // Test what item should display
            RefreshAllItems();
        }

        public float ScrollPercent
        {
            get { return Mathf.InverseLerp(MinRootPosY, MaxRootPosY, RootPosY); }
            set
            {
                RootPosY = Mathf.Lerp(MinRootPosY, MaxRootPosY, value);
                RefreshAllItems();
            }
        }


        private void RefreshAllItems()
        {
            var realizingStarted = false;
            RangeStart = 0;
            RangeEnd = 0;

            // Go through all virtual items
            for (var i = 0; i < _virtualItems.Count; i++)
            {
                var item = _virtualItems[i];

                if (ShouldRealize(item))
                {
                    // Figure out range start and end index
                    if (!realizingStarted)
                    {
                        RangeStart = i;
                        realizingStarted = true;
                    }

                    RangeEnd = i;

                    if (item.IsRealized)
                        item.Update();
                    else
                        RealizeItem(item);
                }
                else
                {
                    VisualizeItem(item);
                }
            }
        }

        private void OnForwardScrolling()
        {
            RangeStartVisualizeTest();
            RangeEndRealizeTest();
        }

        private void RangeStartVisualizeTest()
        {
            if (RangeStart >= _virtualItems.Count - 1 || RangeStart >= RangeEnd) return;

            var item = _virtualItems[RangeStart];
            if (!ShouldRealize(item))
            {
                VisualizeItem(item);

                RangeStart += 1;
                RangeStartVisualizeTest();
            }
        }

        private void RangeEndRealizeTest()
        {
            if (RangeEnd >= _virtualItems.Count - 1) return;

            var item = _virtualItems[RangeEnd + 1];
            if (ShouldRealize(item))
            {
                RealizeItem(item);

                RangeEnd += 1;
                RangeEndRealizeTest();
            }
        }

        private void OnBackwardScrolling()
        {
            RangeEndVisualizeTest();
            RangeStartRealizeTest();
        }

        private void RangeEndVisualizeTest()
        {
            if (RangeEnd <= RangeStart) return;

            var item = _virtualItems[RangeEnd];
            if (!ShouldRealize(item))
            {
                VisualizeItem(item);

                RangeEnd -= 1;
                RangeEndVisualizeTest();
            }
        }

        private void RangeStartRealizeTest()
        {
            if (RangeStart <= 0) return;

            var item = _virtualItems[RangeStart - 1];
            if (ShouldRealize(item))
            {
                RealizeItem(item);

                RangeStart -= 1;
                RangeStartRealizeTest();
            }
        }

        private void RealizeItem(VirtualItem item)
        {
            if (item.IsRealized) return;

            item.Realize();
        }

        private void VisualizeItem(VirtualItem item)
        {
            if (!item.IsRealized) return;

            item.Virtualize();
        }

        private float _dirtyY;
        private bool _isDirty;

        void Update()
        {
            if (!_inited) return;

            _dirtyY = RootPosY;
            _isDirty = false;

            var absV = Math.Abs(_velocity) ;
            if (absV > 0.03f)
            {
                _dirtyY += _velocity;

                // Velocity attenuation
                _velocity *= 0.8f;

                var minV  = Mathf.Sign(_velocity) *  Mathf.Min(Mathf.Abs(_velocity),MaxSpeed);
                _velocity = minV;

                _isDirty = true;
            }

            // Clamp root position between max and min smoothly
            if (_dirtyY < MinRootPosY)
            {
                _dirtyY = Mathf.Lerp(_dirtyY, MinRootPosY, 0.1f);

                if (MinRootPosY - _dirtyY < 0.03f)
                    _dirtyY = MinRootPosY;

                _isDirty = true;
            }
            else if (_dirtyY > MaxRootPosY)
            {
                _dirtyY = Mathf.Lerp(MaxRootPosY, _dirtyY, 0.9f);

                if (Math.Abs(_dirtyY - MaxRootPosY) < 0.03f)
                    _dirtyY = MaxRootPosY;

                _isDirty = true;
            }

            if (_isDirty)
            {
                // Detect scrolling direction
                var isForward = RootPosY - _dirtyY < 0;

                RootPosY = _dirtyY;

                if (isForward)
                    OnForwardScrolling();
                else
                    OnBackwardScrolling();
            }
        }

        private bool ShouldRealize(VirtualItem item)
        {
            var itemStartY = item.Position.y;
            var itemEndY = item.Position.y - item.ListViewItem.ItemHeight;
            var rect = GetClipRect();
            var clipStart = GetClipStartY(rect);
            var clipEndY = GetClipEndY(rect);

            bool result;
            if (clipEndY > itemStartY || clipStart < itemEndY)
            {
                result = false;
            }
            else
            {
                result = true;
            }

            if (EnableDebug)
            {
                UnityEngine.Debug.Log(" ShouldRealize ->" +
                                      " name: " + item.ListViewItem.gameObject.name +
                                      " index: " + item.Index +
                                      " itemStartY: " + itemStartY +
                                      " itemEndY: " + itemEndY +
                                      " clipStart: " + clipStart +
                                      " clipEndY: " + clipEndY +
                                      " result: " + result);
            }

            return result;
        }

        #endregion


        protected virtual Rect GetClipRect()
        {
            throw new NotImplementedException();
        }

        private float GetClipEndY(Rect rect)
        {
            return rect.y - rect.height / 2 - rect.center.y;
        }

        private float GetClipStartY(Rect rect)
        {
            return rect.y + rect.height / 2 - rect.center.y;
        }
    }
}