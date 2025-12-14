using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using Excel;
using System;
using DG.Tweening;
using GameClass;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MainLineItem : UIControllerBase, IHeedCallUI
    {
        static readonly float EffectTime = 0.5f;
        [UIFieldInit("MainLineItem")]
        public SimpleRaycast mainLineitem;

        [UIFieldInit("Node")]
        public GameObject Node;

        [UIFieldInit("CommItemTf")]
        public GameObject CommItemTf;

        [UIFieldInit("effectTf")]
        public GameObject effectTf;

        [UIFieldInit("NextOp")]
        public GameObject NextOp;

        [UIFieldInit("Button")]
        public Button Nodebtn;

        [UIFieldInit("Number")]
        public Text Number;

        [UIFieldInit("CurText")]
        public Text CurText;

        [UIFieldInit("Image")]
        public Image image;

        [UIFieldInit("di")]
        public Image diImage;

        [UIFieldInit("Select")]
        public Image Select;

        [UIFieldInit("PassNumber")]
        public Text PassNum;

        [UIFieldInit("CommItem")]
        public CommItem commItem;

        [UIFieldInit("Name")]
        public GameObject NameGo;

        [UIFieldInit("effectafter")]
        public Transform effectafter;
        //是否是歧路分路的起点
        public bool isMistakeStart;
        public Action<LogicNodeInfo> OnClickAction;

        public MainLineNode nodeConfig;
        public MainLineCheckPoint CheckPoint;
        public UIEffectObject effect;
        private bool isGray;
        public bool Passone;
        private MainLineLineItem lineItem;
        private Dictionary<int, MainLineItem> allItems;
        private Transform lineTf;
        public LogicNodeInfo logicNodeInfo;
        private bool animOver;
        public int weakValue;
        public int PosIndex;
        private MainLineItemRewardItem rewardItem;
        private UIEffectObject Nexteffect;
        private int SpecialType;

        private MainLineItemImageLight imageLight;

        public bool MainLineItemIsBattle;
        protected override void OnAwake()
        {
            Nodebtn.onClick.Add(() =>
            {
                if (logicNodeInfo.staus == NodeInfoStaus.UnLock && animOver)
                {
                    OnClickAction?.Invoke(logicNodeInfo);
                }
            });
        }

        public void SetLogicNodeInfo(LogicNodeInfo logic, Dictionary<int, MainLineItem> dallItems, Transform tlineTf)
        {
            logicNodeInfo = logic;
            allItems = dallItems;
            lineTf = tlineTf;
            nodeConfig = logic.LineNode;
            CheckPoint = logic.CheckPoint;
            image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
            PassNum.gameObject.SetActive(false);
            NameGo.SetActive(false);
            //Select.gameObject.SetActive(false);
            //Number.text = $"关卡:{CheckPoint.id}节点:{nodeConfig.id.ToString()}";
            //Number.gameObject.SetActive(true);
            CurText.text = GameDocument.Instance.MainLineManager.GetNodeName(nodeConfig.id);

            var SpecialConfig = GameDocument.Instance.MainLineManager.GetHotfixNodeSpecialConfigByNodeId(nodeConfig.id);
            SpecialType = SpecialConfig != null ? SpecialConfig.nodetype : 0;
            CommItemTf.SetActive(false);
            var reward = GameDocument.Instance.MainLineManager.GetShowRewardConfigByNodeId(nodeConfig.id);
            var config = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId + 1);
            if (!GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodeConfig.id) && config != null && nodeConfig.id <= config.mainlinenodeid)
            {
                CommItemTf.SetActive(reward != null);
                if (reward != null)
                {
                    rewardItem = CreateChildController<MainLineItemRewardItem>(UIControllerBase.AssetList.MainLineItemReward, CommItemTf.transform);
                    rewardItem.SetData(reward);
                }
            }
            else
            {
                CommItemTf.SetActive(false);
            }
            switch (logic.staus)
            {
                case NodeInfoStaus.None:
                case NodeInfoStaus.Pass:
                    NextOp.SetActive(false);
                    if (SpecialType == 0)
                    {
                        image.gameObject.SetActive(false);
                        NameGo.SetActive(false);
                        diImage.SetUIGray();
                        if (nodeConfig.nodetype == 3)
                        {
                            //SetPassWord();已通关的密码型取消显示密码
                            //image.SetUIGray();
                            //diImage.SetUIGray();
                        }

                        if (CheckPoint.type == 4 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint == CheckPoint.id)//传送节点  
                        {
                            image.Recovery();
                            diImage.Recovery();
                            image.gameObject.SetActive(true);
                            NameGo.SetActive(true);
                        }
                        else
                        {
                            image.gameObject.SetActive(true);
                            image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                            diImage.gameObject.SetActive(false);
                        }
                    }
                    else
                    {
                        image.gameObject.SetActive(true);
                        image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                        if (imageLight!=null)
                        {
                            imageLight.Dispose();
                        }
                        diImage.gameObject.SetActive(false);
                    }
                    break;
                case NodeInfoStaus.Lock:
                        NextOp.SetActive(false);
                        NameGo.SetActive(true);
                    break;
                case NodeInfoStaus.UnLock:
                    //lineline(false);
                    image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                    NextOp.gameObject.SetActive(nodeConfig.nodetype != 0);
                    NameGo.SetActive(true);
                    if (SpecialType == 0)
                    {
                        CommItemTf.gameObject.SetActive(false);
                        //Select.gameObject.SetActive(false);
                    }
                    else
                    {
                        CreateImageItemLight();
                    }
                    animOver = true;
                    break;
                case NodeInfoStaus.Hide:
                    if (SpecialType == 0)
                    {
                        NextOp.SetActive(false);
                        Node.SetActive(nodeConfig.nodetype == 2);
                    }
                    else
                    {
                        image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                        Node.SetActive(true);
                    }

                    break;
            }
            if (logic.staus != NodeInfoStaus.Hide &&
                logic.CheckPoint.type != 4)
            {
                Node.SetActive(nodeConfig.nodetype != 0);
            }
            mainLineitem.raycastTarget = nodeConfig.nodetype != 0 && logic.staus == NodeInfoStaus.UnLock;
            if (nodeConfig.nodetype == 0)
            {
                if (!string.IsNullOrWhiteSpace(CheckPoint.effect))
                {
                    if (logic.staus != NodeInfoStaus.Hide && CheckPoint.type != 5 && CheckPoint.id == GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint) //秘境的关卡特效是在显示秘境关卡的时候播放
                    {
                        //已通关的关卡取消显示法阵
                        string effectPatch = CheckPoint.effect;
                        effect = CreateUIEffect(effectPatch, gameObject.transform.parent);
                        effect.gameObject.transform.localPosition = Vector3.zero;
                        effect.gameObject.SetParent(lineTf);
                    }
                    else
                    {     //秘境空白节点要显示图片特殊处理
                        if (CheckPoint.type == 5 && GameDocument.Instance.MainLineManager.MainLineProgress.UnlockNodes.Contains(nodeConfig.id) ||
                            CheckPoint.type == 5 && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodeConfig.id))
                        {
                            Node.SetActive(true);
                            image.Recovery();
                            image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                            image.gameObject.SetActive(true);
                            Node.gameObject.SetActive(true);
                            diImage.gameObject.SetActive(false);
                            NameGo.SetActive(false);
                        }
                    }
                }
                if (logic.CheckPoint.type == 4)
                {
                    image.gameObject.SetActive(nodeConfig.id == GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode);
                }
            }
            //5秘境是前置节点通关了才显示  //3歧路型关卡是解锁后才显示
            //CheckPoint.type == 5 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint < CheckPoint.id ||
            if (
                CheckPoint.type == 3 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint < CheckPoint.id)
            {
                Node.SetActive(false);
            }//3歧路型关卡 选择一条路线后另一条路线要隐藏  解锁2条线 
            else if (CheckPoint.type == 3 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint == CheckPoint.id)
            {
                MistakeShow();
            }
            //Select.gameObject.SetActive(nodeConfig.id == GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode);
            if (SpecialType==0&& CheckPoint.type != 3 && nodeConfig.id == GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode)
            {
                image.Recovery();
                diImage.gameObject.SetActive(false);
                image.gameObject.SetActive(true);
                image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                image.transform.localPosition = diImage.transform.localPosition;

            }
            else if (CheckPoint.type == 3)
            {
                if (GameDocument.Instance.MainLineManager.NewMainLineProgress.Progress.Count > GameDocument.Instance.MainLineManager.MainLineProgress.Progress.Count)
                {
                    var lastNode = GameDocument.Instance.MainLineManager.NewMainLineProgress.Progress[GameDocument.Instance.MainLineManager.NewMainLineProgress.Progress.Count - 1];
                    var lastNodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(lastNode);
                    if (lastNode == nodeConfig.id && lastNodeConfig.afternodeid.Count != 0)
                    {
                        image.Recovery();
                        diImage.gameObject.SetActive(false);
                        image.gameObject.SetActive(true);
                        image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                        image.transform.localPosition = diImage.transform.localPosition;
                    }
                }
                else
                {
                    if (nodeConfig.id == GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode)
                    {
                        image.Recovery();
                        diImage.gameObject.SetActive(false);
                        image.gameObject.SetActive(true);
                        image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                        image.transform.localPosition = diImage.transform.localPosition;
                    }
                }
            }
            //if (CheckPoint.id > GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint && nodeConfig.nodetype != 2)
            if (logicNodeInfo.isLoad == false)
            {
                Node.SetActive(false);
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
            ShowCurEffect();
            MainLineItemIsBattle = NextOp.activeSelf == true;
        }

        private void CreateImageItemLight()
        {
            if (imageLight == null)
            {
                imageLight = CreateChildController<MainLineItemImageLight>(UIControllerBase.AssetList.MainLineItemImageLight, image.transform);
                imageLight.SetImage(GameDocument.Instance.StrImgeLib[nodeConfig.noderes]);
            }
        }

        private void ShowCurEffect()
        {
            if (Node.activeSelf && NextOp.activeSelf)
            {
                ReleaseUIEffect(Nexteffect);
                if (nodeConfig.nodetype == 1 &&SpecialType ==0)
                {
                    Nexteffect = CreateUIEffect(UIEffectloader.ui_zxcg_dangqian_putong01, effectafter.transform);
                }
                else if (nodeConfig.nodetype == 2&& SpecialType == 0)
                {
                    Nexteffect = CreateUIEffect(UIEffectloader.ui_zxcg_dangqian_boss01, effectafter.transform);
                }
            }
        }
        public void Pozhen()
        {   //破阵型 里面的普通节点
            //if (logicNodeInfo.staus != NodeInfoStaus.Pass && CheckPoint.type == 2 && nodeConfig.nodetype == 1)
            //{
            //    var CommonNode = 0;
            //    foreach (var item in CheckPoint.nodelist)
            //    {
            //        var node = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
            //        if (node != null && node.nodetype == 2)     //破阵型 里面的boss节点
            //        {
            //            // CreateLine(false, lineTf, allItems[item].gameObject.transform.parent as RectTransform, gameObject.transform.parent as RectTransform);

            //        }
            //        else if (node != null && node.nodetype == 1)//破阵型 里面的普通节点
            //        {
            //            CommonNode++;
            //        }
            //    }
            //    weakValue = 100 / CommonNode;
            //}
        }

        //判断歧路节点是否显示
        private void MistakeShow()
        {
            if (GameDocument.Instance.MainLineManager.NewMainLineProgress.UnlockNodes.Contains(nodeConfig.id) ||
                 GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodeConfig.id))
            {
                return;
            }
            //找到歧路的分路节点 分路的开始节点
            MainLineNode MistakeConfig = null;
            foreach (var item in CheckPoint.nodelist)
            {
                MistakeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                if (MistakeConfig != null && MistakeConfig.afternodeid.Count > 1)
                {
                    break;
                }
            }
            if (MistakeConfig != null)
            {
                if (MistakeConfig.afternodeid.Contains(nodeConfig.id))  //当前节点如果是歧路分路的起始节点如果是解锁 或者通过表示选择了这条路
                {
                    isMistakeStart = true;
                    //Node.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.UnlockNodes.Contains(nodeConfig.id) ||
                    //    GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodeConfig.id));
                    Node.SetActive(GameDocument.Instance.MainLineManager.PassCheckNode.Contains(nodeConfig.id));
                }
                else
                {//如果不是歧路分路的起始节点就判断前置知道的显示状态
                    Node.SetActive(MistakeFrist(MistakeConfig.afternodeid, nodeConfig));
                }
            }
            ShowCurEffect();
        }

        private bool MistakeFrist(List<int> frists, MainLineNode node)
        {
            if (node != null)
            {
                foreach (var item in node.prevnodeid)
                {
                    if (!frists.Contains(item))
                    {
                        var tempnode = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                        return MistakeFrist(frists, tempnode);
                    }
                    else
                    {
                        // return (frists.Contains(item) && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(item) ||
                        //                      frists.Contains(item) && GameDocument.Instance.MainLineManager.NewMainLineProgress.UnlockNodes.Contains(item));
                        return (frists.Contains(item) && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(item));
                    }
                }
            }
            return false;
        }
        private void SetPassWord()
        {
            NameGo.gameObject.SetActive(false);
            if (GameDocument.Instance.MainLineManager.MainLineProgress.Progress.Contains(nodeConfig.id))
            {
                var pass = GameDocument.Instance.MainLineManager.MainLineProgress.Progress.IndexOf(nodeConfig.id) + 1;
                PassNum.gameObject.SetActive(true);
                image.SetSprite(UISpriteLoader.MainLine._zxcg_guanqia_weichufa_kong, true);
                PassNum.text = pass.ToString();
            }
            else
            {
                var pasNode = GameDocument.Instance.MainLineManager.pswMaps.FirstOrDefault(s => s != null && s.PointId == CheckPoint.id);
                if (pasNode != null)
                {
                    var pass = pasNode.Psw.IndexOf(nodeConfig.id) + 1;
                    PassNum.gameObject.SetActive(true);
                    image.SetSprite(UISpriteLoader.MainLine._zxcg_guanqia_weichufa_kong, true);
                    PassNum.text = pass.ToString();
                }
                else
                {
                    var pass = CheckPoint.correctorder.IndexOf(nodeConfig.id) + 1;
                    PassNum.gameObject.SetActive(true);
                    image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
                    PassNum.text = pass.ToString();
                }
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
        }

        public IEnumerator ShowPassAnim(bool Showline = false)
        {
            animOver = false;
            // if (nodeConfig.nodetype != 0 && nodeConfig.nodetype != 4)
            ReleaseUIEffect(Nexteffect);
            if (SpecialType ==0)
            {
                if (nodeConfig.nodetype != 0)
                {
                    if (nodeConfig.nodetype == 3)//密码
                    {
                        var effectName = UIEffectloader.ui_zxcg_yicaozuo_jiguan;
                        effect = CreateUIEffect(effectName, effectTf.transform);
                        Node.gameObject.SetActive(false);
                        yield return new WaitForSeconds(1f);
                        ReleaseUIEffect(effect);
                        effect = null;
                        image.SetSprite(UISpriteLoader.MainLine._zxcg_guanqia_weichufa_kong, true);
                        Node.gameObject.SetActive(true);
                        image.SetUIGray();
                        diImage.SetUIGray();
                        SetPassWord();
                        NextOp.gameObject.SetActive(false);
                        NameGo.gameObject.SetActive(false);
                        //Select.gameObject.SetActive(false);
                    }
                    else
                    {
                        image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
                        Node.gameObject.SetActive(false);
                        if (CheckPoint.type != 4)
                        {
                            NameGo.gameObject.SetActive(false);
                        }
                        //loading 界面关闭后才开始播动画
                        var view2 = GameDocument.Instance.UIManager.GetUIViewModel<LoadingView>();
                        while (view2 != null && view2.UIState != EnumViewState.Hidden)
                        {
                            yield return null;
                        }
                        var effectName = CommonTools.MainlinePassEffectStr(nodeConfig.nodetype);
                        //if (nodeConfig.nodetype != 4)//传送节不是播放插旗的动画不等0.5f
                        //{
                        //   yield return new WaitForSeconds(EffectTime);
                        //}

                        if (GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode == nodeConfig.id ||
                            CheckPoint.type == 3 && nodeConfig.afternodeid.Count == 0)//歧路分路
                        {
                            effectName = UIEffectloader.ui_zxcg_tongguan_01;
                        }

                        if (CheckPoint.type == 2 && nodeConfig.nodetype == 2)//破阵型里面的boss节点通关
                        {
                            StartCoroutine(PassCheckPointAnim());
                        }
                        var teffect = CreateUIEffect(effectName, effectTf.transform);
                        Node.gameObject.SetActive(false);
                        yield return new WaitForSeconds(EffectTime);
                        ReleaseUIEffect(teffect);

                        if (GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode != nodeConfig.id)
                        {
                            image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
                            if (CheckPoint.type != 3 && nodeConfig.nodetype != 4 ||
                               CheckPoint.type == 3 && nodeConfig.afternodeid.Count != 0)//传送节点动画播放后不变灰 
                            {
                                image.gameObject.SetActive(false);
                                image.SetUIGray();
                                diImage.SetUIGray();

                            }
                            else if (CheckPoint.type == 3 && nodeConfig.afternodeid.Count == 0)
                            {
                                diImage.gameObject.SetActive(false);
                                image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);//歧路错误的终点也不变灰 播放传送动画后才变灰
                                image.transform.localPosition = diImage.transform.localPosition;
                            }
                        }
                        else
                        {
                            diImage.gameObject.SetActive(false);
                            image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                            image.transform.localPosition = diImage.transform.localPosition;
                        }

                        CommItemTf.SetActive(false);

                        Node.gameObject.SetActive(true);
                        NextOp.gameObject.SetActive(false);
                        //Select.gameObject.SetActive(false);
                        //Select.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode == nodeConfig.id);

                        //if (Showline == true)
                        //{
                        //    // lineline(false);
                        //}
                    }
                }
                else if (CheckPoint.type == 4)//迷阵
                {
                    NextOp.gameObject.SetActive(false);
                    image.Recovery();
                    diImage.Recovery();
                    var teffect = CreateUIEffect(UIEffectloader.ui_chuansong_01, gameObject.transform);
                    teffect.gameObject.transform.localPosition = new Vector3(0, -4f);
                    yield return new WaitForSeconds(1f);
                    ReleaseUIEffect(teffect);
                    image.gameObject.SetActive(false);
                    //Select.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode == nodeConfig.id);
                }
                image.SyncSpritePivot();
                image.SetNativeSize();
            }
            else
            {
                if (imageLight != null)
                {
                    imageLight.Dispose();
                }
                NextOp.gameObject.SetActive(false);
                image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
                image.SyncSpritePivot();
                image.SetNativeSize();
            }
            mainLineitem.raycastTarget = nodeConfig.nodetype != 0 && logicNodeInfo.staus == NodeInfoStaus.UnLock;
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }

        List<int> dialogIds1 = new List<int>();
        List<int> dialogIds2 = new List<int>();

        //战斗后判断是否有对话 顺序 对话--->通关动画---->连线动画------>解锁动画
        public IEnumerator ShowPassDialogue()
        {
            animOver = false;
            //var NodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(nodeConfig.id);
            var LaterPlots = logicNodeInfo.LaterPlots;
            if (LaterPlots.Count > 0)
            {
                dialogIds1.Clear();
                dialogIds2.Clear();
                int ComicsId = 0;
                bool findFlag = false;
                for (int i = 0; i < LaterPlots.Count; i++)
                {
                    if (findFlag == false)
                    {
                        if (LaterPlots[i] < 0)
                        {
                            ComicsId = LaterPlots[i];
                            findFlag = true;
                        }
                        else
                        {
                            dialogIds1.Add(LaterPlots[i]);
                        }
                    }
                    else
                    {
                        dialogIds2.Add(LaterPlots[i]);
                    }
                }
                if (dialogIds1.Count > 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(dialogIds1), () =>
                        {
                            GameDocument.Instance.MainLineManager.SetTriggerNodeLaterPlot(GameDocument.Instance.MainLineManager.MainLineProgress.LastOperationtNode);
                        });
                    }
                    while (view != null && view.UIState != EnumViewState.Hidden)
                    {
                        yield return null;
                    }
                }
                if (ComicsId != 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                {
                    GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>().SetData(ComicsId, logicNodeInfo.LineNode.id);
                    var view3 = GameDocument.Instance.UIManager.GetUIViewModel<MainLineBarrageView>();
                    while (view3 != null && view3.UIState != EnumViewState.Hidden)
                    {
                        yield return null;
                    }
                }
                if (dialogIds2.Count > 0 && GameDocument.Instance.PlayerManager.CloseMainlinePlot == false)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<DialogueView>();
                    if (view != null)
                    {
                        view.SetData(new List<int>(dialogIds2), () =>
                        {
                            GameDocument.Instance.MainLineManager.SetTriggerNodeLaterPlot(GameDocument.Instance.MainLineManager.MainLineProgress.LastOperationtNode);
                        });
                    }
                    while (view != null && view.UIState != EnumViewState.Hidden)
                    {
                        yield return null;
                    }
                }
                GameDocument.Instance.MainLineManager.SetTriggerNodeLaterPlot(GameDocument.Instance.MainLineManager.MainLineProgress.LastOperationtNode);
            }
            ///等待新手引导的对话关闭
            while (GameDocument.Instance.NewbeeGuideManager.NewbeeDialogShow)
            {
                yield return null;
            }
            ///功能解锁 升级关闭
            while (GameDocument.Instance.MainLineManager.ShowUIQueue.Count > 0)
            {
                var a = GameDocument.Instance.MainLineManager.ShowUIQueue.Dequeue();
                var view = a.specialAction.Invoke();
                while (view != null && view.UIState != UIObject.EnumViewState.Hidden)
                {
                    yield return null;
                }
            }
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }

        //连线动画
        public IEnumerator ShowLineAnim()
        {
            //Node.gameObject.SetActive(nodeConfig.nodetype != 0);
            //animOver = false;
            //if (nodeConfig.prevnodeid.Count != 0)
            //{
            //    var flag = lineline();
            //    if (flag)
            //    {
            //        yield return new WaitForSeconds(1f);
            //    }
            //}
            //animOver = true;
            yield return MianlineAnim.EndFlag;
        }
        public IEnumerator ShowLineAnim(bool flag)
        {
            //Node.gameObject.SetActive(nodeConfig.nodetype != 0);
            animOver = false;
            if (nodeConfig.prevnodeid.Count != 0)
            {
                // lineline(flag);
                //yield return new WaitForSeconds(1f);
            }
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }

        public IEnumerator ShowMoveEffect()
        {
            //插旗
            if (CheckPoint.type == 4 ||
                CheckPoint.type == 3 && nodeConfig.id == GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode)
            {
                var teffect = CreateUIEffect(UIEffectloader.ui_chuansong_02, gameObject.transform);
                teffect.gameObject.transform.localPosition = new Vector3(0, -3.48f);
                yield return new WaitForSeconds(1f);
                image.SetSprite(UISpriteLoader.MainLine._zxcg_icon_yitongguo, true);
                image.transform.localPosition = diImage.transform.localPosition;
                image.gameObject.SetActive(true);
                diImage.gameObject.SetActive(false);
                ReleaseUIEffect(teffect);
                if (CheckPoint.type == 3)
                {
                    diImage.Recovery();
                }
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
            yield return MianlineAnim.EndFlag;
        }
        //路线消失
        public IEnumerator MissLineAnim()
        {
            //if (lineItem == null)
            //{
            //    Pozhen();
            //}
            //var line = lineItem.gameObject.GetComponent<RectTransform>();
            //ILDotween.To(() => line.sizeDelta, (x) => { line.sizeDelta = x; }, new Vector2(0, 8f), 1f).SetEase(Ease.Linear);
            //yield return new WaitForSeconds(1f);
            yield return MianlineAnim.EndFlag;
        }

        /// <summary> 关卡通关特效 </summary>
        public IEnumerator PassCheckPointAnim()
        {
            animOver = false;
            ReleaseUIEffect(effect);
            var teffect = CreateUIEffect(CheckPoint.passeffect, gameObject.transform);
            teffect.gameObject.transform.localPosition = Vector3.zero;
            teffect.gameObject.SetParent(lineTf);
            yield return new WaitForSeconds(1f);
            effect = CreateUIEffect($"{CheckPoint.effect}", gameObject.transform);
            effect.gameObject.transform.localPosition = Vector3.zero;
            effect.gameObject.SetParent(lineTf);
            ReleaseUIEffect(teffect);
            ReleaseUIEffect(effect);//通关特效后取消法阵特效
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }

        //解锁动画
        public IEnumerator ShowUnLockAnim(bool flag = true)
        {
            animOver = false;
            if (SpecialType == 0)
            {
                //空白节点不做动画 //密码节点也不做动画
                Debug.Log($"logicNodeInfo{logicNodeInfo.LineNode.id}==>ShowUnLockAnim{logicNodeInfo.staus}");
                if (logicNodeInfo.staus != NodeInfoStaus.Hide)
                {
                    if (nodeConfig.nodetype != 0 && flag ||
        nodeConfig.nodetype == 0 && CheckPoint.type == 4 && flag)//迷阵里面的空白节点要播放解锁动画
                    {
                        Node.gameObject.SetActive(false);
                        image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                        // image.SetUIGray();
                        ReleaseUIEffect(effect);
                        var effectName = CommonTools.MainlineUnLockEffectStr(nodeConfig.nodetype);
                        if (CheckPoint.type == 3) //歧路里面 分路点是普通节点
                        {
                            if (nodeConfig.afternodeid.Count > 1)
                            {
                                var count = 0;
                                foreach (var item in nodeConfig.afternodeid)
                                {
                                    var config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(item);
                                    if (config != null && config.nodetype == 1) //分路点是普通节点
                                    {
                                        count++;
                                        if (count > 1)
                                        {
                                            effectName = UIEffectloader.ui_zxcg_chufa_wushi;
                                            break;
                                        }
                                    }
                                }

                            }
                        }
                        effect = CreateUIEffect(effectName, effectTf.transform);
                        effect.gameObject.transform.localPosition = Vector3.zero;
                        //var grayImage = effect.GetUIElement<Image>("grayImage");
                        //var normalImage = effect.GetUIElement<Image>("normalImage");
                        ////grayImage.SetUIGray();
                        //grayImage.SetSprite(nodeConfig.noderes, true);
                        //normalImage.SetSprite(nodeConfig.noderes, true);
                        effect.Play();
                        AudioManager.PlaySound(80);
                        yield return new WaitForSeconds(EffectTime);
                        Node.gameObject.SetActive(true);
                        NextOp.gameObject.SetActive(true);
                        CommItemTf.gameObject.SetActive(false);
                        PassNum.gameObject.SetActive(false);
                        image.Recovery();
                        image.gameObject.SetActive(true);
                        NameGo.SetActive(true);
                        diImage.Recovery();
                        ReleaseUIEffect(effect);
                        effect = null;
                    }
                    NextOp.gameObject.SetActive(nodeConfig.nodetype != 0);
                    CommItemTf.gameObject.SetActive(false);
                    ShowCurEffect();
                    //Select.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode == nodeConfig.id);
                    mainLineitem.raycastTarget = nodeConfig.nodetype != 0 && logicNodeInfo.staus == NodeInfoStaus.UnLock;
                    MainLineItemIsBattle = NextOp.activeSelf == true;
                }
            }
            else
            {
                Node.SetActive(true);
                NextOp.gameObject.SetActive(true);
                image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                CreateImageItemLight();
                NameGo.SetActive(true);
                ShowCurEffect();
                //Select.gameObject.SetActive(GameDocument.Instance.MainLineManager.NewMainLineProgress.LastOperationtNode == nodeConfig.id);
                mainLineitem.raycastTarget = nodeConfig.nodetype != 0 && logicNodeInfo.staus == NodeInfoStaus.UnLock;
                MainLineItemIsBattle = NextOp.activeSelf == true;
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }

        /// <summary>
        /// 迷阵解锁过的不需要动画
        /// </summary>
        /// <returns></returns>
        public IEnumerator PassUnlock()
        {
            animOver = false;
            NextOp.gameObject.SetActive(nodeConfig.nodetype != 0);
            CommItemTf.gameObject.SetActive(false);
            ShowCurEffect();
            //Select.gameObject.SetActive(nodeConfig.nodetype != 0);
            animOver = true;
            yield return MianlineAnim.EndFlag;
        }
        public IEnumerator ShowBossEffect(bool isRight)
        {
            if (isRight)
            {
                var effectPath = CommonTools.MainlineWeakEffectStr(nodeConfig.nodetype);
                effect = CreateUIEffect(effectPath, effectTf.transform);
            }
            else
            {
                var effectPath = CommonTools.MainlineEnhanceEffectStr(nodeConfig.nodetype);
                effect = CreateUIEffect(effectPath, effectTf.transform);
            }
            yield return new WaitForSeconds(1f);
            ReleaseUIEffect(effect);
            yield return MianlineAnim.EndFlag;
        }

        //秘境关卡从隐藏到显示 
        public IEnumerator ShowHidetoShow()
        {
            if (SpecialType == 0)
            {
                if (logicNodeInfo.staus != NodeInfoStaus.Pass)
                {
                    if (nodeConfig.nodetype != 0)
                    {
                        Node.SetActive(false);
                        ReleaseUIEffect(effect);
                        NextOp.gameObject.SetActive(false);
                        var effectPatch = CommonTools.MainlineShowEffectStr(nodeConfig.nodetype);
                        if (CheckPoint.type == 3 && nodeConfig.afternodeid.Count > 1) //歧路里面 分路点
                        {
                            effectPatch = UIEffectloader.ui_zxcg_weichufa_wushi;
                        }
                        effect = CreateUIEffect(effectPatch, effectTf.transform);

                        // var grayImage = effect.GetUIElement<Image>("Image_01");
                        // grayImage.SetSprite(nodeConfig.noderes, true);
                        //if (staus == NodeInfoStaus.Lock)
                        //{
                        //grayImage.SetUIGray();
                        //image.SetUIGray();
                        //}
                        //else if (staus == NodeInfoStaus.UnLock)
                        //{
                        //    image.Recovery();
                        //    grayImage.Recovery();
                        //}
                        effect.Play();
                        yield return new WaitForSeconds(EffectTime);
                        Node.SetActive(true);
                        ReleaseUIEffect(effect);
                        effect = null;
                    }
                    else
                    { //迷阵空白节点只显示底座
                        if (CheckPoint.type == 4)
                        {
                            ReleaseUIEffect(effect);
                            NextOp.gameObject.SetActive(false);
                            var effectPatch = CommonTools.MainlineShowEffectStr(nodeConfig.nodetype);
                            effect = CreateUIEffect(effectPatch, effectTf.transform);
                            effect.Play();
                            yield return new WaitForSeconds(EffectTime);
                            image.gameObject.SetActive(false);
                            diImage.gameObject.SetActive(true);
                            Node.SetActive(true);
                            ReleaseUIEffect(effect);
                            effect = null;
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(CheckPoint.effect))
                            {
                                if (logicNodeInfo.staus != NodeInfoStaus.Hide && CheckPoint.type != 5 && CheckPoint.id == GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint) //秘境的关卡特效是在显示秘境关卡的时候播放
                                {
                                    //已通关的关卡取消显示法阵
                                    string effectPatch = CheckPoint.effect;
                                    effect = CreateUIEffect(effectPatch, gameObject.transform.parent);
                                    effect.gameObject.transform.localPosition = Vector3.zero;
                                    effect.gameObject.SetParent(lineTf);
                                }
                            }
                        }

                    }
                }

            }
            else
            {
                image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
                NameGo.SetActive(true);
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
            yield return MianlineAnim.EndFlag;
        }

        public IEnumerator ShowHidetoPass()
        {
            if (nodeConfig.nodetype != 0)
            {
                //Node.SetActive(false);
                //ReleaseUIEffect(effect);
                //NextOp.gameObject.SetActive(false);
                //var effectPatch = CommonTools.MainlineShowEffectStr(nodeConfig.nodetype);
                //if (CheckPoint.type == 3 && nodeConfig.afternodeid.Count > 1) //歧路里面 分路点
                //{
                //    effectPatch = UIEffectloader.ui_zxcg_weichufa_wushi;
                //}
                //effect = CreateUIEffect(effectPatch, effectTf.transform);
                //effect.Play();
                //yield return new WaitForSeconds(1f);
                Node.SetActive(true);
                diImage.SetUIGray();
                image.gameObject.SetActive(false);
                ReleaseUIEffect(effect);
                effect = null;
            }
            yield return MianlineAnim.EndFlag;
        }

        /// <summary>
        /// 秘境关卡从隐藏到显示之前播放的关卡特效
        /// </summary>
        /// <returns></returns>
        public IEnumerator HidetoShowEffect()
        {
            string effectPatch = CheckPoint.effect;
            var tempEffect = CreateUIEffect(effectPatch, effectTf.transform);
            var timage = tempEffect.GetUIElement<Image>("Image_01");
            timage.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
            tempEffect.gameObject.transform.localPosition = new Vector3(0, 44f);
            //tempEffect.gameObject.SetParent(lineTf);
            yield return new WaitForSeconds(1f);
            image.Recovery();
            diImage.gameObject.SetActive(false);
            image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
            Node.gameObject.SetActive(true);
            NextOp.gameObject.SetActive(false);
            ReleaseUIEffect(tempEffect);
            image.SyncSpritePivot();
            image.SetNativeSize();
            yield return MianlineAnim.EndFlag;
        }
        //锁的状态
        public void ShowLock()
        {
            Node.SetActive(true);
            logicNodeInfo.staus = NodeInfoStaus.Lock;
            if (lineItem != null)
            {
                lineItem.Dispose();
            }
            NextOp.gameObject.SetActive(false);
            image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.noderes], true);
            //image.SetUIGray();
            if (CheckPoint.type == 3 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint == CheckPoint.id)
            {
                MistakeShow();
            }
        }
        //如果是歧路型节点要根据分路节点是否选择更新显示


        public IEnumerator ShowNone(NodeInfoStaus nodeInfo, NodeInfoStaus infoStaus)
        {
            NextOp.SetActive(false);
            if (nodeInfo != infoStaus)
            {
                image.SetSprite(GameDocument.Instance.StrImgeLib[nodeConfig.nodeoperatres], true);
                Node.gameObject.SetActive(false);
                var effectName = CommonTools.MainlinePassEffectStr(nodeConfig.nodetype);
                if (nodeConfig.nodetype != 4)//传送节不是播放插旗的动画不等0.5f
                    yield return new WaitForSeconds(0.5f);
                var teffect = CreateUIEffect(effectName, effectTf.transform);
                Node.gameObject.SetActive(false);
                yield return new WaitForSeconds(1f);
                ReleaseUIEffect(teffect);
                CommItemTf.SetActive(false);
                Node.gameObject.SetActive(true);
            }
            image.SyncSpritePivot();
            image.SetNativeSize();
            yield return MianlineAnim.EndFlag;
        }


        public void LockToShow()
        {
            if (CheckPoint.type == 3 && GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint == CheckPoint.id)
            {
                MistakeShow();
            }
        }

        public IEnumerator PassToPass()
        {
            var CheckPointConfig = GameDocument.Instance.MainLineManager.GetConfigByCheckPointId(GameDocument.Instance.MainLineManager.MainLineProgress.CurCheckPoint);
            if (CheckPointConfig != null && CheckPointConfig.type == 4 ||
                CheckPointConfig != null && CheckPointConfig.type == 3)
            {
                var teffect = CreateUIEffect(UIEffectloader.ui_chuansong_01, gameObject.transform);
                yield return new WaitForSeconds(1f);
                ReleaseUIEffect(teffect);
                //image.SetSprite(nodeConfig.nodeoperatres, true);
                //image.SetUIGray();
                image.gameObject.SetActive(false);
                diImage.SetUIGray();

            }
            yield return MianlineAnim.EndFlag;
        }

        protected override void OnHide()
        {
            ReleaseUIEffect(effect);
            if (lineItem != null)
                lineItem.Dispose();
            if (rewardItem != null)
            {
                rewardItem.Dispose();
            }
            if (imageLight!=null)
            {
                imageLight.Dispose();
            }
        }

        private void CreateLine(bool flag, Transform transform, RectTransform start, RectTransform end)
        {
            lineItem = CreateChildController<MainLineLineItem>(UIControllerBase.AssetList.MainLineLineItem, transform);
            float dic = Vector3.Distance(start.localPosition, end.localPosition);
            var line = lineItem.gameObject.GetComponent<RectTransform>();
            if (flag)
            {
                ILDotween.To(() => line.sizeDelta, (x) => { line.sizeDelta = x; }, new Vector2(dic, 8f), 1f).SetEase(Ease.Linear);
            }
            else
            {
                lineItem.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(dic, 8f);
            }
            var angle = Vector2.SignedAngle(Vector2.left, (start.position - end.position).normalized);
            lineItem.gameObject.transform.position = start.position;
            lineItem.gameObject.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0, 0, angle);

        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MainLineStageCanPlay };

        public IPointerClickHandler InterableUI => Nodebtn;
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.MainLineStageCanPlay)
            {
                return logicNodeInfo.staus == NodeInfoStaus.UnLock;
            }

            return false;
        }
    }

}

