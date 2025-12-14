using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using Excel;
using System.Linq;

namespace ETHotfix
{
    public class MainTaskChapterTitleItem : UIControllerBase, ILoopListItem<MainLineMission>
    {
        [UIFieldInit("select")]
        public GameObject select;

        [UIFieldInit("Text")]
        public Text name;

        [UIFieldInit("ItemBtn")]
        public ButtonEx ItemBtn;

        [UIFieldInit("bg")]
        public Image bg;

        [UIFieldInit("lock")]
        public Image lockimg;

        public Action<MainTaskChapterTitleItem> Clickaction;

        static readonly string color ="#d6827b";
        static readonly string color2 ="#ffe4bd";
        static readonly string color3 ="#999898";

        public MainLineMission CurData;
        protected override void OnAwake()
        {
            ItemBtn.onClick.Add(() =>
            {
                if (GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig.ContainsKey(CurData.id))
                {
                    if (GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(CurData.id))
                    {
                        Clickaction?.Invoke(this);
                    }
                    else
                    {
                        var CheckNodes = GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig[CurData.id];
                        if (CheckNodes != null && CheckNodes.Count > 0)
                        {
                            var firstCheck = CheckNodes[0];
                            if (firstCheck.nodelist.Count > 0)
                            {
                                var firstNode = firstCheck.nodelist[0];
                                var node = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(firstNode);
                                if (node != null && node.prevnodeid.Count > 0)
                                {
                                    var prevnode = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(node.prevnodeid[node.prevnodeid.Count - 1]);
                                    if (prevnode != null)
                                    {
                                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[69], GameDocument.Instance.MainLineManager.GetNodeName(prevnode.id)));
                                    }
                                }

                            }
                        }
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[68]);
                }
            });
        }

        public void SetData(MainLineMission data)
        {
            CurData = data;
            select.gameObject.SetActive(false);
            lockimg.gameObject.SetActive(!GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(data.id));
            if (GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig.ContainsKey(data.id))
            {
                bg.Recovery();
                if (GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(data.id))
                {
                    name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color);
                }
                else
                {
                    name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color3);
                }
            }
            else
            {
                bg.SetUIGray();
                name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color3);
            }
        }

        public void Select(MainLineMission item)
        {
            select.SetActive(item == CurData);
            if (GameDocument.Instance.MainLineManager.ChapterPassCheckPointConfig.ContainsKey(CurData.id))
            {
                bg.Recovery();
                if (item == CurData)
                {
                    Clickaction?.Invoke(this);
                    name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color2);
                }
                else
                {
                    lockimg.gameObject.SetActive(!GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(CurData.id));
                    if (GameDocument.Instance.MainLineManager.LogicNodesInfos.Keys.Contains(CurData.id))
                    {
                        name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color);
                    }
                    else
                    {
                        name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color3);
                    }
                }
            }
            else
            {
                bg.SetUIGray();
                name.text = GameDocument.Instance.StrLib[CurData.title].SetColorByForamt(color3);
            }
        }
    }


}
