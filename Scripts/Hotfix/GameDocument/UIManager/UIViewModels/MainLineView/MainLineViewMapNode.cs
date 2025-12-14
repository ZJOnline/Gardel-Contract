using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using DG.Tweening;
using System.Linq;
using Excel;
using ETHotfix.GameManager;
using System;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class MianlineAnim
    {
        public static object EndFlag = "endFlag";

        private List<IEnumerator> enumerators;

        public MianlineAnim(List<IEnumerator> ietor)
        {
            enumerators = ietor;
        }

        public void Play(UIObject ooo)
        {
            foreach (var itor in enumerators)
                ooo.StartCoroutine(itor);
        }

        public bool IsComplete
        {
            get
            {
                foreach (var itor in enumerators)
                {
                    if (itor.Current != MianlineAnim.EndFlag)
                        return false;
                }
                return true;
            }
        }
    }

    public class MainLineViewMapNode : UIControllerBase
    {
        [UIFieldInit("Point")]
        public List<Transform> Points;

        [UIFieldInit("MapImage")]
        public RectTransform MapImage;

        [UIFieldInit("LineTf")]
        public GameObject LineTf;

        [UIFieldInit("Cloud")]
        public List<CloudEffectMiss> CloudGoList;

        [UIFieldInit("Viewport")]
        public Transform Viewport;

        [UIFieldInit("CloudNode")]
        public Transform CloudNodeTf;

        private List<int> PassWord;
        public Dictionary<int, MainLineItem> mainLineItems;

        public Dictionary<int, MainLineBoxItem> mainLineBoxItems;

        public Dictionary<int, MainLineCloud> mainlineClouds;

        private List<MainLineLineItem> linelineItems;
        private int LastPassCheckPointId;
        private int lastNode;
        private int posIndex;
        public int ChapterId;
        private List<LogicNodeInfo> LogicNodes;
        //关卡对应的节点
        //private Dictionary<int, List<MainLineItem>> mainLineItems;

        private MainLineView mainlineview;
        protected override void OnAwake()
        {
            mainlineClouds = new Dictionary<int, MainLineCloud>();
            mainLineItems = new Dictionary<int, MainLineItem>();
            mainLineBoxItems = new Dictionary<int, MainLineBoxItem>();
            PassWord = new List<int>();
            linelineItems = new List<MainLineLineItem>();
        }
        public void LogicMap(int iChapterId)
        {
            mainlineview = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            ChapterId = iChapterId;
            LogicNodes = GameDocument.Instance.MainLineManager.LogicNodesInfos[iChapterId];
            List<int> UnLockList = new List<int>();
            if (LogicNodes.Count > Points.Count)
            {
                Debug.Log("" + iChapterId + "点跟配置数量不一致:配置的逻辑点" + LogicNodes.Count + "地图点" + Points.Count);
                // return;
            }
            var UnLockAftercheckpoint = 0;
            var UnLockLogicNodes = LogicNodes.Where(s => s.staus == NodeInfoStaus.UnLock).OrderBy(s => s.LineNode.id).ToList();
            if (UnLockLogicNodes.Count > 0)
            {
                SetPos(UnLockLogicNodes[0].Pos);
                var CurUnLockNode = UnLockLogicNodes[0];
                MainLineNode MistakeConfig = null;
                if (CloudGoList != null)
                {
                    if (CurUnLockNode.CheckPoint.type == 3) //找到歧路的分路节点 分路的开始节点
                    {
                        foreach (var item in CurUnLockNode.CheckPoint.nodelist)
                        {
                            MistakeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                            if (MistakeConfig != null && MistakeConfig.afternodeid.Count > 1)
                            {
                                break;
                            }
                        }
                    }
                    foreach (var cloud in CloudGoList)
                    {
                        if (cloud.CheckPoint == CurUnLockNode.CheckPoint.id)
                        {
                            if (CurUnLockNode.CheckPoint.type == 5) //秘境
                            {
                                cloud.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.CurCheckPoint < cloud.CheckPoint);
                            }
                            else if (CurUnLockNode.CheckPoint.type == 3) //歧路判断分路的起点是否通关
                            {
                                var nodelist = CurUnLockNode.CheckPoint.nodelist;
                                for (int i = 0; i < nodelist.Count; i++)
                                {
                                    cloud.gameObject.SetActive(true);
                                    if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodelist[i]) &&
                                        MistakeConfig != null && MistakeConfig.afternodeid.Contains(nodelist[i]))
                                    {
                                        cloud.gameObject.SetActive(false);
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            cloud.gameObject.SetActive(CurUnLockNode.CheckPoint.id < cloud.CheckPoint);
                        }
                    }
                }
            }
            else
            {
                SetPos(LogicNodes.Count - 1);
                if (CloudGoList != null)
                {
                    foreach (var cloud in CloudGoList)
                    {
                        cloud.gameObject.SetActive(false);
                    }
                }

            }
            for (int i = 0; i < LogicNodes.Count; i++)
            {
                if (MonoCommonTools.IsContain(Viewport.transform as RectTransform, Points[LogicNodes[i].Pos], 1.2f, 1.2f) ||
                      LogicNodes[i].CheckPoint.id == GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint)
                {
                    //节点解锁 通关 boss节点才显示 
                    if (LogicNodes[i].isLoad || UnLockAftercheckpoint == LogicNodes[i].CheckPoint.id)
                    {
                        if (LogicNodes[i].staus == NodeInfoStaus.UnLock)
                        {//如果当前节点是解锁 记录后置节点
                            UnLockAftercheckpoint = LogicNodes[i].CheckPoint.aftercheckpoint;
                        }
                        //宝箱类型
                        if (LogicNodes[i].LineNode.nodetype == 5)
                        {
                            CreateLineBoxItem(LogicNodes[i], i, Points[i]);
                        }
                        else
                        {
                            CreateLineItem(LogicNodes[i], i, Points[i]);

                        }

                    }
                }
            }
        }

        public void UpdateShowItem()
        {
            var UnLockAftercheckpoint = 0;
            //Debug.Log((MapImage as RectTransform).anchoredPosition.ToString());
            for (int i = 0; i < LogicNodes.Count; i++)
            {
                if (MonoCommonTools.IsContain(Viewport as RectTransform, Points[LogicNodes[i].Pos], 1.2f, 1.2f) && !mainLineItems.ContainsKey(LogicNodes[i].LineNode.id) ||
                    LogicNodes[i].CheckPoint.id == GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint && !mainLineItems.ContainsKey(LogicNodes[i].LineNode.id))
                {
                    //节点解锁 通关 boss节点才显示 
                    if (LogicNodes[i].isLoad || UnLockAftercheckpoint == LogicNodes[i].CheckPoint.id)
                    {
                        if (LogicNodes[i].staus == NodeInfoStaus.UnLock)
                        {//如果当前节点是解锁 记录后置节点
                            UnLockAftercheckpoint = LogicNodes[i].CheckPoint.aftercheckpoint;
                        }
                        if (LogicNodes[i].LineNode.nodetype == 5)
                        {
                            CreateLineBoxItem(LogicNodes[i],i, Points[i]);
                        }
                        else
                        {
                            CreateLineItem(LogicNodes[i], i, Points[i]);

                        }
                        if (mainlineClouds.ContainsKey(LogicNodes[i].LineNode.id))
                        {
                            mainlineClouds[LogicNodes[i].LineNode.id].Dispose();
                            mainlineClouds.Remove(LogicNodes[i].LineNode.id);
                        }
                    }
                    else
                    {
                        if (!mainlineClouds.ContainsKey(LogicNodes[i].LineNode.id))
                        {
                            var config = GameDocument.Instance.MainLineManager.GetHotfixConfigByCheckPointId(LogicNodes[i].LineNode.id);
                            if (config != null && !string.IsNullOrEmpty(config.cloudeffect))
                            {
                                var cloud = CreateChildController<MainLineCloud>(config.cloudeffect, CloudNodeTf);
                                cloud.gameObject.transform.localPosition = Points[i].localPosition;
                                mainlineClouds.Add(LogicNodes[i].LineNode.id, cloud);
                            }

                        }
                    }
                }
            }

        }


        private void CreateLineBoxItem(LogicNodeInfo logic, int index, Transform tf)
        {
            if (!mainLineBoxItems.ContainsKey(logic.LineNode.id))
            {
                var boxItem = CreateChildController<MainLineBoxItem>(MainLineItem.AssetList.MainLineBoxItem, tf);
                mainLineBoxItems.Add(logic.LineNode.id, boxItem);
                boxItem.SetLogicNodeInfo(logic);
                boxItem.PosIndex = index;
                boxItem.OnClickAction = onClickPoint;
            }
        }

        private void CreateLineItem(LogicNodeInfo logic, int index, Transform tf)
        {
            if (!mainLineItems.ContainsKey(logic.LineNode.id))
            {
                var temp = CreateChildController<MainLineItem>(GameDocument.Instance.MainLineManager.GetNodeSpecialRes(logic.LineNode.id), tf);
                mainLineItems.Add(logic.LineNode.id, temp);
                temp.SetLogicNodeInfo(logic, mainLineItems, LineTf.transform);
                temp.PosIndex = index;
                temp.OnClickAction = onClickPoint;
            }
        }


        public void MainLineAnimManager(List<NodeItemStatus> events)
        {
            //对话
            List<IEnumerator> showDialogue = new List<IEnumerator>();
            //迷阵错误路线提示
            List<IEnumerator> mazeDialogue = new List<IEnumerator>();
            //节点通关动画
            List<IEnumerator> showPass = new List<IEnumerator>();
            //关卡通关动画
            List<IEnumerator> showPassEffect = new List<IEnumerator>();
            //通过后提示
            List<IEnumerator> showPassMess = new List<IEnumerator>();
            //线动画
            List<IEnumerator> showLine = new List<IEnumerator>();
            //解锁动画
            List<IEnumerator> showUnlock = new List<IEnumerator>();
            //解锁动画后boss播放动画
            List<IEnumerator> showBossEffect = new List<IEnumerator>();
            //boss动画后提示
            List<IEnumerator> showmessage = new List<IEnumerator>();
            //重置提示
            List<IEnumerator> backshowMessage = new List<IEnumerator>();
            List<int> UnLockList = new List<int>();
            //伪造解锁 
            List<IEnumerator> phonyUnlock = new List<IEnumerator>();
            List<IEnumerator> phonyLine = new List<IEnumerator>();
            List<IEnumerator> phonyEffect = new List<IEnumerator>();
            List<IEnumerator> secretCheckPointMessage = new List<IEnumerator>();
            //歧路跟秘境要隐藏云
            List<IEnumerator> cloudEffect = new List<IEnumerator>();
            //秘境的空白节点播放动画
            List<IEnumerator> secretCheckEffect = new List<IEnumerator>();
            bool passPozhenBoss = false;
            bool secretCheckPoint = false;
            mainlineview.readyShowFirstPay = false;
            List<NodeItemStatus> removeEvent = new List<NodeItemStatus>();
            foreach (var item in events)
            {
                var config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item.Item1);
                //宝箱节点
                if (config.nodetype == 5)
                {
                    if (mainLineBoxItems.ContainsKey(item.Item1))
                    {
                        if (item.Item2 == GameManager.NodeInfoStaus.Lock &&
                            item.Item3 == GameManager.NodeInfoStaus.UnLock)
                        {
                            UnLockList.Add(item.Item1);
                            showUnlock.Add(mainLineBoxItems[item.Item1].ShowUnLockAnim());
                        }

                        if (item.Item2 == GameManager.NodeInfoStaus.UnLock &&
                            item.Item3 == GameManager.NodeInfoStaus.Pass)
                        {
                            showPass.Add(mainLineBoxItems[item.Item1].ShowPassAnim());
                        }
                        removeEvent.Add(item);
                    }
                }
                else
                {
                    if (!mainLineItems.ContainsKey(item.Item1))
                    {
                        var tempNode = LogicNodes.FirstOrDefault(s => s.LineNode.id == item.Item1);
                        if (tempNode != null && tempNode.CheckPoint.mainlinemissionid == ChapterId)
                        {
                            var temp = CreateChildController<MainLineItem>(GameDocument.Instance.MainLineManager.GetNodeSpecialRes(tempNode.LineNode.id), Points[tempNode.Pos]);
                            mainLineItems.Add(tempNode.LineNode.id, temp);
                            temp.SetLogicNodeInfo(tempNode, mainLineItems, LineTf.transform);
                            temp.OnClickAction = onClickPoint;
                        }
                    }
                    if (mainLineItems.ContainsKey(item.Item1))
                    {
                        if (mainlineview != null && mainlineview.readyShowFirstPay == false)
                        {
                            if (GameDocument.Instance.GameConfig.islockpayment)//屏蔽充值时 首充不弹出
                            {
                                mainlineview.readyShowFirstPay = false;
                            }
                            else
                            {
                                mainlineview.readyShowFirstPay = item.Item1 == GameDocument.Instance.GameConfig.showfirstpaywhenmainlinestageclear && item.Item2 == NodeInfoStaus.UnLock && item.Item3 == NodeInfoStaus.Pass;
                            }
                        }
                        removeEvent.Add(item);
                        if (mainLineItems[item.Item1].isMistakeStart == true && item.Item3 == NodeInfoStaus.Pass)
                        {
                            var next = CloudMiss(item.Item1);
                            if (next != null)
                            {
                                cloudEffect.Add(next);//歧路差个移动到云的位置 
                            }
                        }
                        if (item.Item2 == GameManager.NodeInfoStaus.UnLock &&
                            item.Item3 == GameManager.NodeInfoStaus.Pass)
                        {
                            showDialogue.Add(mainLineItems[item.Item1].ShowPassDialogue());
                            showPass.Add(mainLineItems[item.Item1].ShowPassAnim());

                            //如果通过歧路节点 没有后置节点
                            if (mainLineItems[item.Item1].CheckPoint.type == 3 && mainLineItems[item.Item1].nodeConfig.afternodeid.Count == 0)
                            {
                                showmessage.Add(ShowMessage(GameDocument.Instance.StrLib[3020], null));//前面是死路，将返回岔路口
                                showLine.Add(mainLineItems[item.Item1].PassToPass());
                            }//破阵型的普通节点先播放通关动画 然后路线消失 然后提示
                            else if (mainLineItems[item.Item1].CheckPoint.type == 2)
                            {
                                if (mainLineItems[item.Item1].nodeConfig.nodetype == 2)//BOSS节点
                                {
                                    //showPass.Add(mainLineItems[item.Item1].PassCheckPointAnim());
                                    passPozhenBoss = true;
                                }
                                if (mainLineItems[item.Item1].nodeConfig.nodetype == 1)//普通节点
                                {
                                    showLine.Add(mainLineItems[item.Item1].MissLineAnim());
                                    //破阵型普通节点通关查找boss节点添加增强虚弱的特效 todo     
                                    for (int i = 0; i < mainLineItems[item.Item1].CheckPoint.nodelist.Count; i++)
                                    {
                                        var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(mainLineItems[item.Item1].CheckPoint.nodelist[i]);
                                        if (nodeConfig.nodetype == 2)
                                        {
                                            if (mainLineItems.ContainsKey(nodeConfig.id))
                                            {
                                                showBossEffect.Add(mainLineItems[nodeConfig.id].ShowBossEffect(true));
                                            }
                                            break;
                                        }
                                    }
                                    //backshowMessage.Add(ShowMessage(string.Format(GameDocument.Instance.StrLib[3019], mainLineItems[item.Item1].weakValue), null));//你成功破除一个阵眼，Boss变得虚弱了
                                    showmessage.Add(ShowMessage(string.Format(GameDocument.Instance.StrLib[3019], mainLineItems[item.Item1].weakValue), null));//你成功破除一个阵眼，Boss变得虚弱了
                                }
                                else if (mainLineItems[item.Item1].nodeConfig.nodetype == 0)
                                {
                                    //showPassEffect.Add(mainLineItems[item.Item1].PassCheckPointAnim());

                                }
                            }
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.Lock &&
                            item.Item3 == GameManager.NodeInfoStaus.UnLock)
                        {
                            showLine.Add(mainLineItems[item.Item1].ShowLineAnim());
                            UnLockList.Add(item.Item1);
                            showUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim());
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.Pass &&
                            item.Item3 == GameManager.NodeInfoStaus.UnLock ||
                            item.Item2 == GameManager.NodeInfoStaus.None &&
                            item.Item3 == GameManager.NodeInfoStaus.UnLock)
                        {
                            UnLockList.Add(item.Item1);
                            if (mainLineItems[item.Item1].CheckPoint.type == 4)
                            {
                                showUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim(true));
                            }
                            else
                            {
                                showUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim());
                            }
                            //密码操作不对的时候
                            if (mainLineItems[item.Item1].nodeConfig.nodetype == 3 && backshowMessage.Count == 0)
                            {
                                SetPos(mainLineItems[item.Item1].PosIndex);
                                backshowMessage.Add(ShowMessage(GameDocument.Instance.StrLib[3016], null));//挑战失败，需要重新启动机关
                            }
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.UnLock &&
                             item.Item3 == GameManager.NodeInfoStaus.Lock)
                        {
                            mainLineItems[item.Item1].ShowLock();
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.UnLock &&
                           item.Item3 == GameManager.NodeInfoStaus.None)
                        {
                            showPass.Add(mainLineItems[item.Item1].ShowNone(item.Item2, item.Item3));
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.Lock &&
                             item.Item3 == GameManager.NodeInfoStaus.Pass)
                        {
                            //迷阵里面的空白节点
                            if (mainLineItems[item.Item1].CheckPoint.type == 4)
                            {
                                phonyEffect.Add(mainLineItems[item.Item1].ShowMoveEffect());
                                phonyUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim(false));
                                phonyLine.Add(MoveMapPos(mainLineItems[item.Item1].PosIndex));
                            }
                            else
                            {
                                showPass.Add(mainLineItems[item.Item1].ShowPassAnim(true));
                            }
                        }
                        else if (item.Item2 == GameManager.NodeInfoStaus.Hide &&
                            item.Item3 == GameManager.NodeInfoStaus.UnLock ||
                            item.Item2 == GameManager.NodeInfoStaus.Hide &&
                            item.Item3 == GameManager.NodeInfoStaus.Lock ||
                            item.Item2 == GameManager.NodeInfoStaus.Hide &&
                            item.Item3 == GameManager.NodeInfoStaus.Pass)
                        {
                            if (item.Item3 == GameManager.NodeInfoStaus.Lock)
                            {
                                showPassMess.Add(mainLineItems[item.Item1].ShowHidetoShow());
                            }
                            else if (item.Item3 == GameManager.NodeInfoStaus.Pass)
                            {
                                showPassMess.Add(mainLineItems[item.Item1].ShowHidetoPass());////歧路的正确路线到boss的时候差个出现到消失
                            }
                            else if (item.Item3 == GameManager.NodeInfoStaus.UnLock)
                            {
                                showPassMess.Add(mainLineItems[item.Item1].ShowHidetoShow());
                                //秘境型关卡的空白节点用来确定播放关卡特效
                                if (mainLineItems[item.Item1].CheckPoint.type == 5 && mainLineItems[item.Item1].nodeConfig.nodetype == 0)
                                {
                                    secretCheckPoint = true;
                                    var next = CloudMiss(item.Item1);
                                    if (next != null)
                                    {
                                        cloudEffect.Add(next);
                                    }
                                    secretCheckPointMessage.Add(MoveMapPos(mainLineItems[item.Item1].PosIndex));//移动到云的位置
                                    secretCheckEffect.Add(mainLineItems[item.Item1].HidetoShowEffect());
                                }
                                else
                                {
                                    showLine.Add(mainLineItems[item.Item1].ShowLineAnim());
                                    UnLockList.Add(item.Item1);
                                    showUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim());////差个出现到变大
                                }
                            }
                        }
                        else if (mainLineItems[item.Item1].CheckPoint.type == 4 &&
                            item.Item2 == item.Item3)
                        {
                            if (item.Item1 == GameDocument.Instance.MainLineManager.TransferTarget)
                            {
                                backshowMessage.Add(mainLineItems[item.Item1].ShowMoveEffect());
                            }
                            if (item.Item1 == GameDocument.Instance.MainLineManager.MainLineProgress.CurNode)
                            {
                                showPass.Add(mainLineItems[item.Item1].ShowPassAnim());
                            }
                            else
                            {
                                //showPass.Add(mainLineItems[item.Item1].ShowNone(item.Item2, item.Item3));
                            }
                            if (item.Item2 == NodeInfoStaus.UnLock)
                            {
                                showPass.Add(mainLineItems[item.Item1].ShowPassAnim()); ;
                                //UnLockList.Add(item.Item1);
                                showUnlock.Add(mainLineItems[item.Item1].ShowUnLockAnim(true));
                            }
                        }
                        else
                        {
                            if (item.Item2 == GameManager.NodeInfoStaus.Pass &&
                            item.Item3 == GameManager.NodeInfoStaus.Pass)//迷阵关卡前面一关 从插旗到变灰
                            {
                                if (mainLineItems[item.Item1].CheckPoint.type == 4 || mainLineItems[item.Item1].CheckPoint.type == 0)
                                {
                                    showPass.Add(mainLineItems[item.Item1].PassToPass());
                                }
                                else
                                {
                                    backshowMessage.Add(mainLineItems[item.Item1].ShowMoveEffect());
                                }
                            }
                            else
                            {
                                mainLineItems[item.Item1].LockToShow();
                            }
                        }
                        //密码型关卡Boss节点的时候要做特殊操作
                        if (mainLineItems[item.Item1].nodeConfig.nodetype == 2)
                        {
                            var pointConfig2 = GameDocument.Instance.MainLineManager.GetConfigByCheckPointId(GameDocument.Instance.MainLineManager.MainLineProgress.AlreadyPassed);
                            if (pointConfig2 != null && pointConfig2.type == 1)
                            {
                                bool passprevnodeid = true;
                                foreach (var prevnodeid in mainLineItems[item.Item1].nodeConfig.prevnodeid)
                                {
                                    if (!GameDocument.Instance.MainLineManager.PassCheckNode.Contains(prevnodeid))
                                    {
                                        passprevnodeid = false;
                                        break;
                                    }
                                }
                                if (passprevnodeid)
                                {
                                    #region 判断密码正确
                                    var record = GameDocument.Instance.MainLineManager.MainLineProgress.PswRecord.First(s => s.PointId == pointConfig2.id);
                                    bool isRight = true;
                                    if (record != null)
                                    {
                                        for (int i = 0; i < record.Psw.count; i++)
                                        {
                                            if (!(i < pointConfig2.correctorder.Count &&
                                                record.Psw[i] == pointConfig2.correctorder[i]))
                                            {
                                                isRight = false;
                                                break;
                                            }
                                        }
                                    }
                                    showBossEffect.Add(mainLineItems[item.Item1].ShowBossEffect(isRight));
                                    var content = isRight ? GameDocument.Instance.StrLib[3017] : GameDocument.Instance.StrLib[3018];
                                    showmessage.Add(ShowMessage(content, mainLineItems[item.Item1]));//密码提示
                                    #endregion
                                }
                            }
                        }
                        //判断当前操作的节点是否是正确的路线
                        if (mainLineItems[item.Item1].CheckPoint.type == 4 && item.Item1 == GameDocument.Instance.MainLineManager.MainLineProgress.LastTransferNode)
                        {
                            if (!mainLineItems[item.Item1].CheckPoint.correctorder.Contains(GameDocument.Instance.MainLineManager.MainLineProgress.LastTransferNode))
                            {
                                mazeDialogue.Add(ShowMessage(GameDocument.Instance.StrLib[3041], null));//传送门提示
                            }
                            // mainLineItems[item.Item1].Select.gameObject.SetActive(false);
                        }

                    }
                }
            }
            if (UnLockList.Count > 0)
            {
                if (phonyLine.Count == 0)
                {
                    if (mainLineItems.ContainsKey(UnLockList[0]))
                    {
                        showLine.Add(MoveMapPos(mainLineItems[UnLockList[0]].PosIndex));
                    }
                    if (mainLineBoxItems.ContainsKey(UnLockList[0]))
                    {
                        showLine.Add(MoveMapPos(mainLineBoxItems[UnLockList[0]].PosIndex));
                    }
                   
                }
            }
            if (GameDocument.Instance.MainLineManager.PassCheckReward.Count > 0)
            {
                showPassMess.Add(ShowReward());
            }
            if (passPozhenBoss)
            {//如果破阵里面有boss通关不提示bOSS削弱
                backshowMessage.Clear();
                showBossEffect.Clear();
                showmessage.Clear();
            }

            if (secretCheckPoint)
            {
                // secretCheckPointMessage.Add(ShowMessage(GameDocument.Instance.StrLib[3021], null));//发现神秘关卡
                showmessage.Add(ShowMessage(GameDocument.Instance.StrLib[3021], null));//发现神秘关卡
            }
            foreach (var item in removeEvent)
            {
                GameDocument.Instance.MainLineManager.AllEvents.Remove(item);
            }
            if (GameDocument.Instance.MainLineManager.AllEvents.Count > 0)
            {
                foreach (var item in GameDocument.Instance.MainLineManager.AllEvents)
                {
                    Debug.Log($"{item.Item1}===={item.Item2}==={ item.Item3}");
                }

            }
            if (showDialogue.Count > 0 || showPass.Count > 0 || secretCheckPointMessage.Count > 0 || showPassEffect.Count > 0 || showPassMess.Count > 0 || phonyLine.Count > 0 || phonyEffect.Count > 0 || phonyUnlock.Count > 0 || showLine.Count > 0 || backshowMessage.Count > 0 ||
                showUnlock.Count > 0 || showBossEffect.Count > 0 || showmessage.Count > 0 || cloudEffect.Count > 0 || mazeDialogue.Count > 0)
            {
                StartCoroutine(PlayAnim(showPass, mazeDialogue, showDialogue, secretCheckPointMessage, cloudEffect, showPassEffect, secretCheckEffect, showLine, showPassMess, phonyLine, phonyUnlock, phonyEffect, backshowMessage, showUnlock, showBossEffect, showmessage));
            }
            else
            {
                EventManager.Dispatch(HotfixEventId.MainlineStageClearByUI);
            }
        }

        IEnumerator ShowMessage(string content, MainLineItem item)
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], content,
                MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                 {
                     if (item != null)
                     {
                         onClickPointAction(item.logicNodeInfo);
                     }
                 });
            var view2 = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();

            while (view2 != null && view2.UIState != EnumViewState.Hidden)
            {
                yield return null;
            }

            yield return MianlineAnim.EndFlag;
        }
        IEnumerator CloudMiss(int ItemId)
        {
            if (CloudGoList != null)
            {
                foreach (var cloud in CloudGoList)
                {
                    if (cloud.CheckPoint == mainLineItems[ItemId].CheckPoint.id)
                    {
                        return cloud.MissEffect();
                    }
                }
            }
            return null;
        }
        IEnumerator MoveMapPos(int index)
        {

            if (index >= 0 || index < Points.Count)
            {
                if (index != posIndex)
                {
                    posIndex = index;
                    //Debug.Log($"MoveMapPos befor:{MapImage.transform.localPosition}");
                    var target = MapImage.ParentMoveByChildScreenCenter(Points[index]);
                    Debug.Log($"MoveMapPos after:{target}");
                    MapImage.DOLocalMove(target, 0.5f);
                    yield return new WaitForSeconds(0.5f);
                }
            }
            yield return MianlineAnim.EndFlag;
        }

        IEnumerator ShowReward()
        {
            CommGetView.Invoke(GameDocument.Instance.MainLineManager.PassCheckReward);
            GameDocument.Instance.MainLineManager.PassCheckReward.Clear();
            var view2 = GameDocument.Instance.UIManager.GetUIViewModel<CommGetView>();
            view2.ShowTipContent(GameDocument.Instance.StrLib[1307]);
            while (view2 != null && view2.UIState != EnumViewState.Hidden)
            {
                yield return null;
            }
            yield return MianlineAnim.EndFlag;
        }

        private IEnumerator PlayAnim(params List<IEnumerator>[] itors)
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                view.Raycastmask_SimpleRaycast.enabled = true;
            }
            //foreach (var itor in itors)
            //{
            //    var ani = new MianlineAnim(itor);
            //    ani.Play(this);
            //    while (!ani.IsComplete) yield return null;
            //}

            for (int i = 0; i < itors.Count(); i++)
            {
                EventManager.Dispatch(HotfixEventId.SpecifyMainlineStageEffect, ChapterId + "|" + i);
                var itor = PlayETTask(GameDocument.Instance.MainLineManager.CurEventConfig.EffectActions, i);
                while (itor.MoveNext()) yield return itor.Current;
                var ani = new MianlineAnim(itors[i]);
                ani.Play(this);
                while (!ani.IsComplete) yield return null;
                if (i == itors.Count() - 1)
                {
                    EventManager.Dispatch(HotfixEventId.SpecifyMainlineStageEffect, ChapterId + "|" + i);
                    itor = PlayETTask(GameDocument.Instance.MainLineManager.CurEventConfig.EffectActions, i);
                    while (itor.MoveNext()) yield return itor.Current;
                }
            }
            GameDocument.Instance.MainLineManager.NewPassNode.Clear();
            if (view != null)
            {
                StartCoroutine(view.AnimOver());
            }
        }

        IEnumerator PlayETTask(List<Func<int, IEnumerator>> funcs, int index)
        {
            List<IEnumerator> tasks = new List<IEnumerator>();
            foreach (var item in funcs)
            {
                // var itor = item.Invoke(index);
                tasks.Add(item.Invoke(index));
            }
            int count = tasks.Count;

            foreach (var item in tasks)
            {
                ItorRunner.Run(this, item, () => count--);
            }

            while (count > 0)
            {
                yield return null;
            }
        }




        private void onClickPoint(LogicNodeInfo lineItem)
        {
            if (lineItem != null && lineItem.LineNode != null)
            {
                var config = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId + 1);

                if (config != null && lineItem.LineNode.id >= config.mainlinenodeid)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000423]);
                    GameDocument.Instance.UIManager.ShowUI<MainLinePlotTaskView>().SetData
                    (GameDocument.Instance.MainLineManager.CurChapterId, GameDocument.Instance.MainLineManager.CurKeyNodeId);
                    return;
                }

                if (GameDocument.Instance.PlayerManager.PlayerLv >= lineItem.CheckPoint.unlocklv)
                {
                    //破阵型点击boss节点要先判断普通节点是否通关
                    if (lineItem.CheckPoint.type == 2 && lineItem.LineNode.nodetype == 2)
                    {
                        bool pass = true;
                        foreach (var item in lineItem.CheckPoint.nodelist)
                        {
                            var node = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                            if (node != null && node.nodetype == 1)     //破阵型 里面的普通节点
                            {
                                if (!GameDocument.Instance.MainLineManager.PassCheckNode.Contains(item))
                                {
                                    pass = false;
                                    break;
                                }
                            }
                        }
                        if (!pass)
                        {
                            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[3027], MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                            {
                                if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    onClickPointAction(lineItem);
                                }
                            });
                        }
                        else
                        {
                            onClickPointAction(lineItem);
                        }
                    }
                    else
                    {
                        onClickPointAction(lineItem);
                    }
                }
                else
                {

                    GameDocument.Instance.UIManager.ShowUI<InsufficientLevelView>().SetData(lineItem.CheckPoint.unlocklv);
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3001], lineItem.CheckPoint.unlocklv));
                }
            }
        }

        public void AutoOpenReadyFight()
        {
            var UnLockLogicNodes = LogicNodes.Where(s => s.staus == NodeInfoStaus.UnLock).OrderBy(s => s.LineNode.id).ToList();
            if (UnLockLogicNodes.Count > 0)
            {
                onClickPoint(UnLockLogicNodes[0]);
            }
        }
        List<int> BeforedialogIds1 = new List<int>();
        List<int> BeforedialogIds2 = new List<int>();
        private async void onClickPointAction(LogicNodeInfo lineItem)
        {
            var BeforedPlots = lineItem.BeforedPlots;
            if (BeforedPlots.Count > 0)
            {
                if (GameDocument.Instance.MainLineManager.TriggerNodeBeforePlot(lineItem.LineNode.id) == false)
                {
                    BeforedialogIds1.Clear();
                    BeforedialogIds2.Clear();
                    int ComicsId = 0;
                    bool findFlag = false;
                    for (int i = 0; i < BeforedPlots.Count; i++)
                    {
                        if (findFlag == false)
                        {
                            if (BeforedPlots[i] < 0)
                            {
                                ComicsId = BeforedPlots[i];
                                findFlag = true;
                            }
                            else
                            {
                                BeforedialogIds1.Add(BeforedPlots[i]);
                            }
                        }
                        else
                        {
                            BeforedialogIds2.Add(BeforedPlots[i]);
                        }
                    }
                    if (BeforedialogIds1.Count > 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                    {
                        var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                        if (view != null)
                        {
                            view.SetData(new List<int>(BeforedialogIds1), () =>
                            {
                                GameDocument.Instance.MainLineManager.SetTriggerNodeBeforePlot(lineItem.LineNode.id);
                            });
                        }
                        await Awaiters.Until(() => view.UIState == EnumViewState.Hidden);
                    }
                    if (ComicsId != 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                    {
                        GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>().SetData(ComicsId, lineItem.LineNode.id);
                        var view3 = GameDocument.Instance.UIManager.GetUIViewModel<MainLineBarrageView>();
                        await Awaiters.Until(() => view3.UIState == EnumViewState.Hidden);
                    }
                    if (BeforedialogIds2.Count > 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                    {
                        var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                        if (view != null)
                        {
                            view.SetData(new List<int>(BeforedialogIds2), () =>
                            {
                                GameDocument.Instance.MainLineManager.SetTriggerNodeBeforePlot(lineItem.LineNode.id);
                            });
                        }
                        await Awaiters.Until(() => view.UIState == EnumViewState.Hidden);
                    }
                }

            }

            await Awaiters.NextFrame;
            NodeItemAction(lineItem);
        }

        private void NodeItemAction(LogicNodeInfo lineItem)
        {
            if (lineItem.LineNode != null)
            {
                if (GameDocument.Instance.PlayerManager.PlayerLv >= lineItem.CheckPoint.unlocklv)
                {
                    switch (lineItem.LineNode.nodetype)
                    {
                        case 1: //1， 普通节点（进战斗）//2， boss节点（进战斗）
                        case 2:
                            {
                                //迷阵型打过的关卡不进战斗
                                if (lineItem.CheckPoint.type == 4 && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(lineItem.LineNode.id))
                                {
                                    PuzzleCheckPoint(lineItem);
                                }
                                else
                                {
                                    LastPassCheckPointId = 0;
                                    PassWord.Clear();
                                    ShowReadyFight(lineItem.FightMakeId, lineItem.LineNode.id);
                                }
                            }
                            break;
                        case 3:
                            {
                                PassWordType(lineItem);
                            }
                            break;//3， 密码节点
                        case 4:
                            {
                                LastPassCheckPointId = 0;
                                PassWord.Clear();
                                PuzzleCheckPoint(lineItem);
                            }
                            break;//4， 传送节点
                        case 5:
                            {
                                GameDocument.Instance.MainLineManager.CsPassmainlineBoxNode(lineItem.LineNode.id);
                            }
                            break;//宝箱类型
                        default:
                            break;
                    }
                }
                else
                {
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3001], lineItem.CheckPoint.unlocklv));
                }

            }

        }

        private void PuzzleCheckPoint(LogicNodeInfo lineItem)
        {
            GameDocument.Instance.MainLineManager.PuzzleCheckPoint(lineItem.LineNode, (response) =>
            {
                switch (response.Operation)
                {
                    case Proto.OperationTypeEnum.OteEnterBattle:
                        ShowReadyFight(lineItem.FightMakeId, lineItem.LineNode.id);
                        break;
                    case Proto.OperationTypeEnum.OteTransferAndEnterbattle:
                        {
                            var config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(response.TransferTarget);
                            if (config != null)
                            {
                                ShowReadyFight(config.fightmakeid, config.id);
                            }
                        }
                        break;
                }
            });

        }

        private void ShowReadyFight(int fightmakeid, int nodeId)
        {
            //var view = GameDocument.Instance.UIManager.ShowUI<ReadyFightView>();
            //if (view != null)
            //{
            //    view.SetData(Proto.BattleSubTypeEnum.BsteMainLineCheckPoint, fightmakeid, nodeId.ToString());
            //}
            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteMainLineCheckPoint, fightmakeid, nodeId.ToString());
        }

        //提交密码
        private void PassWordType(LogicNodeInfo lineItem)
        {
            //if (PassWord.Count == 0)
            //{
            //    LastPassCheckPointId = lineItem.CheckPoint.id;
            //}
            //else if (LastPassCheckPointId != lineItem.CheckPoint.id)
            //{
            //    LastPassCheckPointId = lineItem.CheckPoint.id;
            //    PassWord.Clear();
            //}
            //if (!PassWord.Contains(lineItem.nodeConfig.id))
            //{
            //    PassWord.Add(lineItem.nodeConfig.id);
            //    lineItem.setPass(PassWord.IndexOf(lineItem.nodeConfig.id) + 1);
            //}
            //int passNum = 0;
            //foreach (var item in lineItem.CheckPoint.nodelist)
            //{
            //    var NodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
            //    if (NodeConfig.nodetype == 3)
            //    {
            //        passNum++;
            //    }
            //}
            // if (passNum == PassWord.Count)
            {
                GameDocument.Instance.MainLineManager.InputPassword(lineItem.LineNode.id, (flag) =>
                 {
                     //if (flag == false)
                     //{
                     //    LastPassCheckPointId = 0;
                     //    PassWord.Clear();
                     //}
                     TipsView.ShowTipsView("激活成功");
                 });
            }
        }

        private void SetPos(int posIndex = 0)
        {
            //var posIndex = lastNode;
            //foreach (var item in mainLineItems.Keys)
            //{
            //    if (mainLineItems[item].Passone == true)
            //    {
            //        posIndex = item;
            //        break;
            //    }
            //}
            //posIndex = posIndex - 1;
            if (posIndex < 0 || posIndex >= Points.Count)
            {
                return;
            }
            this.posIndex = posIndex;
            MapImage.localPosition = MapImage.ParentMoveByChildScreenCenter(Points[posIndex]);

        }

        public void ClearAll()
        {
            foreach (var item in linelineItems)
            {
                item.Dispose();
            }
            linelineItems.Clear();
            foreach (var item in mainLineItems.Keys)
            {
                mainLineItems[item].Dispose();
            }
            mainLineItems.Clear();

            foreach (var item in mainlineClouds.Keys)
            {
                mainlineClouds[item].Dispose();
            }
            mainlineClouds.Clear();

            foreach (var item in mainLineBoxItems.Keys)
            {
                mainLineBoxItems[item].Dispose();
            }
            mainLineBoxItems.Clear();
        }

        protected override void OnHide()
        {
            StopAllCoroutines();
        }

        private void CreateLine(bool flag, Transform transform, RectTransform start, RectTransform end)
        {
            var lineItem = CreateChildController<MainLineLineItem>(UIControllerBase.AssetList.MainLineLineItem, transform);
            float dic = Vector3.Distance(start.localPosition, end.localPosition);
            var line = lineItem.gameObject.GetComponent<RectTransform>();
            if (flag)
            {
                ILDotween.To(() => line.sizeDelta, (x) => { line.sizeDelta = x; }, new Vector2(dic, 8f), 1f).SetEase(Ease.OutCubic);
            }
            else
            {
                lineItem.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(dic, 8f);
            }
            var angle = Vector2.SignedAngle(Vector2.left, (start.position - end.position).normalized);
            lineItem.gameObject.transform.position = start.position;
            lineItem.gameObject.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0, 0, angle);
            linelineItems.Add(lineItem);
        }

        public UIEffectObject CreateMapEffect(string effect, int posX, int posY, bool front = true)
        {
            UIEffectObject teffect = null;
            if (front == false)
            {
                teffect = CreateUIEffect(effect, LineTf.transform);
                teffect.gameObject.transform.localPosition = new Vector2(posX, posY);
            }
            else
            {
                teffect = CreateUIEffect(effect, CloudNodeTf);
                teffect.gameObject.transform.localPosition = new Vector2(posX, posY);
            }
            return teffect;
        }

        public void ReleaseMapEffect(UIEffectObject obj)
        {
            ReleaseUIEffect(obj);
        }

        public Vector3 MovePos(float fX, float fY)
        {
            try
            {
                var oldPos = MapImage.anchoredPosition3D;
                ILDotween.To(() => MapImage.anchoredPosition3D, (pos) => { MapImage.anchoredPosition3D = pos; }, new Vector3() { x = fX, y = fY }, 1f);
                return oldPos;
            }
            catch (Exception e)
            {
                Debug.Log(e);
                return Vector3.zero;
            }

        }
    }

    public static class ItorRunner
    {
        public static void Run(UIObject ui, IEnumerator itor, Action callBack)
        {
            ui.StartCoroutine(runFunc(itor, callBack));
        }

        static IEnumerator runFunc(IEnumerator itor, Action callBack)
        {
            while (itor.MoveNext())
            {
                yield return itor.Current;
            }

            callBack?.Invoke();
        }
    }
}
