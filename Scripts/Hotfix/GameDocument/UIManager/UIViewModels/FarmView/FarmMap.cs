using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System.Linq;

namespace ETHotfix
{
    public class FarmMap : UIControllerBase
    {
        [UIFieldInit("MineNode")]
        public UnityEngine.GameObject MineNode;
        [UIFieldInit("viewPortFix")]
        public UnityEngine.GameObject viewPortFix;
        [UIFieldInit("ContentBg")]
        public SimpleRaycast ContentBg;
        [UIFieldInit("MapNode")]
        public UnityEngine.UI.ScrollRect MapNode_ScrollRect;
        [UIFieldInit("MapNode")]
        public ForceStretch MapNode_ForceStretch;

        private FarmManager manager => GameDocument.Instance.FarmManager;

        private List<Transform> m_minePosInfo = new List<Transform>();
        private RectTransform mapRect;
        private RectTransform viewPortRectTrans;
        private Dictionary<Transform, FarmMineObject> m_containShowPos = new Dictionary<Transform, FarmMineObject>();
        private GameObjectPool m_mineObjectPool;
        private GameObject mineObjectTemplate;
        private string abName;

        private bool isInit = false;
        protected override void OnAwake()
        {
            mapRect = MapNode_ForceStretch.transform as RectTransform;
            viewPortRectTrans = viewPortFix.transform as RectTransform;
            //注册界面矿区位置节点
            for (int i = 0; i < MineNode.transform.childCount; i++)
            {
                var trans = MineNode.transform.GetChild(i);
                m_minePosInfo.Add(trans);
            }
            m_mineObjectPool = GameObjectPool.CreateSetScalePool("MineobjectPool", gameObject.transform);
            var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(FarmMineObject));
            abName = abInfo.UIControllerAssetBundleName;
            var prefabName = abInfo.UIControllerAssetName;
            GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
            mineObjectTemplate = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            MapNode_ScrollRect.onValueChanged.AddListener(OnScrollMoving);
            manager.action_OneMine += OnUpdateMine;
            manager.action_Steals += OnSteals;
        }

        private void OnScrollMoving(Vector2 _pos)
        {
            if (isInit)
            {
                UpdateMineNodeUI();
            }
        }

        public void InitMapUI()
        {
            UpdateMineNodeUI();
            isInit = true;
        }

        private void UpdateMineNodeUI()
        {
            for (int i = 0; i < m_minePosInfo.Count; i++)
            {
                if (i >= manager.MineList.Count)
                {
                    //目前界面上有91个点，但是矿只规划了90个，所以i会超出
                    break;
                }
                var pos = m_minePosInfo[i];
                if (MonoCommonTools.IsContain(viewPortRectTrans, pos))
                {
                    var minelist = manager.MineList;
                    if (!m_containShowPos.ContainsKey(pos))
                    {
                        var mineGo = m_mineObjectPool.Get(mineObjectTemplate, pos);
                        mineGo.transform.localPosition = Vector3.zero;
                        var mine = AddMissingController<FarmMineObject>(mineGo);
                        mine.SetData(minelist[i]);        //????
                        m_containShowPos.Add(pos, mine);
                    }
                    else
                    {
                        if (m_containShowPos[pos].MineInfo == null)
                            m_containShowPos[pos].SetData(minelist[i]);        //????
                    }
                    pos.gameObject.SetActive(true);
                }
                else
                {
                    if (m_containShowPos.ContainsKey(pos))
                    {
                        m_mineObjectPool.Release(m_containShowPos[pos].gameObject);
                        m_containShowPos.Remove(pos);
                    }
                    pos.gameObject.SetActive(false);
                }
            }

            OnSteals();
        }

        private void OnSteals()
        {
            //这里先判断显示的矿中是否有5个可以偷取，如果没有的话这里计算并通过action处理
            CheckStealNum(manager.ShowStealMaxNum);
        }

        private void CheckStealNum(int allnum)
        {
            List<FarmUIStealInfo> UIStealList = new List<FarmUIStealInfo>();
            int shownum = 0;
            foreach (var item in m_containShowPos)
            {
                if (manager.CanSteal(item.Value.MineInfo.Idx))
                {
                    ++shownum;
                    if(shownum >= allnum)
                    {
                        manager.action_UISteal?.Invoke(UIStealList);
                        return;
                    }
                }
            }
            int neednum = allnum - shownum;
            //临时的可偷取的位置和数据字典
            List<FarmUIStealInfo> templist = new List<FarmUIStealInfo>();
            //需要由近及远的找出位置信息
            for (int i = 0; i < m_minePosInfo.Count; i++)
            {
                if(i >= manager.MineList.Count)
                {
                    //目前界面上有91个点，但是矿只规划了90个，所以i会超出
                    break;
                }
                if (m_containShowPos.ContainsKey(m_minePosInfo[i]))
                {
                    continue;
                }
                var info = manager.MineDic[manager.MinePosIdxDic[i]];
                if (manager.CanSteal(info.Idx))
                {
                    templist.Add(new FarmUIStealInfo(info.Idx, viewPortRectTrans.InverseTransformPoint(m_minePosInfo[i].position)));
                }
            }
            //排序
            templist = templist.OrderBy(s =>
            {
                float f = Vector3.Distance(viewPortRectTrans.anchoredPosition3D, s.Pos);
                return -f;
            }).ToList();
            //templist.Sort((a, b) =>
            //{
            //    float disA = Vector3.Distance(viewPortRectTrans.anchoredPosition3D, a.Pos);
            //    float disB = Vector3.Distance(viewPortRectTrans.anchoredPosition3D, b.Pos);
            //    return disA.CompareTo(disB);
            //});
            for (int i = 0; i < templist.Count; i++)
            {
                //有可能总的能偷取数量都不够，但是有多的这里就排除掉了
                if (i < neednum)
                {
                    UIStealList.Add(templist[i]);
                }
                else
                {
                    break;
                }
            }
            manager.action_UISteal?.Invoke(UIStealList);
        }

        public async ETTask SetViewportTarget(int idx, bool smooth = false)
        {
            var contentRect = ContentBg.transform as RectTransform;
            var targetPos = (m_minePosInfo[manager.MineIdxPosDic[idx]] as RectTransform).anchoredPosition;
            var contentEndPosition = new Vector2(mapRect.rect.width / 2, mapRect.rect.height / 2) - targetPos;
            if (!smooth)
                contentRect.anchoredPosition = contentEndPosition;
            else
                ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    contentEndPosition,
                    0.2f
                    );

            await 0.2f;
        }

        private void OnUpdateMine(int idx)
        {
            foreach (var item in m_containShowPos)
            {
                if(item.Value.MineInfo.Idx == idx)
                {
                    item.Value.UpdateMine();
                    break;
                }
            }
        }

        protected override void OnDispose()
        {
            m_mineObjectPool.ClearAll();
            mineObjectTemplate = null;
            GameDocument.Instance.UIManager.ResourcesComponent.UnloadBundle(abName);
            manager.action_OneMine -= OnUpdateMine;
            manager.action_Steals -= OnSteals;
        }
    }
}
